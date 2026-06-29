# GrowthOS Engineering Guide

## Status

Source of truth:

- Vision
- Product Discovery
- PRD
- UX Specification
- Architecture Specification

Purpose:

This document is the engineering constitution for GrowthOS. It defines the standards every developer must follow before implementation begins.

Scope:

- Engineering philosophy
- Coding standards
- Project structure
- Module development rules
- Dependency rules
- Domain rules
- CQRS rules
- AI development rules
- Testing strategy
- Logging and observability
- Security standards
- Git workflow
- Definition of Done
- Walking skeleton
- Sprint roadmap

This guide does not redesign the product or architecture.

## 1. Engineering Philosophy

### Maintainability Over Speed Theater

Fast development matters, but only when the system remains easy to change. A feature is not done when it works once. It is done when another senior engineer can safely understand, test, modify, and operate it.

### Readability Over Cleverness

Prefer plain code, explicit names, and obvious control flow. Clever abstractions are allowed only when they reduce real complexity. If an engineer must mentally simulate a framework inside the product code, the design is probably too clever.

### Simplicity Over Unnecessary Abstraction

Do not create abstractions for imagined futures. Create abstractions where the architecture already requires them: module boundaries, AI providers, storage, notification delivery, payment providers, and clock/time access.

### Domain-First Development

GrowthOS is a coaching system, not a CRUD application. The domain language must be visible in code: Journey, Goal, Mission, Reflection, Growth Memory, Progress, Weekly Review, Notification. Technical names should not hide product concepts.

### Vertical Slices

Build features as complete vertical slices through Presentation, Application, Domain, Infrastructure, persistence, tests, and observability. Avoid building large horizontal layers that do nothing user-visible for weeks.

### Modular Monolith Discipline

The application is deployed as one system but developed as independent modules. Module boundaries are real. A module owns its domain, application layer, infrastructure, presentation endpoints, database schema, migrations, and tests.

### AI-Assisted Development With Human Architectural Control

AI tools may help write drafts, tests, and boilerplate, but engineers own architecture, invariants, security, privacy, and maintainability. AI-generated code must be reviewed like code from a very fast junior developer: useful, but never trusted blindly.

### Evidence Over Assumptions

GrowthOS depends on trust. The product must not claim progress, memory, or personalization without evidence. The same principle applies internally: engineering decisions should be documented when they affect long-term architecture.

### Production From Day One

MVP does not mean fragile. Authentication, logging, validation, error handling, security, migrations, health checks, and observability are part of the foundation, not later polish.

### Every Module Independently Maintainable

A developer should be able to understand a module without reading the whole system. Modules should expose explicit contracts and communicate through domain events or public application contracts, not hidden table access.

## 2. Coding Standards

### General C# Standards

- Use C# conventions consistently.
- Use nullable reference types.
- Prefer explicit names over abbreviations.
- Avoid static mutable state.
- Keep methods short enough to understand.
- Avoid boolean parameters when an enum or intention-revealing method is clearer.
- Prefer immutable value objects.
- Keep domain classes persistence-ignorant.
- Use `async` for I/O.
- Pass `CancellationToken` through application and infrastructure operations.

### Naming Conventions

Classes:

- Use PascalCase nouns or noun phrases.
- Examples: `Mission`, `GrowthMemoryItem`, `WeeklyReview`.

Interfaces:

- Prefix with `I`.
- Name by capability.
- Examples: `IMissionRepository`, `IAiProvider`, `IClock`.

Commands:

- Use imperative verb phrase ending with `Command` only if needed for clarity.
- Preferred naming: `SubmitReflection`, `StartMission`, `FlagMemory`.
- If a suffix is used by convention in a project: `SubmitReflectionCommand`.
- Be consistent within the codebase once chosen.

Queries:

- Use `Get`, `List`, `Search`, or `Find` naming.
- Examples: `GetTodaysMission`, `ListMissionHistory`, `GetGrowthMemoryOverview`.

Handlers:

- Match request name plus `Handler`.
- Examples: `SubmitReflectionHandler`, `GetTodaysMissionHandler`.

Events:

- Use past-tense facts.
- Examples: `MissionCompleted`, `ReflectionSubmitted`, `GrowthMemoryUpdated`.
- Do not name events as commands, such as `CompleteMissionEvent`.

DTOs:

- Use purpose-based names.
- Request DTOs: `SubmitReflectionRequest`.
- Response DTOs: `TodaysMissionResponse`.
- Internal application DTOs: `TodaysMissionDto`.
- Read models: `TodaysMissionView`, `ProgressStoryView`.

Entities:

