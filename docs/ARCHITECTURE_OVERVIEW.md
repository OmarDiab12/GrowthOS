# Architecture Overview

GrowthOS is a modular monolith built with ASP.NET Core 8 and Angular.

## Backend

The backend uses:

- Modular Monolith
- Clean Architecture
- DDD
- CQRS with MediatR
- EF Core and SQL Server
- ASP.NET Identity
- JWT
- Serilog
- Hangfire
- SignalR
- FluentValidation

## Module Boundary Rule

Each module owns its own Domain, Application, Infrastructure, Presentation, Contracts, and future database schema.

Modules communicate through:

- Public contracts.
- Application contracts.
- Domain/integration events.
- Outbox infrastructure.

Modules must not communicate through:

- Cross-module EF navigation.
- Direct database table access.
- References to another module's Domain or Infrastructure.

## AI Boundary Rule

AI provider access, prompts, prompt versions, structured outputs, cost tracking, audit, retries, and failover belong in the AI Coach module. Other modules may request AI operations through contracts only.

## Sprint 0 Slice

The current walking skeleton lives in the Missions module:

- Presentation endpoint: `/api/v1/today`
- Application query: `GetTodayStatusQuery`
- Domain model: `FoundationProbe`
- Infrastructure repository: `EfTodayStatusRepository`
- Persistence: `MissionsDbContext`

This is not a business feature. It is an architecture probe.
