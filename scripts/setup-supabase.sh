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

echo
echo "==> Pushing migrations..."
supabase db push

echo
echo "==> Fetching API keys..."
API_KEYS_JSON="$(supabase projects api-keys --project-ref "$PROJECT_REF" -o json 2>/dev/null || true)"

SERVICE_ROLE_KEY="$(echo "$API_KEYS_JSON" | python3 -c '
import json,sys
data=json.load(sys.stdin)
for item in data:
  name=(item.get("name") or item.get("id") or "").lower()
  if "service" in name:
    print(item.get("api_key") or item.get("key") or "")
    break
' 2>/dev/null || true)"

ANON_KEY="$(echo "$API_KEYS_JSON" | python3 -c '
import json,sys
data=json.load(sys.stdin)
for item in data:
  name=(item.get("name") or item.get("id") or "").lower()
  if "anon" in name:
    print(item.get("api_key") or item.get("key") or "")
    break
' 2>/dev/null || true)"

SUPABASE_URL="https://${PROJECT_REF}.supabase.co"

if [[ -z "$SERVICE_ROLE_KEY" ]]; then
  echo "Could not parse service role key automatically."
  echo "Copy it from: https://supabase.com/dashboard/project/${PROJECT_REF}/settings/api"
  read -r -p "Paste SERVICE_ROLE_KEY: " SERVICE_ROLE_KEY
fi

cat > "$ENV_FILE" <<EOF
# Supabase — backend only (auto-filled by scripts/setup-supabase.sh)
SUPABASE_URL=${SUPABASE_URL}
SUPABASE_KEY=${SERVICE_ROLE_KEY}
SUPABASE_SERVICE_ROLE_KEY=${SERVICE_ROLE_KEY}

# Frontend — talks only to the .NET API
NEXT_PUBLIC_API_URL=http://localhost:8080

# Docker ports / CORS
API_PORT=8080
FRONTEND_PORT=3000
FRONTEND_ORIGIN=http://localhost:3000
EOF

echo
echo "==> Wrote ${ENV_FILE}"
echo "    SUPABASE_URL=${SUPABASE_URL}"
if [[ -n "$ANON_KEY" ]]; then
  echo "    (anon key available; not needed by Next in this architecture)"
fi
echo
echo "Next steps:"
echo "  1. Optional seeds: open SQL Editor and run supabase/seed.sql"
echo "  2. docker compose up --build"
echo "  3. Open http://localhost:3000"
