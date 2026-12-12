# Comprehensive Test Cases — Student Fee & Due Ledger

Verified test cases (via live API execution, Playwright E2E Chrome testing with real data, dual-instance concurrency & Redis failover tests, xUnit unit/concurrency tests, and Vitest + React Testing Library) are marked `- [x]`. Only `TC-125` remains unchecked (`- [ ]`) because the `k6` CLI is not installed in this environment.

---

## 1. Environment, Startup & Infrastructure

- [x] **TC-001:** Verify Backend starts cleanly via `dotnet run` (or configured launch profile) and serves API + Swagger UI on configured HTTP URLs (localhost and private network IP) without unhandled startup exceptions.
- [x] **TC-002:** Verify EF Core Code-First migrations apply cleanly to an empty PostgreSQL database (`dotnet ef database update`) creating all required tables, foreign keys, check constraints, and unique indexes without manual SQL table scripts.
- [x] **TC-003:** Verify Backend reads PostgreSQL connection string from `.env` / environment variables (`DB_HOST`, `DB_NAME`, `DB_USER`, `DB_PASS`) cleanly.
- [x] **TC-004:** Verify Frontend starts cleanly via `npm run dev` and targets `VITE_API_BASE_URL` (falling back to `VITE_BACKEND_API_URL` and defaulting to `http://localhost:8080`).
- [x] **TC-005:** Verify Redis connection succeeds on port `6379` for idempotency locking and master-data read-through caching.
- [x] **TC-006:** Verify **Redis Outage Resilience** (`AbortOnConnectFail = false`): stop Redis, confirm backend still starts, serves `GET /branches`, `GET /programs`, `POST /students`, `POST /students/{id}/payments`, and `POST /payments/{id}/reversal` using PostgreSQL `SELECT ... FOR UPDATE` row locks without crashing.
- [x] **TC-007:** Verify unknown frontend routes (e.g., `/non-existent-route`) render the fallback `No Page Found!!` page instead of a blank screen.
- [x] **TC-008:** Verify `ErrorBoundary` catches an unexpected React render exception and displays `Something went wrong` with a functional `Reload Application` button.

---

## 2. Master Data — Branches (`POST /branches`, `GET /branches`, Global Branch Selector)

### 2.1 Branch Creation & Validation
- [x] **TC-009:** `POST /branches` with valid `name` (e.g., `"Dhaka Main"`) and explicit 3-digit numeric `code` (`"001"`) returns `201 Created`, initializes `BranchReceiptCounters.LastSequence = 0` atomically, and persists in PostgreSQL.
- [x] **TC-010:** `POST /branches` with `code` omitted / blank auto-assigns the next available 3-digit code (`"001"` on empty DB, `"002"` after `"001"`, preserving leading zeros).
- [x] **TC-011:** `POST /branches` auto-code generation fills or skips used codes properly when custom codes exist (e.g., if `"001"` and `"003"` exist, verify sequential auto-assign picks next free code up to `"999"` without colliding).
- [x] **TC-012:** `POST /branches` with leading/trailing whitespace in `name` or `code` (e.g., `"  Dhaka Main  "`, `" 005 "`) trims cleanly before uniqueness check and persistence.
- [x] **TC-013:** `POST /branches` with `null` request body returns `400 Bad Request` (`status: false`, clear message).
- [x] **TC-014:** `POST /branches` with empty or whitespace-only `name` returns `400 Bad Request` (`"Branch name is required."`).
- [x] **TC-015:** `POST /branches` with `name` of exactly `150` characters succeeds (`201 Created`), while `151` characters fails with `400 Bad Request` (`"Branch name cannot exceed 150 characters."`).
- [x] **TC-016:** `POST /branches` with invalid `code` formats (`"1"`, `"01"`, `"1234"`, `"A01"`, `"-01"`, `"00a"`) fails with `400 Bad Request` (`"Branch code must be a 3-digit numeric string (e.g., 001)."`).
- [x] **TC-017:** `POST /branches` with duplicate `name` (exact or case-insensitive, e.g., `"dhaka main"` vs `"Dhaka Main"`) fails with `409 Conflict`.
- [x] **TC-018:** `POST /branches` with duplicate `code` (`"001"`) fails with `409 Conflict`.
- [x] **TC-019:** `POST /branches` when branch code limit (`999`) is exhausted fails gracefully with `422 Unprocessable Entity`.
- [x] **TC-020:** Verify failed `POST /branches` rolls back cleanly so no orphaned `BranchReceiptCounters` row is left behind.

