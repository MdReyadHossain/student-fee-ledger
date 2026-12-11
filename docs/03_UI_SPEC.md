# 03_UI_SPEC.md — Frontend UI Specification

## 1. Design Philosophy
- **Functional & Clear over Decorative:** Clean, responsive, easy-to-use layout (Tailwind CSS or a lightweight component library like shadcn/ui or Ant Design).
- **Zero Blank Screens:** Global React Error Boundary + friendly inline/toast error banners for all API/network failures.
- **Timezone Consistency:** Every date and timestamp rendered in the UI **must** be formatted in `Asia/Dhaka` (`UTC+6`) using `Intl.DateTimeFormat('en-GB', { timeZone: 'Asia/Dhaka', ... })` or `dayjs`/`luxon` with timezone plugin, regardless of the user's browser/OS timezone.
- **Double-Submit Protection:** All mutation buttons (`Save`, `টাকা নাও`, `Reverse`) must enter a `loading/disabled` state immediately on click and attach a unique `Idempotency-Key` header per submission attempt.

---

## 2. Global Layout & Navigation
- **Top Header Bar:**
  - App Title: **Student Fee & Due Ledger**
  - **Global Branch Selector Dropdown** (prominently placed on the top right):
    - Displays all branches (`001 - Dhaka Main`, `002 - Chattogram`, etc.).
    - Persists selection in `localStorage`.
    - Shows a clear badge: *"Active Counter: [Branch Name]"* so cashiers always know which branch payments/enrollments will be recorded under.
- **Navigation Menu (Sidebar or Top Tabs):**
  1. `Setup (Admin)` -> `/setup`
  2. `ভর্তি (Enroll)` -> `/enroll`
  3. `Student তালিকা (Students)` -> `/students`
  4. `দৈনিক Collection (Daily Report)` -> `/collections`
  5. `Due Report (Bonus)` -> `/due-report`

---

## 3. Screen Specifications

### Screen 1: Setup (Admin) (`/setup`)
Divided into three clean sections/cards:
1. **Branches:**
   - Form: Branch Name (required), Branch Code (optional 3-digit or auto-assigned). Button: `Create Branch`.
   - Table: List of existing branches (Code, Name).
2. **Programs & Courses:**
   - Form: Program Name (required) + dynamic list of Courses (Course Name, Fee in integer BDT) with `+ Add Course` / remove row buttons. Button: `Create Program`.
3. **Existing Programs & Fee Management:**
   - Accordion or table listing all Programs and their Courses with current fees.
   - Each course row has an inline `Edit Fee` button -> opens inline input/modal to enter new integer fee -> calls `PATCH /courses/{courseId}`.
   - Helper note: *"Changing a course fee only affects future enrollments."*

### Screen 2: ভর্তি / Enrollment (`/enroll`)
- **Form Fields:**
  - Student Name (text, required)
  - Mobile Number (text, required)
  - Program (dropdown, required)
  - Courses (checkbox list populated from selected program, showing course name & current fee; at least 1 required)
  - Discount % (number input, `0` to `100`, step `0.01`, default `0`)
- **Live Preview (Optional UX Enhancement):** Show estimated total fee, discount, and payable as the cashier checks courses.
- **Action:** `Save / ভর্তি করুন` button.
- **Post-Save View:** Display a clear confirmation card with:
  - Course-wise breakdown table: `Course Name | Fee | Discount | Payable`
  - Totals: `Total Fee`, `Total Discount`, `Total Payable`
  - Quick action buttons: `View Student Details` and `Enroll Another Student`.

### Screen 3: Student তালিকা / Student List (`/students`)
- **Search Bar:** Instant or debounced search input by **Name** or **Mobile Number**.
- **Table Columns:**
  - Student Name (clickable link to `/students/{studentId}`)
  - Mobile
  - Program
  - Enrolled Branch
  - Total Payable (BDT)
  - Total Paid (BDT)
  - **Due (BDT)** (highlighted if > 0, green badge `Paid` if 0)
  - Action: `Details` button.

### Screen 4: Student Details (`/students/{studentId}`)
- **Header:** Student Name, Mobile, Program, Enrolled Branch, Enrolled Date (`Asia/Dhaka`).
- **Summary Cards:** `Total Payable` | `Total Paid` | `Current Due`.
- **Course-wise Breakdown Table:** `Course | Fee | Discount | Payable`.
- **"টাকা নাও" (Collect Payment) Form:**
  - Disabled/hidden with a "Fully Paid" badge if `due === 0`.
  - Input: **Amount (BDT)** (integer, min `1`, max `due`).
  - Input: **Received At (Optional)** (date-time picker labeled `Bangladesh Time (UTC+6)`; leave blank for "Now").
  - Shows active branch from top dropdown: *"Receiving at: [Active Branch]"*.
  - Button: `টাকা নাও` (disabled while submitting, sends `Idempotency-Key`).
- **Payments & Reversals History Table:**
  - Columns: `Receipt #` (10-digit monospace) | `Amount` | `Branch` | `Received At (BDT)` | `Status` (`Active` / `Reversed`) | `Action`.
  - For `Active` payments: `Reverse` button.
  - Clicking `Reverse` opens a modal requiring a **Reversal Reason** (non-empty text) and a `Confirm Reverse` button (disabled while submitting, sends `Idempotency-Key`).
  - For `Reversed` payments: display Reversal Reason and `Reversed At (BDT)` timestamp clearly.

### Screen 5: দৈনিক Collection / Daily Collection (`/collections`)
- **Filters:**
  - Branch Dropdown (defaults to global active branch, can be changed to inspect any branch).
  - Date Picker (`YYYY-MM-DD`, defaults to today in `Asia/Dhaka`).
- **Summary Cards:**
  - `Total Collected` (BDT)
  - `Total Reversed` (BDT)
  - `Net Collection` (BDT — `Total Collected - Total Reversed`; can be negative if prior-day payments were reversed today).
- **Itemized Tables:**
  - **Payments Collected Today:** Receipt #, Student Name, Amount, Received At (`Asia/Dhaka`), Status.
  - **Reversals Processed Today:** Original Receipt #, Student Name, Amount, Reason, Reversed At (`Asia/Dhaka`).

### Screen 6: Branch Due Report (`/due-report`) — Bonus
- **Filter:** Branch Dropdown (defaults to active branch).
- **Summary Card:** Grand Total Due for all students enrolled in the selected branch.
- **Program-wise Breakdown Table:** `Program Name | Total Students | Students with Due | Total Payable | Total Paid | Total Due`.

---

## 4. Error Handling UX
- **422 Unprocessable Entity (Overpayment):** Show clear alert: *"Payment exceeds remaining due (Current Due: X BDT)."*
- **409 Conflict (Already Reversed / Duplicate):** Show clear alert from backend `detail` field.
- **400 Bad Request (Validation):** Highlight invalid fields and show validation messages.
- **Network / Server Down:** Show non-blocking banner: *"Cannot connect to the server. Please check if the backend is running on the configured URL."*