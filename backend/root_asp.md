# Coding Agent Execution Protocol — Backend Core & Daemon (.NET)

**Project:** `eduinstit-backend-core`  
**Execution Context:** Server-Side Engine, Multi-Tenant REST API & On-Prem Biometric Service Daemon  
**Host Application:** ASP.NET Core Web API + C# Background Worker (.NET LTS)

---

## 1. MANDATORY CONTEXT INGESTION

Before reading, modifying, or executing any code inside this repository, you **MUST** read and cross-reference the 6 primary system specification documents located in the root architecture directory:

1. **`prd.md`** — Product Requirement Document (Core business logic, 33 modules, NFRs, SLA targets).
2. **`app_flow.md`** — Application Flow & State Machines (State transitions, lottery algorithms, biometric sync daemon loop).
3. **`ui_spec.md`** — UI & Design System (Review contrast rules and validation messages in English & Bengali).
4. **`trd.md`** — Technical Requirements Document (Section 2.3: Solution architecture, MFS pipelines, SMS gateways, Daemon).
5. **`db_schema.md`** — Relational Database Schema (PostgreSQL 17 DDL, constraints, compound indexes, triggers, RLS policies).
6. **`schema.dbml`** — DBML Diagram Schema (Visual relational mappings).

---

## 2. REPOSITORY ROLE & STRICT TECHNICAL RULES

* **Architecture:** Clean Architecture with CQRS via MediatR:
  * `EduInstit.Domain`: Pure domain entities, value objects, domain events. No external dependencies.
  * `EduInstit.Application`: Commands, queries, handlers, validators (FluentValidation), behaviors.
  * `EduInstit.Infrastructure`: EF Core DbContext, PostgreSQL RLS interceptors, MFS services, SMS adapters, Redis.
  * `EduInstit.WebApi`: Controllers, SignalR Hubs, middleware, filters, auth configuration.
  * `EduInstit.BiometricDaemon`: Standalone C# Windows Service for ZKTeco hardware synchronization.
* **Strict Multi-Tenancy Enforcement:**
  * Every tenant-bound entity **must** inherit from `BaseTenantEntity` and implement `ITenantEntity` (`TenantId UUID NOT NULL`).
  * EF Core Global Query Filter `HasQueryFilter(e => e.TenantId == CurrentTenantId)` must be present on every tenant entity.
  * PostgreSQL Row-Level Security (RLS) is mandatory: the `TenantSecurityDbInterceptor` must execute `SET LOCAL app.current_tenant_id = '{id}'` on every opened database connection.
* **Universal Audit Timestamps:**
  * Every single table must have `created_at` and `updated_at` with time zone. Handled via the PostgreSQL trigger `set_updated_at_column()`.
* **Security & Tokens:**
  * Passwords must be hashed using Argon2id.
  * Access tokens: RS256-signed JWT (15-minute expiry).
  * Refresh tokens: High-entropy 256-bit keys stored in Redis (7-day sliding expiration).
* **Financial & Mark Immutability:**
  * General ledger and voucher records are append-only.
  * Critical transactional entities must utilize optimistic concurrency tokens (`xmin`).

---

## 3. EXECUTION DISCIPLINE & PLAN UPDATES

1. Read **`plan.md`** and start with the earliest unchecked item in **Phase 1** or **Phase 2**.
2. Implement each CQRS command, migration, or endpoint atomically.
3. Write automated unit and integration tests verifying multi-tenant data isolation and role security.
4. As soon as a step is completed and passes verification, update the corresponding checkbox in **`plan.md`** from `[ ]` to `[x]`.