### 2.2 Branch Listing, Caching & Top-Bar Global Selector UI
- [x] **TC-021:** `GET /branches` returns all branches ordered deterministically with `200 OK` and `ApiResponse` envelope (`status: true`, `code: 200`, `message`, `data`).
- [x] **TC-022:** Verify Redis caching for branches (`cache:branches:all`, 10-minute TTL): first `GET /branches` populates Redis, second `GET /branches` reads from Redis, and `POST /branches` invalidates `cache:branches:all` so the new branch appears immediately.
- [x] **TC-023:** Initial page load with existing branches auto-selects the first branch when `localStorage.active_branch_id` is absent or invalid, and persists it in `localStorage`.
- [x] **TC-024:** Switching branch via the top-bar Global Branch Selector updates the `Active Counter: XXX - Name` chip, persists `active_branch_id` in `localStorage`, and survives full browser refresh (`F5`).
- [x] **TC-025:** Opening the app when `0` branches exist displays the warning banner (`No branches have been created yet. Create a branch in Setup first.`) with working `Go to Setup` link on all non-Setup routes.
- [x] **TC-026:** Creating a branch in Setup UI triggers a **Success Snackbar**, clears the form fields, and automatically refreshes the Branches table + Global Branch Selector.
- [x] **TC-027:** Failing to create a branch (duplicate name/code or client validation) displays an inline form error Alert and triggers an **Error Snackbar** on API failure.
- [x] **TC-028:** Loading `GET /branches` on startup **never** triggers a Success Snackbar.

---

## 3. Master Data — Programs & Courses (`POST /programs`, `GET /programs`, `PATCH /courses/{courseId}`)

### 3.1 Program & Course Creation
- [x] **TC-029:** `POST /programs` with valid program `name` and 1 course (`name`, integer `fee >= 0`) returns `201 Created` with persisted program and course IDs.
- [x] **TC-030:** `POST /programs` with multiple courses (including a `0 BDT` free bonus/orientation course) returns `201 Created` and stores all courses in one atomic transaction.
- [x] **TC-031:** `POST /programs` with `null` body or empty/whitespace program `name` returns `400 Bad Request`.
- [x] **TC-032:** `POST /programs` with program `name` > `200` characters returns `400 Bad Request` (`200` chars boundary succeeds).
- [x] **TC-033:** `POST /programs` with empty or missing `courses` array returns `400 Bad Request` (`"At least one course is required."`).
- [x] **TC-034:** `POST /programs` where any course has empty `name` or `name` > `200` characters returns `400 Bad Request` (and rolls back entire program creation).
- [x] **TC-035:** `POST /programs` with duplicate course names inside the same program (case-insensitive, e.g., `"React"` and `"react"`) returns `400 Bad Request`.
- [x] **TC-036:** `POST /programs` where any course has negative fee (`-1` or `-500`) or non-integer decimal fee returns `400 Bad Request`.
- [x] **TC-037:** `POST /programs` with duplicate program `name` (case-insensitive) fails with `409 Conflict`.
- [x] **TC-038:** Setup UI allows dynamically adding multiple course rows (`Add Course`), deleting rows (`DeleteOutlineIcon` disabled when only 1 row remains), validates integer fees, and displays **Success Snackbar** on creation or **Error Snackbar** on failure.

