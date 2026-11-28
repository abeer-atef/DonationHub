# DonationHub

Donation management and crowdfunding platform (REST API) built with ASP.NET Core on .NET 10.
This repository contains **Sprint 1**: Clean Architecture foundation, Identity (JWT + refresh-token rotation) and Categories.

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

## Project structure

```
Domain/          Entities, value objects, enums, domain rules (no packages)
Application/     Features (vertical slices), interfaces, DTOs, options
Infrastructure/  EF Core, repositories, Identity, JWT, service implementations
Api/             Controllers, middleware, Program.cs (composition root)
```

Dependencies flow one way: Api -> Infrastructure -> Application -> Domain.

## Design decisions

| Decision | Why | Alternative / trade-off |
|---|---|---|
| **Writes go through Generic Repository + Unit of Work (`SaveChangesAsync`); reads use `DbContext` directly with `AsNoTracking` and DTO projection** | Writes need change tracking so EF knows what changed and domain rules are applied; `SaveChangesAsync` saves all changes in one transaction. Reads don't modify anything, so tracking is wasted work, and `Select` to a DTO fetches only the needed columns and never exposes entities. | Using the repository for reads too: simpler shape, but slower and leaks entities. Trade-off: two ways to access data. |
| **Four layers, interfaces defined in Application** | Dependency Inversion: Application knows nothing about EF or Identity, so logic is testable and technology can be swapped. | Single project: faster to write, but everything is tangled. |
| **`AuthService` lives in Infrastructure** | It depends on `UserManager` (ASP.NET Identity); Application stays free of technical packages. | Putting it in Application would force an Identity package there. |
| **Refresh tokens stored hashed (SHA-256)** | If the database leaks, real tokens can't be stolen. | Storing plain text: simpler but dangerous. |
| **Refresh-token rotation** | Each refresh revokes the old token, so a replayed (stolen) token is rejected. | Static refresh token: simpler but weaker. |
| **Short access token (15 min) and `ClockSkew = Zero`** | Limits damage if stolen; 15 minutes really means 15. | Long-lived token: more convenient, less secure. |
| **Soft delete via interceptor + global query filter** | Automatic, so nobody forgets to filter `IsDeleted` or hard-deletes by mistake (Rule 9). | Manual `IsDeleted` checks in every query: easy to forget. |
| **Same error for wrong email and wrong password (IDN-12)** | Prevents user enumeration. | Separate messages: clearer for users but reveals who is registered. |
| **Options pattern + `ValidateOnStart`** | Missing or invalid settings stop the app at startup instead of failing at first use, and there are no scattered magic strings. | `IConfiguration["..."]` directly: quicker but typo-prone and fails late. |

## What is included in Sprint 1

- Clean Architecture solution, rich domain model with invariants
- EF Core (Fluent API, migrations, soft-delete interceptor + query filter)
- Generic Repository + Unit of Work
- Options pattern with startup validation
- Identity: register, login, refresh rotation, logout, me, admin staff, seeding
- Categories CRUD with bilingual names and delete protection
- Scalar API docs with Bearer authentication