# DECISIONS.md — Architectural & Engineering Decisions

## 1. Gapless 10-Digit Receipt Numbering (`BBBSSSSSSS`)
- **Decision:** Use a dedicated `BranchReceiptCounters` table with PostgreSQL row-level locking (`SELECT ... FOR UPDATE`) inside the exact same `READ COMMITTED` ACID transaction as the `Payments` insert.
- **Why not PostgreSQL `SEQUENCE` or Redis `INCR`?** Both `SEQUENCE` and `INCR` advance outside transaction rollback boundaries. If a payment fails validation or is rolled back after increment, a permanent receipt gap is left behind, violating strict audit requirements. With `BranchReceiptCounters` + `FOR UPDATE`, a rolled-back payment automatically rolls back `LastSequence`, guaranteeing 100% gapless, sequential receipt numbers.

## 2. Deadlock-Free Concurrency Control
- **Decision:** Acquire PostgreSQL row locks in a strict deterministic order:
  1. `Students` row (`SELECT * FROM "Students" WHERE "Id" = @studentId FOR UPDATE`)
  2. `BranchReceiptCounters` row (`SELECT * FROM "BranchReceiptCounters" WHERE "BranchId" = @branchId FOR UPDATE`, only for payments)
- **Benefit:** Concurrent payments and reversals on the same student serialize cleanly on the `Students` row lock, preventing overpayments (`422`), duplicate reversals (`409`), and cross-operation deadlocks across horizontally scaled backend instances.

## 3. Redis Strategy (Idempotency & Read-Through Cache)
- **Decision:** Redis is never the source of truth for balances or receipt sequences. It serves two roles:
  1. **Distributed Idempotency (`Idempotency-Key`):** `SET idemp:{operation}:{key} "IN_PROGRESS" NX EX 30` prevents duplicate submissions from UI double-clicks or network retries. Completed responses are cached for 24h; failed attempts release the `IN_PROGRESS` key so corrected retries succeed. If Redis is unavailable, `AbortOnConnectFail = false` allows DB row locks to continue protecting invariants.
  2. **Master Data Caching:** `cache:branches:all` and `cache:programs:all` (10-minute TTL) invalidated on `POST /branches`, `POST /programs`, and `PATCH /courses/{courseId}`.

## 4. Immutable Enrollment Snapshots & Financial Rounding
- **Decision:** `StudentCourses` copies `CourseNameSnapshot`, `FeeSnapshot`, `DiscountAmount`, and `PayableAmount` at enrollment time. Subsequent `PATCH /courses/{courseId}` updates never alter existing students' fees or dues.
- **Rounding:** `decimal` arithmetic with `MidpointRounding.AwayFromZero` (`87.5 -> 88`). Course-wise discounts round courses `0..n-2` half-up and assign the remainder to the last course, clamping safely if the last course has a `0` fee so `sum(courseDiscounts) == totalDiscount` and `0 <= discount <= fee` always hold.

## 5. `Asia/Dhaka` (UTC+6) Timezone Consistency
- **Decision:** Store all timestamps as `timestamptz` (UTC) in PostgreSQL. Convert `YYYY-MM-DD` day boundaries for Daily Collection using `TimeZoneConverter` (`Asia/Dhaka` -> `18:00 UTC` prior day to `18:00 UTC` target day). Format all UI timestamps explicitly with `timeZone: 'Asia/Dhaka'`.
- **Reversal Immutability:** Reversals are attributed to `Payment.BranchId` and counted on `ReversedAt` date, so reversing a payment on a later date never alters historical daily collection reports.

## 6. Backend & Frontend Boilerplate Consistency
- **Backend (`Controller -> Service -> Repository`):** All endpoints follow the project's `ServiceReturn<T>` and `ApiResponse<T>` (`status`, `code`, `message`, `data`) pattern with `WithPagination<T>` for long lists (`GET /students?page=1&perPage=10&searchKey=`). Entities use Data Annotations (`[Key]`, `[ForeignKey]`, `[Index]`, `[Precision]`) with automatic `CreatedAt`/`UpdatedAt` auditing in `AppDbContext.SaveChanges`/`SaveChangesAsync` and generic `DeleteBehavior.Restrict` enforcement.
- **Frontend (Material UI + Redux-Saga):** Built with **Material UI (MUI)** and a modular **Redux-Saga** architecture (`interface`, `Slice` with action/success/failed/reset, `Saga`, `Selector`, and `services/*.service.ts`).