- Use domain nouns.
- Examples: `MissionActivity`, `MissionResponse`, `MemoryEvidence`.

Value Objects:

- Use domain concept names.
- Examples: `ConfidenceRating`, `MissionDuration`, `MemoryConfidence`.

Repositories:

- Use aggregate root name.
- Examples: `IMissionRepository`, `IGrowthMemoryRepository`.
- Do not create repositories for every table.

Specifications:

- Name by intent and suffix with `Specification`.
- Examples: `TodaysMissionSpecification`, `ActiveMemoriesForContextSpecification`.

Factories:

- Name by aggregate or concept.
- Examples: `MissionFactory`, `GrowthMemoryFactory`.

Policies:

- Name by rule or decision.
- Examples: `MissionRegenerationPolicy`, `NotificationQuietPolicy`, `MemoryAcceptancePolicy`.

Domain Services:

- Name by domain capability.
- Examples: `MemoryConfidenceService`, `ScenarioReadinessService`.

Extension Methods:

- Name files as `{TargetType}Extensions`.
- Keep extension methods small and obvious.
- Do not hide business rules in extension methods.

Constants:

- Prefer strongly typed options, enums, or value objects.
- Use constants only for true constants.
- Do not create global constants bags.

Namespaces:

Pattern:

- `GrowthOS.{Module}.{Layer}`
- `GrowthOS.{Module}.Domain.Aggregates`
- `GrowthOS.{Module}.Application.Commands`
- `GrowthOS.{Module}.Infrastructure.Persistence`
- `GrowthOS.{Module}.Presentation.Endpoints`

Folder Naming:

- PascalCase for .NET folders.
- Feature folders inside layers are allowed when they improve navigation.
- Do not mix unrelated concepts in a `Common` folder.

File Naming:

- One primary type per file.
- File name matches primary type.
- Nested private types are allowed only when they are implementation details.

### Angular Standards

- Use standalone components.
- Organize by feature, not by technical type alone.
- Use Signals for local and feature state.
- Keep server-enforced business rules on the backend.
- Use typed API clients.
- Keep Tailwind usage consistent and restrained.
- Avoid duplicating validation rules that must be authoritative on the server; frontend validation improves UX only.

## 3. Project Structure

Solution root:

- `GrowthOS.sln`: main solution.
- `src`: production source.
- `tests`: all automated tests.
- `docs`: approved product, UX, architecture, and engineering documents.
- `build`: build configuration and CI helpers.
- `scripts`: repeatable developer and operational scripts.

Backend:

- `src/GrowthOS.Api`: ASP.NET Core host, middleware, routing, auth setup, OpenAPI, SignalR registration.
- `src/GrowthOS.Bootstrapper`: module composition and dependency registration.
- `src/GrowthOS.SharedKernel`: minimal shared domain primitives.
- `src/GrowthOS.BuildingBlocks`: cross-cutting technical building blocks.
- `src/Modules/{Module}/GrowthOS.{Module}.Domain`: domain model.
- `src/Modules/{Module}/GrowthOS.{Module}.Application`: commands, queries, handlers, contracts.
- `src/Modules/{Module}/GrowthOS.{Module}.Infrastructure`: persistence, repositories, external adapters.
- `src/Modules/{Module}/GrowthOS.{Module}.Presentation`: endpoints, request/response mapping.
- `src/Modules/{Module}/GrowthOS.{Module}.Contracts`: public contracts used by other modules.

Frontend:

- `src/Web/growthos-web`: Angular app.
- `src/Web/growthos-web/src/app/core`: app-wide services, interceptors, auth client.
- `src/Web/growthos-web/src/app/shell`: app shell and navigation composition.
- `src/Web/growthos-web/src/app/features/today`: Today's Mission UX.
- `src/Web/growthos-web/src/app/features/onboarding`: onboarding UX.
- `src/Web/growthos-web/src/app/features/missions`: mission activity flows.
- `src/Web/growthos-web/src/app/features/memory`: Growth Memory UX.
- `src/Web/growthos-web/src/app/features/progress`: progress and weekly review UX.
- `src/Web/growthos-web/src/app/features/coach`: contextual coach UX.
- `src/Web/growthos-web/src/app/features/notifications`: notification preferences/feed.
- `src/Web/growthos-web/src/app/features/settings`: account and preferences.
- `src/Web/growthos-web/src/app/shared`: genuinely reusable UI primitives.

Tests:

