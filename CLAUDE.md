# DockFlow

ASP.NET Core Web API (.NET 10, controllers) with EF Core + PostgreSQL (Npgsql).
Solution: `DockFlow.slnx`. The project is at an early stage: only the empty three-layer scaffold exists.

**Core principle:** prefer simple, explicit, maintainable solutions over abstractions. Architecture should help development, not slow it down.

## Hard rules

1. **Never commit or push to `master`.** All work goes through a branch and a Pull Request. Use the `git-workflow` skill for any git operation.
2. **Never claim a build or test passed without running it.** Report the real result.
3. **Ask before deciding** when requirements are unclear, or when a choice has big consequences (see "Undecided" below).
4. **Get approval first** for: a new project or layer, a new NuGet package, a new architectural pattern.
5. **Keep changes focused.** No refactoring of unrelated code, no speculative features.
6. Never commit secrets. Credentials come from user secrets / environment variables, never from source control.

## Commands

```bash
dotnet build DockFlow.slnx
dotnet test DockFlow.slnx            # no test projects yet
dotnet run --project DockFlow.Api --launch-profile https

# Local connection string (User Secrets, never in appsettings.json)
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=dockflow;Username=postgres;Password=..." --project DockFlow.Api

# Migrations (Infrastructure holds the DbContext, Api is the startup project)
dotnet ef migrations add <Name> --project DockFlow.Infrastructure --startup-project DockFlow.Api --output-dir Persistence/Migrations
dotnet ef database update        --project DockFlow.Infrastructure --startup-project DockFlow.Api
```

## Core Principles

### 1. SOLID Principles

- **Single Responsibility**: each class or method has one reason to change.
- **Open/Closed**: open for extension, closed for modification.
- **Liskov Substitution**: implementations must be substitutable for their abstraction.
- **Interface Segregation**: many small client-specific interfaces over one general-purpose interface.
- **Dependency Inversion**: depend on abstractions, not concretions.

All code must follow SOLID. Examples use DockFlow-style names.

#### S: Single Responsibility
A class has one reason to change. A service orchestrates one business area; persistence belongs to repositories; side effects (email, files) belong to their own abstractions.

```csharp
// ❌ Wrong: one class validates, queries the DB and sends email
public class DockService
{
    public async Task CreateAsync(CreateDockRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Name)) throw new Exception("bad");
        _db.Docks.Add(new Dock { Name = r.Name });
        await _db.SaveChangesAsync();
        await _smtp.SendAsync("admin@x.com", "Dock created");
    }
}

// ✅ Right: each class does one job
public sealed class DockService(IDockRepository docks, INotificationService notifications) : IDockService
{
    public async Task<DockModel> CreateAsync(CreateDockModel model, CancellationToken ct)
    {
        var dock = new Dock { Name = model.Name };
        await docks.AddAsync(dock, ct);              // persistence in the repository
        await notifications.DockCreatedAsync(dock.Id, ct); // side effect behind an abstraction
        return DockModel.From(dock);
    }
}
```

#### O: Open/Closed
Open for extension, closed for modification. Add new behavior by adding a new implementation, not by editing a growing `if/switch` in working code.

```csharp
// ❌ Wrong: every new carrier means editing this method
public decimal Calculate(string carrier, decimal weight) => carrier switch
{
    "dhl" => weight * 2,
    "ups" => weight * 3,
    _ => throw new NotSupportedException()
};

// ✅ Right: add a new class and register it, existing code is untouched
public interface IShippingCostCalculator
{
    string Carrier { get; }
    decimal Calculate(decimal weight);
}
public sealed class DhlCalculator : IShippingCostCalculator { /* ... */ }
public sealed class UpsCalculator : IShippingCostCalculator { /* ... */ }
```

#### L: Liskov Substitution
Any implementation must be usable wherever its abstraction is expected, without surprises. Do not throw `NotSupportedException`, weaken guarantees or ignore the contract in an override.

```csharp
// ❌ Wrong: callers of IDockRepository crash on this implementation
public sealed class ReadOnlyDockRepository : IDockRepository
{
    public Task AddAsync(Dock dock, CancellationToken ct) => throw new NotSupportedException();
}

// ✅ Right: do not promise what you cannot do; split the abstraction
public interface IDockReader { Task<Dock?> GetByIdAsync(Guid id, CancellationToken ct); }
public interface IDockWriter { Task AddAsync(Dock dock, CancellationToken ct); }
public sealed class ReadOnlyDockStore : IDockReader { /* ... */ }
```

