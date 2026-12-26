# DonationHub

Donation management and crowdfunding platform (REST API) built with ASP.NET Core on .NET 10.
This repository contains **Sprint 1** (Clean Architecture, Identity, Categories) and **Sprint 2** (CQRS with MediatR, Result pattern, Campaigns, unit tests).

## Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB, Express or full)
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

## Setup

### 1. Connection string
`Api/appsettings.json` uses Windows Authentication by default (no password).
Change `ConnectionStrings:DefaultConnection` if your server name is different.

### 2. Secrets (never committed)
Secrets are stored with `dotnet user-secrets`, not in `appsettings.json`:

```powershell
dotnet user-secrets init --project Api
dotnet user-secrets set "Jwt:SecretKey" "<random string, at least 32 characters>" --project Api
dotnet user-secrets set "SeedAdmin:Password" "<admin password>" --project Api

# Development-only test users (optional)
dotnet user-secrets set "DevSeed:ManagerEmail" "<email>" --project Api
dotnet user-secrets set "DevSeed:ManagerPassword" "<password>" --project Api
dotnet user-secrets set "DevSeed:DonorEmail" "<email>" --project Api
dotnet user-secrets set "DevSeed:DonorPassword" "<password>" --project Api
```

Passwords must have 8+ characters, an uppercase letter, a lowercase letter and a digit.
The app refuses to start if a required option is missing (`ValidateOnStart`).

### 3. Database
```powershell
dotnet ef database update --project Infrastructure --startup-project Api
```

## Run

```powershell
dotnet run --project Api
```

On startup the app seeds the roles, the Admin (from `SeedAdmin` options) and, in Development only, a Campaign Manager, a Donor and five categories.

## Try it (Scalar)

1. Open `http://localhost:<port>/scalar/v1` (Development only).
2. Call `POST /api/v1/auth/login` and copy the `accessToken`.
3. Click **Authorize**, choose **Bearer**, paste the token.
4. Call a protected endpoint such as `GET /api/v1/auth/me` (401 without the token, 200 with it).

## Try Sprint 2 (Scalar)

1. Login as the seeded Admin and click **Authorize**.
2. `POST /api/v1/campaigns` -> 201 with a `Location` header and `rowVersion`.
3. `PUT /api/v1/campaigns/{id}` with the `rowVersion` -> 200 and a new `rowVersion`.
4. `PUT` again with the old `rowVersion` -> **409** `Campaign.ConcurrencyConflict`.
5. `GET /api/v1/campaigns/{id}` with `Accept-Language: ar` -> Arabic title and description.
6. `POST /api/v1/campaigns` with an empty title -> 400 `Validation.Failed` with `errors`.

Run the tests with:

```powershell
dotnet test
```

## Project structure

```
Domain/          Entities, value objects, enums, Result/Error, domain rules (no packages)
Application/     Features (vertical slices: commands, queries, handlers, validators), interfaces, DTOs, options
Infrastructure/  EF Core, repositories, Identity, JWT, service implementations
Api/             Controllers, contracts (request bodies), middleware, Program.cs (composition root)
UnitTests/       xUnit tests (Moq, FluentAssertions)
```

Api references Application and Infrastructure; Infrastructure references Application; Application references Domain. Api reaches Domain types (such as `Result`) transitively.

## Design decisions