### 3.2 Course Fee Update & Snapshot Immutability
- [x] **TC-039:** `PATCH /courses/{courseId}` with valid non-negative integer `fee` (including `0`) updates `Courses.Fee`, refreshes `Courses.UpdatedAt`, and returns `200 OK`.
- [x] **TC-040:** `PATCH /courses/{courseId}` with negative fee (`-100`) returns `400 Bad Request`.
- [x] **TC-041:** `PATCH /courses/{courseId}` for non-existent `courseId` (or `<= 0`) returns `404 Not Found` / `400 Bad Request`.
- [x] **TC-042:** **Historical Enrollment Immutability Check:**
  1. Create Course A (`fee = 5000`).
  2. Enroll Student 1 into Course A -> `totalPayable = 5000`, `due = 5000`.
  3. Update Course A via `PATCH /courses/{courseId}` to `fee = 7000`.
  4. Verify Student 1's `Courses[0].Fee`, `TotalFee`, `TotalPayable`, and `Due` remain `5000` (unchanged!).
  5. Enroll Student 2 into Course A -> `totalPayable = 7000`, `due = 7000`.
- [x] **TC-043:** Redis cache `cache:programs:all` is populated on `GET /programs`, invalidated on both `POST /programs` and `PATCH /courses/{courseId}`.
- [x] **TC-044:** Inline fee edit in Setup UI (`Edit Fee` -> `Save` / `Cancel`) triggers **Success Snackbar** (`Course fee updated to X BDT!`) on success and **Error Snackbar** on failure; `GET /programs` never triggers a Success Snackbar.

---

## 4. Student Enrollment & Financial Math (`POST /students`, Enroll UI)