#### I: Interface Segregation
Many small, focused interfaces beat one fat interface. A client must not depend on methods it does not use.

```csharp
// ❌ Wrong: a controller that only needs dock CRUD depends on reports and email too
public interface IDockService
{
    Task<DockModel> CreateAsync(CreateDockModel model, CancellationToken ct);
    Task<byte[]> ExportReportAsync(CancellationToken ct);
    Task SendReminderEmailsAsync(CancellationToken ct);
}

// ✅ Right: split by responsibility
public interface IDockService { Task<DockModel> CreateAsync(CreateDockModel model, CancellationToken ct); }
public interface IDockReportService { Task<byte[]> ExportAsync(CancellationToken ct); }
public interface IDockReminderService { Task SendRemindersAsync(CancellationToken ct); }
```

#### D: Dependency Inversion
High-level code (services) depends on abstractions it owns, not on concrete low-level code (EF Core, SMTP, HTTP clients). Dependencies are injected through the constructor.

```csharp
// ❌ Wrong: the service creates and knows the concrete infrastructure
public class DockService
{
    private readonly ApplicationDbContext _db = new();
    public Dock? Get(Guid id) => _db.Docks.Find(id);
}

// ✅ Right: depend on the interface defined in Application, implemented in Infrastructure
public sealed class DockService(IDockRepository docks) : IDockService
{
    public Task<Dock?> GetAsync(Guid id, CancellationToken ct) => docks.GetByIdAsync(id, ct);
}
```

### 2. Clean Code Principles

- **Meaningful names**: intention-revealing names for variables, methods and classes; use domain terminology.
- **Small methods**: one method does one thing and does it well; shallow nesting; few parameters.
- **No magic numbers or strings**: use named constants, enums or strongly typed models.
- **DRY**: every piece of business knowledge has a single representation. Do not duplicate business rules across features.
- **KISS and YAGNI**: simplest thing that works; no speculative features or abstractions.
- **Clear comments**: comments explain *why*, never *what*.

### 3. Type Safety

- Nullable reference types are on. Do not silence warnings with `!` without a reason.
- No `object`, `dynamic` or `var`-hidden types where a real type is possible.
- No unsafe casts. Use pattern matching (`is`, `switch`) and validation.
- Use real `enum`s, value objects and records instead of strings and loose primitives.
- Errors are typed: throw specific exception types, never bare `Exception`.
- Map between layers with explicit mappers; never reuse one type across API, Application and Domain.

## Project Structure

### Layers and Dependency Rules

Three layers, inspired by Clean Architecture. Dependencies point inward only.

| Project | Role | May reference |
|---|---|---|
| `DockFlow.Application` | Use cases, business rules, domain model, abstractions | nothing |
| `DockFlow.Infrastructure` | EF Core, external services, background jobs | Application |
| `DockFlow.Api` | HTTP, composition root (startup wiring) | Application, Infrastructure (only for DI registration in `Program.cs`) |

- Application must not reference Api or Infrastructure, and must not use HTTP clients, cloud SDKs or provider-specific types.
- Infrastructure implements interfaces defined in Application.
- No circular dependencies. Keep unrelated features decoupled.

### Feature-Based Architecture

Each feature follows this structure. Create folders only when there is code for them.

```
DockFlow.Api/
├── Controllers/               # HTTP request handlers (DocksController)
├── Contracts/
│   ├── Requests/              # Request DTOs
│   ├── Responses/             # Response DTOs (incl. PagedResponse<T>)
│   └── Mappings/              # DTO <-> Application model mapping
├── Middleware/                # Global exception handler etc.
├── Filters/  Extensions/  Configuration/
└── Program.cs

DockFlow.Application/
├── Features/
│   └── Docks/                 # one folder per feature
│       ├── Services/          # Business logic (DockService)
│       ├── Interfaces/        # IDockService, IDockRepository
│       ├── Models/            # Application models + entity mapping
│       └── Validators/
├── Common/
│   ├── Exceptions/            # NotFoundException, ConflictException, ...
│   ├── Models/                # PagedResult<T>
│   └── Interfaces/
├── Domain/
│   ├── Entities/  ValueObjects/  Enums/  Rules/
└── DependencyInjection.cs     # AddApplication()

DockFlow.Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/        # only where conventions are not enough (indexes, unique)
│   ├── Repositories/          # DockRepository : IDockRepository
│   └── Migrations/
├── Services/  Integrations/  BackgroundJobs/
└── DependencyInjection.cs     # AddInfrastructure(connectionString)
```

