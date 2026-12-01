# Frontend — Taxi Admin

Next.js **16.4.6** + Tailwind CSS **4.3.5** + `tailwind-styled-components`. Package manager: **pnpm**.

Talks only to the .NET API. Server Components use `API_URL` (e.g. `http://api:8080` in Compose); `NEXT_PUBLIC_API_URL` is the browser-facing host URL. Supabase stays on the backend.

## Atomic Design

```
src/components/
  atoms/        Basic UI building blocks
  molecules/    Simple combinations of atoms
  organisms/    Complex UI sections
  templates/    Page layouts
src/app/        Next.js pages (compose templates + data)
```

Each component lives in its own folder:

```
ComponentName/
  ComponentName.tsx
  styles.ts                 # tailwind-styled-components
  index.ts
```

## Getting Started

```bash
pnpm install
pnpm dev
```

Open [http://localhost:3000](http://localhost:3000).

## Scripts

| Command       | Description        |
|---------------|--------------------|
| `pnpm dev`    | Development server |
| `pnpm build`  | Production build   |
| `pnpm start`  | Serve production   |
| `pnpm lint`   | ESLint             |
