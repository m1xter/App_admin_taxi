# Taxi Admin App — Frontera / RUTA Lines

Fleet, partner and driver management, multi-currency fee collection and financial control for a taxi line.  
Backend **.NET 10** with Onion Architecture, **EF Core 10** (Code-First, Fluent API) on **PostgreSQL 15**.

> Status: **project foundation** (Phases 1 and 2 of the proposal). JWT/RBAC, FluentValidation, full fee collection, KPIs, the React + Vite frontend and CI/CD are later phases.

## Structure

```
backend/src/
  Core.Domain/          BaseEntity, enums, entities with business rules, ConversionMonetaria (no dependencies)
  Core.Application/     Services, DTOs, repository interfaces, IUnitOfWork, IDateTimeProvider
  Infrastructure/       ApplicationDbContext, Fluent API configurations, seeding, migrations, repositories
  Presentation.API/     Controllers (no try-catch), 10 middlewares (RFC 7807, logging, rate limit…), DI registration
frontend/               Next.js placeholder (to be replaced by React + Vite in Phase 4)
docker-compose.yml      PostgreSQL 15 (healthcheck) + API + frontend
```

Dependencies point inward:

`Presentation.API → Core.Application → Core.Domain`  
`Infrastructure → Core.Application, Core.Domain`

## Domain model

| Entity              | Highlights                                                                                          |
|---------------------|-----------------------------------------------------------------------------------------------------|
| `Person`            | Unique `IdNumber`; license and medical data required for `Driver` / `Both`                          |
| `Vehicle`           | 4 unique keys; `ChangeStatus()` enforces the state flow and insurance / debt rules                  |
| `ExchangeRate`      | One rate per day, `NUMERIC(18,4)`                                                                   |
| `VehicleAssignment` | Filtered unique indexes: one open assignment per vehicle and per driver                             |
| `Fee`               | `RegisterPayment()` (full payment, VES/USD), `Extend()`, `Cancel()`; unique receipt number          |
| `OperatingExpense`  | Categorized expenses with applied rate and USD equivalent; `Cancel()`                               |

All entities inherit `BaseEntity` (`Id` GUID, `CreatedAt`/`UpdatedAt` UTC, `IsDeleted`) with a global `HasQueryFilter(e => !e.IsDeleted)`.  
Amounts are `NUMERIC(18,2)`, rates `NUMERIC(18,4)`, every FK uses `DeleteBehavior.Restrict`, and physical deletes are blocked in `SaveChangesAsync`.

## Requirements

- Docker + Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (only for running `dotnet` / `dotnet ef` outside Docker)
- [pnpm](https://pnpm.io) (frontend)

## Run with Docker (local hot reload)

```bash
cp .env.example .env
docker compose up --build
```

Compose uses the `Dockerfile.dev` images: the API runs with `dotnet watch` and the frontend with `next dev`.  
Edit files under `backend/src` or `frontend` and the containers reload without rebuilding.  
Migrations and seed data are applied on API startup (`APPLY_MIGRATIONS_ON_STARTUP=true`).

Production images (`backend/Dockerfile`, `frontend/Dockerfile`) stay available for later deploy builds.

| Service   | URL                              |
|-----------|----------------------------------|
| Frontend  | http://localhost:3000            |
| API       | http://localhost:8080            |
| Health    | http://localhost:8080/api/health |
| Swagger*  | http://localhost:8080/swagger    |
| OpenAPI*  | http://localhost:8080/swagger/v1/swagger.json |

\*Swagger / OpenAPI are only available in Development. The UI includes tags, RFC 7807 error schemas, response headers (`X-Correlation-Id`, `X-Response-Time-Ms`, `X-Api-Version`) and XML docs from controllers.

## Migrations and seeding

```bash
cd backend
dotnet tool restore

# Apply migrations (schema + seed data)
dotnet ef database update -p src/Infrastructure -s src/Presentation.API

# Create a migration after changing the model
dotnet ef migrations add <Name> -p src/Infrastructure -s src/Presentation.API -o Persistence/Migrations
```

The connection string comes from `ConnectionStrings__DefaultConnection` (defaults to `localhost:5432/taxiadmin` in Development).  
Any PostgreSQL works, including Supabase (see the commented `DATABASE_CONNECTION_STRING` in `.env.example`).

### Supabase security

The `RestrictPublicApiAccess` migration enables Row Level Security (without policies) on every domain table and, when the `anon` / `authenticated` roles exist (Supabase), revokes all their privileges, including default privileges for future tables. It is a no-op on plain PostgreSQL.  
The API must connect as the table owner (the `postgres` user), which bypasses RLS. Do not use `anon` or `authenticated` credentials.  
Tables added by later migrations need `ENABLE ROW LEVEL SECURITY` in their own migration.

## Local development (without Docker)

```bash
docker compose up db -d
cd backend/src/Presentation.API
dotnet run
```

```bash
cd frontend
cp ../.env.example .env.local
pnpm install
pnpm dev
```

## Endpoints (base)

- `GET /api/health` — API status and database connection
- `GET /api/vehicles?status=active` — vehicles with owner
- `GET /api/vehicles/{id}`
- `PATCH /api/vehicles/{id}/status` — `{ "status": "suspended", "reason": "..." }`, validated by domain rules
- `GET /api/people?role=driver`
- `GET /api/fees?status=overdue&vehicleId=...&page=1&pageSize=20`

Every error returns `application/problem+json` (RFC 7807) with **Spanish** messages: `400` for business-rule violations (`InvalidOperationException` / `ArgumentException`) and for malformed requests, `404` for `KeyNotFoundException` and unknown routes, `409` when a concurrent update conflicts (optimistic concurrency via PostgreSQL `xmin`), `405`/`415` for unsupported methods or content, and `500` with a generic message for anything else. Identifiers and JSON field names stay in English; human-readable messages and sample data are in Spanish.

## Code documentation

All code is documented with XML comments in Spanish (`<summary>`, `<param>`, `<exception>`) plus inline comments explaining non-obvious rules.