- `tests/GrowthOS.UnitTests`: fast isolated unit tests.
- `tests/GrowthOS.DomainTests`: domain invariants and policies.
- `tests/GrowthOS.ApplicationTests`: command/query handlers with mocked infrastructure.
- `tests/GrowthOS.IntegrationTests`: EF Core, database, auth, module infrastructure.
- `tests/GrowthOS.ArchitectureTests`: dependency and boundary enforcement.
- `tests/GrowthOS.ContractTests`: module contract and API contract stability.
- `tests/GrowthOS.FunctionalTests`: API-level user flows.
- `tests/GrowthOS.E2ETests`: frontend/backend critical journeys.

Ownership:

- Each module team owns all projects under its module.
- Platform team owns `Api`, `Bootstrapper`, `SharedKernel`, `BuildingBlocks`, build, CI, observability.
- Frontend team owns Angular feature folders, aligned with product surfaces.

## 4. Module Development Rules

Every module must include:

- Application
- Domain
- Infrastructure
- Presentation
- Contracts
- Events
- Persistence
- Configuration
- Tests

### Domain

Responsibilities:

- Aggregates.
- Entities.
- Value objects.
- Domain events.
- Domain services.
- Factories.
- Policies.
- Specifications.
- Business rules and invariants.

Not allowed:

- EF Core attributes unless explicitly approved.
- ASP.NET Core references.
- MediatR references.
- Logging infrastructure.
- AI provider SDKs.
- Other module implementation references.

### Application

Responsibilities:

- Commands.
- Queries.
- Handlers.
- Validators.
- DTOs.
- Authorization checks.
- Transaction orchestration.
- Repository interfaces if they are module-owned.
- Module public application contracts.

Not allowed:

- Provider SDK calls.
- Direct SQL except via approved query services.
- Business rules that belong in Domain.
- Cross-module table queries.

### Infrastructure

Responsibilities:

- EF Core DbContext.
- Entity configurations.
- Repositories.
- External service adapters.
- Background job implementations.
- Storage providers.
- Module configuration.

Not allowed:

- Defining domain concepts.
- Exposing EF entities outside the module.
- Calling other module databases directly.
- Bypassing application handlers for mutations.

### Presentation

Responsibilities:

- API endpoints/controllers.
- Request/response models.
- Endpoint authorization attributes.
- Problem Details mapping.
- SignalR hubs where required.

Not allowed:

- Business rules.
- Direct DbContext access.
- Direct repository access.
- Direct AI provider calls.

### Contracts

Responsibilities:

- Explicit module-to-module contracts.
- Integration DTOs.
- Public domain event contracts where needed.

Not allowed:

- Internal domain entities.
- Persistence models.
- Provider-specific types.

### Events

Responsibilities:

- Publish immutable facts after state change.
- Keep payloads minimal and stable.
- Include ids, timestamps, correlation ids where needed.

Not allowed:

- Large raw user content unless explicitly required.
- Commands disguised as events.
- Mutable event payloads.

### Persistence

Responsibilities:

- One schema per module.
- Module-owned migrations.
- Optimistic concurrency.
- Audit columns.
- Indexes for module-owned queries.

Not allowed:

- Cross-schema EF navigation.
- Shared DbContext across modules.
- Hidden coupling through shared tables.

### Configuration

Responsibilities:

- Strongly typed module options.
- Startup validation.
- Environment-specific values through configuration providers.

Not allowed:

- Secrets in source.
- Magic strings spread across handlers.

### Tests

Responsibilities:

- Domain tests for invariants.
- Application tests for handlers.
- Integration tests for persistence/adapters.
- Contract tests for public contracts.
- Architecture tests for boundaries.

Not allowed:

- Untested business rules.
- Tests that depend on execution order.
- Brittle tests around implementation details instead of behavior.

## 5. Dependency Rules

### Layer Dependencies

Allowed:

- Domain references SharedKernel only.
- Application references Domain, Contracts, SharedKernel, BuildingBlocks abstractions.
- Infrastructure references Application and Domain.
- Presentation references Application and Contracts.
- API host references Presentation modules and Bootstrapper.

Not allowed:

- Domain referencing Application, Infrastructure, Presentation, ASP.NET Core, EF Core, MediatR, or AI SDKs.
- Application referencing Infrastructure.
- Presentation referencing Infrastructure directly.
- One module referencing another module's Infrastructure or Domain.
- Cross-module database access.

### Module Communication

Modules communicate through:

- Domain events.
- Public contracts.
- Application-level query contracts.
- Outbox-dispatched integration events.

Modules must not communicate through:

- Shared database tables.
- Direct EF navigation.
- Internal classes from another module.
- Copy-pasted hidden contracts.

### Shared Code Rules

SharedKernel should stay tiny:

