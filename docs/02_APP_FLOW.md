# 02_APP_FLOW.md — Application & System Flows

## 1. Global Initialization Flow
1. Cashier/Admin opens the React web app.
2. App fetches `GET /branches`.
3. App checks `localStorage` for a previously selected `branchId`.
   - If valid and exists in the fetched list, set as active branch.
   - Otherwise, auto-select the first branch (or prompt to create one in Setup if none exist).
4. Active `branchId` is attached to Enrollment (`enrolledBranchId`) and Payment (`branchId`) requests.

---

## 2. Admin Setup Flow
1. **Create Branch:**
   - Admin enters Branch Name (and optional 3-digit code, or auto-generated).
   - `POST /branches` -> Inserts branch + initializes `branch_receipt_counters` row (`last_sequence = 0`) in a single DB transaction.
   - Invalidates Redis `branches:all` cache.
2. **Create Program with Courses:**
   - Admin enters Program Name and 1+ Courses (Name + integer Fee).
   - `POST /programs` -> Inserts program and its courses in a single DB transaction.
   - Invalidates Redis `programs:all` cache.
3. **Update Course Fee:**
   - Admin edits a course's fee.
   - `PATCH /courses/{courseId}` -> Updates `courses.fee` only. Existing `student_courses` snapshots remain untouched.
   - Invalidates Redis `programs:all` cache.

---

## 3. Student Enrollment Flow (ভর্তি)
1. Cashier ensures their active branch is selected in the top bar.
2. Cashier opens the **Enrollment** screen.
3. Cashier inputs:
   - Student Name, Mobile Number
   - Selects a Program -> UI displays available courses with current fees.
   - Checks 1 or more Courses.
   - Enters Discount % (`0` - `100`, max 2 decimals).
4. Cashier clicks **Save (ভর্তি করুন)**.
5. Backend (`POST /students`):
   - Validates inputs and ensures all selected courses belong to the selected program.
   - Checks duplicate enrollment (same mobile + same program -> `409 Conflict`).
   - Snapshots current course fees.
   - Calculates `totalFee`, `totalDiscount` (Half-Up), `totalPayable`, and allocates course-wise discount (adjusting rounding remainder on the last course so sums match exactly).
   - Inserts `students` and `student_courses` in a single transaction.
6. UI displays the confirmation summary showing course-wise fee, discount, payable, and a link to Student Details.

---

## 4. Payment Collection Flow (টাকা নেওয়া) — Concurrency & Idempotency Safe
1. Cashier opens **Student Details** (`GET /students/{studentId}`).
2. Cashier enters Payment Amount (integer > 0) and optionally `receivedAt` (in `Asia/Dhaka` time).
3. Frontend generates a unique UUID `Idempotency-Key` when the form is ready/submitted, disables the submit button, and sends `POST /students/{studentId}/payments` with header `Idempotency-Key: <uuid>` and `branchId` (from global selector).
4. **Backend Execution Flow:**
   - **Step A (Idempotency Check):** Check Redis for `idemp:payment:{key}`.
     - If completed response exists -> return cached response immediately.
     - If in-progress lock exists -> return `409 Conflict` (duplicate in-flight request).
     - Otherwise, acquire short-TTL Redis lock (`SET NX`).
   - **Step B (Validation):** Validate `amount > 0` (integer) and `receivedAt <= UtcNow` (if provided; else `UtcNow`).
   - **Step C (Database Transaction with Deterministic Lock Ordering):**
     1. Lock the student row: `SELECT * FROM students WHERE id = @studentId FOR UPDATE`. (Serializes all concurrent payments/reversals for this student).
     2. Compute current due: `totalPayable - SUM(non-reversed payments)`.
     3. If `amount > due` -> Rollback transaction, release Redis lock, return `422 Unprocessable Entity` with clear message.
     4. Lock the branch receipt counter row: `SELECT * FROM branch_receipt_counters WHERE branch_id = @branchId FOR UPDATE`.
     5. Increment `last_sequence = last_sequence + 1`.
     6. Format 10-digit receipt number: `{branch.code:D3}{last_sequence:D7}`.
     7. Insert into `payments` table.
     8. Commit transaction. *(If anything fails before commit, `last_sequence` rolls back automatically -> 100% gapless).*
   - **Step D (Idempotency Save):** Store response in Redis under `idemp:payment:{key}` (TTL: 24 hours).
5. UI displays success toast with the generated 10-digit Receipt Number and refreshes Student Details.

---

## 5. Payment Reversal Flow (Reverse)
1. On **Student Details**, cashier clicks **Reverse** next to a non-reversed payment.
2. Modal/inline form prompts for mandatory **Reason**.
3. Frontend sends `POST /payments/{paymentId}/reversal` with `Idempotency-Key` header and disables the button.
4. **Backend Execution Flow:**
   - **Step A (Idempotency Check):** Check Redis for `idemp:reversal:{key}`.
   - **Step B (Database Transaction):**
     1. Fetch payment to get `studentId`. If not found -> `404 Not Found`.
     2. Lock the student row: `SELECT * FROM students WHERE id = @studentId FOR UPDATE`. (Blocks concurrent payments on the same student).
     3. Re-check if `payment_reversals` already has a record for `paymentId`. If yes -> Rollback and return `409 Conflict`.
     4. Insert into `payment_reversals` with `reason`, `reversed_at = UtcNow`, and `branch_id = payment.branch_id` (original payment's branch).
     5. Commit transaction.
   - **Step C (Idempotency Save):** Store response in Redis.
5. UI refreshes Student Details: the payment is marked as **Reversed** (button disabled/hidden), reversal entry appears in history, and student's `due` increases by the reversed amount.

---

## 6. Daily Collection Report Flow (দৈনিক Collection)
1. Cashier opens **Daily Collection** screen.
2. Defaults to the currently selected Branch and today's date in `Asia/Dhaka` (`YYYY-MM-DD`).
3. Frontend calls `GET /branches/{branchId}/collections?date=YYYY-MM-DD`.
4. Backend converts `YYYY-MM-DD` (in `Asia/Dhaka`) to UTC start/end timestamps:
   - `startUtc = YYYY-MM-DD 00:00:00 +06:00` converted to UTC.
   - `endUtc = (YYYY-MM-DD + 1 day) 00:00:00 +06:00` converted to UTC.
5. Backend queries:
   - All `payments` where `branch_id = @branchId` AND `received_at >= startUtc AND received_at < endUtc`.
   - All `payment_reversals` joined with `payments` where `payments.branch_id = @branchId` AND `reversed_at >= startUtc AND reversed_at < endUtc`.
6. Returns `totalCollected`, `totalReversed`, `netCollection` (`totalCollected - totalReversed`), and itemized lists of payments and reversals.

---

## 7. Bonus: Branch Due Report Flow
1. User opens **Branch Due Report** screen (or tab).
2. Selects a Branch (defaults to active branch).
3. Frontend calls `GET /branches/{branchId}/due-report`.
4. Backend aggregates all students where `enrolled_branch_id = @branchId`, computes each student's due, groups by `program_id`, and returns program-wise student count, total payable, total paid, total due, and grand total due.