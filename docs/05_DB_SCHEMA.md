# 05_DB_SCHEMA.md — PostgreSQL Database Schema

## 1. Entity Relationship Overview
- `branches` 1──1 `branch_receipt_counters`
- `programs` 1──* `courses`
- `branches` 1──* `students` (enrolled branch)
- `programs` 1──* `students`
- `students` 1──* `student_courses` (immutable fee/discount snapshot)
- `students` 1──* `payments` (immutable)
- `branches` 1──* `payments` (collection branch)
- `payments` 1──0..1 `payment_reversals` (immutable; `UNIQUE(payment_id)` enforces reverse-once)

---

## 2. PostgreSQL DDL

```sql
-- 1. Branches
CREATE TABLE branches (
    id BIGSERIAL PRIMARY KEY,
    code VARCHAR(3) NOT NULL UNIQUE CHECK (code ~ '^[0-9]{3}$'),
    name VARCHAR(150) NOT NULL UNIQUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 2. Gapless Receipt Counter per Branch (Locked via SELECT ... FOR UPDATE)
CREATE TABLE branch_receipt_counters (
    branch_id BIGINT PRIMARY KEY REFERENCES branches(id) ON DELETE RESTRICT,
    last_sequence BIGINT NOT NULL DEFAULT 0 CHECK (last_sequence >= 0 AND last_sequence <= 9999999)
);

-- 3. Programs
CREATE TABLE programs (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL UNIQUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- 4. Courses (Current Fee)
CREATE TABLE courses (
    id BIGSERIAL PRIMARY KEY,
    program_id BIGINT NOT NULL REFERENCES programs(id) ON DELETE RESTRICT,
    name VARCHAR(200) NOT NULL,
    fee INTEGER NOT NULL CHECK (fee >= 0),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (program_id, name)
);

-- 5. Students (Represents a Student Enrollment in a Program)
CREATE TABLE students (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    mobile VARCHAR(20) NOT NULL,
    enrolled_branch_id BIGINT NOT NULL REFERENCES branches(id) ON DELETE RESTRICT,
    program_id BIGINT NOT NULL REFERENCES programs(id) ON DELETE RESTRICT,
    discount_percent NUMERIC(5,2) NOT NULL DEFAULT 0.00 CHECK (discount_percent >= 0 AND discount_percent <= 100),
    total_fee INTEGER NOT NULL CHECK (total_fee >= 0),
    total_discount INTEGER NOT NULL CHECK (total_discount >= 0),
    total_payable INTEGER NOT NULL CHECK (total_payable >= 0),
    enrolled_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (mobile, program_id)
);

CREATE INDEX idx_students_name ON students (LOWER(name));
CREATE INDEX idx_students_mobile ON students (mobile);
CREATE INDEX idx_students_enrolled_branch ON students (enrolled_branch_id);

-- 6. Student Courses (Immutable Snapshot at Enrollment Time)
CREATE TABLE student_courses (
    id BIGSERIAL PRIMARY KEY,
    student_id BIGINT NOT NULL REFERENCES students(id) ON DELETE RESTRICT,
    course_id BIGINT NOT NULL REFERENCES courses(id) ON DELETE RESTRICT,
    course_name_snapshot VARCHAR(200) NOT NULL,
    fee_snapshot INTEGER NOT NULL CHECK (fee_snapshot >= 0),
    discount_amount INTEGER NOT NULL CHECK (discount_amount >= 0),
    payable_amount INTEGER NOT NULL CHECK (payable_amount >= 0),
    UNIQUE (student_id, course_id)
);

-- 7. Payments (Immutable Financial Ledger)
CREATE TABLE payments (
    id BIGSERIAL PRIMARY KEY,
    receipt_number CHAR(10) NOT NULL UNIQUE CHECK (receipt_number ~ '^[0-9]{10}$'),
    student_id BIGINT NOT NULL REFERENCES students(id) ON DELETE RESTRICT,
    branch_id BIGINT NOT NULL REFERENCES branches(id) ON DELETE RESTRICT,
    amount INTEGER NOT NULL CHECK (amount > 0),
    received_at TIMESTAMPTZ NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_payments_student_id ON payments (student_id);
CREATE INDEX idx_payments_branch_received_at ON payments (branch_id, received_at);

-- 8. Payment Reversals (Immutable, Strictly Once per Payment)
CREATE TABLE payment_reversals (
    id BIGSERIAL PRIMARY KEY,
    payment_id BIGINT NOT NULL UNIQUE REFERENCES payments(id) ON DELETE RESTRICT,
    branch_id BIGINT NOT NULL REFERENCES branches(id) ON DELETE RESTRICT,
    reason TEXT NOT NULL CHECK (LENGTH(TRIM(reason)) > 0),
    reversed_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_reversals_branch_reversed_at ON payment_reversals (branch_id, reversed_at);
```

---

## 3. Data Integrity & Concurrency Notes
1. **No Cascades on Financial Tables:** All foreign keys use `ON DELETE RESTRICT` to prevent accidental deletion of ledger records.
2. **Reverse-Once Enforcement:** `payment_reversals.payment_id` has a `UNIQUE` constraint at the database level as a final safety net in addition to row-level locking on `students`.
3. **Receipt Uniqueness:** `payments.receipt_number` has a `UNIQUE` constraint and `CHAR(10)` format check.
4. **Due Calculation Query:**
   ```sql
   SELECT
       s.total_payable - COALESCE(SUM(p.amount) FILTER (WHERE pr.id IS NULL), 0) AS due
   FROM students s
   LEFT JOIN payments p ON p.student_id = s.id
   LEFT JOIN payment_reversals pr ON pr.payment_id = p.id
   WHERE s.id = @studentId
   GROUP BY s.id;
   ```