- Entity base.
- Aggregate root base.
- Value object base.
- Domain event abstraction.
- Result/Error primitives.
- Strongly typed id helpers.
- Clock abstraction.
- Correlation context.

BuildingBlocks may contain technical reusable infrastructure:

- MediatR pipeline behaviors.
- Problem Details helpers.
- Outbox abstractions.
- EF Core base configurations.
- Observability helpers.

If shared code becomes domain-specific, it belongs in a module.

## 6. Domain Rules

### Entities

Entities have identity and lifecycle. They should protect their own invariants and expose behavior methods instead of public setters.

### Aggregates

Aggregates are consistency boundaries. Only aggregate roots are loaded and saved by repositories. Keep aggregate boundaries small enough to avoid contention.

Rules:

- Mutate aggregate state through methods.
- Raise domain events from aggregate behavior.
- Do not expose mutable collections.
- Do not use aggregate roots as DTOs.

### Value Objects

Value objects are immutable and equality-based. They validate themselves at creation.

Use value objects for:

- Ratings.
- Durations.
- Confidence scores.
- Email addresses.
- Mission difficulty.
- Memory confidence.

### Domain Events

Domain events are past-tense facts. They should be raised when something important happened inside the domain.

Rules:

- Events should not contain behavior.
- Events should not expose large sensitive payloads.
- Events should include ids and timestamps.
- Events should be dispatched after transaction commit through outbox.

### Factories

Use factories when aggregate creation has rules or requires multiple value objects. Do not use factories as generic constructors with extra ceremony.

### Specifications

Specifications express reusable domain query intent. Do not put complex infrastructure concerns in specifications.

### Repositories

Repositories are for aggregate roots. They should expose intention-revealing methods and not become generic data access buckets.

Good:

- `GetTodaysMission`
- `GetById`
- `Add`
- `Save`

Avoid:

- `GetAll`
- Generic repository abstractions that erase domain intent.

### Business Rules

Business rules belong in Domain unless they depend on external systems. If a rule is important enough to describe in product or architecture docs, it must have tests.

Examples:

- One primary mission per day.
- Mission regeneration requires a reason.
- AI-inferred memory requires evidence.
- Flagged memory cannot be high-confidence context.
- Weekly review requires enough evidence or must be labeled limited evidence.

## 7. CQRS Rules

### Commands

Use commands for operations that mutate state or trigger domain behavior.

Rules:

- Commands should represent user or system intent.
- Commands should be validated before handling.
- Commands should be idempotent when exposed to clients.
- Commands should return minimal results.

### Queries

Use queries for read-only operations.

Rules:

- Queries must not mutate state.
- Queries return DTOs/read models.
- Complex UI screens should use purpose-built read models.
- Query handlers may use optimized read stores inside their owning module.

### Handlers

Handlers orchestrate. They should remain thin:

1. Authorize.
2. Load aggregate or read model.
3. Invoke domain behavior.
4. Persist.
5. Publish events/outbox.
6. Return result.

Handlers should not:

- Contain complex business rules.
- Render prompts.
- Call AI providers.
- Access another module's database.

### Validation

FluentValidation handles input shape:

- Required fields.
- Length.
- Ranges.
- Allowed values.
- File metadata.

Domain handles invariants:

- State transitions.
- Evidence requirements.
- Business policies.

### Transactions

One command equals one transaction inside one module. Cross-module workflows are eventually consistent through events. Do not introduce distributed transactions.

### Pipeline Behaviors

Required MediatR behaviors:

- Validation.
- Authorization.
- Idempotency.
- Transaction.
- Logging/correlation.
- Performance timing.
- Exception mapping.
- Outbox/domain event collection.
- Cache invalidation.

Pipeline behaviors should be tested and kept deterministic.

## 8. AI Development Rules

This section is critical. AI is powerful, expensive, and dangerous when it leaks into business logic.

### Core AI Rules

- AI never accesses the database directly.
- AI never owns business invariants.
- AI never writes domain state directly.
- AI only receives explicit Context Objects.
- AI outputs must be structured for domain-affecting operations.
- AI responses are validated before use.
- AI prompts are versioned.
- AI requests are auditable.
- AI costs are tracked.
- AI provider code lives only in the AI module.
- AI confidence is advisory; domain confidence is authoritative.

### Context Objects

AI context must be built by `AiContextBuilder` through public module contracts.

Context objects should include:

- Current operation.
- User profile summary.
- Active Journey.
- Active goal.
- Relevant mission history.
- Relevant high-confidence memories.
- Recent reflections.
- Progress summary.

