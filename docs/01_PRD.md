# 01_PRD.md — Product Requirements Document (Student Fee & Due Ledger)

## 1. Product Overview
The **Student Fee & Due Ledger** is a multi-branch financial ledger system for a nationwide training institute. It manages branches, academic programs, courses with dynamic fees, student enrollments with percentage discounts, multi-installment fee payments with strict audit-compliant gapless receipts, payment reversals, and daily branch collection reconciliation.

The system is designed for high-concurrency enrollment seasons where multiple cashiers across multiple branches process hundreds of payments per minute simultaneously, backed by multiple horizontally scaled backend instances.

## 2. Target Users & Roles
*No authentication/login is required for this system. Role separation is handled via UI navigation and a global Branch Selector.*

1. **Admin:** Configures branches, creates programs with courses and initial fees, and updates course fees.
2. **Cashier:** Selects their active branch from the global header dropdown, enrolls students, collects fee payments (for any student, regardless of enrolled branch), reverses erroneous payments, and reconciles daily cash collections.

## 3. Core Functional Requirements

### 3.1 Master Data Setup (Admin)
- **Branches:** Create and list branches. Each branch must have a unique 3-digit numeric code (e.g., `001`, `002`) used for receipt identification.
- **Programs & Courses:** Create a program (e.g., *"Web Development - Spring 2027 Batch"*) along with one or more courses, each having an individual integer fee (BDT).
- **Course Fee Updates:** Update the fee of an existing course. Fee changes must **only** apply to future enrollments and must **never** alter the fee, discount, payable, or due of already enrolled students.

### 3.2 Student Enrollment (ভর্তি)
- Enroll a student into a specific program at the cashier's currently selected branch (`enrolledBranchId`).
- Capture: Student Name, Mobile Number, Program, 1 or more Courses from that program, and an optional Discount Percentage (`0` to `100`, up to 2 decimal places).
- Snapshot the current course fees at the moment of enrollment.
- Immediately compute and return/display course-wise fee, course-wise discount, course-wise payable, total fee, total discount, and total payable.

### 3.3 Student Directory & Ledger Details
- **Student List:** View all enrolled students with their program, total payable, total paid, and current due. Support searching by student name or mobile number.
- **Student Details:** View full breakdown:
  - Course-wise fee, discount, and payable.
  - Summary: Total payable, total paid (excluding reversed payments), and remaining due.
  - Complete chronological history of all payments and reversals.

### 3.4 Payment Collection (টাকা নেওয়া)
- A student can pay in one or multiple installments at **any** branch counter.
- Capture: Payment amount (positive integer BDT) and optional `receivedAt` timestamp (defaults to current time if omitted).
- **Overpayment Prevention:** Payment amount cannot exceed the student's current due. Attempting to overpay must fail with HTTP `422 Unprocessable Entity`, even under concurrent payment requests for the same student.
- **Receipt Generation:** Every successful payment generates a unique, 10-digit, branch-identifiable, strictly sequential, **gapless** receipt number.

### 3.5 Payment Reversal (Reverse)
- Payments are immutable (cannot be edited or deleted). Mistakes must be corrected via Reversal.
- Capture: Mandatory reversal `reason`.
- A payment can only be reversed **once**. Subsequent reversal attempts on the same payment must fail with HTTP `409 Conflict`.
- Reversing a payment restores the student's due amount by the reversed payment's amount.
- The receipt number of a reversed payment is **never** reused.

### 3.6 Daily Collection Report (দৈনিক Collection)
- View daily cash reconciliation for a selected **Branch** and **Date** (`YYYY-MM-DD`).
- **Immutability Rule:**
  - Payments are counted on the day of their `receivedAt` timestamp under the branch where the payment was collected.
  - Reversals are counted on the day of their `reversedAt` timestamp under the **original payment's branch**.
  - Consequently, reversing a payment on a later date never alters a previous day's collection report.

### 3.7 Bonus Features (Included in Scope)
- **Branch Due Report:** Total due of all students enrolled in a specific branch, grouped by program.
- **Load Test Script:** Automated load testing script (e.g., k6 or NBomber) demonstrating concurrency safety, gapless receipts, and zero overpayments, with results documented in `README.md`.

## 4. Mandatory Business Rules & Constraints

### 4.1 Financial Math
- All monetary amounts are **whole integers** (BDT). No decimals in currency.
- `discountPercent`: `0 <= discountPercent <= 100`, max 2 decimal places.
- **Total Discount Formula:**
  $$\text{totalDiscount} = \text{RoundHalfUp}\left(\frac{\text{totalFee} \times \text{discountPercent}}{100}\right)$$
  *(Halfway values round up: e.g., `87.5 -> 88`)*
- **Total Payable:** $\text{totalPayable} = \text{totalFee} - \text{totalDiscount}$.
- **Current Due:** $\text{due} = \text{totalPayable} - \sum(\text{non-reversed payments})$.

### 4.2 Receipt Numbering & Audit Integrity
- Exactly **10 digits** (`BBBSSSSSSS`): 3-digit branch code + 7-digit sequential counter per branch.
- Strictly sequential, **no gaps**, **no duplicates**, even under high concurrency or failed/rolled-back transactions.

### 4.3 Timezone Rules
- A "day" is strictly defined in **Bangladesh Standard Time (`Asia/Dhaka`, UTC+6)**, regardless of server or client OS timezone.
- `receivedAt` cannot be in the future (compared against current UTC/Dhaka time).
- All dates and times in the UI must be displayed in `Asia/Dhaka`.

### 4.4 Concurrency & Multi-Instance Safety
- Multiple backend instances will run concurrently in production.
- Concurrent operations (payments and reversals) on the **same student** must be serialized/blocked to prevent race conditions and overpayments.
- Double-clicking "টাকা নাও" (Collect Payment) or "Reverse" in the UI must never create duplicate payments or reversals.

## 5. Non-Functional Requirements
- **Stack:** Backend C# (.NET 8+), PostgreSQL, Redis, Frontend React 18+.
- **Configuration:** Backend runs on `http://localhost:8080`. PostgreSQL, Redis, and Frontend API Base URL must be configurable via environment variables.
- **Usability:** Every feature must be accessible via the UI (no Postman or direct DB access needed). All errors (overpayment, validation, network/server down) must be displayed in clear, user-friendly messages—no blank screens or console-only errors.