No `Helpers`, `Utils` or `Managers` dumping grounds.

### Request flow

```
Controller (Api)  ->  Service (Application)  ->  Repository interface (Application)
                                                        ^ implemented by
                                                  Repository (Infrastructure)  ->  DbContext / PostgreSQL
```

- **Controller**: HTTP only. Calls one service method and returns `Ok(...)`. Depends only on service interfaces; no logic, no branching.
- **Service**: business workflow. Validates, applies domain rules, calls repositories and other abstractions. Never touches EF Core or SQL.
- **Repository**: all database calls (EF Core queries, inserts, updates). Contains no business rules.

Create folders and abstractions only when there is real code for them. No `Helpers`, `Utils` or `Managers` dumping grounds.

### Models Structure
Three kinds of types, never mixed or reused across boundaries:

| Type | Lives in | Example |
|---|---|---|
| Request / response DTO | `Api/Contracts/{Requests,Responses}` | `CreateDockRequest`, `DockResponse` |
| Application model | `Application/Features/<Feature>/Models` | `CreateDockModel`, `DockModel` |
| Domain entity | `Application/Domain/Entities` | `Dock` |

- One type per file; file name equals type name. Prefer `record` for DTOs and models. Split by responsibility: do not put all types of a feature in one file.
- Mapping is explicit and hand-written, as extension methods: `request.ToModel()` and `model.ToResponse()` in `Api/Contracts/Mappings`, `entity.ToModel()` in the feature's `Models` folder. No AutoMapper or similar without approval.
- No unsafe casts. Use pattern matching (`is`, `switch`) and validation. No `object`/`dynamic` where a real type is possible.

### Type Organization (Single Responsibility)

**DO:**
- One type per file; file name equals type name.
- Separate request and response DTOs; separate Application models from API DTOs.
- Use real enums, `record`s for DTOs and models.
- Use dedicated read models for complex queries (e.g. `DockWithBookingsModel`).
- Split types by responsibility and feature.

**DON'T:**
- Put all types of a feature in one monolithic file.
- Use `object` or `dynamic`.
- Mix domain concerns in one type or file.
- Expose entities from the API, or accept them in requests.
- Reuse one type across API, Application and Domain just because the fields look the same.

## C# Standards

### 1. Enums vs Magic Strings

```csharp
// ✅ Real enum, stored as text in PostgreSQL via HasConversion<string>() in the EF configuration
public enum DockStatus { Available, Occupied, Maintenance }

// ❌ Magic strings: typos compile and fail at runtime
public string Status { get; set; } = "occupied";
if (dock.Status == "ocupied") { ... }
```

### 2. Model and DTO Definitions

```csharp
// ✅ Request DTO (Api/Contracts/Requests)
public sealed record CreateDockRequest(string Name, int Capacity);

// ✅ Response DTO (Api/Contracts/Responses)
public sealed record DockResponse(Guid Id, string Name, int Capacity, DockStatus Status, DateTime CreatedAtUtc);

// ✅ Application model (Application/Features/Docks/Models)
public sealed record DockModel(Guid Id, string Name, int Capacity, DockStatus Status, DateTime CreatedAtUtc);
```

### 3. Data Mapping

Explicit, hand-written extension methods. No unsafe casting, no AutoMapper without approval.

```csharp
// Application/Features/Docks/Models/DockMappings.cs
public static class DockMappings
{
    public static DockModel ToModel(this Dock dock) =>
        new(dock.Id, dock.Name, dock.Capacity, dock.Status, dock.CreatedAtUtc);
}

// Api/Contracts/Mappings/DockContractMappings.cs
public static class DockContractMappings
{
    public static CreateDockModel ToModel(this CreateDockRequest r) => new(r.Name, r.Capacity);

    public static DockResponse ToResponse(this DockModel m) =>
        new(m.Id, m.Name, m.Capacity, m.Status, m.CreatedAtUtc);
}
```

## Architecture Layers

### 1. Controllers (Api)

**Responsibilities:** receive HTTP requests, bind and validate route/query/body input at the HTTP level, delegate to a service, return the right status code and response DTO.
**Not allowed:** business logic, any branching (`if`/`switch`), calling anything other than a service (never a repository, an infrastructure abstraction or `DbContext`), `try/catch` (errors go to the global exception handler), building error responses, instantiating services manually.
**A controller action is one call to a service plus `return Ok(...)`** (or `CreatedAtAction`, `NoContent`). Failures are exceptions thrown by the service and handled by the middleware.