Context objects must not include:

- Entire raw chat history by default.
- Sensitive data unrelated to the operation.
- Flagged memories as trusted context.
- Internal database entities.

### Structured Outputs

Structured outputs are required for:

- Mission generation.
- Mission feedback.
- Mission analysis.
- Memory candidate proposal.
- Weekly review generation.
- Notification copy suggestion if used.

Every structured output must have:

- Schema name.
- Schema version.
- Validation rules.
- Rejection behavior.
- Tests with valid and invalid examples.

### Prompt Templates

Prompt templates are code assets or versioned content assets owned by the AI module.

Rules:

- No inline prompts in handlers.
- Every prompt has a key and version.
- Prompt changes require version increment when behavior changes.
- Prompt input contract is documented.
- Prompt output schema is documented.
- Prompt tests cover representative contexts.

### Prompt Testing

Each prompt should have:

- Golden input fixtures.
- Expected schema validation.
- Safety expectations.
- Token budget expectations.
- Regression tests for known failure cases.

Prompt tests do not guarantee model behavior, but they catch contract drift.

### AI Audit

Every AI request records:

- Request id.
- Operation type.
- User id.
- Prompt key and version.
- Context source references.
- Provider/model.
- Token usage.
- Cost.
- Structured output validation result.
- Safety findings.
- Domain action taken.

Raw prompt/output retention must follow privacy policy.

### Memory Rules

- Every memory has evidence.
- Every memory has confidence.
- Every memory has status.
- Every memory has source.
- Every memory can be superseded.
- Every user-visible memory can be flagged.
- AI proposes memory candidates; Growth Memory accepts or rejects them.

### Hallucination Protection

AI must not:

- Claim unsupported progress.
- Invent user history.
- Store guesses as facts.
- Reintroduce corrected memories.
- Make medical, legal, or financial claims in MVP.
- Produce shame or guilt-based coaching.

Domain and application layers must reject unsupported AI claims.

### Rate Limits And Cost

Every AI operation must declare:

- Token budget.
- Retry policy.
- Rate limit class.
- Expected cost category.
- Fallback behavior.

Features cannot ship without cost visibility.

### AI Logging

Log metadata, not sensitive raw content. Use correlation ids. Redact mission responses, reflections, transcripts, and raw prompts unless stored under approved audit retention rules.

## 9. Testing Strategy

### Testing Pyramid

Most tests should be fast unit/domain/application tests. Integration and E2E tests should cover critical paths, not every permutation.

### Unit Tests

Purpose:

Test small pure units.

Required for:

- Value objects.
- Policies.
- Domain services.
- Utility logic.

### Domain Tests

Purpose:

Prove business invariants.

Required for:

- Aggregate state transitions.
- Domain events.
- Mission lifecycle.
- Memory acceptance/correction.
- Notification quiet policy.

### Application Tests

Purpose:

Prove command/query handlers orchestrate correctly.

Required for:

- Validation behavior.
- Authorization behavior.
- Transaction/outbox behavior.
- Idempotency.
- Handler success/failure paths.

### Integration Tests

Purpose:

Prove infrastructure works.

Required for:

- EF Core mappings.
- SQL Server migrations.
- Repository behavior.
- Outbox dispatch.
- Hangfire jobs.
- ASP.NET Identity integration.
- AI provider adapters with fake provider.

### Architecture Tests

Purpose:

Prevent boundary decay.

Required rules:

- Domain does not reference Infrastructure or Presentation.
- Modules do not reference other modules' Domain or Infrastructure.
- Presentation does not reference Infrastructure.
- AI provider SDK references exist only in AI Infrastructure.
- Cross-module dependencies go through Contracts.

### Contract Tests

Purpose:

Protect public contracts.

Required for:

- Module contracts.
- API request/response formats.
- Structured AI output schemas.
- Integration events.

### End-To-End Tests

Purpose:

Prove critical user journeys.

MVP critical journeys:

- Register -> onboarding -> first mission.
- Start mission -> submit response -> feedback -> reflection.
- Memory update visible after mission.
- Progress empty state -> progress after missions.
- Auth failure and recovery.

### Minimum Coverage Expectations

Coverage is a signal, not a goal. Minimum expectations:

- Domain layer: high coverage for business rules, target 90%+ for aggregate/policy behavior.
- Application layer: target 80%+ for handlers and pipeline behavior.
- Infrastructure: meaningful integration tests for critical persistence and external adapters.
- Frontend: component and flow tests for critical UX states.

No feature with new domain behavior ships without domain tests.

## 10. Logging And Observability

### Structured Logging

