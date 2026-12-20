# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

Solution file is `API_hm_3.slnx` (new XML solution format; requires a recent .NET SDK). All projects target `net10.0`.

```powershell
dotnet build API_hm_3.slnx
dotnet run --project API_hm_3                  # http://localhost:5212 (profile "http")
dotnet run --project API_hm_3 --launch-profile https   # https://localhost:7097
```

In Development, Swagger UI is served at `/swagger` (backed by `/openapi/v1.json`), and the static frontend at `/home.html`. `API_hm_3/API_hm_3.http` can be used for manual requests.

There is no lint configuration.

## Tests

```powershell
dotnet test API_hm_3.slnx                 # all tests
dotnet test Tests/UnitTests               # fast, no database needed
dotnet test Tests/IntegrationTests        # needs SQL Server
```

- **`Tests/UnitTests`** (xUnit + Moq): controllers with a mocked service and the real `AutoMapping` profile (`TestMapperFactory`), services with a mocked repository, and `PasswordService` with real zxcvbn.
- **`Tests/IntegrationTests`** (xUnit + `WebApplicationFactory<Program>`): calls the real API over HTTP against a real SQL Server database, `My_Stor_Test`. `DatabaseFixture` drops and recreates it once per run with `EnsureCreated()` and seeds it from `SeedData`. `CustomWebApplicationFactory` refuses any database name other than `My_Stor_Test`, and removes the logging providers so NLog doesn't send emails. Override the connection string with the `MYSTOR_TEST_CONNECTION` environment variable.
- Existing tests are protected by a `PreToolUse` hook (`.claude/hooks/protect-tests.ps1`, registered in `.claude/settings.json`): Claude cannot edit or delete test files under `Tests/` that are tracked by git, or change them through shell commands. It may add new test files (they stay editable until committed). Change existing tests by hand.
- Test names follow `Method_Scenario_ExpectedResult`. All integration test classes use `[Collection(DatabaseCollection.Name)]`, so they share one database and don't run in parallel.

## Database MCP server

`.mcp.json` registers `mystor-db`, a read-only MCP server for the database, run by Data API builder (`dab`) from `dab-config.json`. Tables are read-only, write tools are off, `Users.Password` is hidden, and `.claude/settings.json` denies the write tools. The connection string is not in the repo; `dab-config.json` reads it from the `MYSTOR_CONNECTION` environment variable. To set up on a new machine:

```powershell
dotnet tool install -g Microsoft.DataApiBuilder
[Environment]::SetEnvironmentVariable('MYSTOR_CONNECTION', 'Server=<server>;Database=My_Stor;Integrated Security=True;TrustServerCertificate=True', 'User')
```

Then restart Claude Code and approve the server.

## Architecture

Layered ASP.NET Core Web API (an online store: users, products, categories, orders), split into five projects. Dependency direction:

```
API_hm_3 (web host, controllers, AutoMapper profile, wwwroot)
  ├─> DTOs      (request/response records)
  ├─> Entities  (EF entity classes, namespace `Entities`)
  └─> Service   (business logic)  ──> Repository (EF Core data access) ──> Entities
```

- **Controllers** (`API_hm_3/Controllers`) take/return DTOs only and map to/from entities with the injected `IMapper`. All mappings live in a single profile, `API_hm_3/AutoMapping.cs`; a new DTO needs a `CreateMap` entry there.
- **DTOs** are C# positional `record`s with camelCase parameter names (e.g. `UserDTOResponse(int userId, ...)`); naming pattern is `<Entity>DTORequest` / `<Entity>DTOResponse`.
- **Services** are mostly thin pass-throughs to repositories. Exception: `PasswordService` scores password strength with `zxcvbn-core` and has no repository.
- **Repositories** use `MyStorContext` directly.
- **Database**: SQL Server, database-first. `MyStorContext` (namespace `Repository.Models`) was scaffolded with EF Core Power Tools (`Repository/efpt.config.json`, fluent API only), while the entity classes were moved to the separate `Entities` project. There are no EF migrations; schema changes are made in the DB and re-scaffolded. Connection string `ConnectionStrings:Default` in `API_hm_3/appsettings.json` points to a local machine-specific SQL Server instance with Integrated Security.
- **Logging**: NLog via `builder.Host.UseNLog()`, configured in `API_hm_3/nlog.config` — Info+ to JSON files in `c:\tmp\`, Error+ emailed via SMTP.
- **Frontend**: plain HTML/JS in `API_hm_3/wwwroot` (`home.html` for register/login, `Update.html` for profile update) calling the API with `fetch`. UI strings and some API error messages are in Hebrew.

## Dependency injection

DI is the backbone of the layering. Each layer depends only on the **interface** of the layer below and receives it through **constructor injection**. No class creates its own dependencies with `new`.

| Class | Injected through its constructor |
|---|---|
| `*Controller` | `I<Name>Service`, `IMapper` (plus `ILogger<T>` in `UsersController`) |
| `*Service` | `I<Name>Repository` |
| `*Repository` | `MyStorContext` |

All registrations are in `API_hm_3/Program.cs`:
- Each interface/implementation pair is registered with `AddScoped<IX, X>()`. The interface sits next to its implementation: `Service/IUserService.cs`, `Repository/IUserRepository.cs`, and so on.
- `MyStorContext` is registered with `AddDbContext` using `ServiceLifetime.Transient`.
- `IMapper` comes from `AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())`, which finds the `AutoMapping` profile.
- `ILogger<T>` comes from NLog through `builder.Host.UseNLog()`.
