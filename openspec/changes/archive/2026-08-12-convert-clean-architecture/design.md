## Context

The solution is a single monolithic Web API project (`HackerRank1`, net8.0) with mixed namespaces: `LibraryService.WebAPI.*` (controllers, `Startup`, `Program`, `Data/LibraryContext.cs`, `Services/*`, `DTO/*`) and `HackerRank1.*` (`AuthController`, `Services/AuthenticationService.cs`, `Helpers/TokenGenerator.cs`, `Entities/JwtSettings.cs`, `DTO/User.cs`, `Migrations/*`). See proposal.md - Why for motivation. State and constraints that shape the approach:

- `Startup.ConfigureServices` is a 140-line composition root: binds `JwtSettings` directly, registers `AuthenticationService` + `TokenGenerator`-adjacent auth, configures JWT bearer, CORS `Frontend` (Vite at `localhost:5173`), Swagger, `AddDbContextPool<LibraryContext>(UseNpgsql, poolSize: 20)`, and transient app services.
- `LibraryContext` also defines the `Book` and `Library` entities; `Services/*` depend on `LibraryContext` directly (EF leak into the logic layer).
- JWT login is a hardcoded `admin` / `1234` check (`AuthenticationService`) with a static `TokenGenerator.GenerateToken` helper; `AuthController` returns a `TokenResponse(token)` record defined inline.
- Two test projects: `LibraryService.Integration.Test/` (in `.sln`, net8.0) and an orphaned duplicate `IntegrationTest/` (net6.0). Both bootstrap `WebApplicationFactory<Program>` with `builder.UseStartup<Startup>()`, then replace `LibraryContext` with a pre-opened SQLite in-memory singleton via `services.RemoveAll(typeof(LibraryContext))` + `AddSingleton(context)`.
- **The 3 existing integration tests currently FAIL** against current code (missing `POST`/`DELETE` books and `DELETE` library, `[Authorize]` on books `GET`, `NotImplementedException` stubs). The user decided the refactor must make them pass (see proposal.md - What Changes).
- The `.sln` references only `HackerRank1` + `LibraryService.Integration.Test`. Stray files exist: `NewFolder/`, `HackerRank1.csproj.Backup.tmp`.

## Goals / Non-Goals

**Goals:**
- Layered project split (Domain / Application / Infrastructure / WebAPI) with the dependency rule enforced by project references.
- Application layer free of EF/framework references: repository interfaces + use-case services + DTOs/contracts + options contracts.
- Infrastructure owns EF Core (`LibraryContext`, `Migrations/`), repository implementations, and JWT token generation; exposes static DI extensions.
- WebAPI contains thin controllers and the composition root only (Startup/Program, pipeline config).
- Options pattern for `JwtSettings` with validation on start; token generation behind `ITokenGenerator`.
- All 3 existing integration tests pass; solution builds warning-free-from-errors.

**Non-Goals:**
- No schema change (single `InitialCreate` migration preserved; new migrations must NOT be added).
- No change to route templates, JSON field names, login (`admin`/`1234`), token TTL, issuer/audience semantics.
- No new frameworks (no MediatR/CQRS, no FluentValidation, no AutoMapper) — contracts stay, implementation style is plain DI + explicit mapping to match the size of the codebase.
- Not expanding the stub methods beyond what the tests need (`Add` on books, `Delete` on both).

## Decisions

1. **Project split mirroring .NET conventions** — four projects: `LibraryService.Domain`, `LibraryService.Application`, `LibraryService.Infrastructure`, `LibraryService.WebAPI`, all net8.0.
   - Domain: `Book`, `Library`, `JwtSettings`. Zero package references.
   - Application: `IBookRepository`, `ILibraryRepository`, `ILibrariesService`/`IBooksService` (rewritten as repository users), `IAuthenticationService`, `ITokenGenerator`, DTOs (`BookForm`, `LibraryForm`, `User`, `TokenResponse`), and Application exceptions. References Domain only.
   - Infrastructure: `Persistence/LibraryContext.cs` + `Migrations/`, `Persistence/Repositories/{LibraryRepository,BookRepository}.cs`, `Security/JwtTokenGenerator.cs`, `DependencyInjection.cs`. References Application.
   - WebAPI: `Controllers/`, `Program`/`Startup`, `appsettings*`, `Properties/launchSettings.json`. References Application + Infrastructure.
   - Alternative considered: keep a single project with folder-per-layer — rejected: it does not enforce the dependency rule (a compiler-enforced boundary is the core value of Clean Architecture).

