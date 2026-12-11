# Wind Loss Tracker

A portfolio-scale renewable energy application that tracks, explains, and reports
wind/solar/battery downtime and production losses. Built to mirror the RWE
"downtime & production-loss" platform while exercising the modern cloud-native
.NET + React stack called out in the RWE and Emerson job descriptions.

> Status: **scaffold**. The API runs and serves a health check plus a sample
> assets endpoint; the React app lists assets from the API. Feature work follows
> the roadmap below.

---

## Is Rider the right IDE?

**Yes for the backend.** Rider is JetBrains' .NET/C# IDE and handles this
solution natively: solution/project loading, run configurations, debugging,
NuGet, EF Core migrations, Docker, and unit/integration tests.

For the **React + TypeScript frontend**, **WebStorm** or **VS Code** feel a bit
smoother, but Rider has JS/TS support and can open the whole monorepo. Two common
setups:

- **All-in-one:** open `WindLossTracker.sln` in Rider and use the built-in
  terminal for `npm` commands.
- **Split:** Rider for the backend, WebStorm/VS Code opened at `src/frontend`
  for the React app.

---

## Prerequisites

| Tool | Version | Notes |
|------|---------|-------|
| .NET SDK | 8.0+ | Required to build/run the API |
| JetBrains Rider | 2024.x+ | Backend IDE |
| Node.js | 18+ | Frontend build/dev server |
| Docker Desktop | latest | Optional: Postgres + RabbitMQ |
| PostgreSQL | 16 (via Docker) | Not needed until persistence is wired up |

> The scaffold currently does **not** require a database to run — the sample
> endpoint returns seeded data. Postgres is wired for future work.

---

## Project structure

```
WindLossTracker/
├── WindLossTracker.sln            # Open this in Rider
├── README.md
├── .gitignore
├── docs/
│   ├── architecture.md            # Layer design + target messaging flow
│   └── runbook.md                 # Local run + incident procedures
├── infra/
│   └── docker-compose.yml         # Postgres + RabbitMQ
├── .github/workflows/ci.yml       # Build/test backend + build frontend
├── src/
│   ├── backend/
│   │   ├── WindLoss.Domain/       # Entities, enums (no dependencies)
│   │   ├── WindLoss.Application/  # MediatR commands/queries, use cases
│   │   ├── WindLoss.Infrastructure/  # EF Core, PostgreSQL, integrations
│   │   └── WindLoss.Api/          # Minimal API, Swagger, composition root
│   └── frontend/                  # React + TypeScript + Vite
│       ├── package.json
│       ├── vite.config.ts
│       ├── index.html
│       └── src/
│           ├── main.tsx
│           ├── App.tsx
│           └── index.css
└── tests/
    ├── WindLoss.UnitTests/        # xUnit + FluentAssertions
    └── WindLoss.IntegrationTests/ # WebApplicationFactory smoke test
```

---

## Run it in Rider

1. **Open the solution:** `File > Open` → `WindLossTracker/WindLossTracker.sln`.
2. Wait for Rider to restore NuGet packages.
3. In the **Run/Debug configurations** dropdown, select **WindLoss.Api**
   (Rider auto-creates it from `Properties/launchSettings.json`).
4. Click **Run** (⌃R / Ctrl+R).
5. Rider opens `http://localhost:5080/swagger`. Verify:
    - `GET http://localhost:5080/health`
    - `GET http://localhost:5080/api/assets`

### Run the backend from the terminal (alternative)

```bash
cd WindLossTracker
dotnet run --project src/backend/WindLoss.Api
```

### Run the frontend

```bash
cd WindLossTracker/src/frontend
npm install
npm run dev        # http://localhost:5173
```

The frontend calls the API at `http://localhost:5080` by default. Override with a
`src/frontend/.env` file:

```
VITE_API_URL=http://localhost:5080
```

### Optional: start Postgres + RabbitMQ

```bash
cd WindLossTracker
docker compose -f infra/docker-compose.yml up -d
```

### Run tests

```bash
cd WindLossTracker
dotnet test
```

Or use Rider's **Unit Tests** tool window (▶ next to each test).

---

## API endpoints (current)

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/health` | Liveness/readiness check |
| GET | `/api/assets` | Sample asset registry (via MediatR) |
| GET | `/swagger` | Interactive OpenAPI docs |

---

## Tech stack

| Concern | Choice |
|---------|--------|
| Backend | C# / .NET 8, Clean Architecture, **MediatR** |
| API | Minimal API + OpenAPI/Swagger |
| Data | PostgreSQL via EF Core (SQL Server optional) |
| Messaging | RabbitMQ (local) → Azure Service Bus (cloud) |
| Frontend | React + TypeScript + Vite |
| Auth | OIDC + JWT + role-based access control (planned) |
| Observability | OpenTelemetry + Serilog → Grafana (planned) |
| Containers | Docker; AKS for deployment (planned) |
| CI/CD | GitHub Actions (scaffolded) |
| Testing | xUnit, FluentAssertions, WebApplicationFactory |

---

## Roadmap

- [ ] **Phase 1** — Asset/event CRUD against PostgreSQL + EF Core migrations.
- [ ] **Phase 2** — RabbitMQ ingestion, categorization engine, loss calculation.
- [ ] **Phase 3** — React dashboard, OIDC auth + RBAC, Grafana metrics.
- [ ] **Phase 4** — Dockerfile + AKS deploy, Playwright e2e, architecture diagram.
- [ ] **Phase 5** — Runbook, API spec export, cost/reliability review.

---

## Why this project

- Domain-matches RWE's downtime/production-loss platform.
- Demonstrates the Emerson-preferred cloud-native, microservice, container,
  CI/CD, and testing skills.
- Doubles as AZ-204 portfolio prep and produces the documentation, observability,
  and security artifacts both roles emphasize.
