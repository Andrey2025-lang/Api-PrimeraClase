## Why

The `HackerRank1` solution is a single monolithic Web API project: controllers, EF Core context, entity types, DTOs, JWT auth, and business logic are all mixed into one project (and a single 140-line `Startup` composition root). This couples the domain to EF/Npgsql, makes the code hard to test in isolation, mixes several namespaces (`LibraryService.WebAPI.*` and `HackerRank1.*`), and prevents swapping infrastructure. Converting to Clean Architecture splits responsibilities into concentric layers that depend only inward and follows standard .NET Clean Architecture best practices.

## What Changes

- Split the solution into four projects following .NET Clean Architecture conventions:
  - **`LibraryService.Domain`** — entities (`Book`, `Library`, `JwtSettings`), no framework references, no outward dependencies.
  - **`LibraryService.Application`** — use cases built on repository interfaces, service contracts, DTOs/response contracts, and the `JwtSettings` options contract. Depends only on Domain.
  - **`LibraryService.Infrastructure`** — EF Core `LibraryContext` + `Migrations/`, repository implementations, JWT token generation, and layer DI registration. Depends on Application.
  - **`LibraryService.WebAPI`** — thin controllers, `Program`/`Startup`, Swagger/CORS, composition root. Depends on Application + Infrastructure.
- Enforce the **dependency rule** via project references (Presentation → Application → Domain, Presentation → Infrastructure → Application; nothing inward references outward).
- Replace service-direct-`DbContext` coupling with **repository abstractions** declared in Application (`ILibraryRepository`, `IBookRepository`) and implemented in Infrastructure with EF Core.
- Adopt the **Options pattern** for `JwtSettings` (`IOptions<JwtSettings>` with configuration binding + validation on start) instead of ad-hoc binding in `Startup.ConfigureServices`.
- Put **JWT token generation behind an interface** (`ITokenGenerator` in Application, EF/JWT implementation in Infrastructure) instead of the static `TokenGenerator` helper.
- Centralize **per-layer DI registration** in static `DependencyInjection` extension classes (Application: `AddApplication`; Infrastructure: `AddPersistence`, `AddAuth`) invoked from the WebAPI composition root.
- Return DTO/response contracts from controllers instead of raw entities, preserving the exact current JSON shapes (`[JsonProperty]` names, camelCase Newtonsoft serialization).
- Unify namespaces to `LibraryService.*` and apply file-scoped namespaces consistently.
- Normalize the solution: retire the `HackerRank1` project, remove the orphaned `IntegrationTest/` net6.0 duplicate, drop stray `NewFolder/` and `HackerRank1.csproj.Backup.tmp`, and update the `.sln`.
- **Bring the existing integration tests to green**: implement the endpoints the tests exercise but that are currently missing or contradictory — `POST /api/libraries/{id}/books` (201 / 404), `DELETE /api/libraries/{id}` (204 / 404), library-existence checks on the books `GET` (200 / 404), and remove `[Authorize]` from `GET /api/libraries/{id}/books` so the unauthenticated test can run. Fill the `NotImplementedException` stubs (`LibrariesService.Delete`, `BooksService.Add/Update/Delete`). These are **behavior fixes required by the existing test contract**, not new features.
- Outside that test contract, **no external API behavior changes**: routes, HTTP status codes, JSON shapes, JWT semantics (hardcoded `admin` / `1234` login) remain identical. The single `InitialCreate` EF migration is preserved as-is (no schema change).

## Capabilities

This is a pure structural refactor: externally observable API behavior does not change. Per the spec-driven schema guidance, it opts out of specs (`skip_specs: true` in `.openspec.yaml`) instead of inventing requirement deltas.

### New Capabilities

None.

### Modified Capabilities

None.

## Impact

- **Code moved**: `Controllers/` → WebAPI; `Services/` → Application (interfaces) + Infrastructure (persistence impls) + uses Application DTOs; `Data/LibraryContext.cs` entities → Domain and context → Infrastructure; `DTO/` → Application; `Entities/JwtSettings.cs` → Domain; `Helpers/TokenGenerator.cs` → Infrastructure (behind `ITokenGenerator`); `Migrations/` → Infrastructure (namespace updated).
- **Projects**: new `LibraryService.Domain`, `LibraryService.Application`, `LibraryService.Infrastructure`, `LibraryService.WebAPI`; old `HackerRank1` retired.
- **Namespaces**: unified to `LibraryService.{Domain,Application,Infrastructure,WebAPI}` layer-based convention.
- **Configuration**: `appsettings.json` / `appsettings.Development.json` / `Properties/launchSettings.json` move to the WebAPI project; keys (`JwtSettings`, `ConnectionStrings`) unchanged.
- **Build/test**: `dotnet build` and `dotnet test` must pass; integration tests assert the HTTP contract end-to-end.
- **References**: `HackerRank1.sln`, `*.csproj`, test project `ProjectReference` chain (test → WebAPI/Infrastructure).
- **Non-goals**: do not change route contracts, behavior, auth semantics, or DB schema beyond the test-contract fixes above (POST/DELETE books, DELETE library, GET-books 404 check, removing `[Authorize]` from books `GET`). No new features, no schema migration.