2. **Repository abstraction** — Application declares `ILibraryRepository` and `IBookRepository` whose method sets mirror today's service usage (`Get(ids)`, `Add`, `AddRange`, `Update`, `Delete` for libraries; `Get(libraryId, ids)`, `Add`, `Update`, `Delete`, plus an existence helper for books). Infrastructure implements them over `LibraryContext`.
   - Rationale: Application services stop touching `LibraryContext`; tests can later substitute repository fakes. Alternative: Application referencing EF directly — simpler but couples the use-case layer to Npgsql details and violates the dependency rule.
   - Keep repository methods pass-through so the refactor does not change query semantics. The pre-existing `LibrariesService`/`BooksService` become the Application use-case layer delegating to these repositories.

3. **Options pattern for JwtSettings** — `Startup` binds `Configuration.GetSection("JwtSettings")` via `services.AddOptions<JwtSettings>().Bind(...)` + `.Validate(...)` + `services.AddSingleton<IOptions<JwtSettings>>`-style registration (or equivalent `Configure<T>` + add validator with `ValidateOnStart`), removing the manual `GetSection(...).Get<JwtSettings>()` throw.
   - Consumer (`AuthController` / `ITokenGenerator` impl) resolves `IOptions<JwtSettings>`.
   - Rationale: standard ASP.NET Core options convention; validation now happens at startup rather than via ad-hoc throw. Alternative: keep direct singleton wiring — smaller diff but not best practice and untestable.

4. **Token generation behind an interface** — Application defines `ITokenGenerator` (`string GenerateToken(User user, JwtSettings settings)`); Infrastructure implements `JwtTokenGenerator` using the JWT libraries (already referenced). The static `TokenGenerator` helper is deleted.
   - Rationale: JWT construction is infrastructure detail; controllers depend on the contract. Alternative: keep the static helper — couples presentation to a concrete JWT implementation.

5. **Per-layer DI registration** — `Application.DependencyInjection.AddApplication(this IServiceCollection)` (services + 

repos registration glue) and `Infrastructure.DependencyInjection.AddPersistence(connString)` + `AddAuth(JwtSettings configuration)` (extension methods living in each layer), invoked from `Startup.ConfigureServices`.
   - Preserve original lifetimes exactly: `AuthenticationService` scoped, `LibrariesService`/`BooksService` transient, DbContext pooled (scoped), `JwtSettings`/options singleton.
   - Rationale: the composition root calls simple, single-purpose registration methods and never references EF/JWT implementations directly. Alternative: one large startup method — recreates the coupling we are removing.

6. **Controllers map to status codes; Application signals "not found"** — define `NotFoundException` (and no other custom exceptions) in Application. `BooksService.Add` throws it when the library does not exist; `Get`/`Delete` operations that miss a library/book throw it; controllers translate it to `404 NotFound`. Success paths return DTOs/entities through `Ok`/`Created`/`NoContent` exactly as the tests expect:
   - `POST /api/libraries/{id}/books` → `201 Created` (library exists) / `404` (missing library).
   - `GET /api/libraries/{id}/books` → `200 Ok` (library exists, list) / `404` (missing library). Allowed anonymous (see decision 7).
   - `DELETE /api/libraries/{id}` → `204 NoContent` (existing, cascade deletes books) / `404` (missing).
   - `LibrariesController` keeps existing `GET`/`GET{id}`/`POST`/`PUT` semantics unchanged.
   - Rationale: keeps presentation thin and use-case behavior testable in isolation. Alternative: controllers inline `SingleOrDefault`+null checks — leaks persistence details into presentation.

7. **Remove `[Authorize]` from `GET /api/libraries/{id}/books`** — required solely to satisfy `TestGetBooks_Ok_NotFound`, which calls the endpoint without a token. All other security posture (`[Authorize]` elsewhere, JWT login flow, `/login` anonymous) is unchanged.
   - Rationale per user decision: test contract wins; treating this as a bug fix rather than a feature.

