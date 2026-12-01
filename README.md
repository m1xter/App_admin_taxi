# Taxi Admin App

Taxi fleet administration with a **.NET 10 API**, **Next.js + Tailwind CSS** (`tailwind-styled-components`), and **Supabase**, orchestrated with Docker Compose.

## Structure

```
backend/src/
  TaxiAdmin.Domain/          Entities, enums, interfaces (core)
  TaxiAdmin.Application/     Use cases, DTOs, application services
  TaxiAdmin.Infrastructure/  Supabase and external adapters
  TaxiAdmin.Api/             Controllers / Presentation
frontend/                    Next.js + Tailwind Atomic Design
supabase/                    CLI config, migrations, seeds
scripts/setup-supabase.sh   Create/link cloud project + fill .env
docker-compose.yml
.env.example
```

Onion (dependencies point inward):

`Api → Application → Domain`  
`Infrastructure → Domain` (implements Domain ports)

## Requirements

- Docker + Docker Compose
- [pnpm](https://pnpm.io) (frontend)
- [Supabase CLI](https://supabase.com/docs/guides/cli) (`brew install supabase/tap/supabase`)
- A [Supabase](https://supabase.com) account

## Supabase setup (recommended)

From the repo root, in **your own terminal** (needs browser login):

```bash
# 1) Login once
supabase login

# 2) Create cloud project, link it, push migrations, write .env
./scripts/setup-supabase.sh
```

The script will ask for:
- Organization id (`supabase orgs list`)
- DB password for the new project

Then it fills `.env` with:

- `SUPABASE_URL`
- `SUPABASE_SERVICE_ROLE_KEY`

Optional seeds (Spanish sample drivers):

```bash
# After project is linked
supabase db execute --file supabase/seed.sql
# or paste supabase/seed.sql in the SQL Editor
```

### Manual alternative

1. Create a project at https://supabase.com/dashboard
2. Run migration SQL from `supabase/migrations/` (+ `supabase/seed.sql`)
3. Copy URL + **service_role** key into `.env` (`cp .env.example .env`)

The frontend never talks to Supabase directly — only the .NET API does.

## Run with Docker

```bash
docker compose up --build
```

Services:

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
export SUPABASE_URL=...
export SUPABASE_KEY=...
dotnet run
```

### Frontend

```bash
cd frontend
cp ../.env.example .env.local
pnpm install
pnpm dev
```

## Useful endpoints

- `GET /api/health` — API status and Supabase connection
- `GET /api/taxis` — taxi list from Supabase
