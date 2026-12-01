#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

PROJECT_NAME="${SUPABASE_PROJECT_NAME:-taxi-admin}"
REGION="${SUPABASE_REGION:-us-east-1}"
ENV_FILE="${ROOT_DIR}/.env"

echo "==> Taxi Admin — Supabase setup"
echo

if ! command -v supabase >/dev/null 2>&1; then
  echo "Supabase CLI is not installed."
  echo "Install: brew install supabase/tap/supabase"
  exit 1
fi

if ! supabase projects list >/dev/null 2>&1; then
  echo "You are not logged in. Opening Supabase login..."
  supabase login
fi

echo
echo "Organizations:"
supabase orgs list
echo

ORG_ID="${SUPABASE_ORG_ID:-}"
if [[ -z "$ORG_ID" ]]; then
  read -r -p "Enter your org id: " ORG_ID
fi

DB_PASSWORD="${SUPABASE_DB_PASSWORD:-}"
if [[ -z "$DB_PASSWORD" ]]; then
  read -r -s -p "Enter a strong DB password for the new project: " DB_PASSWORD
  echo
fi

echo
echo "==> Creating cloud project '${PROJECT_NAME}' in ${REGION}..."
CREATE_OUTPUT="$(supabase projects create "$PROJECT_NAME" \
  --org-id "$ORG_ID" \
  --db-password "$DB_PASSWORD" \
  --region "$REGION" \
  --size micro 2>&1)" || true

echo "$CREATE_OUTPUT"

PROJECT_REF="$(echo "$CREATE_OUTPUT" | grep -Eo '[a-z]{20}' | head -n 1 || true)"

if [[ -z "$PROJECT_REF" ]]; then
  echo
  echo "Could not detect project ref from create output."
  echo "Existing projects:"
  supabase projects list
  read -r -p "Enter project ref manually: " PROJECT_REF
fi

echo
echo "==> Linking project ${PROJECT_REF}..."
supabase link --project-ref "$PROJECT_REF"

DATABASE_CONNECTION_STRING="Host=db.${PROJECT_REF}.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=${DB_PASSWORD};SSL Mode=Require"

cat > "$ENV_FILE" <<ENVEOF
# Database — Supabase Postgres used by EF Core (auto-filled by scripts/setup-supabase.sh)
DATABASE_CONNECTION_STRING=${DATABASE_CONNECTION_STRING}
APPLY_MIGRATIONS_ON_STARTUP=false

# Frontend — talks only to the .NET API
API_URL=http://api:8080
NEXT_PUBLIC_API_URL=http://localhost:8080

# Docker ports / CORS
API_PORT=8080
FRONTEND_PORT=3000
FRONTEND_ORIGIN=http://localhost:3000
ENVEOF

echo
echo "==> Wrote ${ENV_FILE}"
echo "    Database host: db.${PROJECT_REF}.supabase.co"
echo
echo "Next steps:"
echo "  1. Apply EF Core migrations and seed data:"
echo "       cd backend && dotnet tool restore"
echo "       ConnectionStrings__DefaultConnection=\"\$DATABASE_CONNECTION_STRING\" \\"
echo "         dotnet ef database update -p src/TaxiAdmin.Infrastructure -s src/TaxiAdmin.Api"
echo "     (or set APPLY_MIGRATIONS_ON_STARTUP=true in .env)"
echo "  2. docker compose up --build"
echo "  3. Open http://localhost:3000"