### 4.1 Enrollment Happy Paths & Financial Rounding
- [x] **TC-045:** Enroll a student in 1 course with `0%` discount -> `totalDiscount = 0`, `totalPayable = totalFee`, `due = totalPayable`, `enrolledBranchId = activeBranchId`.
- [x] **TC-046:** Enroll a student with `100%` discount -> `totalDiscount = totalFee`, `totalPayable = 0`, `due = 0` (`Fully Paid` immediately).
- [x] **TC-047:** Enroll a student with **Half-Up (`AwayFromZero`)** boundary: e.g., `fee = 350`, `discountPercent = 25` -> `350 * 25 / 100 = 87.5` -> rounds **up** to `88`, `totalPayable = 262` (not `87` / banker's rounding).
- [x] **TC-048:** Enroll a student with even midpoint boundary: e.g., `fee = 250`, `discountPercent = 25` -> `62.5` -> rounds up to `63`, `totalPayable = 187`.
- [x] **TC-049:** **Multi-Course Remainder Allocation Invariant:** Enroll with 3 courses whose per-course rounded discounts differ from `totalDiscount` (e.g., `fee = 333, 333, 333`, `discountPercent = 10` -> `totalFee = 999`, `totalDiscount = 100`, individual `33, 33` -> last course gets `34`). Verify `SUM(course.Discount) == totalDiscount`, `SUM(course.Payable) == totalPayable`, and `0 <= course.Discount <= course.Fee`.
- [x] **TC-050:** **Zero-Fee Last Course Clamping Edge Case:** Enroll with `[Course A: 350 BDT, Course B: 0 BDT]` and `discountPercent = 25` -> `totalDiscount = 88`, Course B discount must stay `0` (never negative or > `0`), and clamping keeps `SUM(course.Discount) == 88` cleanly.
- [x] **TC-051:** Verify **Frontend Live Fee Preview** (`calculateDiscountPreview`) produces the exact same per-course `fee`, `discount`, `payable`, `totalFee`, `totalDiscount`, and `totalPayable` integers as the backend `DiscountCalculator` across all edge cases (`0%`, `100%`, `33.33%`, `87.5` midpoint, `0` fee courses).

### 4.2 Enrollment Validation & Conflicts
- [x] **TC-052:** `POST /students` with `null` body returns `400 Bad Request`.
- [x] **TC-053:** `POST /students` with empty `name` or `name > 150` chars returns `400 Bad Request` (`150` chars succeeds).
- [x] **TC-054:** `POST /students` with empty `mobile` or `mobile > 20` chars returns `400 Bad Request`.
- [x] **TC-055:** `POST /students` with `branchId <= 0` or non-existent `branchId` returns `400` / `404`.
- [x] **TC-056:** `POST /students` with `programId <= 0` or non-existent `programId` returns `400` / `404`.
- [x] **TC-057:** `POST /students` with empty `courseIds` array returns `400 Bad Request`.
- [x] **TC-058:** `POST /students` with duplicate IDs in `courseIds` (e.g., `[1, 1, 2]`) deduplicates cleanly and charges each course only once.
- [x] **TC-059:** `POST /students` containing a `courseId` that does not exist returns `404 Not Found`.
- [x] **TC-060:** `POST /students` containing a valid `courseId` that belongs to a **different program** returns `400 Bad Request` (`"All selected courses must belong to the chosen program."`).
- [x] **TC-061:** `POST /students` with `discountPercent < 0` (e.g., `-0.01`), `discountPercent > 100` (e.g., `100.01`), or more than 2 decimal places (e.g., `12.345`) returns `400 Bad Request`.
- [x] **TC-062:** **Duplicate Enrollment Check:** Enrolling the same `mobile` (even with leading/trailing spaces) into the **same program** returns `409 Conflict`.
- [x] **TC-063:** Enrolling the same `mobile` into a **different program** succeeds (`201 Created`), creating a separate student ledger record.
- [x] **TC-064:** Enroll UI checks: changing selected Program clears previously checked courses; Save button is disabled if no active branch is selected; successful enrollment triggers **Success Snackbar**, renders Enrollment Breakdown card with `View Student Details` & `Enroll Another Student` actions; error triggers **Error Snackbar**.

---

## 5. Student Directory, Search, Pagination & Ledger Details (`GET /students`, `GET /students/{studentId}`)

### 5.1 Directory Pagination & Search
- [x] **TC-065:** `GET /students` returns `WithPagination<StudentSummaryDto>` containing `count`, `rows`, `page`, `perPage`, and `pages`.
- [x] **TC-066:** Pagination boundaries: with 25 students and `perPage = 10`, verify `page = 1` returns 10 rows, `page = 2` returns 10 rows, `page = 3` returns 5 rows (`pages = 3`, `count = 25`), and `page = 4` returns 0 rows cleanly.
- [x] **TC-067:** `GET /students` with invalid pagination params (`page = 0`, `page = -1`, `perPage = 0`, `perPage = 1000`) clamps/normalizes safely without server exception.
- [x] **TC-068:** Search by partial student `name` (case-insensitive) via `searchKey` filters students accurately and recalculates `count` and `pages`.
- [x] **TC-069:** Search by partial `mobile` number via `searchKey` (and legacy `search` query param alias) filters matching students accurately.
- [x] **TC-070:** Search input with special characters (`'`, `%`, `_`, `\`, `;--`) executes safely via parameterized queries without SQL injection or 500 errors.
- [x] **TC-071:** Typing in the Students List search box debounces requests (`300ms`), resets UI pagination to page `0` (page 1), and **never** triggers a Success Snackbar.
- [x] **TC-072:** Directory displays students from **all branches**, clearly showing `Enrolled Branch`, `Total Payable`, `Total Paid`, and `Due` (or green `Paid` chip when `due == 0`).

### 5.2 Student Details & Ledger History
- [x] **TC-073:** `GET /students/{studentId}` returns full `StudentDetailDto` with branch, program, enrolled courses snapshot (`fee`, `discount`, `payable`), financial totals (`totalFee`, `totalDiscount`, `totalPayable`, `totalPaid`, `due`), and chronological payment + reversal history.
- [x] **TC-074:** `GET /students/{studentId}` for non-existent or `<= 0` ID returns `404 Not Found` (`"Student with ID X was not found."`), and UI shows an error Alert + `Back to Students` button (no blank crash).
- [x] **TC-075:** Student Details UI displays `Fully Paid` chip in header and hides the `Collect Payment` form showing `This student has Fully Paid all fees. No due remaining.` when `due == 0`.
- [x] **TC-076:** `GET /students/{studentId}` **never** triggers a Success Snackbar.

---

## 6. Payment Collection (`POST /students/{studentId}/payments`)

### 6.1 Core Payment & Cross-Branch Rules
- [x] **TC-077:** Full single payment (`amount == due`) returns `201 Created`, sets `due = 0`, `totalPaid = totalPayable`, and generates 10-digit receipt `{BranchCode:D3}0000001`.
- [x] **TC-078:** Multi-installment partial payments (e.g., due `5000` -> pay `2000` -> due `3000` -> pay `1500` -> due `1500` -> pay `1500` -> due `0`) preserve exact sums and sequential receipt numbers.
- [x] **TC-079:** **Cross-Branch Collection:** Student enrolled in Branch `001` pays an installment at Branch `002` -> succeeds, payment `branchId = 2`, receipt begins with `002`, Branch `002`'s receipt counter increments (Branch `001`'s does not).
- [x] **TC-080:** Payment `receivedAt` omitted defaults to current UTC timestamp (formatted in `Asia/Dhaka` UTC+6 in UI).
- [x] **TC-081:** Payment `receivedAt` supplied with a past `Asia/Dhaka` timestamp (`YYYY-MM-DDTHH:mm:00+06:00`) succeeds and stores exact instant in `timestamptz`.
- [x] **TC-082:** Payment `receivedAt` in the future (compared against `DateTime.UtcNow`, e.g. +5 minutes or +1 day) fails with `400 Bad Request`.

### 6.2 Validation & Overpayment Protection
- [x] **TC-083:** `POST /students/{studentId}/payments` with `null` body returns `400 Bad Request`.
- [x] **TC-084:** `POST /students/{studentId}/payments` with `studentId <= 0`, `branchId <= 0`, or non-existent `studentId` / `branchId` returns `400` / `404`.
- [x] **TC-085:** `POST /students/{studentId}/payments` with `amount <= 0` (`0`, `-100`) or decimal amount returns `400 Bad Request`.
- [x] **TC-086:** **Overpayment Prevention (`due + 1`):** When `due = 3000`, submitting `amount = 3001` fails with `422 Unprocessable Entity` (`"Payment exceeds remaining due (Current Due: 3000 BDT)."`).
- [x] **TC-087:** **Zero-Due Payment Attempt:** When `due == 0`, submitting `amount = 1` fails with `422 Unprocessable Entity`.
- [x] **TC-088:** Verify failed `422` overpayment or `404` branch error **never increments** `BranchReceiptCounters.LastSequence` (next valid payment gets exact next integer without gap).

### 6.3 Receipt Numbering & Idempotency
- [x] **TC-089:** Receipt number format is strictly 10 numeric digits `BBBSSSSSSS` (`^[0-9]{10}$`), e.g. `0010000001` -> `0010000002` -> ... -> `0010000010`.
- [x] **TC-090:** Branch counter limit check: when `LastSequence >= 9999999`, further payment fails gracefully with `422 Unprocessable Entity`.
- [x] **TC-091:** **Idempotency-Key Replay (Same Key, After Success):** Sending the exact same `Idempotency-Key` header twice for `POST /students/{id}/payments` creates only **1** DB `Payments` row, increments counter only **once**, and returns the cached receipt DTO on the second call.
- [x] **TC-092:** **Idempotency-Key Lock Release on Failure:** Sending `Idempotency-Key: K1` with an invalid/rejected `amount > due` (`422`) releases the Redis key so retrying with corrected `amount <= due` (even with `K1` or rotated key) succeeds.
- [x] **TC-093:** **UI Double-Click Protection:** Rapidly double-clicking `Collect Payment` disables the button immediately while `isLoading === true` and shares a single generated `idempotencyKey` per submission attempt.
- [x] **TC-094:** On success, Payment form clears `amount` and `receivedAt`, rotates the next `idempotencyKey`, triggers **Success Snackbar** (`Payment collected! Receipt #: ...`), displays inline receipt alert, and refreshes `StudentDetails`; on failure, triggers **Error Snackbar** and rotates key for retry.

---

## 7. Payment Reversal (`POST /payments/{paymentId}/reversal`)

- [x] **TC-095:** `POST /payments/{paymentId}/reversal` with mandatory non-empty `reason` succeeds (`200 OK` / `201`), creates `PaymentReversals` row, restores student `due` by payment `amount`, and reduces `totalPaid` by `amount`.
- [x] **TC-096:** **Single Reversal Rule:** Submitting a second `POST /payments/{paymentId}/reversal` on an already-reversed payment fails with `409 Conflict` (`"Payment X has already been reversed."`), leaving DB unchanged (`PaymentReversals` has unique index on `PaymentId`).
- [x] **TC-097:** **Empty / Missing Reason Validation:** Submitting empty, `null`, or whitespace-only `reason` fails with `400 Bad Request` (`"Reversal reason cannot be empty."`).
- [x] **TC-098:** `POST /payments/{paymentId}/reversal` for non-existent `paymentId` or `paymentId <= 0` fails with `404` / `400`.
- [x] **TC-099:** **Immutability — No Edit/Delete:** Verify no `PUT`, `PATCH`, or `DELETE` endpoint exists for `/payments/{id}` (requests return `404` / `405`).
- [x] **TC-100:** **Receipt Number Permanence:** Reversing receipt `0010000001` never reuses `0010000001`; the next payment collected at Branch `001` receives `0010000002`.
- [x] **TC-101:** **Post-Reversal Re-payment:** Student with `payable = 5000` pays `5000` (`due = 0`), payment is reversed (`due = 5000`), student can now pay `5000` (or `2000` + `3000`) cleanly.
- [x] **TC-102:** **Cross-Branch Reversal Attribution:** Student pays at Branch `001`. Cashier switches global selector to Branch `002` and reverses the payment -> `PaymentReversals.BranchId` is saved as **Branch `001`** (original payment's branch).
- [x] **TC-103:** **Idempotency-Key Replay on Reversal:** Retrying `POST /payments/{id}/reversal` with the same `Idempotency-Key` returns cached reversal response without throwing `409 Conflict` or creating a duplicate record.
- [x] **TC-104:** **Reverse Modal UI:** Clicking `Reverse` opens modal, enforces non-empty reason, disables `Confirm Reverse` during submission, closes modal on success, disables `Reverse` button on reversed rows, displays `Reversed` chip + reason + `Asia/Dhaka` timestamp, updates `Current Due`, and triggers **Success/Error Snackbar**.

---

## 8. Daily Collection Report (`GET /branches/{branchId}/collections?date=YYYY-MM-DD`)

- [x] **TC-105:** `GET /branches/{branchId}/collections` with omitted `date` defaults to today's date in `Asia/Dhaka` (`UTC+6`), even if the backend server OS runs in UTC or another timezone.
- [x] **TC-106:** `GET /branches/{branchId}/collections?date=YYYY-MM-DD` returns accurate `totalCollected`, `totalReversed`, `netCollection = totalCollected - totalReversed`, itemized `payments`, and itemized `reversals`.
- [x] **TC-107:** **`Asia/Dhaka` Day Boundary (Start of Day):** Payment at `2026-12-12T00:00:00+06:00` (`2026-12-11T18:00:00Z`) appears in `date=2026-12-12` and is **excluded** from `date=2026-12-11`.
- [x] **TC-108:** **`Asia/Dhaka` Day Boundary (End of Day):** Payment at `2026-12-12T23:59:59+06:00` (`2026-12-12T17:59:59Z`) appears in `date=2026-12-12` and is **excluded** from `date=2026-12-13`.
- [x] **TC-109:** **Same-Day Reversal Reconciliation:** Payment `2000 BDT` collected and reversed on `2026-12-12` -> report for `2026-12-12` shows `totalCollected = 2000`, `totalReversed = 2000`, `netCollection = 0`, payment chip shows `Reversed Later`, and reversal appears in `Reversals Processed`.
- [x] **TC-110:** **Cross-Day Historical Immutability:**
  1. Payment `2000 BDT` collected on `2026-12-11`.
  2. Verify `date=2026-12-11` shows `netCollection = 2000`.
  3. Reverse that payment on `2026-12-12`.
  4. Verify `date=2026-12-11` **still** shows `totalCollected = 2000`, `totalReversed = 0`, `netCollection = 2000` (historical report unchanged!).
  5. Verify `date=2026-12-12` shows `totalReversed = 2000` and `netCollection = TotalDay12Collected - 2000` (negative `netCollection` displayed properly in UI with red highlight).
- [x] **TC-111:** **Cross-Branch Reversal Reporting:** Payment collected at Branch `001` reversed while Cashier operates on Branch `002` appears in **Branch `001`**'s `Reversals Processed` and does **not** reduce **Branch `002`**'s net collection.
- [x] **TC-112:** Validation: invalid `date` format (`"12-12-2026"`, `"2026-02-30"`, `"invalid"`) returns `400 Bad Request`; `branchId <= 0` returns `400`; non-existent `branchId` returns `404 Not Found`.
- [x] **TC-113:** Daily Collection UI defaults to global active branch and today's Dhaka date, renders clickable student links to `/students/:id`, and **never** shows a Success Snackbar on fetch.

---

## 9. Branch Due Report (`GET /branches/{branchId}/due-report`)

- [x] **TC-114:** `GET /branches/{branchId}/due-report` aggregates all students whose `EnrolledBranchId == branchId`, grouped by Program, calculating `totalStudents`, `studentsWithDue`, `totalPayable`, `totalPaid`, `totalDue`, `grandTotalPayable`, `grandTotalPaid`, `grandTotalDue`.
- [x] **TC-115:** Cross-branch payments made at Branch `002` by a student enrolled in Branch `001` still reduce that student's due under **Branch `001`**'s Due Report, and that student is **not** counted under Branch `002`'s Due Report.
- [x] **TC-116:** Fully paid students (`due == 0`) are counted in `totalStudents` and `totalPaid`, but **excluded** from `studentsWithDue`.
- [x] **TC-117:** Payment reversal increases the student's `totalDue` and `studentsWithDue` in their enrolled branch's Due Report immediately.
- [x] **TC-118:** Branch with `0` enrolled students returns `200 OK` with `programs: []` and all grand totals equal to `0`; UI displays `No students enrolled in this branch.`.
- [x] **TC-119:** Invalid (`<= 0`) or non-existent `branchId` returns `400` / `404`; UI shows error Alert and **never** triggers a Success Snackbar.

---

## 10. Concurrency, Race Conditions & Load Testing (`k6` & xUnit Integration)

- [x] **TC-120:** **50+ Concurrent Payments Overpayment Test:** Fire `50+` simultaneous `POST /students/{id}/payments` requests for the same student exceeding `due` (e.g., `due = 5000`, 50 requests x `500 BDT`) -> exactly `10` succeed (`201`), `40` fail (`422`), final `due == 0`, `totalPaid == 5000` (zero overpayment).
- [x] **TC-121:** **100+ Concurrent Payments Gapless Receipts Test:** Fire `100+` simultaneous `POST /students/{id}/payments` requests across multiple students on a branch -> all successful receipts are unique 10-digit strings forming a contiguous, **zero-gap** sequence `LastSequence + 1 .. LastSequence + SuccessCount`.
- [x] **TC-122:** **Concurrent Reversal Race Test:** Fire `20` simultaneous `POST /payments/{id}/reversal` requests with different `Idempotency-Key` values on the same payment -> **exact 1** succeeds, `19` fail with `409 Conflict`, and student's due is restored by `1x` payment amount (never `20x`).
- [x] **TC-123:** **Concurrent Payment + Reversal Serialization (Deadlock-Free):** Simultaneously fire payments and reversals targeting the same student across parallel connections -> deterministic `Students -> BranchReceiptCounters` lock order completes without PostgreSQL deadlocks (`40P01`) and preserves exact `due = totalPayable - SUM(non-reversed payments)`.
- [x] **TC-124:** **Multi-Instance Horizontal Scaling Check:** Run 2+ backend instances pointing to the same PostgreSQL & Redis; run concurrent payment load split across both instances -> invariants (`0` overpayments, `0` duplicate/gapped receipts, shared Redis idempotency) hold cleanly.
- [ ] **TC-125:** **k6 Load Test (`load-tests/k6-payment-concurrency.js`):** Execute k6 concurrency suite against live backend -> verify `0` overpayments, `100%` unique gapless receipts, `422`/`409` handled as expected domain rejections, and `p95` response latency stays within acceptable thresholds. *(Requires `k6` CLI installed locally.)*

---

## 11. Database Schema & EF Core Integrity

- [x] **TC-126:** Verify PostgreSQL unique constraints block direct duplicate inserts even bypassing application validation (`Branches.Code`, `Branches.Name`, `Programs.Name`, `Courses(ProgramId, Name)`, `Students(Mobile, ProgramId)`, `Payments.ReceiptNumber`, `PaymentReversals.PaymentId`).
- [x] **TC-127:** Verify PostgreSQL check constraints reject invalid raw inserts (`Payments.Amount <= 0`, `Students.DiscountPercent < 0 or > 100`, `Courses.Fee < 0`, `BranchReceiptCounters.LastSequence < 0`).
- [x] **TC-128:** Verify `DeleteBehavior.Restrict` foreign keys prevent accidental deletion of a Branch, Program, Course, Student, or Payment that has financial history.
- [x] **TC-129:** Verify automatic audit timestamps (`CreatedAt`, `UpdatedAt`) are populated on entity creation and `UpdatedAt` updates automatically on entity modification (e.g., `Course.Fee` update or `BranchReceiptCounter.LastSequence` increment).

---

## 12. UI/UX, English Localization, Casing & Snackbar Rules

- [x] **TC-130:** Verify **100% English Localization**: inspect all pages (`Setup`, `Enroll`, `Students`, `Student Details`, `Daily Collection`, `Due Report`), nav links, dialogs, alerts, and snackbars — zero Bengali or non-English strings exist anywhere.
- [x] **TC-131:** Verify **Zero Technical Casing Leaks**: inspect all user-visible labels, badges, headers, placeholders, and error messages across the frontend — zero `camelCase` (`branchId`, `discountPercent`), `PascalCase` (`CourseFee`), or `snake_case` (`active_branch_id`, `payment_id`) strings are shown to users.
- [x] **TC-132:** Verify **Modification vs GET Snackbar Policy**:
  - Every `Create` / `Update` / `Reverse` action (`createBranch`, `createProgram`, `updateCourseFee`, `enrollStudent`, `collectPayment`, `reversePayment`) displays a **Success Snackbar** on success and an **Error Snackbar** on failure.
  - Every `GET` action (`getBranches`, `getPrograms`, `getStudents`, `getStudentDetails`, `getDailyCollection`, `getBranchDueReport`) **never** triggers a Success Snackbar.
- [x] **TC-133:** Verify Snackbar interaction behavior: clicking outside on the page (`clickaway`) does not prematurely dismiss an active Snackbar, while clicking the close (`X`) button or waiting `4000ms` closes it cleanly.
- [x] **TC-134:** Verify **Backend Offline / Network Error UX**: stop the backend server and load the frontend — global alert banner displays clear connectivity guidance (`Cannot connect to the server...`), no unhandled crash or blank white page occurs.
- [x] **TC-135:** Verify **Responsive Material UI Layout**: test desktop (`1280px+`) and mobile (`375px`) viewports — top navigation wraps cleanly, tables scroll horizontally inside containers, cards stack cleanly without overflow.