| Decision | Why | Alternative / trade-off |
|---|---|---|
| **CQRS with MediatR; writes use Repository + Unit of Work (`CompleteAsync`), reads use `IAppDbContext` with `AsNoTracking` + `Select`** | Writes need change tracking and one transaction. Reads skip tracking and project to DTOs, so entities are never exposed. `IAppDbContext` exposes `IQueryable` only, so Application never references the concrete DbContext. | Repository for reads too: uniform, but slower and leaks entities. Trade-off: two data-access paths. |
| **Four layers, interfaces defined in Application** | Dependency Inversion: Application knows nothing about EF or Identity, so logic is testable and technology can be swapped. | Single project: faster to write, but everything is tangled. |
| **Identity behind `IIdentityService`, implemented in Infrastructure** | It depends on `UserManager` (ASP.NET Identity); Application stays free of technical packages and the Auth handlers depend only on the interface. | Referencing Identity directly from Application: simpler, but couples use cases to the framework. |
| **Refresh tokens stored hashed (SHA-256)** | If the database leaks, real tokens can't be stolen. | Storing plain text: simpler but dangerous. |
| **Refresh-token rotation** | Each refresh revokes the old token, so a replayed (stolen) token is rejected. | Static refresh token: simpler but weaker. |
| **Short access token (15 min) and `ClockSkew = Zero`** | Limits damage if stolen; 15 minutes really means 15. | Long-lived token: more convenient, less secure. |
| **Soft delete via interceptor + global query filter** | Automatic, so nobody forgets to filter `IsDeleted` or hard-deletes by mistake (Rule 9). | Manual `IsDeleted` checks in every query: easy to forget. |
| **Same error for wrong email and wrong password (IDN-12)** | Prevents user enumeration. | Separate messages: clearer for users but reveals who is registered. |
| **Options pattern + `ValidateOnStart`** | Missing or invalid settings stop the app at startup instead of failing at first use, and there are no scattered magic strings. | `IConfiguration["..."]` directly: quicker but typo-prone and fails late. |
| **`Result` / `Error` / `ErrorType` live in Domain** | Entities report expected failures as values. `ErrorType` describes the kind of failure only; the HTTP status mapping is in the Api layer (agreed with the instructor). | Result in Application: cleaner separation, but entities could not return it. |
| **Result instead of exceptions for expected failures** | The signature shows an operation can fail, and there is no exception cost. | Exceptions: simpler flow, but hidden in the signature. Unexpected errors still use exceptions (generic 500). |
| **`ValidationBehavior` in the MediatR pipeline** | Input validation runs before every handler, so handlers never repeat it. | Validating inside each handler: duplicated and easy to forget. |
| **Optimistic concurrency with `RowVersion`** | No lost updates when two admins edit the same campaign; the second gets 409. | Pessimistic locking: safe, but blocks users and does not scale. |
| **`GetByIdAsync` uses a filtered query instead of `FindAsync`** | `FindAsync` bypasses the soft-delete filter, so deleted campaigns could be edited. | `FindAsync`: slightly faster, but unsafe with query filters. |
| **`Money` is used inside domain methods; entities persist `decimal`** | Enforces non-negative amounts, 3-letter currency and same-currency math without EF complex-type mapping. | Mapping `Money` as a complex property: richer model, more migration complexity. |
| **Two extra catalogue codes: `Auth.Unauthorized`, `Auth.Forbidden`** | Cover 401/403 returned by the JWT middleware, which the catalogue did not define. | Returning those responses without a `code`. |

## What is included

### Sprint 1
- Clean Architecture solution, rich domain model with invariants
- EF Core (Fluent API, migrations, soft-delete interceptor + query filter)
- Generic Repository + Unit of Work
- Options pattern with startup validation
- Identity: register, login, refresh rotation, logout, me, admin staff, seeding
- Categories CRUD with bilingual names and delete protection
- Scalar API docs with Bearer authentication

### Sprint 2
- CQRS with MediatR [12.5.0]: every use case (Auth, Categories, Campaigns) is a command/query slice
- Result pattern with an error catalogue; `ErrorType` is mapped to HTTP status in the Api layer
- Validation pipeline (`ValidationBehavior` + FluentValidation)
- RFC 9457 ProblemDetails for every error (`code`, `traceId`, `errors` for validation); unexpected exceptions are logged and returned as a generic 500
- Campaigns module (CMP-01..06, 10, 11): optimistic concurrency with `RowVersion`, soft delete, `Accept-Language` (en/ar, fallback en), `progressPercent` and `daysLeft`
- `CancellationToken` forwarded to EF Core; `TimeProvider` instead of `DateTime.UtcNow`
- Unit tests (xUnit, Moq [4.18.4], FluentAssertions [7.0.0])

## Known limitations

- Auth slices have no unit tests yet (planned as backlog).
- Campaigns stay `Active` after the end date until an expiry job is added (Sprint 3).
- NuGet reports vulnerability warnings (NU1902/NU1903) on transitive packages; versions are pinned by the program, so they were reported to the mentors rather than upgraded.