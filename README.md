# CodeClass · Step By Step Coding

Run live programming lectures and timed coding exams from a shared browser-based classroom.

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/) [![Angular 22](https://img.shields.io/badge/Angular-22-DD0031)](https://angular.dev/) [![Docker Compose](https://img.shields.io/badge/Docker-Compose-2496ED)](compose.yaml)

## Screenshots

![CodeClass live lecture code editor](docs/screenshots/live-lecture.jpg)

![CodeClass personal workspace and code editor](docs/screenshots/personal-workspace.jpg)

![CodeClass exam submission and instructor evaluation panel](docs/screenshots/exam-grading.jpg)

## Key features

**Teaching**

- Organize courses, sections and enrollments with distinct student, instructor and admin permissions.
- Start a lecture and share committed Monaco editor changes with students in the same file group.
- Draft and publish exams, then grade code submissions with marks and feedback.

**Learning**

- Work in a personal file with autosave, language selection and downloads.
- Run C++, Python or Java with standard input and execution results through Piston.
- Start timed attempts, submit code per question and review released feedback.

## Architecture

```mermaid
flowchart LR
    WEB["Angular and Monaco"] --> NG["Nginx"]
    NG -->|"REST and SignalR"| API["ASP.NET Core API"]
    API --> APP["Application handlers and contracts"]
    APP --> DOMAIN["Domain rules"]
    ADAPT["Persistence, security and infrastructure"] --> APP
    API --> ADAPT
    ADAPT --> APPDB[("SQL Server application DB")]
    ADAPT --> AUTHDB[("SQL Server security DB")]
    ADAPT --> CACHE[("Redis")]
    ADAPT --> PISTON["Piston service"]
    API --> SEQ["Seq"]
```

The API dispatches feature commands and queries through a custom mediator.
Domain rules sit below the handlers, and adapters implement persistence,
identity and external execution contracts. Scrutor adds logging and cache
decorators at composition time. Separate EF Core contexts own academic data
and security data.

### Database structure

The academic database stores teaching data and saved code. Each lecture has at most one file. Each user has at most one personal workspace file, created on first use.

```mermaid
erDiagram
    Courses ||--o{ Sections : contains
    Sections ||--o{ Enrollments : accepts
    Sections ||--o{ Lectures : schedules
    Lectures ||--o| LectureFiles : owns
    Sections ||--o{ Exams : assigns
    Exams ||--o{ ExamQuestions : contains
    Exams ||--o{ ExamAttempts : receives
    ExamAttempts ||--o{ Submissions : includes
    ExamQuestions ||--o{ Submissions : receives
    WorkspaceFiles {
        uniqueidentifier Id PK
        uniqueidentifier UserId UK
        nvarchar SavedContent
        bigint SavedRevision
    }
```

A student can have one attempt per exam and one submission per question in that attempt. The submission stores the code, grade, reviewer and feedback.

The security database stores Identity accounts, roles and refresh tokens. The application links these accounts to workspace owners, instructors, students and reviewers by user ID. SQL foreign keys stay within each database.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : receives
    AspNetRoles ||--o{ AspNetUserRoles : grants
    AspNetRoles ||--o{ AspNetRoleClaims : includes
    AspNetUsers ||--o{ AspNetUserClaims : holds
    AspNetUsers ||--o{ AspNetUserLogins : uses
    AspNetUsers ||--o{ AspNetUserTokens : owns
    AspNetUsers ||--o{ RefreshTokens : rotates
```

## Design decisions

### Cache scope

- **Problem** · Repeated read requests can hit the same application data from multiple views.
- **Solution** · Selected server reads use Redis decorators. Angular caches completed reads and clears affected entries after writes and real-time events. File details and session checks always reach the API.
- **Trade-off** · Two cache layers require deliberate invalidation. Redis runs in memory and loses its cached entries on restart.

### Live file synchronization

- **Problem** · Students need committed lecture code and instructors need to preserve local drafts during conflicts.
- **Solution** · SignalR authorizes access to a file group, saves changes with revision checks and broadcasts after persistence.
- **Trade-off** · This is revision-based synchronization. Concurrent edits require conflict handling in the editor.

### Authentication and token rotation

- **Problem** · Classroom actions need API-level access checks across three roles.
- **Solution** · JWT access and rotating refresh tokens use HttpOnly cookies; API role and resource checks enforce access. A background service cleans up expired refresh tokens.
- **Trade-off** · Identity has separate migrations, and cross-database academic references require application checks.

### Exam and workspace integrity

- **Problem** · Retries and concurrent writes can produce duplicate attempts, submissions or workspace files.
- **Solution** · Unique indexes cover one attempt per exam and student, one submission per attempt and question, and one workspace per user. Concurrency tokens protect mutable records.
- **Trade-off** · Conflicting changes need explicit outcomes and recovery in the client.

### Code execution

- **Problem** · Students need compiler and runtime output from editor drafts.
- **Solution** · The API forwards authorized execution requests to an internal Piston service with resource limits.
- **Trade-off** · Piston runs in a privileged container by default. Run it on a dedicated Linux VM for untrusted workloads.

## Tech stack

| Area | Technology |
| --- | --- |
| Backend | ASP.NET Core .NET 10, mediator and feature handlers |
| Frontend | Angular 22, Monaco, Tailwind CSS 4 |
| Data and caching | SQL Server 2022, separate application and security databases, Redis 7 |
| Real-time | SignalR file groups |
| Security | ASP.NET Core Identity, cookie JWTs, role and resource checks |
| Testing | xUnit, Moq, FluentAssertions and Vitest |
| DevOps | Docker Compose, Nginx, Serilog and Seq |

## Getting started

Use Docker with Compose. For a host frontend build use Node.js 24, as in its Dockerfile.

```bash
git clone https://github.com/FerasAbukweik/StepByStepCoding.git
cd StepByStepCoding
cp .example.env .env
```

Set `SA_PASSWORD`, `JWT_KEY`, `REDIS_PASSWORD` and
`SEQ_ADMIN_PASSWORD` in the local file. Set `ADMIN_SEED_ENABLED=true` and
fill in `ADMIN_FULL_NAME`, `ADMIN_EMAIL` and `ADMIN_PASSWORD` for the
first login. Generate a unique JWT signing key and keep `.env` out of Git.

**Piston starts in privileged mode.** Use a dedicated Linux VM for untrusted student code.

```bash
docker compose up
```

Compose applies pending migrations to both databases and prepares C++, Python
and Java in parallel. The API waits for both tasks to finish successfully before
seeding the administrator. The first runtime download can take several minutes.
Use `docker compose up -d --build` after code changes to rebuild and run in the background.

| Service | Address |
| --- | --- |
| Angular | [http://localhost:4000](http://localhost:4000), or `FRONTEND_PORT` |
| API and hubs | `/api` and `/hubs` on the Angular origin |
| Seq | [http://localhost:5341](http://localhost:5341), or `SEQ_PORT` |
| SQL Server and Redis | Compose network only |

See the [Docker guide](DOCKER.md) for startup details. For host development, use the .NET 10 SDK and configure SQL Server and Redis
using `ConnectionStrings__ApplicationConnection`,
`ConnectionStrings__SecurityConnection` and `ConnectionStrings__Redis`.
Set the API's `Jwt` and `AdminSeed` settings and apply both EF migrations
before starting the API on the frontend proxy's target. Install EF Core CLI
10.x if you do not already have it.

```bash
dotnet ef database update --project Infrastructure/StepByStepCoding.Security --startup-project API/StepByStepCoding.Api --context ApplicationSecurityDbContext
dotnet ef database update --project Infrastructure/StepByStepCoding.Persistence --startup-project API/StepByStepCoding.Api --context ApplicationDbContext
```

```bash
dotnet run --project API/StepByStepCoding.Api --no-launch-profile -- --urls http://localhost:5080
```

In a second terminal:

```bash
cd FrontEnd/CodeClass
npm ci
npm start
```

Open [http://127.0.0.1:4200](http://127.0.0.1:4200).

## Running tests

```bash
dotnet test StepByStepCoding.sln
cd FrontEnd/CodeClass
npm ci
npm test
```

Backend tests cover authentication, token rotation, cookies, authorization,
domain entities, cache decorators, SignalR delivery and code execution service
behavior. Frontend tests cover caching, dialogs, editor behavior, unsaved
changes and exam work areas.

## Project structure

```text
API/                  # Controllers, middleware, cookie handling and hubs
Core/                 # Application handlers and domain entities
Infrastructure/       # SQL persistence, Identity, Redis and execution adapters
FrontEnd/CodeClass/    # Angular classroom and Monaco editor
Tests/                # Backend test suite
docs/screenshots/     # Project screenshots
compose.yaml          # Services, database migrations and Piston setup
```

## API overview

The API exposes authentication and users, courses, sections, enrollments,
lectures and files, exams and questions, attempts and submissions. File
execution uses `POST /api/files/run`. In Development, open `/scalar/v1`
for interactive API documentation or `/openapi/v1.json` for the schema.

The [SignalR hub](API/StepByStepCoding.Api/Hubs/AppHub.cs) broadcasts committed
edits to the entire file group, including the sender.

## Author

Firas Abukweik · [LinkedIn](https://www.linkedin.com/in/firas-abukweik/) ·
[GitHub](https://github.com/FerasAbukweik) · [Email](mailto:firas.abukweik@gmail.com)
