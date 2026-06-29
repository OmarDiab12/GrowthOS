# GrowthOS

GrowthOS is an AI Growth Operating System. Sprint 0 creates the production-ready solution foundation only. It does not implement product features.

## What Exists

- ASP.NET Core 8 modular monolith solution.
- Clean Architecture module skeletons.
- CQRS/MediatR pipeline foundation.
- EF Core SQL Server configuration.
- ASP.NET Identity foundation.
- JWT authentication configuration.
- Serilog structured logging.
- Health checks.
- OpenAPI/Swagger.
- Hangfire registration.
- SignalR hub placeholder.
- Cross-cutting abstractions for current user, time, storage, email, notifications, background jobs, outbox, and AI providers.
- Angular shell with Tailwind, routing, Signals, lazy placeholders, and a foundation API status call.
- Unit, domain, application, integration, architecture, contract, and functional test projects.

## Walking Skeleton

`GET /api/v1/today`

Response:

```json
{
  "message": "GrowthOS is running."
}
```

The slice proves:

Angular -> API -> Presentation -> Application -> Domain -> Infrastructure -> Database-aware repository -> Response.

## How To Run

Backend:

```powershell
dotnet restore GrowthOS.sln
dotnet build GrowthOS.sln
dotnet run --project src/GrowthOS.Api/GrowthOS.Api.csproj
```

Frontend:

```powershell
cd src/Web/growthos-web
npm install
npm run build
npm start
```

Tests:

```powershell
dotnet test GrowthOS.sln
```

## Notes

- Angular latest currently requires a newer Node patch than this machine has, so Sprint 0 uses the latest compatible Angular CLI line available for Node 22.20.0.
- The database connection defaults to LocalDB in `src/GrowthOS.Api/appsettings.json`.
- No business features are implemented in Sprint 0.

## Approved References

- [PRD](docs/PRD.md)
- [UX Specification](docs/UX_SPEC.md)
- [Architecture Specification](docs/ARCHITECTURE_SPEC.md)
- [Engineering Guide](docs/ENGINEERING_GUIDE.md)
- [Solution Structure](docs/SOLUTION_STRUCTURE.md)
- [Development Guide](docs/DEVELOPMENT_GUIDE.md)
- [Architecture Overview](docs/ARCHITECTURE_OVERVIEW.md)
- [Sprint 0 Checklist](docs/SPRINT_0_CHECKLIST.md)
