# Todo API

Todo task management API, users register, log in, and manage their own
tasks. ASP.NET Core (.NET 10), EF Core + SQLite, JWT auth.

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download) — check with `dotnet --version` (≥ 10.0).

## Run it

From this `backend/` directory:

```bash
dotnet run --project TodoApi   # start the API http://localhost:5123
dotnet test                    # run the tests
```

On first run EF Core creates a SQLite file (`TodoApi/todo.db`) from the
migration. Delete that file and restart for a fresh database.

In `Development` the app serves an interactive API explorer (Scalar) at
`http://localhost:<port>/scalar/v1` — paste a JWT and exercise every endpoint.

## What it does

- **Auth** — Exposes EPs for a user to register and login.
- **Tasks** — Exposes EPs for a user to create, manage, delete tasks.

Uses a simple JWT for authenticated routes: `Authorization: Bearer <token>`.

## Project structure

```text
backend/TodoApi/
- Controllers/   HTTP endpoints
- Data/          DbContext, Entities, EF configurations
- Extensions/    DI wiring
- Helpers/       reusable infrastructure helpers
- Migrations/    EF Core  
- Models/        request/response DTOs 
- Services/      business logic + interfaces 
- Validators/    FluentValidation rules 
backend/TodoApi.Tests/    
-                Tests
```

## Trade-offs/Assumptions

- Passwords are hashed with ASP.NET's built-in `PasswordHasher<T>`, could
use a stronger algo, or not manage passwords within by using another provider/idp.
- Added a public ID for user, even with a small app, reduces exposing schema/user info.
Tasks were not done that way for simplicity.
- Data access is always scoped to the current authenticated user
- Added complexity for validators, but adds consistency for a needed function.
- Services manage dbcontext directly to keep it simple.
- Applying the migration on startup to keep it simple.
- All dates are stored as UTC.
- Auth model is basic, no refresh token or advanced management of the session intentionally
to keep it simple.
- Keeping dto mapping manual for simplicity.
- Tests are minimal but cover the main scenarios.
- No versioning on the EPs since its a single basic client.
- No extensive logging, but a sinlge logger was added to the unhandled expception handler


## Scalability

- Kept it stateless, so no sticky sessions.
- Currenlty using indexes.
- Indexing is minimal having just two tables, unique Email and PublicId, plus a composite (OwnerId, CreatedAtUtc) for the task list, but addtional tuning could be needed with new tables and queries at scale.
- General query improvements, ie: pagination for the items could be useful.
- Adding a L1/L2 cache layer could also be beneficial for scale in general, this app would be questionable for that improvement.

## What could/should be added in the future

- Move to a server db instead of SQlite.
- Refresh tokens and better session management.
- Pagination, filtering, and sorting on the task list.
- Extend the publicid to tasks.
- Rate limiting on the auth endpoints.
- Secret store for different envs, ie: Key Vault.
- A stronger password hash like Argon2 or integration with idp.
- This seems like a forever small app, but say it does grow, introducing a repository layer
with access to a micro orm like dapper or ado for accessing procs could be beneficial.
- Change migration deployment to a hardend process in the CI/CD.
- CI/CD Actions for GitHub.
- Add a dockerfile.