```csharp
[ApiController]
[Route("api/docks")]
public sealed class DocksController(IDockService docks) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DockResponse>> GetById(Guid id, CancellationToken ct)
    {
        var dock = await docks.GetByIdAsync(id, ct);   // throws NotFoundException -> 404 via global handler
        return Ok(dock.ToResponse());
    }

    [HttpPost]
    public async Task<ActionResult<DockResponse>> Create(CreateDockRequest request, CancellationToken ct)
    {
        var dock = await docks.CreateAsync(request.ToModel(), ct);
        return CreatedAtAction(nameof(GetById), new { id = dock.Id }, dock.ToResponse());
    }
}
```

### 2. Services (Application)

**Responsibilities:** business workflow and orchestration, input validation and sanitization, applying domain rules, calling repositories and other abstractions, returning Application models.
**Not allowed:** EF Core, SQL, `HttpContext`, HTTP/API types, direct use of another feature's repository (go through that feature's service).

```csharp
public sealed class DockService(IDockRepository docks, ILogger<DockService> logger) : IDockService
{
    public async Task<DockModel> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var dock = await docks.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Dock), id);

        return dock.ToModel();
    }

    public async Task<DockModel> CreateAsync(CreateDockModel model, CancellationToken ct)
    {
        if (await docks.ExistsByNameAsync(model.Name, ct))
            throw new ConflictException($"Dock '{model.Name}' already exists.");

        var dock = new Dock { Name = model.Name, Capacity = model.Capacity };
        await docks.AddAsync(dock, ct);

        logger.LogInformation("Dock {DockId} created", dock.Id);
        return dock.ToModel();
    }
}
```

- One service per feature or business area, behind an interface the controller depends on. Split a service when it grows unrelated methods or too many dependencies.
- Business rules live in domain entities and value objects, not scattered across services.

### 3. Repositories (Infrastructure)

**Responsibilities:** all database access (queries, inserts, updates, deletes), query building, returning domain entities or read models. The only place that uses `ApplicationDbContext`.
**Not allowed:** business rules, returning `IQueryable` to services, HTTP concerns.

```csharp
public sealed class DockRepository(ApplicationDbContext db) : IDockRepository
{
    public Task<Dock?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Docks.FirstOrDefaultAsync(d => d.Id == id, ct);          // tracked: the service may modify it

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct) =>
        db.Docks.AsNoTracking().AnyAsync(d => d.Name == name, ct);   // read-only: AsNoTracking

    public async Task AddAsync(Dock dock, CancellationToken ct)
    {
        db.Docks.Add(dock);
        await db.SaveChangesAsync(ct);
    }
}
```

- Interface (`IDockRepository`) lives in Application `Features/Docks/Interfaces/`; implementation lives in Infrastructure `Persistence/Repositories/`.
- One repository per aggregate/entity that needs one. Methods are named after intent (`GetByIdAsync`, `ExistsByNameAsync`), not generic CRUD. No single god `IRepository<T>`.
- Reads: project with `Select`, use `AsNoTracking`, avoid N+1 and loading whole collections.
- Writes: repository methods call `SaveChangesAsync(ct)` themselves. If one operation must be atomic across several repositories, ask before introducing a unit of work.
- Do not catch and log-and-rethrow in repositories. Let exceptions propagate to the global handler.
- Rely on EF Core conventions (keys, relationships, nullability). Configure only what conventions cannot do (unique constraints, indexes) in `IEntityTypeConfiguration<T>` classes in `Persistence/Configurations`, one only for entities that need it. Global rules (decimal precision, enum-as-string) go in `ConfigureConventions` of the DbContext. No attributes on entities.

### 4. Abstractions (interfaces)

Interfaces define contracts for services and repositories, enable dependency inversion and testing. They live in Application, next to the feature that owns them.

```csharp
public interface IDockService
{
    Task<DockModel> GetByIdAsync(Guid id, CancellationToken ct);
    Task<DockModel> CreateAsync(CreateDockModel model, CancellationToken ct);
}

public interface IDockRepository
{
    Task<Dock?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    Task AddAsync(Dock dock, CancellationToken ct);
}
```

### 5. Validation and Domain Rules

**Responsibilities:** input validation, business rules, invariants. This replaces generic "utils".