Use Serilog structured logs. Every request and background job should include:

- Correlation id.
- Causation id where relevant.
- Module.
- Operation name.
- User id or safe user reference.
- Duration.
- Outcome.

### Correlation IDs

Correlation id flows through:

- HTTP request.
- Command/query handler.
- Domain events.
- Outbox messages.
- Hangfire jobs.
- AI requests.
- Notifications.

### Tracing

The system should be ready for distributed tracing even while monolithic. Preserve trace context in logs and background jobs.

### Metrics

Track:

- API latency.
- Error rate.
- Command/query duration.
- Database duration.
- AI latency.
- AI cost.
- AI failures.
- Mission generation success.
- Mission completion.
- Reflection completion.
- Memory candidate acceptance/rejection.
- Notification delivery.
- Hangfire failures.

### Health Checks

Health checks:

- API liveness.
- SQL Server connectivity.
- Hangfire storage.
- AI provider availability where safe.
- Email provider connectivity where safe.
- Storage provider connectivity if voice enabled.

### Error Handling

Use Problem Details for API errors. Do not leak stack traces or sensitive data. Expected domain failures should return stable error codes.

### Audit Logging

Audit:

- Authentication events.
- Profile changes.
- Memory creation/update/correction.
- AI domain-affecting requests.
- Notification preference changes.
- Billing/entitlement changes.
- Admin access.

Audit logs must be privacy-aware and tamper-resistant enough for operational trust.

## 11. Security Standards

### Authentication

- ASP.NET Identity.
- JWT access tokens.
- Refresh token rotation.
- Account lockout.
- Secure password policy.
- Email verification if required by product stage.

### Authorization

- Policy-based authorization.
- Resource ownership checks.
- Future tenant boundary readiness.
- Entitlement checks for paid features.

### Secrets

- No secrets in source.
- No secrets in logs.
- Use environment variables or managed secret storage.
- Rotate provider keys when compromised or exposed.

### OWASP

Required protections:

- Input validation.
- Output encoding.
- Rate limiting.
- Secure headers.
- CSRF protection if cookies are used.
- SQL injection protection through parameterization.
- File upload validation for voice.
- Authentication brute-force protection.

### Rate Limiting

Apply rate limits to:

- Authentication endpoints.
- AI endpoints.
- Mission generation.
- Coach conversation.
- Voice upload/transcription.
- Notification preference changes where abuse is possible.

### PII Handling

Sensitive data:

- Email.
- Country/native language.
- Mission responses.
- Reflections.
- Growth Memory.
- Voice recordings.
- Transcripts.

Rules:

- Classify sensitive fields.
- Redact logs.
- Minimize retention.
- Encrypt storage where required.
- Restrict admin access.

### Encryption

- TLS in transit.
- Database encryption at rest where available.
- Object storage encryption for voice.
- Application-level encryption for highly sensitive fields if required.

### Audit Logs

Security-relevant changes must produce audit records. Audit logs must include actor, action, target, timestamp, and correlation id.

### Security Headers

API/frontend hosting should set appropriate headers:

- HSTS.
- Content Security Policy.
- X-Content-Type-Options.
- Referrer-Policy.
- Frame protection.

## 12. Git Workflow

### Branch Naming

Use:

- `feature/{short-description}`
- `fix/{short-description}`
- `chore/{short-description}`
- `docs/{short-description}`
- `spike/{short-description}`

Examples:

- `feature/mission-walking-skeleton`
- `fix/reflection-validation`
- `docs/engineering-guide`

### Commit Messages

Use conventional commits:

- `feat: add mission request command`
- `fix: prevent flagged memory from context`
- `test: add architecture boundary tests`
- `docs: add engineering guide`
- `chore: configure solution build`

### Pull Request Rules

Every PR must include:

- Summary.
- Scope.
- Tests run.
- Screenshots or API examples when relevant.
- Risks.
- Migration notes if persistence changes.
- Security/privacy notes if sensitive data is touched.

### Code Review Checklist

Reviewers check:

- Product/architecture alignment.
- Module boundaries.
- Domain invariants.
- Validation.
- Authorization.
- Error handling.
- Tests.
- Logging/observability.
- Security and PII handling.
- Migration safety.
- AI audit/structured output rules where relevant.

### Merge Strategy

Use squash merge for feature branches unless release history requires preserving commits. PR title should become clean commit message.

### Release Strategy

Use trunk-based development with protected main branch. Releases are tagged. Use feature flags for incomplete or risky features.

### Versioning

Version:

- API.
- Prompt templates.
- Structured output schemas.
- Database migrations.
- Public module contracts.

