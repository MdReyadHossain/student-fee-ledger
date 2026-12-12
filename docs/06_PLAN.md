# 06_PLAN.md — Milestone-Based Implementation Plan

Use this checklist to execute the project step-by-step. Commit incrementally to Git after completing each milestone.

---

## Milestone 1: Project Scaffolding & Infrastructure
- [x] Initialize Git repository with `backend/` and `frontend/` folders and root `.gitignore`.
- [x] Create `docker-compose.yml` for local PostgreSQL 15+ and Redis 7+ instances.
- [x] Scaffold .NET 8+ Web API project in `backend/` configured to run on `http://localhost:8080`.
- [x] Configure environment variable support for PostgreSQL (`ConnectionStrings__DefaultConnection`) and Redis (`ConnectionStrings__Redis`).
- [x] Scaffold React 18+ TypeScript app (Vite + Material UI (MUI) + React Router) in `frontend/`.
- [x] Configure `VITE_API_BASE_URL` environment variable in `frontend/`.

## Milestone 2: Database Schema & EF Core Setup
- [x] Install EF Core (`Npgsql.EntityFrameworkCore.PostgreSQL`), `StackExchange.Redis`, and `TimeZoneConverter`.
- [x] Implement all 8 entities (`Branch`, `BranchReceiptCounter`, `Program`, `Course`, `Student`, `StudentCourse`, `Payment`, `PaymentReversal`) matching `05_DB_SCHEMA.md`.
- [x] Configure Fluent API constraints (unique indexes, check constraints, `ON DELETE RESTRICT`).
- [x] Create initial EF Core migration and verify automatic/CLI migration against PostgreSQL.
- [x] Implement global RFC 7807 `ProblemDetails` exception handling middleware.

## Milestone 3: Master Data APIs & Redis Caching
- [x] Implement `POST /branches` (creates branch + initializes `branch_receipt_counters`, auto-assigns 3-digit code if omitted, invalidates cache).
- [x] Implement `GET /branches` (with Redis read-through cache).
- [x] Implement `POST /programs` (creates program + courses in one transaction, invalidates cache).
- [x] Implement `GET /programs` (with Redis read-through cache).
- [x] Implement `PATCH /courses/{courseId}` (updates fee without affecting existing `student_courses`, invalidates cache).

## Milestone 4: Student Enrollment & Ledger APIs
- [x] Implement Half-Up discount rounding utility (`MidpointRounding.AwayFromZero`) and course-wise discount allocation logic.
- [x] Implement `POST /students` (validates program/courses, snapshots fees, prevents duplicate mobile+program with `409`).
- [x] Implement `GET /students` (returns all students with computed `totalPaid` and `due`, supports `?search=` by name or mobile).
- [x] Implement `GET /students/{studentId}` (returns full course-wise breakdown, summary, and chronological payments/reversals).

## Milestone 5: Payments, Reversals, Concurrency & Idempotency
- [x] Implement Redis-backed `IdempotencyService` (`Idempotency-Key` header handling with `IN_PROGRESS` lock + 24h response cache).
- [x] Implement `Asia/Dhaka` timezone helper (validate `receivedAt <= UtcNow`, convert Dhaka date boundaries to UTC).
- [x] Implement `POST /students/{studentId}/payments`:
  - [x] Idempotency check.
  - [x] Transaction with deterministic lock order (`students` `FOR UPDATE` -> `branch_receipt_counters` `FOR UPDATE`).
  - [x] Overpayment check (`amount > due` -> `422 Unprocessable Entity`).
  - [x] Gapless 10-digit receipt generation (`BBBSSSSSSS`).
- [x] Implement `POST /payments/{paymentId}/reversal`:
  - [x] Idempotency check.
  - [x] Transaction locking `students` `FOR UPDATE`.
  - [x] Reject already-reversed payment with `409 Conflict`.
  - [x] Record reversal under original payment's `branch_id` with `reversed_at = UtcNow`.

## Milestone 6: Reporting APIs (Core + Bonus)
- [ ] Implement `GET /branches/{branchId}/collections?date=YYYY-MM-DD`:
  - [ ] Default `date` to today in `Asia/Dhaka` if omitted.
  - [ ] Aggregate `totalCollected` (by `received_at`), `totalReversed` (by `reversed_at` on original payment's branch), and `netCollection`.
  - [ ] Return itemized payments and reversals lists.
- [ ] *(Bonus)* Implement `GET /branches/{branchId}/due-report` (total due of students enrolled in the branch, grouped by program).

## Milestone 7: Frontend UI Implementation
- [ ] Build global layout with top **Branch Selector Dropdown** (persisted in `localStorage`) and navigation links.
- [ ] Build `Asia/Dhaka` date/time formatting utility and global Error Boundary + API error toast/banner handler.
- [ ] Build **Setup (Admin)** screen (Create Branch, Create Program + Courses, Update Course Fee).
- [ ] Build **ভর্তি (Enrollment)** screen (form + post-save course-wise breakdown).
- [ ] Build **Student তালিকা (Student List)** screen (table + search by name/mobile).
- [ ] Build **Student Details** screen (course breakdown, summary, "টাকা নাও" form with `Idempotency-Key` & double-click lock, payment history with `Reverse` modal & reason).
- [ ] Build **দৈনিক Collection (Daily Collection)** screen (branch & date filter, summary cards, itemized tables).
- [ ] *(Bonus)* Build **Branch Due Report** screen.

## Milestone 8: Testing, Load Testing & Documentation
- [ ] Write backend unit tests for Half-Up rounding, course-wise discount allocation, and `Asia/Dhaka` day boundaries.
- [ ] Write integration/concurrency tests verifying:
  - [ ] 50+ concurrent payments on the same student never cause overpayment (`422`).
  - [ ] 100+ concurrent payments (including failing ones) produce strictly gapless, unique 10-digit receipt numbers.
  - [ ] Concurrent reversals on the same payment succeed exactly once (`409` on others).
  - [ ] Course fee change does not alter existing student due.
- [ ] *(Bonus)* Write a load test script (e.g., k6) and record results in `README.md`.
- [ ] Finalize `README.md`, `DECISIONS.md`, and `AI_USAGE.md`.