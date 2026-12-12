# Student Fee & Due Ledger

A multi-branch financial ledger system for managing academic programs, course fees, student enrollments with Half-Up percentage discounts, multi-installment fee payments with strictly sequential gapless 10-digit receipt numbers, payment reversals, and daily `Asia/Dhaka` (UTC+6) branch collection reconciliation.

## Tech Stack
- **Backend:** C# / .NET 8 Web API (`Controller -> Service -> Repository`), Entity Framework Core 9 (Code-First Migrations), `Npgsql.EntityFrameworkCore.PostgreSQL`, `StackExchange.Redis`, `TimeZoneConverter`.
- **Frontend:** React 18, TypeScript, Vite, **Material UI (MUI)**, Redux Toolkit + **Redux-Saga** (`interface`, `Slice`, `Saga`, `Selector`), React Router, Axios.
- **Database & Cache:** PostgreSQL + Redis.
- **Testing:** xUnit (`backend/StudentFeeLedger.Tests/`) + Vitest & React Testing Library (`frontend/src/__tests__/`).

---

## Project Structure
- `backend/` — .NET 8 Web API (`backend.csproj`, `backend.sln`)
  - `Controllers/`, `Services/`, `Repositories/`, `Interfaces/`, `Models/`, `Helpers/`, `Migrations/`
  - `StudentFeeLedger.Tests/` — xUnit unit & PostgreSQL concurrency integration tests
- `frontend/` — React + TypeScript + MUI + Redux-Saga app
  - `src/services/` — API service clients
  - `src/state/features/` — Redux-Saga feature modules (`branches`, `programs`, `students`, `payments`, `reports`, etc.)
  - `src/components/ledger/` — UI screens (`SetupPage`, `EnrollPage`, `StudentsListPage`, `StudentDetailsPage`, `DailyCollectionPage`, `BranchDueReportPage`)
  - `src/__tests__/` — Vitest & RTL unit tests
- `load-tests/` — k6 concurrency load test script (`k6-payment-concurrency.js`)
- `docs/` — PRD, App Flow, UI Spec, TRD, DB Schema, Implementation Plan

---

## Setup & Running Locally

### 1. Infrastructure (PostgreSQL & Redis)
Start local PostgreSQL and Redis via Docker Compose (or configure external credentials in `backend/.env`):
```bash
docker compose up -d
```

### 2. Backend (.NET 8 Web API)
Configure `backend/.env` (or environment variables `ConnectionStrings__DefaultConnection` / `DATABASE_URL` and `ConnectionStrings__Redis` / `REDIS_URL`), then apply EF Core migrations and run:
```bash
cd backend
dotnet ef database update
dotnet run
```
The backend listens on `http://*:7007` (accessible via `http://localhost:7007` and your private LAN IP; Swagger UI at `/swagger`).

### 3. Frontend (React + Vite + MUI)
Configure `frontend/.env` (`VITE_API_BASE_URL=http://localhost:7007`), install packages, and start dev server:
```bash
cd frontend
npm install
npm run dev
```

---

## Core API Endpoints
All responses use the `ApiResponse<T>` envelope (`{ status, code, message, data }`):

| Method | Path | Purpose |
|---|---|---|
| `POST` | `/branches` | Create branch (auto-assigns 3-digit code if omitted) & initialize receipt counter |
| `GET` | `/branches` | List all branches (Redis read-through cache) |
| `POST` | `/programs` | Create program with courses in one transaction |
| `GET` | `/programs` | List programs & courses (Redis read-through cache) |
| `PATCH` | `/courses/{courseId}` | Update course fee (future enrollments only) |
| `POST` | `/students` | Enroll student & snapshot course fees/discounts |
| `GET` | `/students?page=1&perPage=10&searchKey=` | Paginated (`WithPagination<T>`) student directory with paid/due |
| `GET` | `/students/{studentId}` | Full student ledger, course breakdown & payment/reversal history |
| `POST` | `/students/{studentId}/payments` | Collect installment (`Idempotency-Key`, `SELECT ... FOR UPDATE`, 10-digit receipt) |
| `POST` | `/payments/{paymentId}/reversal` | Reverse payment once (`Idempotency-Key`, `409` on duplicate) |
| `GET` | `/branches/{branchId}/collections?date=YYYY-MM-DD` | Daily collection report in `Asia/Dhaka` |
| `GET` | `/branches/{branchId}/due-report` | *(Bonus)* Branch due report grouped by program |

---

## Automated Tests & Concurrency Verification

### Run Backend Build & Full Test Suite
```bash
cd backend
dotnet build
dotnet test
```

### Run Frontend Build & Unit Tests
```bash
cd frontend
npm run build
npm run test
```

### Concurrency & Audit Integrity Results (Verified Against Live PostgreSQL)
Executed via `ConcurrencyIntegrationTests` (`dotnet test --filter "FullyQualifiedName~ConcurrencyIntegrationTests"`):
1. **Overpayment Prevention (`FiftyPlusConcurrentPaymentsOnSameStudent_NeverCauseOverpayment`):**
   - 60 concurrent `500 BDT` payment requests against a `10,000 BDT` payable student → **20 succeeded (`201`)**, **40 rejected (`422 Unprocessable Entity`)**, final `Due = 0 BDT` (`13 s`).
2. **Gapless 10-Digit Receipt Numbers (`HundredPlusConcurrentPayments_ProduceStrictlyGaplessUnique10DigitReceipts`):**
   - 120 concurrent `500 BDT` requests across 2 students (`15,000 BDT` and `5,000 BDT` payables) at one branch → **40 succeeded (`201`)**, **80 rejected (`422`)**, receipts formed an exact, unique, gapless sequence from `BBB0000001` through `BBB0000040`, and `BranchReceiptCounters.LastSequence == 40` (`17 s`).
3. **Reverse-Once Enforcement (`ConcurrentReversalsOnSamePayment_SucceedExactlyOnce`):**
   - 30 concurrent reversal requests on the same payment → **1 succeeded (`201`)**, **29 rejected (`409 Conflict`)**, due restored cleanly (`5 s`).
4. **Immutable Course Fee Snapshots (`CourseFeeChange_DoesNotAlterExistingStudentDueInPostgres`):**
   - Updating a course fee from `10,000` to `15,000` left an already-enrolled student's fee/due untouched (`10,000` / `6,000` remaining) while newly enrolled students received `15,000` (`7 s`).

### Load Test Script (`k6`)
A k6 load test script is provided at `load-tests/k6-payment-concurrency.js`:
```bash
BASE_URL=http://localhost:7007 k6 run load-tests/k6-payment-concurrency.js
```
It runs 120 concurrent payment iterations (`30` VUs) and 30 concurrent reversal iterations (`20` VUs) against the running HTTP API and asserts `201`/`422`/`409` status invariants and non-negative final student due.

---

## Additional Documentation
- [`DECISIONS.md`](DECISIONS.md) — Key architectural decisions & trade-offs
- [`AI_USAGE.md`](AI_USAGE.md) — AI usage & verification summary