## 13. Definition Of Done

A feature is done only when all relevant items are complete:

### Architecture

- Fits approved module boundaries.
- No forbidden dependencies.
- No product or UX redesign.
- Public contracts documented if added.

### Domain

- Business rules implemented in Domain.
- Invariants tested.
- Domain events raised where needed.

### Application

- Commands/queries implemented.
- Validators added.
- Authorization enforced.
- Idempotency handled where needed.
- Transactions correct.

### Infrastructure

- Persistence implemented.
- Migrations added.
- Indexes considered.
- Background jobs idempotent.
- External adapters abstracted.

### API

- Endpoint follows naming/versioning standards.
- Problem Details errors.
- Auth policies.
- OpenAPI metadata.

### Frontend

- Matches UX spec.
- Handles loading, empty, error, and success states.
- Accessible keyboard/focus behavior.
- No server-only business rules duplicated as authority.

### Tests

- Domain tests.
- Application tests.
- Integration tests where infrastructure changed.
- Architecture tests still pass.
- Contract tests updated where contracts changed.
- Critical E2E updated where flow changed.

### Documentation

- Relevant docs updated.
- ADR added for significant decision.
- Runbook updated for operational behavior if needed.

### Logging And Observability

- Structured logs added.
- Correlation id preserved.
- Metrics added for important operations.
- Audit records added for sensitive actions.

### Security And Privacy

- Authorization verified.
- PII redaction considered.
- Secrets not introduced.
- Rate limits considered.
- Data retention considered.

### Performance

- Query patterns reviewed.
- Indexes considered.
- AI token/cost impact reviewed.
- No obvious N+1 issues.

### Review

- PR reviewed by at least one engineer.
- High-risk changes reviewed by module owner or architect.
- CI passes.

## 14. Walking Skeleton Plan

Goal:

Prove the architecture before building business features.

The walking skeleton should be a thin but complete vertical slice through backend, frontend, database, auth, validation, logging, tests, and deployment pipeline.

### Walking Skeleton Scope

Build:

- Solution structure.
- Module project structure.
- SharedKernel and BuildingBlocks.
- API host.
- Configuration system.
- Serilog structured logging.
- Correlation id middleware.
- Problem Details error handling.
- Health checks.
- Swagger/OpenAPI.
- ASP.NET Identity foundation.
- JWT authentication.
- EF Core SQL Server setup.
- Per-module DbContext pattern.
- Outbox foundation.
- MediatR pipeline behaviors.
- Architecture tests.
- Minimal Angular shell.
- Auth flow placeholder.
- Today screen placeholder.
- One complete vertical slice.

### Recommended Vertical Slice

Use a non-AI, low-risk slice:

Authenticated user requests Today's Mission placeholder.

Flow:

1. User authenticates.
2. API receives `GET /api/v1/missions/today`.
3. Mission module query handler returns either no mission empty state or seeded placeholder mission.
4. Response uses standard DTO.
5. Logs include correlation id.
6. Authorization is enforced.
7. Tests cover API, application query, architecture boundary, and frontend loading/empty state.

Why this slice:

- Proves auth.
- Proves API conventions.
- Proves module wiring.
- Proves query flow.
- Proves frontend shell.
- Avoids premature AI complexity.

### Walking Skeleton Non-Goals

Do not build:

- Real mission generation.
- Real AI provider integration.
- Full onboarding.
- Full Growth Memory.
- Payment.
- Notifications.
- Voice.

### Completion Criteria

- `dotnet build` passes.
- Backend tests pass.
- Frontend build passes.
- Architecture tests enforce dependencies.
- API can run locally.
- Angular shell can call authenticated endpoint.
- Health checks work.
- Swagger available.
- Logs are structured.
- CI runs build and tests.

## 15. Development Roadmap

### Sprint 0: Project Foundation

Goal:

Create the skeleton and engineering guardrails.

Deliverables:

- Solution and project structure.
- CI pipeline.
- Coding analyzers/formatting.
- SharedKernel.
- BuildingBlocks.
- API host.
- Angular shell.
- Health checks.
- Serilog.
- Problem Details.
- Swagger.
- Architecture tests.

Dependencies:

- None.

Priority:

Highest. Without this, every later sprint creates inconsistency.

### Sprint 1: Identity Module

Goal:

Enable secure individual accounts.

Deliverables:

- ASP.NET Identity integration.
- Register/login/logout/refresh.
- JWT.
- Current user context.
- Auth API contracts.
- Basic Angular auth flow.
- Audit auth events.

Dependencies:

- Sprint 0.

