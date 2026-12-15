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

4. **Check it works:**
   - `GET https://localhost:7085/health` returns `{"status":"Healthy","database":"Up"}`
   - OpenAPI document: `https://localhost:7085/openapi/v1.json`

   If `/health` returns 503, the API cannot reach the database: check that the database exists and the connection string is correct.

## Useful commands

```bash
dotnet build DockFlow.slnx
dotnet test DockFlow.slnx

# Migrations (DbContext lives in Infrastructure, Api is the startup project)
dotnet ef migrations add <Name> --project DockFlow.Infrastructure --startup-project DockFlow.Api --output-dir Persistence/Migrations
dotnet ef database update        --project DockFlow.Infrastructure --startup-project DockFlow.Api
```
