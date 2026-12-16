# DockFlow

ASP.NET Core Web API (.NET 10) with PostgreSQL and Entity Framework Core.

Projects: `DockFlow.Api` (HTTP), `DockFlow.Application` (business logic), `DockFlow.Infrastructure` (database and integrations). See `CLAUDE.md` for architecture and conventions.

## Requirements

- .NET 10 SDK
- PostgreSQL (local installation)
- EF Core CLI tool: `dotnet tool install --global dotnet-ef`

## Local setup

1. **Create the database.** In pgAdmin (or `createdb`), create an empty database named `dockflow`.

2. **Set the connection string** with .NET User Secrets, so the password never lands in source control:

   ```bash
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=dockflow;Username=postgres;Password=YOUR_PASSWORD" --project DockFlow.Api
   ```

   In Visual Studio you can instead right-click `DockFlow.Api` > *Manage User Secrets* and add:

   ```json
   { "ConnectionStrings": { "Default": "Host=localhost;Port=5432;Database=dockflow;Username=postgres;Password=YOUR_PASSWORD" } }
   ```

   In any other environment, set the environment variable `ConnectionStrings__Default`.

3. **Run the API** (the first time, trust the dev HTTPS certificate: `dotnet dev-certs https --trust`). On startup the app applies pending migrations and, if the database is empty, fills it with demo data:

   ```bash
   dotnet run --project DockFlow.Api --launch-profile https
   ```

4. **Open the app** at `https://localhost:7085`. The frontend (Dashboard, Order List, Order Detail) is static HTML/JS served from `DockFlow.Api/wwwroot` and reads all data from the API below.

5. **Check it works:**
   - `GET https://localhost:7085/health` returns `{"status":"Healthy","database":"Up"}`
   - OpenAPI document: `https://localhost:7085/openapi/v1.json`

   If `/health` returns 503, the API cannot reach the database: check that the database exists and the connection string is correct.

## API

| Endpoint | Purpose |
| --- | --- |
| `GET /api/dashboard?period=Day\|Cw\|Month\|Quarter` | KPIs, Need Attention, balance, activity chart |
| `GET /api/orders` | Order list. Query: `search`, `hubId`, `status`, `dateFrom`, `dateTo`, `tab` (`All`, `CrossDock`, `Consolidation`, `Alerts`, `Drafts`), `page`, `pageSize` |
| `GET /api/orders/recent?count=4` | Most recently created orders (newest first, drafts excluded), used by the Dashboard |
| `GET /api/orders/counts` | Counts for the list tabs (same filters, ignoring `tab` and paging) |
| `GET /api/orders/{id}` | Order detail (404 if missing) |
| `GET /api/hubs` | Hubs for the filter dropdown |

Search (`ILIKE` over order number, destination, carrier and reference numbers), filters, sorting and pagination (`OFFSET`/`LIMIT`) all run in PostgreSQL.

## Frontend

Pages live in `DockFlow.Api/wwwroot`: `index.html` (Dashboard), `orders.html` (Order List), `order.html?id=<id>` (Order Detail). Markup and CSS come from the provided mockup; `js/*.js` fetches data from the API with plain `fetch`, so there is no build step.

## Tests

```bash
dotnet test DockFlow.slnx
```

## Deploy (Docker)

The `Dockerfile` builds and runs the API with the frontend. On a host such as Render, Railway or Fly.io:

1. Create a PostgreSQL database on the platform.
2. Create a web service from this repository (Docker runtime). It listens on `$PORT`.
3. Set the environment variable `ConnectionStrings__Default` to an Npgsql connection string for that database, for example `Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require`. Npgsql does not accept `postgres://` URLs, so convert the URL parts manually.

On first start the app applies migrations and seeds demo data.

## Useful commands

```bash
dotnet build DockFlow.slnx
dotnet test DockFlow.slnx

# Migrations (DbContext lives in Infrastructure, Api is the startup project)
dotnet ef migrations add <Name> --project DockFlow.Infrastructure --startup-project DockFlow.Api --output-dir Persistence/Migrations
dotnet ef database update        --project DockFlow.Infrastructure --startup-project DockFlow.Api
```