### Sprint 2: Journey And Profile Foundation

Goal:

Support onboarding start, active Journey, and user profile shell.

Deliverables:

- Profile module skeleton.
- Journey module skeleton.
- Onboarding state.
- Journey catalog with Professional English Communication.
- Start Journey.
- Store basic profile/preferences.
- Baseline sample placeholder.

Dependencies:

- Identity.

### Sprint 3: Mission Module

Goal:

Implement Today's Mission lifecycle without real AI generation first.

Deliverables:

- Mission aggregate.
- Today's Mission endpoint.
- Mission start.
- Submit response.
- Complete/skip/rate mission.
- Mission events.
- Mission read model.
- Frontend Today and mission activity flow foundation.

Dependencies:

- Journey/Profile.

### Sprint 4: Reflection And Growth Memory Foundation

Goal:

Capture reflection and create evidence-based memory infrastructure.

Deliverables:

- Reflection module.
- Submit reflection.
- Growth Memory aggregate.
- Memory evidence model.
- Memory candidate workflow foundation.
- Flag memory.
- Memory overview read model.

Dependencies:

- Mission.

### Sprint 5: AI Coach Foundation

Goal:

Introduce AI safely through isolated AI module.

Deliverables:

- AI module skeleton.
- Fake provider for tests/local.
- Provider abstraction.
- Prompt template registry.
- Structured output validation.
- AI audit.
- Cost ledger foundation.
- Mission feedback AI operation.
- Memory candidate proposal operation.

Dependencies:

- Mission, Reflection, Memory.

### Sprint 6: Real Mission Generation And Progress

Goal:

Use AI and memory to generate missions and show credible progress.

Deliverables:

- Mission generation request flow.
- AI context builder.
- Memory retrieval for context.
- Progress module foundation.
- Confidence trend.
- Scenario readiness placeholder.
- Transformation moment model.

Dependencies:

- AI, Memory, Mission.

### Sprint 7: Weekly Review And Notifications

Goal:

Close the coaching loop and support conservative return prompts.

Deliverables:

- Weekly review generation.
- Notification preferences.
- Email/in-app notification foundation.
- Hangfire scheduling.
- Notification quiet policies.
- In-app notification feed.

Dependencies:

- Progress, Mission, Reflection.

### Sprint 8: Analytics, Audit, Hardening

Goal:

Prepare for private beta and production learning.

Deliverables:

- Product event tracking.
- AI cost dashboards/query views.
- Audit views for admin/operator use.
- Security review.
- Privacy review.
- Performance pass.
- Retention metrics instrumentation.
- Operational runbooks.

Dependencies:

- All previous sprints.

## Distinguished Engineer Review

### Strong Decisions

- Modular monolith is the right default for early SaaS with serious domain complexity.
- Architecture tests should be added in Sprint 0, not after boundaries decay.
- AI isolation is non-negotiable and correctly emphasized.
- Walking skeleton avoids the trap of building fake product depth before proving wiring.
- Definition of Done includes production concerns early.

### Weak Decisions To Watch

- Too many modules too early can slow delivery if implemented ceremonially.
- Generic repository patterns can hide important query needs.
- Strict boundaries can become bureaucracy if every small read requires excessive ceremony.
- Prompt versioning can be skipped under deadline pressure unless enforced.
- E2E tests can become brittle if overused.

### Suggested Simplifications

- Start with module skeletons but implement only active vertical slices.
- Keep SharedKernel extremely small.
- Use repositories only for aggregate roots; use read services for complex reads.
- Use fake AI provider first to prove contracts before spending time on provider details.
- Delay browser push notifications until email/in-app value is proven.
- Delay billing implementation until entitlement seams are ready and product timing demands it.

### Maintenance Risks

- SharedKernel becoming a dumping ground.
- Application handlers accumulating business rules.
- AI prompts becoming invisible production logic.
- Growth Memory becoming untrusted if correction workflow is weak.
- Eventual consistency creating confusing pending states.
- Logs leaking sensitive mission/reflection content.

### Engineering Leadership Rules

- Boundary violations should block PRs.
- Untested domain rules should block PRs.
- Unversioned prompt behavior changes should block PRs.
- Sensitive logging should block PRs.
- Features that bypass Growth Memory evidence rules should block PRs.

## Guide Approval Criteria

This Engineering Guide is ready when:

- Engineering agrees to enforce module boundaries.
- Sprint 0 and walking skeleton scope are accepted.
- AI development rules are treated as mandatory.
- Definition of Done is accepted by product and engineering.
- Git workflow and review rules are adopted.
- Architecture tests are required before feature development begins.
