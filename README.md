# Taxi Admin App

Taxi fleet administration with a **.NET 10 API** (EF Core 10 + PostgreSQL), **Next.js + Tailwind CSS** (`tailwind-styled-components`), and **Supabase Postgres**, orchestrated with Docker Compose.

## Structure

```
backend/
  dotnet-tools.json            Local tools (dotnet-ef)
  src/
    TaxiAdmin.Domain/          Entities (Driver, Taxi, Trip), enums, ports
    TaxiAdmin.Application/     Use cases, DTOs, repository interfaces, unit of work
    TaxiAdmin.Infrastructure/  EF Core persistence
      Persistence/
        TaxiAdminDbContext.cs  DbContext (also the IUnitOfWork implementation)
        Configurations/        Fluent API, one IEntityTypeConfiguration<T> per entity
        Seed/                  Deterministic HasData seed
        Migrations/            EF Core migrations
        Repositories/          LINQ repositories (AsNoTracking, DTO projections, Include, explicit loading)
    TaxiAdmin.Api/             Controllers / Presentation
frontend/                      Next.js + Tailwind Atomic Design
supabase/                      Local Supabase CLI config (Postgres on port 54322)
scripts/setup-supabase.sh      Create/link cloud project + fill .env
docker-compose.yml
.env.example
```

Clean Architecture (dependencies point inward):

`Api → Application → Domain`  
`Infrastructure → Application, Domain` (implements Application ports)

## Data model

| Table     | Key relations                                                  |
|-----------|----------------------------------------------------------------|
| `drivers` | Unique `license_number`                                        |
| `taxis`   | Unique `plate`; `driver_id → drivers` (optional, `SET NULL`)   |
| `trips`   | `taxi_id → taxis`, `driver_id → drivers` (both `RESTRICT`)     |

Enums are stored as strings and guarded by `CHECK` constraints; money and distance use `numeric` with explicit precision.

## Requirements

- Docker + Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [pnpm](https://pnpm.io) (frontend)
- [Supabase CLI](https://supabase.com/docs/guides/cli) (`brew install supabase/tap/supabase`)
- A [Supabase](https://supabase.com) account

## Database setup

### Cloud Supabase (recommended)

```bash
supabase login
./scripts/setup-supabase.sh
```

The script creates and links the project and writes `DATABASE_CONNECTION_STRING` to `.env`.  
If your network has no IPv6, replace the host with the **Session pooler** connection string from *Project Settings > Database*.

### Local Supabase

```bash
supabase start
```

`appsettings.Development.json` already points to `Host=localhost;Port=54322`.

### Migrations and seeding

Schema and seed data are owned by EF Core:

```bash
cd backend
dotnet tool restore

# Apply migrations (creates tables, indexes, constraints and seed data)
ConnectionStrings__DefaultConnection="<connection string>" \
  dotnet ef database update -p src/TaxiAdmin.Infrastructure -s src/TaxiAdmin.Api

# Add a new migration after changing the model
dotnet ef migrations add <Name> -p src/TaxiAdmin.Infrastructure -s src/TaxiAdmin.Api -o Persistence/Migrations
```

Alternatively set `Database:ApplyMigrationsOnStartup=true` (enabled in Development, `APPLY_MIGRATIONS_ON_STARTUP` in Docker).

## Run with Docker

```bash
cp .env.example .env   # fill DATABASE_CONNECTION_STRING
docker compose up --build
```

| Service   | URL                              |
|-----------|----------------------------------|
| Frontend  | http://localhost:3000            |
| API       | http://localhost:8080            |
| Health    | http://localhost:8080/api/health |
| Swagger*  | http://localhost:8080/swagger    |

\*Swagger is only available in Development.

## Local development (without Docker)

### API

```bash
cd backend/src/TaxiAdmin.Api
dotnet run
```

### Frontend

```bash
cd frontend
cp ../.env.example .env.local
pnpm install
pnpm dev
```

## Endpoints

- `GET /api/health` — API status and database connection
- `GET /api/taxis?status=available` — taxi list (projection with driver name)
- `GET /api/taxis/{id}` — taxi detail with driver, stats and recent trips (single query)
- `PATCH /api/taxis/{id}/status` — update status; `offline` cancels active trips (explicit loading)
- `GET /api/drivers?onlyActive=true` — drivers with aggregated taxi/trip stats
- `GET /api/drivers/{id}` — driver with taxis (eager loading)
- `GET /api/trips?status=completed&page=1&pageSize=20` — paginated trips
