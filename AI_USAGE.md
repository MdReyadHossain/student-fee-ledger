# AI_USAGE.md — AI Collaboration & Verification Log

## How AI Was Used
AI assisted with incremental implementation across all 8 milestones of `docs/06_PLAN.md`, following the product, technical, UI, and schema specifications in `docs/`.

### Human Architectural Directives Enforced
- **Database & Entity Conventions:** EF Core Code-First migrations (`Npgsql.EntityFrameworkCore.PostgreSQL`), Data Annotations (`[Key]`, `[ForeignKey]`, `[Index]`, `[Precision]`), generic `AppDbContext` configuration (`DeleteBehavior.Restrict` and automatic `CreatedAt`/`UpdatedAt` updates), and `.env`-driven PostgreSQL/Redis connection resolution.
- **Backend Layering:** Strict `Controller -> Service -> Repository` separation matching `UserController`, returning `ServiceReturn<T>` and `ApiResponse<T>` envelopes (with `WithPagination<T>` for paginated list endpoints).
- **Frontend Stack & State Management:** Material UI (MUI) exclusively for styling/components and strict 4-file Redux-Saga feature modules (`interface`, `Slice`, `Saga`, `Selector`) backed by `services/*.service.ts`.
- **Server Binding:** Configured `backend` (`http://*:8080`) to listen on both `localhost` and private LAN interfaces via `dotnet run`.

## Verification Performed
Every milestone was verified by running:
- **Backend:** `dotnet build` (`0 Error(s)`), `dotnet test` (unit tests + live PostgreSQL concurrency integration tests in `backend/StudentFeeLedger.Tests/`).
- **Frontend:** `npm run build` (`tsc && vite build`), `npm run test` (Vitest + React Testing Library in `frontend/src/__tests__/`).
- **Database Migrations:** `dotnet ef migrations add` and `dotnet ef database update` verified directly against the configured PostgreSQL database.
