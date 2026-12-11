# 04_TRD.md — Technical Requirements & Architecture Document

## 1. Technology Stack & Configuration
- **Backend:** C# / .NET 8+ (ASP.NET Core Web API)
  - **ORM:** Entity Framework Core 8+ with `Npgsql.EntityFrameworkCore.PostgreSQL` (using raw SQL / `FromSqlInterpolated` for `SELECT ... FOR UPDATE` row-level locking).
  - **Server Port:** `http://localhost:8080` (configured via `ASPNETCORE_URLS` / `launchSettings.json`).
- **Database:** PostgreSQL 15+
- **Cache / Distributed State:** Redis 7+ (`StackExchange.Redis`)
- **Frontend:** React 18+ with TypeScript, Vite, Material UI (MUI), React Router, Axios/Fetch.
- **Environment Variables:**
  - Backend:
    - `ConnectionStrings__DefaultConnection` (or `DATABASE_URL`) — PostgreSQL connection string.
    - `ConnectionStrings__Redis` (or `REDIS_URL`) — Redis connection string.
    - `ASPNETCORE_URLS=http://+:8080`
  - Frontend:
    - `VITE_API_BASE_URL=http://localhost:8080`

---

## 2. Concurrency, Multi-Instance & Audit Architecture

### 2.1 Gapless 10-Digit Receipt Numbers
- **Why NOT PostgreSQL `SEQUENCE` or Redis `INCR`:** Both increment outside transaction rollback scope; a failed/rolled-back payment leaves a permanent gap in receipt numbers, violating the audit rule.
- **Solution:** Dedicated `branch_receipt_counters` table in PostgreSQL with Row-Level Locking (`SELECT ... FOR UPDATE`) inside the exact same ACID transaction as the `payments` insert.
- **Format:** `BBBSSSSSSS` (10 digits):
  - `BBB`: 3-digit zero-padded branch code (`001`–`999`).
  - `SSSSSSS`: 7-digit zero-padded sequential counter (`0000001`–`9999999`).

### 2.2 Deadlock-Free Lock Ordering
To prevent deadlocks when multiple cashiers across multiple backend instances process payments and reversals simultaneously:
- **Strict Lock Order:** Always acquire locks in the following order within a `READ COMMITTED` transaction:
  1. `students` row (`SELECT id FROM students WHERE id = @studentId FOR UPDATE`)
  2. `branch_receipt_counters` row (`SELECT last_sequence FROM branch_receipt_counters WHERE branch_id = @branchId FOR UPDATE`) — *only needed for payments, not reversals*.
- Because `students` is locked first, no two concurrent operations (payment + payment, payment + reversal, reversal + reversal) on the same student can ever interleave.

### 2.3 Redis Usage Strategy
Redis is **never** used as the source of truth for financial balances or receipt counters. It is used for:
1. **Idempotency Keys (`Idempotency-Key` header):**
   - Key: `idemp:{operation}:{key}`
   - Prevents duplicate payments/reversals from UI double-clicks or network retries across multiple backend instances.
   - Flow: `SET key "IN_PROGRESS" NX EX 30` -> execute DB transaction -> `SET key <serialized_response> EX 86400`. If `IN_PROGRESS`, return `409 Conflict`; if completed, return cached HTTP status & body.
2. **Read-Heavy Master Data Caching:**
   - `cache:branches:all` (TTL: 10 mins, invalidated on `POST /branches`)
   - `cache:programs:all` (TTL: 10 mins, invalidated on `POST /programs` and `PATCH /courses/{courseId}`)

### 2.4 Timezone Handling
- All timestamps in PostgreSQL are stored as `TIMESTAMPTZ` (UTC).
- Timezone conversion uses IANA ID `Asia/Dhaka` (with fallback to Windows `Bangladesh Standard Time` via `TimeZoneInfo.FindSystemTimeZoneById` or `TimeZoneConverter` NuGet package).
- Daily Collection `date=YYYY-MM-DD` is parsed as `00:00:00 +06:00` to next day `00:00:00 +06:00`, converted to UTC for indexed range queries (`received_at >= @startUtc AND received_at < @endUtc`).

### 2.5 Rounding Logic
- Use `decimal` in C# with `MidpointRounding.AwayFromZero` for positive values:
  ```csharp
  int totalDiscount = (int)Math.Round((totalFee * discountPercent) / 100m, 0, MidpointRounding.AwayFromZero);
  ```
- Course-wise discount distribution:
  - For courses `0` to `n-2`: `courseDiscount[i] = (int)Math.Round((courseFee[i] * discountPercent) / 100m, 0, MidpointRounding.AwayFromZero)`.
  - For the last course `n-1`: `courseDiscount[n-1] = totalDiscount - sum(courseDiscount[0..n-2])`. (Clamped if edge case, guarantees `sum(courseDiscounts) == totalDiscount`).

---

## 3. API Specification (11 Mandatory + 1 Bonus)

All error responses follow **RFC 7807 `ProblemDetails`** (`type`, `title`, `status`, `detail`).

| # | Method | Path | Purpose | Key Status Codes |
|---|--------|------|---------|------------------|
| 1 | `POST` | `/branches` | Create branch (`{ name, code? }`) | `201`, `400`, `409` |
| 2 | `GET` | `/branches` | List all branches | `200` |
| 3 | `POST` | `/programs` | Create program with courses (`{ name, courses: [{ name, fee }] }`) | `201`, `400` |
| 4 | `GET` | `/programs` | List all programs with courses & current fees | `200` |
| 5 | `PATCH` | `/courses/{courseId}` | Update course fee (`{ fee }`) | `200`, `400`, `404` |
| 6 | `POST` | `/students` | Enroll student (`{ name, mobile, branchId, programId, courseIds[], discountPercent }`) | `201`, `400`, `404`, `409` |
| 7 | `GET` | `/students` | List students with due (`?search=...`) | `200` |
| 8 | `GET` | `/students/{studentId}` | Full student ledger (courses, summary, payments, reversals) | `200`, `404` |
| 9 | `POST` | `/students/{studentId}/payments` | Collect payment (`{ branchId, amount, receivedAt? }`, Header: `Idempotency-Key`) | `201`, `400`, `404`, `409`, `422` |
| 10 | `POST` | `/payments/{paymentId}/reversal` | Reverse payment (`{ reason }`, Header: `Idempotency-Key`) | `201`, `400`, `404`, `409` |
| 11 | `GET` | `/branches/{branchId}/collections` | Daily collection (`?date=YYYY-MM-DD`) | `200`, `400`, `404` |
| 12 | `GET` | `/branches/{branchId}/due-report` | *(Bonus)* Branch due report grouped by program | `200`, `404` |

### Key Payload Details
- **`POST /students` Response (201):** Returns `id`, `name`, `mobile`, `branchId`, `programId`, `programName`, `discountPercent`, `totalFee`, `totalDiscount`, `totalPayable`, `totalPaid`, `due`, `enrolledAt`, and `courses: [{ courseId, courseName, fee, discount, payable }]`.
- **`POST /students/{studentId}/payments` Response (201):** Returns `id`, `receiptNumber` (10-digit string), `studentId`, `branchId`, `branchName`, `amount`, `receivedAt`, `isReversed: false`.
- **`GET /branches/{branchId}/collections?date=YYYY-MM-DD` Response (200):** Returns `branchId`, `branchName`, `date`, `totalCollected`, `totalReversed`, `netCollection`, `payments: [...]`, `reversals: [...]`.