8. **Test normalization** — keep `LibraryService.Integration.Test` (net8.0) as the single integration suite: bump its EF/Sqlite/Mvc.Testing packages from `6.0.0` to `8.0.x` so versions match the net8.0 runtime (today they mix to a build that passes but uses old runtime-independent-testing bits — align them), update `ProjectReference` to `LibraryService.WebAPI` (+ direct `LibraryService.Infrastructure` for seeds/context if needed), adjust namespaces import from `LibraryService.WebAPI.Data` → `LibraryService.Infrastructure.Persistence` and `LibraryService.WebAPI.DTO` → `LibraryService.Application`, and remove the orphaned `IntegrationTest/` net6.0 project. The tests themselves (HTTP contract assertions) are unchanged.
   - Rationale: one green suite defining the contract. Alternative: keep both — duplicate cost, no signal.

9. **Migration placement** — move `Migrations/` into Infrastructure and update namespaces (`HackerRank1.Migrations` → `LibraryService.Infrastructure.Migrations`, snapshot referencing the relocated `LibraryContext`). `Startup.Configure` continues to call `db.Database.Migrate()` against the Npgsql connection at boot, so no separate `dotnet ef` invocation is required.
   - Rationale: migrations belong to persistence infra; startup auto-migrate keeps behavior identical. Risk: mismatch with `LibraryContextModelSnapshot` — mitigated by re-verifying a clean `dotnet build`.

## Risks / Trade-offs

- **`WebApplicationFactory<Program>` / `Startup` bootstrap breaks** → `Program` and `Startup` must stay public in WebAPI and the test project must keep `UseStartup<Startup>`; verify the factory still boots and swaps `LibraryContext` for SQLite.
- **SQLite override of DbContext** → the test registers a singleton `LibraryContext` via `RemoveAll(typeof(LibraryContext))` + `AddSingleton`; the constructors and type name must survive the move (public ctor taking `DbContextOptions<LibraryContext>`). If the override stops working (pool vs singleton), fall back to replacing the `DbContextOptions<LibraryContext>` registration instead. All repositories must be constructed **after** that override (DI resolves the swapped context).
- **Repository translation changes query results** → e.g., wrong `AsNoTracking`/eager-load alters JSON. Keep pass-through semantics and run the tests to confirm counts (`books.Count` asserts).
- **Version drift in packages** → current project targets net8.0 with some `6.0.0` test packages and a `10.0.10` configuration package; align test packages to `8.0.x` and keep runtime packages consistent with net8.0. 0-error build is the gate.
- **Migration snapshot namespace drift** → EF's `LibraryContextModelSnapshot` references the context type; after moving, update the namespace; `dotnet build` will surface any residual `HackerRank1.*` references.
- **JSON contract drift** → entities/DTOs keep `[JsonProperty]` names and Newtonsoft camelCase output; the tests deserialize into `Book`/`Library` types — never rename serialized fields.
- **`[Authorize]` removal scope creep** → only the books `GET` loses the attribute; `/login` stays anonymous and any other protected endpoints stay protected. Verified by a smoke check of `/login` + bearer-protected call.

## Migration Plan

1. Scaffold the four projects and dependency edges (`Domain ← Application ← Infrastructure ← WebAPI`); retire `HackerRank1`.
2. Move entities + `JwtSettings` to Domain; delete the entity definitions from `LibraryContext.cs`.
3. Create `IBookRepository`/`ILibraryRepository` + move DTOs/contracts/exceptions to Application; implement repo concrete classes in Infrastructure; rewire Application services to repositories.
4. Move `LibraryContext` + `Migrations/` into Infrastructure; update namespaces.
5. Move JWT options binding + `ITokenGenerator`/`JwtTokenGenerator`; register via Infrastructure extensions (`AddPersistence`, `AddAuth`) and `AddApplication` from Application.
6. Move controllers to WebAPI; remove `[Authorize]` on books `GET`; add `POST`/`GET{404}` /`DELETE` behaviors; keep `Program`/`Startup` as composition root.
7. Normalize solution & tests (remove duplicate, align package versions, fix references/namespaces).
8. `dotnet build` (0 errors) then `dotnet test` (3/3 green).

## Open Questions

_None._ The previously-open question (minimal pass-through repositories vs richer read models) is resolved as pass-through; the test-contract scope (implementing missing endpoints) was resolved with the user during planning.