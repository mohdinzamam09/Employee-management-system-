# Employee Management System (EMS)

Trainee capstone project — built on the **.NET Fullstack** syllabus track.
Idea based on <https://github.com/kudzaiprichard/employee-management-system>
(employees, projects, tasks, performance monitoring) — re-implemented with **ASP.NET Core + EF Core + Angular**.

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core 8 Web API, Entity Framework Core 8, SQLite (swap to SQL Server in 2 lines) |
| Security | JWT authentication, role-based authorization (Admin / Manager / Employee), BCrypt password hashing, CORS |
| Quality | FluentValidation, global exception middleware, Serilog logging, Swagger/OpenAPI, optimistic concurrency |
| Frontend | Angular 17 (standalone components) + TypeScript, reactive forms, routing, route guards, HTTP interceptor, RxJS |
| Testing | xUnit + Moq (backend), Jasmine + Karma (frontend) |
| DevOps | Dockerfiles + docker-compose, GitHub Actions CI |

## Folder structure

```
ems/
├── backend/
│   ├── EmsApi/            ← Web API (Controllers, Services, Repositories, Models, Dtos, Validators, Middleware, Data)
│   └── EmsApi.Tests/      ← xUnit + Moq tests
├── frontend/              ← Angular app (src/app/core = services/guards/interceptor, src/app/pages = screens)
├── docker-compose.yml
└── .github/workflows/ci.yml
```

## How to run (without Docker)

Prerequisites: **.NET 8 SDK**, **Node.js 18+ / 20**.

**1. Backend** (terminal 1)
```bash
cd backend/EmsApi
dotnet restore
dotnet run
```
API: http://localhost:5000 — Swagger UI: http://localhost:5000/swagger
(The SQLite database `ems.db` is created and seeded automatically on first run.)

**2. Frontend** (terminal 2)
```bash
cd frontend
npm install
npm start
```
App: http://localhost:4200

**3. Tests**
```bash
cd backend && dotnet test EmsApi.Tests                                # backend
cd backend && dotnet test EmsApi.Tests --collect:"XPlat Code Coverage" # with coverage
cd frontend && npm run test:ci                                         # frontend (needs Chrome)
```

## Run with Docker
```bash
docker compose up --build
```
Frontend http://localhost:4200 · API/Swagger http://localhost:5000/swagger

## Demo logins

| Username | Password | Role | Can do |
|---|---|---|---|
| admin | Admin@123 | Admin | everything (incl. delete, register users) |
| manager | Manager@123 | Manager | create/edit employees, projects, tasks; reports |
| employee | Employee@123 | Employee | view data, update status of tasks |

## Features
- **Employees** – CRUD, search by name/email, unique email, soft "active" flag
- **Projects** – CRUD, assign / remove employees (many-to-many)
- **Tasks** – CRUD, filter by project/status, status flow Todo → InProgress → Done, priority, due date
- **Performance** – per-employee total / completed / overdue tasks + completion %, **CSV export**
- **Security** – JWT login, role-based endpoints, Angular route guards, token auto-attached by interceptor, 401 → auto logout

## REST API (base `/api/v1`)

| Method | URL | Role |
|---|---|---|
| POST | /auth/login | anonymous |
| POST | /auth/register | Admin |
| GET | /employees?search=&department= | any logged-in |
| POST / PUT | /employees, /employees/{id} | Admin, Manager |
| DELETE | /employees/{id} | Admin |
| GET | /projects, /projects/{id} | any logged-in |
| POST / PUT | /projects, /projects/{id} | Admin, Manager |
| DELETE | /projects/{id} | Admin |
| POST / DELETE | /projects/{id}/employees/{employeeId} | Admin, Manager |
| GET | /tasks?projectId=&employeeId=&status= | any logged-in |
| POST / PUT / DELETE | /tasks, /tasks/{id} | Admin, Manager |
| PATCH | /tasks/{id}/status | any logged-in |
| GET | /reports/performance, /reports/performance/export | Admin, Manager |

Error format (all errors): `{ "status": 409, "title": "Conflict", "detail": "..." }`
(400 validation, 401 unauthorized, 403 forbidden, 404 not found, 409 conflict/concurrency, 500 server error).

## Syllabus mapping (for your presentation)

| Syllabus module | Where in this project |
|---|---|
| C# fundamentals, OOP, generics, collections | Models, `IRepository<T>`/`Repository<T>`, records for DTOs |
| LINQ, async/await, extension-style mapping | Services (`Select`, `Where`, `GroupBy`-style reports), all I/O is `async` |
| Configuration | `appsettings.json` (Jwt, Cors, ConnectionStrings); use `dotnet user-secrets` for the JWT key |
| SQL & database | EF Core entities, relationships (1-N, N-M), unique index, FK cascade/set-null |
| ASP.NET Core & REST | Controllers, attribute routing, DTOs, status codes, URI versioning (`/api/v1`) |
| Validation & error handling | FluentValidation validators, `ExceptionMiddleware` (ProblemDetails) |
| API documentation | Swagger / OpenAPI at `/swagger` with JWT Authorize button |
| Entity Framework Core | `AppDbContext`, change tracking, `SaveChanges`, repository pattern |
| Authentication & authorization | JWT, `[Authorize(Roles = ...)]` |
| Concurrency control | Optimistic concurrency token `Version` (Guid) → HTTP 409 on conflict |
| Security | BCrypt hashing, CORS whitelist, no secrets/PII in logs, CSV formula-injection protection |
| Testing & code quality | xUnit, Moq, coverage (`coverlet`), SOLID, separation of concerns |
| Logging | Serilog (console + rolling file in `logs/`) |
| Design patterns & SOLID | Repository, Dependency Injection, Service layer, Single Responsibility per class |
| HTML/CSS/JS/TypeScript/Angular | `frontend/` – components, reactive forms, services, DI, RxJS, routing, guards, interceptor |
| Angular testing | `*.spec.ts` (Jasmine/Karma) |
| Full-stack integration | Form → ApiService → Controller → Service → EF Core → DB → response → UI update |
| Docker & CI/CD | `Dockerfile`s, `docker-compose.yml`, GitHub Actions |

## Switching to SQL Server (optional)
1. `dotnet add backend/EmsApi package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.11`
2. In `Program.cs` change `UseSqlite(...)` → `UseSqlServer(...)`
3. In `appsettings.json` set e.g. `"Default": "Server=(localdb)\\MSSQLLocalDB;Database=EmsDb;Trusted_Connection=True;"`

## Quick viva answers
- **Why a repository + service layer?** Controllers stay thin (HTTP only), services hold business rules, repositories hide EF Core → easy to unit test with Moq (Single Responsibility / Dependency Inversion).
- **How does JWT work here?** `/auth/login` checks the BCrypt hash, issues a signed token with the role claim; Angular stores it and the interceptor sends `Authorization: Bearer …`; the API validates signature/issuer/audience/expiry.
- **How is concurrency handled?** Each row has a `Version` GUID marked as a concurrency token. The client sends the version it loaded; if someone else saved first, EF throws `DbUpdateConcurrencyException` → middleware returns 409.
- **Where is validation?** Frontend: reactive form validators (UX). Backend: FluentValidation (the real protection).
- **Why DTOs?** Never expose entities directly (no password hashes, no over-posting), and the API contract stays stable.
- **Why not log everything?** No PII or secrets in logs — only IDs.