- HTTP-level validation (shape, required fields, ranges) on request DTOs; bad input returns `400` before the service runs.
- Business validation in the service or in `Features/<Feature>/Validators`.
- Invariants and business rules inside entities, value objects, or `Domain/Rules` classes.
- Static helper classes only when small and specific, named after what they do. Never a `Utils` class.

### 6. Domain model
- Entities are plain data classes with simple `{ get; set; }` properties, no constructors or guard clauses. Add a constructor, private setter or behavior method only when a concrete business rule needs protecting.
- Use value objects and enums (real `enum` types) instead of primitives and magic strings where it adds safety.
- Domain entities are never returned from the API.

### 7. API rules
- Every action accepts and forwards a `CancellationToken`.
- Never trust client-supplied user ids or permissions. Derive identity from the authenticated principal and check resource ownership in the backend.
- Review authorization every time an endpoint is added or changed.
- Use real PostgreSQL in integration tests, not the EF InMemory provider.

## Error Handling

### 1. Consistent Error Handling

One global exception handler (`IExceptionHandler`) in `Api/Middleware` maps exceptions to `ProblemDetails`. Controllers and services do not catch exceptions just to convert them. Services report failures by throwing (e.g. `NotFoundException`); controllers never check results or build error responses, they just return `Ok(...)`.

| Exception (Application/Common/Exceptions) | HTTP |
|---|---|
| `ValidationException` | 400 |
| `UnauthorizedAccessException` / forbidden | 401 / 403 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| `ServiceUnavailableException` | 503 |
| anything else | 500, generic message, details only in logs |

### 2. Response Format

```csharp
// Success: return the DTO directly with the right status (200, 201 CreatedAtAction, 204)
DockResponse

// Error: ProblemDetails (RFC 9457), produced by the global handler
{ "type": "...", "title": "Not Found", "status": 404, "detail": "Dock 3f2a... was not found." }

// Paginated list: every list endpoint is paginated
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize, int TotalPages);
```

The Application-side counterpart is `PagedResult<T>` in `Common/Models`.

### 3. Rules
- Validate expected failures explicitly; do not use exceptions as normal control flow.
- Use specific application exceptions (e.g. `NotFoundException`, `ValidationException`) mapped to HTTP codes in the global handler.
- Never swallow exceptions. Preserve the original exception when rethrowing (`throw;`).
- Do not report success when an operation partly failed.

## API Documentation (OpenAPI)

`AddOpenApi` is already configured in `Program.cs`.

- Every public endpoint has an XML `<summary>`. Request and response types come from the action signature (`ActionResult<TResponse>`); do not add `[ProducesResponseType]` attributes.
- Document all route parameters and query strings.
- Keep request and response DTOs descriptive so the generated schema is useful.

## Best Practices Checklist

**Do:**
- Feature-based folders; interface for every service and repository.
- Controller → Service → Repository, dependencies through constructors.
- Explicit mapping between DTO, model and entity.
- Validate input early; handle errors in one place.
- `CancellationToken` everywhere; `Async` suffix.
- Document endpoints in OpenAPI; write tests with the code.

**Don't:**
- Business logic in controllers; database access from services or controllers.
- Return or accept entities in the API; reuse one type across API, Application and Domain.
- Logic, branching or error handling in controllers; calling anything but a service from a controller.
- `try/catch` in controllers, or catch-log-rethrow in repositories.
- Service Locator, static service access, `new` for services or repositories.
- Magic strings or numbers; `object`/`dynamic`/unsafe casts where a real type works.
- Circular dependencies; unrelated refactoring; unapproved packages.

## File Naming Conventions
One type per file, file name equals the type name.

| Kind | Name | Example |
|---|---|---|
| Controller | `<Entities>Controller` (plural) | `DocksController` |
| Service + interface | `<Feature>Service`, `I<Feature>Service` | `DockService`, `IDockService` |
| Repository + interface | `<Entity>Repository`, `I<Entity>Repository` | `DockRepository`, `IDockRepository` |
| EF configuration | `<Entity>Configuration` | `DockConfiguration` |
| Request / response | `<Action><Entity>Request`, `<Entity>Response` | `CreateDockRequest`, `DockResponse` |
| Application model | `<Action><Entity>Model`, `<Entity>Model` | `CreateDockModel`, `DockModel` |
| Mapping extensions | `<Entity>Mappings` (Application), `<Entity>ContractMappings` (Api) | `DockMappings`, `DockContractMappings` |
| Enum | singular noun | `DockStatus` |

## Dependency Injection and Configuration

Each layer registers its own services; `Program.cs` only composes them.

