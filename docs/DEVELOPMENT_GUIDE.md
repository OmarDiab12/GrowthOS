# Development Guide

## Prerequisites

- .NET SDK 8.0.415 or compatible .NET 8 SDK.
- Node.js compatible with the Angular CLI version in `src/Web/growthos-web/package.json`.
- SQL Server LocalDB or SQL Server for database-backed work.

## Backend Commands

```powershell
dotnet restore GrowthOS.sln
dotnet build GrowthOS.sln
dotnet test GrowthOS.sln
dotnet run --project src/GrowthOS.Api/GrowthOS.Api.csproj
```

## Frontend Commands

```powershell
cd src/Web/growthos-web
npm install
npm run build
npm start
```

## Engineering Rules

- Do not add business behavior outside the approved module.
- Do not let modules reference another module's Domain or Infrastructure project.
- Do not call AI providers outside the AI Coach module.
- Do not store AI memory without evidence and confidence in later sprints.
- Do not place domain rules in controllers or Angular components.
- Update docs and tests when architecture-relevant behavior changes.

## Sprint 0 Endpoint

Use `GET /api/v1/today` to verify the backend foundation.

## API Docs

Run the API and open:

```text
/swagger
```

## Health Check

```text
/health
```
