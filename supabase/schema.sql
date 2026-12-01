-- Convenience file for the Supabase SQL Editor (manual setup).
-- Preferred path: ./scripts/setup-supabase.sh (migrations + seed via CLI).

create extension if not exists "pgcrypto";

create table if not exists public.taxis (
  id uuid primary key default gen_random_uuid(),
  plate text not null unique,
  driver_name text not null,
  status text not null default 'available'
    check (status in ('available', 'busy', 'offline')),
  created_at timestamptz not null default now()
);

alter table public.taxis enable row level security;

create policy "Allow public read taxis"
  on public.taxis
  for select
  to anon, authenticated
  using (true);

create policy "Allow service role full access"
  on public.taxis
  for all
  to service_role
  using (true)
  with check (true);

insert into public.taxis (plate, driver_name, status)
values
  ('ABC-123', 'Juan Pérez', 'available'),
  ('XYZ-789', 'María López', 'busy')
on conflict (plate) do nothing;