```csharp
// Application/DependencyInjection.cs
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    services.AddScoped<IDockService, DockService>();
    return services;
}

// Infrastructure/DependencyInjection.cs
public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
{
    services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(connectionString));
    services.AddScoped<IDockRepository, DockRepository>();
    return services;
}

// Api/Program.cs: reads configuration, fails fast if the connection string is missing
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");
builder.Services.AddApplication().AddInfrastructure(connectionString);
```

- Constructor injection only. No Service Locator, no static service access.
- Each layer registers its own services in its `DependencyInjection.cs` (`AddApplication()`, `AddInfrastructure(connectionString)`); `Program.cs` only calls them.
- Grouped settings use strongly typed Options with `ValidateOnStart()`.
    - Use `DateTime.UtcNow` directly for the current time. No `TimeProvider` abstraction.

## Cross-Cutting Rules

### Async
- `async`/`await` end to end, `Async` suffix on methods, `CancellationToken` passed through every layer into EF Core and HTTP calls.
- No `.Result`, `.Wait()`, `Task.Run` around I/O, or `async void`.

### External integrations
- Hide behind an Application-defined interface; keep provider models and SDKs inside Infrastructure.
- Explicit timeouts, bounded retries with backoff, only for transient failures and only if the operation is idempotent.
- Do not leak provider details into Application.

### Logging
- Structured logging with message templates (`"Dock {DockId} created"`), never string interpolation.
- Never log passwords, tokens, personal data or raw sensitive payloads.

### Migrations
- Every schema change has a migration. Review the generated file before committing.
- The app applies pending migrations and seeds demo data (only into an empty database) on startup: `InitializeDatabaseAsync` in `Infrastructure/Persistence`.
- Never edit a migration that was already applied. Add a new one.
- Be explicit about destructive changes (drops, type changes) and flag them in the PR.

## Testing Strategy

**Strategy by layer:**
1. **Service tests**: business logic in isolation, repositories mocked.
2. **Repository tests**: real database operations against PostgreSQL.
3. **Endpoint (integration) tests**: API endpoints end to end.
4. **Domain tests**: entities, value objects and rules.


- Test behavior, not implementation. Names describe the scenario, e.g. `CreateDock_WhenNameIsEmpty_ThrowsValidationException`. Structure: Arrange / Act / Assert.
- **Unit tests** (`DockFlow.Application.UnitTests`): business rules and services (with mocked repositories), validation, edge and failure cases. No real DB or network.
- **Repository / integration tests** (`DockFlow.Api.IntegrationTests`): repositories, EF mappings, queries and API endpoints end to end, against real PostgreSQL.
- Cover failure paths, not only the happy path. No tests written just for coverage numbers.
- Add or update tests with every behavior change.

## Code Style

- Standard C# naming: PascalCase for types and members, camelCase for locals and parameters, `I` prefix for interfaces.
- Nullable reference types are on; do not suppress warnings with `!` without a reason.
- File-scoped namespaces. Classes `sealed` unless designed for inheritance.
- Descriptive domain names; avoid generic `Manager`, `Processor`, `Helper`.
- Small focused methods, shallow nesting, few parameters. No magic strings or numbers.
- No comments on code that reads clearly on its own. Comment only the non-obvious *why*, never what the code says.
- Do not create an interface per class. An interface needs a real boundary, substitution or testing benefit.

## Performance Considerations
- Use projections and `AsNoTracking` for reads; no unnecessary `Include`.
- Paginate every list endpoint.
- Validate early, before doing expensive work.
- Caching only for proven hot data and only with approval.

## Before implementing a feature

1. Inspect the solution and the existing code in the affected layers.
2. Check whether similar functionality or a pattern already exists, and reuse it.
3. Pick the simplest design that fits the architecture.

## Before finishing

1. `dotnet build DockFlow.slnx` and the relevant tests: actually run them.
2. Review your own diff for dependency-rule violations and unrelated changes.
3. Report what changed, what was verified, and any open issues.

## Undecided (ask the user before choosing)

- Unit of work for operations spanning several repositories.
- Validation approach: FluentValidation vs hand-written validators.
- Authentication and authorization scheme.
- Test stack details (xUnit assumed; Testcontainers for PostgreSQL proposed).

Once decided, move the decision into the sections above and delete it from this list.

## Skills

- `git-workflow`: branching, commits, Pull Requests. Mandatory for all git work.
- More will be added later (candidates: add-feature, add-migration, add-endpoint, write-tests).
