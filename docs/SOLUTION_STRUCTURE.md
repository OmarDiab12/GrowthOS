# Solution Structure

## Root

- `GrowthOS.sln`: .NET solution.
- `global.json`: pins .NET SDK 8.0.415.
- `Directory.Build.props`: shared .NET build settings.
- `.editorconfig`: repository formatting defaults.
- `src`: production source.
- `tests`: automated tests.
- `docs`: approved product, UX, architecture, and engineering docs.
- `build`: CI/build support.
- `scripts`: local developer scripts.

## Backend

- `src/GrowthOS.Api`: ASP.NET Core host.
- `src/GrowthOS.Bootstrapper`: module composition and DI registration.
- `src/GrowthOS.SharedKernel`: minimal domain primitives.
- `src/GrowthOS.BuildingBlocks`: cross-cutting abstractions and pipeline behaviors.
- `src/Modules/*`: module projects.

## Module Shape

Each module has:

- `GrowthOS.{Module}.Domain`
- `GrowthOS.{Module}.Application`
- `GrowthOS.{Module}.Infrastructure`
- `GrowthOS.{Module}.Presentation`
- `GrowthOS.{Module}.Contracts`
- `Configuration`
- `Tests`

## Frontend

- `src/Web/growthos-web`: Angular workspace.
- `src/app/core`: future app-wide services.
- `src/app/features/*`: lazy feature areas.
- `src/app/shared`: future reusable UI primitives.

## Tests

- `GrowthOS.UnitTests`
- `GrowthOS.DomainTests`
- `GrowthOS.ApplicationTests`
- `GrowthOS.IntegrationTests`
- `GrowthOS.ArchitectureTests`
- `GrowthOS.ContractTests`
- `GrowthOS.FunctionalTests`
