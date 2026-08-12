## 1. Project Scaffolding

- [x] 1.1 Create `LibraryService.Domain` class library (net8.0), no package references
- [x] 1.2 Create `LibraryService.Application` class library (net8.0) referencing Domain
- [x] 1.3 Create `LibraryService.Infrastructure` class library (net8.0) referencing Application
- [x] 1.4 Create `LibraryService.WebAPI` web project referencing Application and Infrastructure
- [x] 1.5 Update `HackerRank1.sln`: remove `HackerRank1` and `IntegrationTest` entries; add the four new projects with the correct dependency edges

## 2. Domain Layer

- [x] 2.1 Move `Book` and `Library` entities from `Data/LibraryContext.cs` into `LibraryService.Domain` (one file per type, namespace `LibraryService.Domain.Entities`)
- [x] 2.2 Move `JwtSettings` from `Entities/JwtSettings.cs` into `LibraryService.Domain` (namespace `LibraryService.Domain.Entities`)
- [x] 2.3 Delete entity definitions from the old `LibraryContext.cs`

## 3. Application Layer

- [x] 3.1 Define `ILibraryRepository` (Get(ids), Add, AddRange, Update, Delete, exists) and `IBookRepository` (Get(libraryId, ids), Add, Update, Delete, library-exists/in-library checks) in `LibraryService.Application`
- [x] 3.2 Move/define `NotFoundException` and any other Application exceptions in `LibraryService.Application`
- [x] 3.3 Move `ILibrariesService` and `IBooksService` contracts into `LibraryService.Application` (namespace `LibraryService.Application.Services` or `.Interfaces`)
- [x] 3.4 Move DTOs `BookForm`, `LibraryForm`, `User` and the `TokenResponse` record into `LibraryService.Application` (preserve all `[JsonProperty]` names)
- [x] 3.5 Rewrite `LibrariesService` in Application to depend on `ILibraryRepository` and implement `Delete` (removed entity); keep Get/Add/AddRange/Update semantics
- [x] 3.6 Rewrite `BooksService` in Application to depend on `IBookRepository`, implement `Add`/`Update`/`Delete`, and throw `NotFoundException` when the library (or book) is missing
- [x] 3.7 Move `IAuthenticationService`/`AuthenticationService` into Application with unchanged hardcoded `admin`/`1234` semantics
- [x] 3.8 Define `ITokenGenerator` contract in Application
- [x] 3.9 Create `Application.DependencyInjection.AddApplication` registering libraries/books/auth services with the original lifetimes (transient libraries/books, scoped auth)

## 4. Infrastructure Layer

- [x] 4.1 Move `LibraryContext` into `LibraryService.Infrastructure.Persistence` with the same `DbSet<Library>`/`DbSet<Book>` members and public `DbContextOptions<LibraryContext>` constructor
- [x] 4.2 Move `Migrations/` (`InitialCreate`, designer, `LibraryContextModelSnapshot`) into Infrastructure and update namespaces from `HackerRank1.Migrations` to `LibraryService.Infrastructure.Migrations` without changing migration content (no schema change)
- [x] 4.3 Implement `LibraryRepository` over `LibraryContext` (Get by ids, Add, AddRange, Update, Delete, exists) with pass-through EF semantics
- [x] 4.4 Implement `BookRepository` over `LibraryContext` (Get by library, Add, Update, Delete, in-library check, library-exists check)
- [x] 4.5 Implement `JwtTokenGenerator` implementing `ITokenGenerator`; delete the old static `Helpers/TokenGenerator.cs`
- [x] 4.6 Create `Infrastructure.DependencyInjection` extensions: `AddPersistence(connectionString)` (Npgsql `AddDbContextPool`, pool 20, retry config) and `AddAuth(Action<JwtSettings>)`/options + `ITokenGenerator` registration
- [x] 4.7 Add EF Core + Npgsql + JWT packages to the Infrastructure csproj (8.0.x line)

## 5. Presentation Layer (WebAPI)

- [x] 5.1 Move `LibrariesController`, `BooksController`, `AuthController` into `LibraryService.WebAPI` keeping route templates unchanged
- [x] 5.2 Rewrite `BooksController`: `GET` all → library-existence 404 else 200 list; add `POST` → 201 on success, 404 for missing library; register book via `BooksService.Add`
- [x] 5.3 Add `DELETE /api/libraries/{libraryId}` → 204 on success (cascade deletes books), 404 for missing library; keep `GET`/`GET{id}`/`POST`/`PUT` semantics on `LibrariesController`
- [x] 5.4 Remove `[Authorize]` from `GET /api/libraries/{libraryId}/books` only (per test contract); leave `/login` anonymous and other endpoints as-is
- [x] 5.5 Rewrite `Startup` (or `Program`) as composition root calling `AddApplication`, `AddPersistence`, `AddAuth`; configure JWT bearer from registered options; keep CORS `Frontend`, Swagger, and `db.Database.Migrate()` boot call
- [x] 5.6 Move `appsettings*.json` and `Properties/launchSettings.json` into WebAPI; update launch profile name to `LibraryService.WebAPI`; keep config keys/values unchanged
- [x] 5.7 Update `WebApplicationFactory<Program>` entry point availability: `Program`/`Startup` remain public in WebAPI

## 6. Tests & Solution Normalization

- [x] 6.1 Update `LibraryService.Integration.Test` csproj: `ProjectReference` to `LibraryService.WebAPI` (+ Infrastructure if needed), align EF/Sqlite/Mvc.Testing packages from 6.0.0 to 8.0.x
- [x] 6.2 Update test imports: `LibraryService.WebAPI.Data` → `LibraryService.Infrastructure.Persistence`, `LibraryService.WebAPI.DTO` → `LibraryService.Application`; keep `SeedLibrary`/test assertions unchanged
- [x] 6.3 Remove the orphaned `IntegrationTest/` (net6.0) project directory and any solution entry
- [x] 6.4 Delete strays: old `HackerRank1/` project folder, `NewFolder/`, `HackerRank1.csproj.Backup.tmp`
- [x] 6.5 Sweep for residual `HackerRank1.*` namespaces and mixed brace styles; normalize to `LibraryService.*` + file-scoped namespaces

## 7. Verification

- [x] 7.1 Run `dotnet build HackerRank1.sln` and fix until 0 errors
- [x] 7.2 Run `dotnet test HackerRank1.sln` and confirm all 3 integration tests pass (`TestAddBook_Ok_GetBook_NotFound`, `TestGetBooks_Ok_NotFound`, `TestDeleteLibrary`)
- [x] 7.3 Confirm no migration was added and the DB schema (`Libraries`, `Books` with FK) is unchanged
- [x] 7.4 Smoke-check JWT flow unchanged: `/login` with `admin`/`1234` returns a token; protected endpoints still reject anonymous requests