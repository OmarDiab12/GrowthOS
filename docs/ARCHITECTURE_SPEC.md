# GrowthOS Architecture Specification

## Status

Source of truth:

- Vision
- Product Discovery
- Product Requirements Document
- UX Specification

Product: GrowthOS

MVP Journey: Professional English Communication

Implementation: Not started

Technology mandate:

- ASP.NET Core 8
- Modular Monolith
- Clean Architecture
- Domain-Driven Design
- CQRS with MediatR
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT
- SignalR
- Hangfire
- FluentValidation
- Serilog
- Angular standalone components, Signals, TypeScript, Tailwind CSS

## Architecture Thesis

GrowthOS should be built as a modular monolith with strict module boundaries, independent database schemas per module, and event-driven collaboration inside the process. The architecture should optimize for fast product learning while preserving future extraction paths for high-scale modules such as AI orchestration, notifications, and analytics.

The central domain is not "English learning." The central domain is growth coaching:

Journey -> Goal -> Mission -> Practice -> Reflection -> Analysis -> Growth Memory -> Progress -> Next Mission

AI is a capability, not the domain owner. The business domain owns coaching concepts and invariants. The AI module owns provider access, prompt orchestration, structured outputs, model audit, token/cost control, and safety. Growth Memory is a first-class domain because it is the strategic advantage of the product.

## Architectural Goals

- Keep GrowthOS mission-first and Journey-agnostic.
- Prevent AI concerns from leaking into business modules.
- Make Growth Memory evidence-based, auditable, and correctable.
- Support B2C MVP without blocking future B2B organizations.
- Enable independent module extraction later.
- Support reliable background AI analysis and mission generation.
- Keep data ownership clear through schema-per-module design.
- Make observability, auditability, and cost tracking first-class.

## 1. Bounded Contexts

### Identity And Access

Why it exists:

Owns authentication, user identity, credentials, JWT issuance, roles, and future organization membership.

Ownership:

Security and platform team.

Boundaries:

Owns account identity but not coaching profile, goals, missions, or personal growth memory.

Responsibilities:

- User registration and sign-in.
- Password and external login support.
- JWT issuance and refresh.
- Role and permission claims.
- Future tenant and organization membership foundation.

Dependencies:

- Uses ASP.NET Identity.
- Publishes `UserRegistered`.
- Consumed by all modules through authenticated user id, never direct Identity tables.

### User Profile And Onboarding

Why it exists:

Captures the user's initial coaching context and ongoing preferences without owning growth insights.

Ownership:

Product experience team.

Boundaries:

Owns stable user-provided facts and preferences. Does not own inferred weaknesses or memory.

Responsibilities:

- Onboarding flow state.
- Role, experience level, target role, preferred practice time.
- Native language/country context where voluntarily provided.
- User practice preferences.
- Baseline sample metadata.

Dependencies:

- Depends on Identity user id.
- Publishes `OnboardingCompleted`, `BaselineSampleSubmitted`, `PracticePreferencesUpdated`.
- Consumed by Coaching, AI, Notifications, and Growth Memory via contracts/events.

### Journey Management

Why it exists:

Keeps GrowthOS extensible beyond Professional English Communication.

Ownership:

Core product platform team.

Boundaries:

Owns Journey definitions and user Journey enrollment. Does not own mission execution.

Responsibilities:

- Journey catalog.
- User Journey lifecycle.
- Journey-specific configuration.
- Goal categories and scenario taxonomies.
- Future multi-Journey support.

Dependencies:

- Publishes `JourneyStarted`, `JourneyPaused`, `JourneyCompleted`.
- Consumed by Goals, Missions, Memory, Progress.

### Goals

Why it exists:

Represents what transformation the user wants and gives missions a direction.

Ownership:

Coaching domain team.

Boundaries:

Owns user goals and target scenarios. Does not own daily mission planning details.

Responsibilities:

- Goal creation and refinement.
- Target scenario selection.
- Goal status and completion.
- Interview date or deadline context.

Dependencies:

- Depends on Journey enrollment.
- Publishes `GoalDefined`, `GoalUpdated`, `GoalCompleted`.
- Consumed by Mission Planning, AI Context Builder, Progress, Notifications.

### Mission Planning And Execution

Why it exists:

Owns Today's Mission, mission state, activities, responses, feedback attachment, and completion.

Ownership:

Core coaching team.

Boundaries:

Owns mission lifecycle and mission activity records. Does not own AI provider calls or long-term memory storage.

Responsibilities:

- Mission generation requests.
- Mission plan persistence.
- Mission activity lifecycle.
- Busy-day mission variants.
- Mission response capture.
- Mission completion/skip/abandon.
- Mission relevance and difficulty feedback.

Dependencies:

- Requests AI outputs through AI module contracts.
- Reads relevant profile/memory summaries through application contracts, not direct tables.
- Publishes `MissionCreated`, `MissionStarted`, `MissionResponseSubmitted`, `MissionCompleted`, `MissionSkipped`, `MissionRated`.

### Reflection

Why it exists:

Captures subjective signals that tune coaching difficulty and confidence tracking.

Ownership:

Coaching domain team.

Boundaries:

Owns reflections attached to missions. Does not infer long-term memory directly.

Responsibilities:

- Difficulty rating.
- Confidence rating.
- Usefulness rating.
- Frustration/motivation signal.
- Optional free-text reflection.

Dependencies:

- Depends on completed mission.
- Publishes `ReflectionSubmitted`.
- Consumed by Growth Memory, Progress, AI Analysis, Notifications.

### Growth Memory

Why it exists:

Stores evidence-based, auditable, correctable long-term coaching memory.

Ownership:

Core intelligence team.

Boundaries:

Owns memory items, evidence links, confidence, correction workflow, supersession, expiry, and retrieval. Does not own raw mission execution or provider prompts.

Responsibilities:

- Memory creation from approved candidates.
- Confidence scoring.
- Evidence tracking.
- User-visible memory summary.
- Correction and flagging.
- Memory retrieval for AI context.
- Memory lifecycle and expiry.

Dependencies:

- Consumes mission, reflection, onboarding, and AI analysis events.
- Publishes `GrowthMemoryCreated`, `GrowthMemoryUpdated`, `GrowthMemoryCorrected`, `GrowthMemorySuperseded`, `GrowthMemoryExpired`.
- Supplies memory context to AI Context Builder through public application contracts.

### AI Orchestration

Why it exists:

Isolates all AI provider, prompt, structured output, safety, audit, token, retry, failover, and cost concerns.

Ownership:

AI platform team.

Boundaries:

Owns AI execution mechanics. Does not own domain decisions such as whether a mission is complete or whether a memory should be accepted.

Responsibilities:

- Provider abstraction.
- Prompt templates and versions.
- Structured output schemas.
- Context building.
- Conversation summarization.
- Token optimization.
- Rate limiting.
- Retry and failover.
- Hallucination protection.
- Cost tracking.
- AI audit trail.

Dependencies:

- Consumes public context from domain modules.
- Returns typed outputs to application services.
- Publishes `AiRequestCompleted`, `AiRequestFailed`, `AiCostRecorded`, `AiStructuredOutputRejected`.

### Progress And Insights

Why it exists:

Shows transformation as a story without becoming a generic analytics dashboard.

Ownership:

Product intelligence team.

Boundaries:

Owns progress projections, scenario readiness, milestones, weekly reviews, and transformation moments. Does not own source mission or memory facts.

Responsibilities:

- Scenario readiness views.
- Confidence trends.
- Weekly review generation.
- Milestone detection.
- Before-and-after comparisons.
- Progress read models.

Dependencies:

- Consumes events from Missions, Reflections, Memory, Goals.
- Requests weekly summary from AI module.
- Publishes `ProgressUpdated`, `WeeklyReviewGenerated`, `AchievementUnlocked`.

### Notifications

Why it exists:

Sends conservative, personal reminders without polluting coaching modules with delivery mechanics.

Ownership:

Engagement platform team.

Boundaries:

Owns notification preferences, requests, scheduling, templates, and delivery status. Does not decide core coaching strategy.

Responsibilities:

- Notification preferences.
- Email, in-app, and future browser push.
- Delivery scheduling.
- Rate limits and quiet rules.
- Personal notification rendering.

Dependencies:

- Consumes `NotificationRequested`, mission completion, habit, and interview events.
- Uses Hangfire for scheduling.
- Uses email provider and SignalR/in-app channels.

### Billing And Subscription

Why it exists:

Supports B2C monetization without coupling payment state into coaching domain.

Ownership:

Revenue platform team.

Boundaries:

Owns plans, subscriptions, invoices, entitlements. Does not own user identity or mission rules.

Responsibilities:

- Trial and subscription status.
- Entitlement checks.
- Payment provider integration later.
- Billing events.

Dependencies:

- Consumed by application authorization policies.
- Publishes `SubscriptionStarted`, `SubscriptionCanceled`, `EntitlementChanged`.

### Observability And Audit

Why it exists:

Supports production operations, AI auditability, privacy auditing, and business metric learning.

Ownership:

Platform team.

Boundaries:

Owns technical logs, audit trails, metrics, and telemetry. Domain modules own their own business events.

Responsibilities:

- Structured logging.
- Audit log storage.
- Product event stream.
- AI execution audit.
- Cost metrics.
- Operational dashboards.

Dependencies:

- Receives events and logs from all modules.
- Must not leak sensitive raw reflections or recordings into logs.

## 2. Modules

Each module follows Clean Architecture:

- Domain: aggregates, entities, value objects, domain events, domain services, policies, specifications.
- Application: commands, queries, handlers, validators, DTOs, mappings, authorization, transactions.
- Infrastructure: EF Core mappings, repositories, external services, background jobs, module integrations.
- Presentation: ASP.NET Core endpoints/controllers, request/response contracts, SignalR hubs where needed.
- Database Schema: one SQL Server schema per module.

### Identity Module

Database schema:

`identity`

Aggregates:

- `UserAccount`
- `RefreshSession`

Entities:

- `ExternalLogin`
- `UserRoleAssignment`

Value Objects:

- `EmailAddress`
- `UserId`
- `JwtTokenId`

Domain Services:

- `TokenPolicyService`
- `UserRegistrationPolicy`

Policies:

- Password policy.
- Account lockout policy.
- Token lifetime policy.

Repositories:

- `IUserAccountRepository`
- `IRefreshSessionRepository`

Specifications:

- `UserByEmailSpecification`
- `ActiveRefreshSessionSpecification`

Events:

- `UserRegistered`
- `UserSignedIn`
- `RefreshTokenRevoked`

Public Contracts:

- Current user id.
- Authentication state.
- Role and entitlement claims.

Internal Services:

- JWT issuer.
- Password reset service.
- Refresh token service.

### User Profile Module

Database schema:

`profile`

Aggregates:

- `UserProfile`
- `OnboardingSession`

Entities:

- `PracticePreference`
- `BaselineSample`

Value Objects:

- `ProfessionalRole`
- `ExperienceLevel`
- `CountryCode`
- `NativeLanguage`
- `PracticeTimeWindow`
- `ConfidenceRating`

Domain Services:

- `OnboardingCompletionPolicy`
- `BaselineSamplePolicy`

Factories:

- `UserProfileFactory`
- `OnboardingSessionFactory`

Policies:

- Minimum onboarding data policy.
- Optional sensitive-data policy.

Repositories:

- `IUserProfileRepository`
- `IOnboardingSessionRepository`

Specifications:

- `IncompleteOnboardingSpecification`
- `ProfileReadyForMissionSpecification`

Events:

- `OnboardingStarted`
- `OnboardingCompleted`
- `BaselineSampleSubmitted`
- `PracticePreferencesUpdated`

Public Contracts:

- Profile summary for coaching.
- Practice preferences.
- Baseline sample metadata.

Internal Services:

- Onboarding progress service.
- Profile summary projector.

### Journey Module

Database schema:

`journey`

Aggregates:

- `JourneyDefinition`
- `UserJourney`

Entities:

- `JourneyScenario`
- `JourneyCapability`
- `JourneyMilestoneDefinition`

Value Objects:

- `JourneyId`
- `JourneySlug`
- `JourneyStatus`
- `ScenarioType`

Domain Services:

- `JourneyEligibilityService`
- `JourneyActivationService`

Factories:

- `UserJourneyFactory`

Policies:

- One active MVP Journey policy.
- Future multi-Journey activation policy.

Repositories:

- `IJourneyDefinitionRepository`
- `IUserJourneyRepository`

Specifications:

- `ActiveUserJourneySpecification`
- `AvailableJourneySpecification`

Events:

- `JourneyStarted`
- `JourneyPaused`
- `JourneyResumed`
- `JourneyCompleted`

Public Contracts:

- Active Journey.
- Journey scenario taxonomy.
- Journey configuration.

Internal Services:

- Journey catalog service.

### Goals Module

Database schema:

`goals`

Aggregates:

- `GrowthGoal`

Entities:

- `TargetScenario`
- `GoalMilestone`

Value Objects:

- `GoalId`
- `GoalStatement`
- `TargetRole`
- `Deadline`
- `GoalStatus`
- `ScenarioReadinessTarget`

Domain Services:

- `GoalPrioritizationService`
- `GoalCompletionEvaluator`

Factories:

- `GrowthGoalFactory`

Policies:

- Active goal policy.
- Goal relevance policy.

Repositories:

- `IGrowthGoalRepository`

Specifications:

- `ActiveGoalsForJourneySpecification`
- `GoalsWithUpcomingDeadlineSpecification`

Events:

- `GoalDefined`
- `GoalUpdated`
- `GoalCompleted`
- `GoalArchived`

Public Contracts:

- Active goal summary.
- Target scenario summary.
- Upcoming deadline context.

Internal Services:

- Goal recommendation projector.

### Mission Module

Database schema:

`mission`

Aggregates:

- `Mission`
- `MissionGenerationRequest`

Entities:

- `MissionActivity`
- `MissionResponse`
- `MissionFeedback`
- `MissionAdjustment`
- `MissionRating`

Value Objects:

- `MissionId`
- `MissionObjective`
- `MissionDifficulty`
- `MissionDuration`
- `MissionScenario`
- `ActivityType`
- `ResponseMode`
- `MissionStatus`
- `MissionRationale`

Domain Services:

- `MissionLifecycleService`
- `MissionAdaptationService`
- `MissionCompletionEvaluator`

Factories:

- `MissionFactory`
- `BusyDayMissionFactory`

Policies:

- One primary mission per day policy.
- Mission regeneration with reason policy.
- Busy-day variant policy.
- Mission completion policy.

Repositories:

- `IMissionRepository`
- `IMissionGenerationRequestRepository`

Specifications:

- `TodaysMissionSpecification`
- `IncompleteMissionSpecification`
- `MissionReadyForAnalysisSpecification`

Events:

- `MissionGenerationRequested`
- `MissionCreated`
- `MissionStarted`
- `MissionResponseSubmitted`
- `MissionFeedbackAttached`
- `MissionCompleted`
- `MissionSkipped`
- `MissionAbandoned`
- `MissionRated`

Public Contracts:

- Today's Mission.
- Mission history summary.
- Mission evidence references.
- Mission feedback summary.

Internal Services:

- Mission read model projector.
- Mission generation coordinator.

### Reflection Module

Database schema:

`reflection`

Aggregates:

- `MissionReflection`

Entities:

- `ReflectionAnswer`

Value Objects:

- `ReflectionId`
- `DifficultyRating`
- `ConfidenceRating`
- `UsefulnessRating`
- `MotivationSignal`
- `FreeTextReflection`

Domain Services:

- `ReflectionCompletionPolicy`

Factories:

- `MissionReflectionFactory`

Policies:

- One reflection per completed mission policy.
- Optional free-text policy.

Repositories:

- `IMissionReflectionRepository`

Specifications:

- `ReflectionForMissionSpecification`
- `RecentReflectionsForJourneySpecification`

Events:

- `ReflectionSubmitted`

Public Contracts:

- Reflection summary.
- Confidence trend input.

Internal Services:

- Reflection signal projector.

### Growth Memory Module

Database schema:

`memory`

Aggregates:

- `GrowthMemoryItem`
- `MemoryCorrectionRequest`
- `MemoryEvidenceBundle`

Entities:

- `MemoryEvidence`
- `MemoryRevision`
- `MemoryReference`
- `MemoryTag`

Value Objects:

- `MemoryId`
- `MemoryType`
- `MemoryStatement`
- `MemoryConfidence`
- `EvidenceSource`
- `EvidenceStrength`
- `MemoryStatus`
- `CorrectionReason`
- `JourneyScope`
- `MemoryVisibility`

Domain Services:

- `MemoryConfidenceService`
- `MemoryAcceptanceService`
- `MemorySupersessionService`
- `MemoryRetrievalService`
- `MemoryPrivacyService`

Factories:

- `GrowthMemoryFactory`
- `MemoryEvidenceFactory`

Policies:

- Evidence-required policy.
- Low-confidence quarantine policy.
- User-flag correction policy.
- Sensitive-memory visibility policy.
- Memory expiry policy.

Repositories:

- `IGrowthMemoryRepository`
- `IMemoryCorrectionRepository`

Specifications:

- `ActiveMemoriesForContextSpecification`
- `MemoriesByTypeSpecification`
- `LowConfidenceMemoriesSpecification`
- `FlaggedMemoriesSpecification`
- `ExpiredMemoryCandidatesSpecification`

Events:

- `MemoryCandidateProposed`
- `GrowthMemoryCreated`
- `GrowthMemoryUpdated`
- `GrowthMemorySuperseded`
- `GrowthMemoryCorrected`
- `GrowthMemoryFlagged`
- `GrowthMemoryExpired`
- `GrowthMemoryReferenced`

Public Contracts:

- Coaching memory context.
- User-visible memory view.
- Memory correction submission.
- Evidence summary.

Internal Services:

- Memory candidate processor.
- Memory confidence recalculator.
- Memory context projector.

### AI Module

Database schema:

`ai`

Aggregates:

- `AiRequest`
- `PromptTemplate`
- `ConversationThread`
- `StructuredOutputDefinition`
- `AiCostLedgerEntry`

Entities:

- `AiMessage`
- `PromptVersion`
- `AiProviderAttempt`
- `StructuredOutputValidation`
- `ConversationSummary`
- `AiSafetyFinding`

Value Objects:

- `AiRequestId`
- `PromptKey`
- `PromptVersionNumber`
- `ModelName`
- `ProviderName`
- `TokenUsage`
- `CostAmount`
- `OutputSchemaName`
- `AiOperationType`

Domain Services:

- `PromptSelectionService`
- `AiContextBuilder`
- `StructuredOutputValidator`
- `ProviderFailoverService`
- `TokenBudgetService`
- `AiSafetyService`
- `AiCostCalculator`

Factories:

- `AiRequestFactory`
- `PromptExecutionPlanFactory`

Policies:

- Provider retry policy.
- Rate limit policy.
- Token budget policy.
- Structured output rejection policy.
- Audit retention policy.
- Safety guardrail policy.

Repositories:

- `IAiRequestRepository`
- `IPromptTemplateRepository`
- `IConversationThreadRepository`
- `IAiCostLedgerRepository`

Specifications:

- `AiRequestsByUserSpecification`
- `PromptVersionByOperationSpecification`
- `FailedAiRequestsSpecification`
- `HighCostOperationSpecification`

Events:

- `AiRequestSubmitted`
- `AiRequestCompleted`
- `AiRequestFailed`
- `AiStructuredOutputRejected`
- `AiCostRecorded`
- `ConversationSummarized`

Public Contracts:

- Generate mission plan.
- Analyze mission response.
- Generate feedback.
- Propose memory candidates.
- Generate weekly review.
- Continue contextual coach conversation.
- Transcribe or process voice if voice is enabled.

Internal Services:

- Provider clients.
- Prompt renderer.
- Context compactor.
- Output schema registry.
- AI audit writer.

### Progress Module

Database schema:

`progress`

Aggregates:

- `ProgressTimeline`
- `WeeklyReview`
- `Achievement`
- `ScenarioReadiness`

Entities:

- `ProgressMoment`
- `ProgressMetricSnapshot`
- `WeeklyRecommendation`

Value Objects:

- `ReadinessScore`
- `ProgressMetricType`
- `ReviewPeriod`
- `AchievementType`
- `TransformationMoment`

Domain Services:

- `ProgressProjectionService`
- `WeeklyReviewPolicy`
- `AchievementDetectionService`
- `ScenarioReadinessService`

Factories:

- `WeeklyReviewFactory`
- `ProgressMomentFactory`

Policies:

- Evidence-backed milestone policy.
- Weekly review eligibility policy.
- No-fake-progress policy.

Repositories:

- `IProgressTimelineRepository`
- `IWeeklyReviewRepository`
- `IAchievementRepository`

Specifications:

- `WeeklyReviewEligibilitySpecification`
- `RecentProgressMomentsSpecification`
- `ScenarioReadinessForJourneySpecification`

Events:

- `ProgressUpdated`
- `WeeklyReviewRequested`
- `WeeklyReviewGenerated`
- `AchievementUnlocked`
- `TransformationMomentCreated`

Public Contracts:

- Progress story view.
- Weekly review view.
- Scenario readiness summary.

Internal Services:

- Progress read model projector.
- Weekly review coordinator.

### Notifications Module

Database schema:

`notifications`

Aggregates:

- `NotificationPreference`
- `NotificationRequest`
- `NotificationDelivery`

Entities:

- `NotificationTemplate`
- `NotificationSchedule`

Value Objects:

- `NotificationChannel`
- `NotificationPurpose`
- `DeliveryStatus`
- `QuietWindow`
- `NotificationPersonalizationContext`

Domain Services:

- `NotificationEligibilityService`
- `NotificationQuietPolicy`
- `NotificationPersonalizationService`

Factories:

- `NotificationRequestFactory`

Policies:

- Max one proactive reminder per day.
- No guilt-based copy.
- Channel permission policy.
- Upcoming interview exception policy.

Repositories:

- `INotificationPreferenceRepository`
- `INotificationRequestRepository`
- `INotificationDeliveryRepository`

Specifications:

- `PendingNotificationDeliveriesSpecification`
- `UserNotificationPreferencesSpecification`
- `RecentlyDismissedReminderSpecification`

Events:

- `NotificationRequested`
- `NotificationScheduled`
- `NotificationDelivered`
- `NotificationFailed`
- `NotificationDismissed`

Public Contracts:

- Notification preferences.
- Request notification.
- In-app notification feed.

Internal Services:

- Email sender.
- In-app SignalR publisher.
- Hangfire scheduler.

### Billing Module

Database schema:

`billing`

Aggregates:

- `Subscription`
- `Plan`
- `Entitlement`

Entities:

- `Invoice`
- `PaymentProviderCustomer`

Value Objects:

- `PlanCode`
- `BillingPeriod`
- `SubscriptionStatus`
- `EntitlementKey`

Domain Services:

- `EntitlementPolicyService`
- `TrialEligibilityService`

Factories:

- `SubscriptionFactory`

Policies:

- Trial policy.
- Entitlement access policy.

Repositories:

- `ISubscriptionRepository`
- `IPlanRepository`
- `IEntitlementRepository`

Specifications:

- `ActiveSubscriptionSpecification`
- `UserEntitlementSpecification`

Events:

- `SubscriptionStarted`
- `SubscriptionCanceled`
- `SubscriptionExpired`
- `EntitlementChanged`

Public Contracts:

- Entitlement check.
- Subscription summary.

Internal Services:

- Payment provider adapter.
- Billing webhook processor.

### Analytics And Audit Module

Database schema:

`audit`

Aggregates:

- `AuditRecord`
- `ProductEvent`
- `OperationalMetric`

Entities:

- `AuditActor`
- `AuditSubject`
- `AuditMetadata`

Value Objects:

- `AuditAction`
- `AuditSeverity`
- `CorrelationId`
- `CausationId`

Domain Services:

- `AuditRedactionService`
- `TelemetryClassificationService`

Repositories:

- `IAuditRecordRepository`
- `IProductEventRepository`

Events:

- Consumes cross-module events for audit projection.

Public Contracts:

- Append audit record.
- Track product event.

Internal Services:

- Serilog sink configuration.
- Metrics exporter.
- Privacy-safe log enricher.

## 3. Domain Model

### Core Aggregates And Roots

`UserAccount`:

- Root for authentication identity.
- Invariant: email identity must be unique.
- Lifecycle: registered -> verified -> active/locked/deleted.

`UserProfile`:

- Root for stable profile and preferences.
- Invariant: belongs to one user; user-provided facts remain distinct from inferred memory.
- Lifecycle: created -> onboarding incomplete -> onboarding complete -> active.

`UserJourney`:

- Root for a user's participation in a Journey.
- Invariant: MVP allows one active Journey; future policies may allow many.
- Lifecycle: started -> active -> paused/completed.

`GrowthGoal`:

- Root for goal and target scenarios.
- Invariant: goal must belong to active Journey; active goal must have at least one target scenario.
- Lifecycle: defined -> active -> updated -> completed/archived.

`Mission`:

- Root for mission plan, activities, responses, feedback, and status.
- Invariant: mission status transitions must be valid; completed mission requires required activities and reflection eligibility.
- Lifecycle: planned -> started -> in progress -> completed/skipped/abandoned.

`MissionReflection`:

- Root for reflection attached to mission.
- Invariant: one reflection per mission; ratings must be within allowed range.
- Lifecycle: created -> submitted.

`GrowthMemoryItem`:

- Root for evidence-based memory.
- Invariant: active memory must have evidence or accepted user-provided source; AI inference cannot be stored as fact; confidence must be bounded.
- Lifecycle: candidate -> active -> updated -> superseded/corrected/expired/archived.

`AiRequest`:

- Root for AI execution audit.
- Invariant: provider attempt, prompt version, operation type, token usage, and output validation status must be recorded.
- Lifecycle: submitted -> running -> completed/failed/rejected.

`WeeklyReview`:

- Root for weekly coaching review.
- Invariant: generated only when enough evidence exists or marked as limited-evidence review.
- Lifecycle: requested -> generated -> viewed -> accepted.

`NotificationRequest`:

- Root for reminder lifecycle.
- Invariant: cannot schedule if preference or quiet policy blocks it.
- Lifecycle: requested -> scheduled -> delivered/failed/dismissed.

### Entities

Entities have identity within an aggregate:

- `MissionActivity`
- `MissionResponse`
- `MissionFeedback`
- `ReflectionAnswer`
- `MemoryEvidence`
- `MemoryRevision`
- `AiProviderAttempt`
- `PromptVersion`
- `ConversationSummary`
- `ProgressMoment`
- `WeeklyRecommendation`
- `NotificationDelivery`

### Value Objects

Value objects must be immutable and validate themselves:

- `EmailAddress`
- `UserId`
- `JourneyId`
- `GoalStatement`
- `MissionDifficulty`
- `MissionDuration`
- `ConfidenceRating`
- `DifficultyRating`
- `MemoryConfidence`
- `EvidenceSource`
- `ReadinessScore`
- `TokenUsage`
- `CostAmount`
- `PromptKey`
- `CorrelationId`

### Domain Services

Use domain services only when behavior does not naturally belong to one aggregate:

- `MissionAdaptationService`: chooses adaptation constraints from history and profile summaries.
- `MemoryConfidenceService`: calculates confidence based on evidence count, source reliability, recency, and contradiction.
- `MemoryAcceptanceService`: decides whether memory candidate may become active.
- `ScenarioReadinessService`: evaluates readiness from mission outcomes, confidence, and memory patterns.
- `NotificationEligibilityService`: applies channel preferences and quiet rules.
- `GoalCompletionEvaluator`: determines whether goal completion evidence is sufficient.

### Factories

Factories create valid aggregate initial states:

- `MissionFactory`
- `BusyDayMissionFactory`
- `GrowthMemoryFactory`
- `WeeklyReviewFactory`
- `UserProfileFactory`
- `GrowthGoalFactory`

### Policies

Policies encode business rules that must be testable:

- One primary mission per user per day.
- Mission regeneration requires user reason or system failure.
- AI-inferred memory requires evidence and confidence threshold.
- User-flagged memory cannot be used as high-confidence context.
- Weekly review requires enough activity or must be labeled limited evidence.
- No proactive reminder after mission completion that day.
- No more than one proactive reminder per day in MVP.

### Specifications

Specifications support query intent without leaking persistence:

- `TodaysMissionSpecification`
- `ActiveMemoriesForContextSpecification`
- `WeeklyReviewEligibilitySpecification`
- `GoalsWithUpcomingDeadlineSpecification`
- `MissionReadyForAnalysisSpecification`
- `RecentlyDismissedReminderSpecification`

### Business Rules And Invariants

- GrowthOS must not create unsupported progress claims.
- AI inference is never equivalent to user-provided fact.
- Every active memory must have evidence or user-provided source.
- Every mission rationale must be explainable.
- Mission completion and performance quality are different facts.
- Users can flag incorrect memories.
- Submitted mission responses must not be lost during AI failure.
- Voice, if enabled, must have text fallback and explicit consent.

### Relationships

- UserAccount has one UserProfile.
- UserProfile has many OnboardingSessions and BaselineSamples.
- UserAccount has many UserJourneys over time.
- UserJourney has many GrowthGoals.
- UserJourney has many Missions.
- Mission has many MissionActivities.
- MissionActivity has zero or more MissionResponses.
- Mission has zero or one MissionReflection.
- GrowthMemoryItem references evidence from missions, reflections, onboarding, profile, or user correction.
- Progress projections reference source evidence but do not own it.

## 4. Domain Events

Events are immutable facts published after successful transaction commit through an outbox-backed dispatcher. Inside the modular monolith, modules subscribe in-process through MediatR notification handlers. The outbox keeps future broker extraction possible.

### Core Events

`UserRegistered`

- Publisher: Identity.
- Subscribers: Profile, Audit.
- Payload: user id, email hash, occurred at.
- Purpose: initialize profile shell and audit account creation.

`OnboardingCompleted`

- Publisher: Profile.
- Subscribers: Journey, Goals, Mission, AI, Audit.
- Payload: user id, profile id, selected Journey, baseline sample id, occurred at.
- Purpose: activate first Journey and prepare first mission.

`BaselineSampleSubmitted`

- Publisher: Profile.
- Subscribers: AI, Memory, Progress.
- Payload: user id, sample id, response mode, Journey id, occurred at.
- Purpose: create first evidence point.

`JourneyStarted`

- Publisher: Journey.
- Subscribers: Goals, Mission, Progress, Memory.
- Payload: user id, Journey id, Journey slug, occurred at.
- Purpose: establish active growth track.

`GoalDefined`

- Publisher: Goals.
- Subscribers: Mission, AI, Notifications, Progress.
- Payload: goal id, user id, Journey id, target scenarios, deadline, occurred at.
- Purpose: steer mission planning.

`MissionGenerationRequested`

- Publisher: Mission.
- Subscribers: AI, Audit.
- Payload: request id, user id, Journey id, reason, target date, occurred at.
- Purpose: request AI-generated mission plan.

`MissionCreated`

- Publisher: Mission.
- Subscribers: Notifications, Progress, Audit.
- Payload: mission id, user id, Journey id, difficulty, duration, scenario, occurred at.
- Purpose: mission is available.

`MissionStarted`

- Publisher: Mission.
- Subscribers: Progress, Audit.
- Payload: mission id, user id, started at.
- Purpose: mark engagement.

`MissionResponseSubmitted`

- Publisher: Mission.
- Subscribers: AI, Memory, Progress, Audit.
- Payload: mission id, activity id, response id, user id, response mode, occurred at.
- Purpose: trigger feedback or analysis.

`MissionCompleted`

- Publisher: Mission.
- Subscribers: Reflection, AI, Memory, Progress, Notifications.
- Payload: mission id, user id, Journey id, completion quality metadata, occurred at.
- Purpose: trigger reflection eligibility, analysis, progress update, notification suppression.

`MissionSkipped`

- Publisher: Mission.
- Subscribers: Progress, Notifications, Memory.
- Payload: mission id, user id, reason, occurred at.
- Purpose: adapt future mission planning.

`ReflectionSubmitted`

- Publisher: Reflection.
- Subscribers: AI, Memory, Progress, Notifications.
- Payload: reflection id, mission id, ratings, occurred at.
- Purpose: update confidence and motivation signals.

`AiRequestCompleted`

- Publisher: AI.
- Subscribers: requesting module, Audit, Analytics.
- Payload: request id, operation type, prompt version, provider, output reference, token usage, cost, occurred at.
- Purpose: complete asynchronous AI operation and record costs.

`AiStructuredOutputRejected`

- Publisher: AI.
- Subscribers: Audit, requesting module.
- Payload: request id, schema name, validation errors, occurred at.
- Purpose: prevent unsafe or malformed AI output from entering domain state.

`MemoryCandidateProposed`

- Publisher: AI or Memory candidate processor.
- Subscribers: Growth Memory.
- Payload: candidate id, user id, Journey id, memory type, statement, evidence references, confidence proposal, occurred at.
- Purpose: evaluate potential memory.

`GrowthMemoryCreated`

- Publisher: Growth Memory.
- Subscribers: Mission, Progress, AI, Audit.
- Payload: memory id, user id, Journey id, type, confidence, occurred at.
- Purpose: make new memory available for coaching.

`GrowthMemoryUpdated`

- Publisher: Growth Memory.
- Subscribers: Mission, Progress, AI.
- Payload: memory id, revision id, confidence, changed fields, occurred at.
- Purpose: update coaching context.

`GrowthMemoryCorrected`

- Publisher: Growth Memory.
- Subscribers: AI, Progress, Audit.
- Payload: memory id, correction id, correction reason, user id, occurred at.
- Purpose: prevent incorrect memory from influencing coaching.

`GrowthMemoryReferenced`

- Publisher: Growth Memory.
- Subscribers: Audit, Analytics.
- Payload: memory id, user id, referencing operation, occurred at.
- Purpose: track memory usage and trust.

`ProgressUpdated`

- Publisher: Progress.
- Subscribers: Notifications, Audit.
- Payload: user id, Journey id, updated metrics, occurred at.
- Purpose: update progress story and possible notification context.

`WeeklyReviewGenerated`

- Publisher: Progress.
- Subscribers: Notifications, Audit.
- Payload: weekly review id, user id, Journey id, period, occurred at.
- Purpose: notify user when review is ready.

`AchievementUnlocked`

- Publisher: Progress.
- Subscribers: Notifications, Audit.
- Payload: achievement id, user id, type, evidence references, occurred at.
- Purpose: surface earned delight moment.

`NotificationRequested`

- Publisher: Progress, Mission, Goals, or Notifications policy.
- Subscribers: Notifications.
- Payload: user id, purpose, channel preference, personalization context, requested delivery window.
- Purpose: request conservative user communication.

## 5. Application Layer

### CQRS Pattern

Commands mutate state and return identifiers or lightweight results. Queries return read models optimized for UI screens. Command handlers own transaction boundaries and publish domain events through the outbox.

### Representative Commands

Identity:

- `RegisterUser`
- `SignInUser`
- `RefreshJwt`
- `RevokeRefreshSession`

Profile:

- `StartOnboarding`
- `SubmitOnboardingStep`
- `SubmitBaselineSample`
- `CompleteOnboarding`
- `UpdatePracticePreferences`

Journey:

- `StartJourney`
- `PauseJourney`
- `ResumeJourney`

Goals:

- `DefineGoal`
- `UpdateGoal`
- `CompleteGoal`

Mission:

- `RequestTodaysMission`
- `CreateMissionFromAiPlan`
- `StartMission`
- `SubmitMissionResponse`
- `AttachMissionFeedback`
- `CompleteMission`
- `SkipMission`
- `RateMission`
- `RequestBusyDayMission`

Reflection:

- `SubmitReflection`

Memory:

- `ProposeMemoryCandidate`
- `AcceptMemoryCandidate`
- `FlagMemory`
- `CorrectMemory`
- `SupersedeMemory`
- `ExpireMemory`

AI:

- `SubmitAiRequest`
- `RecordAiProviderAttempt`
- `ValidateStructuredOutput`
- `RecordAiCost`
- `SummarizeConversation`

Progress:

- `GenerateWeeklyReview`
- `CreateProgressMoment`
- `RecalculateScenarioReadiness`

Notifications:

- `UpdateNotificationPreferences`
- `RequestNotification`
- `ScheduleNotification`
- `MarkNotificationDelivered`
- `DismissNotification`

Billing:

- `StartSubscription`
- `CancelSubscription`
- `ApplyEntitlementChange`

### Representative Queries

- `GetCurrentUser`
- `GetOnboardingState`
- `GetActiveJourney`
- `GetActiveGoal`
- `GetTodaysMission`
- `GetMissionHistory`
- `GetMissionFeedback`
- `GetGrowthMemoryOverview`
- `GetMemoryDetails`
- `GetProgressStory`
- `GetWeeklyReview`
- `GetNotificationPreferences`
- `GetInAppNotifications`
- `GetSubscriptionSummary`
- `GetAiCostSummary`

### Handlers

Handlers should:

- Load aggregate through repository.
- Execute domain behavior.
- Persist changes.
- Append outbox messages.
- Commit transaction.
- Return DTO/result.

Handlers should not:

- Call EF Core directly from Presentation.
- Call AI providers directly.
- Embed prompts.
- Reach across module database schemas.
- Contain business rules that belong in aggregates or policies.

### Validators

FluentValidation validates request shape and user input:

- Required fields.
- Rating ranges.
- Text length.
- Allowed enum values.
- Voice file metadata limits.
- Notification preference constraints.

Domain invariants remain inside domain model even if validators also check them.

### DTOs And Mappings

DTOs are module-specific application contracts. Public API DTOs must not expose persistence entities. Mapping belongs in Application or Presentation, not Domain.

Read models should match UX screens:

- `TodaysMissionView`
- `MissionActivityView`
- `GrowthMemoryOverviewView`
- `ProgressStoryView`
- `WeeklyReviewView`
- `CoachConversationView`

### Authorization

Application handlers enforce:

- Current user owns resource.
- Admin-only operational queries.
- Entitlement-based access where billing applies.
- Future tenant boundaries.

Authorization must happen before aggregate mutation.

### Transactions

Use one transaction per command within a module. Cross-module consistency is eventual through domain events and outbox. Avoid distributed transactions.

### Pipeline Behaviors

MediatR pipeline behaviors:

- Validation behavior.
- Authorization behavior.
- Transaction behavior.
- Idempotency behavior for commands with client request id.
- Logging and correlation behavior.
- Performance timing behavior.
- Exception-to-result behavior.
- Domain event dispatch/outbox behavior.
- Cache invalidation behavior.

### Caching

Cache read-heavy, low-risk projections:

- Journey catalog.
- Prompt template metadata.
- Current user permissions.
- Today's Mission read model for short periods.
- Growth Memory context snapshots with invalidation on memory events.

Do not cache sensitive raw reflections or voice content broadly.

### Logging

Use Serilog structured logs with:

- Correlation id.
- User id hash or internal id where allowed.
- Module.
- Command/query name.
- Duration.
- Outcome.

Logs must redact personal reflections, mission responses, raw AI prompts containing user data, and voice transcript content unless explicitly stored in audit-safe encrypted storage.

### Idempotency

Commands exposed to clients should accept idempotency keys where repeat submission is likely:

- Submit mission response.
- Complete mission.
- Submit reflection.
- Request mission generation.
- Flag memory.
- Payment webhooks.

## 6. Infrastructure

### Persistence

Use SQL Server with EF Core. Each module owns a DbContext and schema. Cross-module references use ids only, not EF navigation properties.

Rules:

- No shared DbContext across modules.
- No direct joins across module schemas in application logic.
- Read models may be projected through event handlers into module-owned tables.
- Migrations are per module.

### Messaging

Inside monolith:

- MediatR notifications for in-process event handling.
- Outbox table per module or shared platform outbox partitioned by module.
- Background dispatcher through Hangfire.

Future:

- Replace dispatcher with broker publishing for extracted services.

### Caching

Initial:

- In-memory cache for single-instance development.
- Distributed cache abstraction for production readiness.

Future:

- Redis when scale requires multi-instance cache coherence.

### Background Jobs

Hangfire jobs:

- Mission generation retry.
- AI analysis retry.
- Memory candidate processing.
- Weekly review generation.
- Notification scheduling and delivery.
- Memory expiry evaluation.
- Conversation summarization.
- Outbox dispatch.
- AI cost aggregation.

Jobs must be idempotent and correlated to source events.

### Authentication

ASP.NET Identity for user store and credential management. JWT for API access. Refresh sessions are persisted and revocable.

### Authorization

Use policy-based authorization:

- `AuthenticatedUser`
- `OwnsResource`
- `HasActiveJourney`
- `HasEntitlement`
- `AdminOperator`
- Future `TenantMember`

### Storage

Use object storage abstraction for:

- Voice recordings if enabled.
- Attachments if future features require.

Store only references in SQL. Define retention and deletion policies before enabling voice.

### AI Providers

Provider adapters implement AI module contracts. Provider-specific SDKs stay inside AI Infrastructure.

Provider capabilities should be modeled:

- Chat completion.
- Structured output.
- Transcription.
- Embeddings if later used.
- Streaming.

### Email

Email provider is abstracted in Notifications Infrastructure. Templates are owned by Notifications, not hard-coded in handlers.

### Notifications

In-app notifications use database-backed feed plus SignalR for real-time updates. Email delivery uses background jobs. Browser push should be added only after UX approval.

### Configuration

Use strongly typed options:

- JwtOptions.
- AiProviderOptions.
- PromptOptions.
- RateLimitOptions.
- StorageOptions.
- NotificationOptions.
- BillingOptions.

Secrets come from secure secret storage, not appsettings committed to source.

### Observability

Use Serilog for structured logs. Add metrics for:

- Request latency.
- Command/query duration.
- AI operation latency.
- AI error rate.
- AI cost per operation.
- Mission generation success.
- Reflection completion.
- Memory candidate acceptance/rejection.
- Notification delivery.
- Hangfire failures.

Add distributed tracing readiness through correlation and causation ids even before microservices.

## 7. AI Architecture

AI is a dedicated module. No other module may call model providers, render prompts, validate AI schemas, count tokens, or implement retries directly.

### AI Provider Abstraction

Define provider-agnostic operations:

- Generate structured text output.
- Generate streaming coaching response.
- Transcribe voice input if enabled.
- Summarize conversation.
- Produce embeddings later if needed.

Provider response must normalize:

- Model name.
- Provider name.
- Prompt version.
- Token usage.
- Cost estimate.
- Latency.
- Finish reason.
- Safety metadata.
- Raw output reference.

### Prompt Templates

Prompt templates are data/versioned assets, not inline strings in handlers.

Template categories:

- Mission generation.
- Mission feedback.
- Mission analysis.
- Memory candidate proposal.
- Weekly review.
- Coach conversation.
- Conversation summarization.
- Notification copy suggestion if approved.

Each template has:

- Prompt key.
- Version.
- Operation type.
- Input contract.
- Output schema.
- Safety notes.
- Token budget.
- Active/inactive status.
- Rollback metadata.

### Conversation Summaries

Conversation history should be summarized to avoid unbounded context.

Rules:

- Keep recent messages in full for active context.
- Summarize older turns with evidence references.
- Do not let conversation summary become authoritative memory.
- Promote facts to Growth Memory only through memory candidate workflow.

### Structured Outputs

All domain-affecting AI operations require structured outputs:

- Mission plan.
- Feedback.
- Memory candidate.
- Weekly review.
- Scenario readiness recommendation.

Structured output validation occurs before domain handlers consume output. Invalid output is rejected and retried or sent to fallback.

### Prompt Versioning

Every AI request stores:

- Prompt key.
- Prompt version.
- Rendered prompt hash.
- Context snapshot hash.
- Output schema version.
- Provider/model.

This enables debugging changes in coaching behavior over time.

### AI Context Builder

The AI Context Builder assembles context through public module contracts:

- Profile summary.
- Active Journey.
- Active goals.
- Recent missions.
- Recent reflections.
- Relevant Growth Memories.
- Progress summary.
- Entitlement or feature flags where needed.

It must not query module tables directly.

Context priority:

1. Current mission or operation.
2. Active goal and target scenario.
3. High-confidence relevant memories.
4. Recent mission evidence.
5. User preferences.
6. Older summarized context.

### Token Optimization

Strategies:

- Retrieve only relevant memories by type, Journey, confidence, and recency.
- Use compact profile summaries.
- Use conversation summaries.
- Store mission response excerpts rather than entire history where safe.
- Enforce token budgets per operation.
- Fail gracefully when context must be reduced.

### Retry Strategy

Retry only safe operations:

- Transient provider failure.
- Rate limit with backoff.
- Structured output parse failure when retry may fix format.

Do not retry blindly when:

- Safety filter blocked output.
- Prompt/input is invalid.
- User canceled operation.

### Rate Limiting

Apply limits by:

- User.
- Operation type.
- Provider.
- Entitlement tier.
- System-wide budget.

Rate limit failures should return calm product errors and fallback paths.

### Provider Failover

Provider failover must preserve:

- Operation type.
- Prompt template compatibility.
- Output schema compatibility.
- Audit record of attempted providers.

Failover is allowed only for providers that support required capabilities.

### Cost Tracking

Track:

- Cost per AI request.
- Cost per completed mission.
- Cost per active user.
- Cost by operation type.
- Cost by provider/model.
- Failed/retried cost.

Cost tracking is required from MVP because daily coaching can become margin-negative.

### Hallucination Protection

Rules:

- AI cannot claim progress without evidence references.
- AI cannot create active memory directly.
- AI-generated memory candidates must be evaluated by Growth Memory policies.
- User-provided facts and inferred insights must be separated.
- Coach responses must admit uncertainty when context is insufficient.
- Domain validators reject unsupported or malformed claims.

### Audit Trail

AI audit includes:

- Request id.
- User id.
- Operation type.
- Prompt version.
- Context source references.
- Provider attempts.
- Structured output validation result.
- Token usage.
- Cost.
- Safety findings.
- Domain action taken from output.

Sensitive raw prompt/output storage should be configurable and privacy controlled.

### Memory Confidence

AI may propose confidence, but Growth Memory owns final confidence. AI confidence is treated as an input signal, not truth.

### Evidence-Based Memory

AI memory candidates must include:

- Statement.
- Memory type.
- Evidence references.
- Observed facts.
- Inference explanation.
- Suggested confidence.
- Suggested coaching impact.

Growth Memory rejects candidates without sufficient evidence.

### Correction Workflow

When user flags memory:

1. Memory status changes to flagged.
2. Flagged memory is excluded from high-confidence context.
3. Correction request records reason and optional note.
4. Memory module evaluates correction.
5. Memory may be corrected, superseded, archived, or restored with lower confidence.
6. AI receives correction event so future summaries do not reintroduce stale claims.

## 8. Growth Memory

### Memory Creation

Sources:

- Onboarding answers.
- Baseline sample.
- Mission responses.
- Reflections.
- Mission ratings.
- AI analysis.
- User corrections.
- Progress milestones.

Creation path:

1. Event creates evidence.
2. AI or rule-based analyzer proposes candidate.
3. Growth Memory validates evidence.
4. Confidence is calculated.
5. Candidate is accepted, quarantined, merged, or rejected.
6. Accepted memory becomes visible if visibility policy allows.

### Memory Updates

Updates occur when new evidence:

- Confirms existing memory.
- Contradicts existing memory.
- Refines scope.
- Changes confidence.
- Shows improvement.

Memory update creates revision history. Never overwrite without revision.

### Memory Expiry

Some memories should decay:

- Temporary motivation pattern.
- Interview deadline.
- Repeated mistake that has not appeared recently.
- Difficulty tolerance.

Stable memories do not automatically expire:

- User-provided goal.
- Native language context.
- Long-term milestone.

### Memory Correction

Users can flag memories as incorrect, outdated, too sensitive, or not useful. MVP should use flag plus correction note, not freeform direct editing.

### Memory Verification

Verification levels:

- User-provided.
- Strongly evidenced.
- Moderately evidenced.
- Weak inference.
- Contradicted.
- Flagged.

Only user-provided and sufficiently evidenced memories are used in important mission rationales.

### Memory Referencing

When memory influences mission or feedback, store `GrowthMemoryReferenced` with operation id. This supports trust metrics and debugging.

### Memory Summarization

Memory summaries are read models for AI context and UX. Summaries must preserve evidence links and should be regenerated when relevant memories change.

### Memory Retrieval

Retrieval filters:

- User id.
- Journey id.
- Operation type.
- Memory type.
- Confidence threshold.
- Recency.
- Scenario relevance.
- Exclusion of flagged/sensitive memories.

### Confidence Scoring

Confidence score range:

- 0.00 to 1.00.

Inputs:

- Source reliability.
- Evidence count.
- Evidence recency.
- Evidence consistency.
- User confirmation.
- User correction.
- AI analysis quality.
- Contradictory evidence.

Suggested interpretation:

- 0.80-1.00: high confidence.
- 0.60-0.79: usable with caution.
- 0.40-0.59: low confidence, avoid strong claims.
- below 0.40: do not use for personalization except as candidate.

### Evidence Model

Evidence records:

- Source module.
- Source entity id.
- Evidence type.
- Excerpt or structured summary.
- Timestamp.
- Strength.
- Privacy classification.

Evidence should reference source records rather than copying sensitive raw content where possible.

### How AI Decides What Becomes Memory

AI does not decide final memory. AI proposes candidates when it detects:

- Repeated mistake.
- Confidence change.
- Scenario preference.
- User-stated goal.
- Motivation pattern.
- Improvement milestone.
- Coaching adjustment need.

Growth Memory policies decide final acceptance.

## 9. Database Design

### Schema Ownership

Schemas:

- `identity`
- `profile`
- `journey`
- `goals`
- `mission`
- `reflection`
- `memory`
- `ai`
- `progress`
- `notifications`
- `billing`
- `audit`

Each module owns tables in its schema and migrations for those tables.

### Relationship Rules

- Cross-module references use ids only.
- No foreign keys across module schemas in MVP unless deliberately accepted for operational simplicity. Prefer logical references to preserve extraction path.
- Module-owned projections may duplicate small pieces of data from events.

### Index Strategy

Common indexes:

- User id plus created date.
- User id plus active status.
- Journey id plus user id.
- Mission target date plus user id.
- Memory user id plus Journey id plus status.
- Memory type plus confidence.
- AI request user id plus operation type plus created date.
- Outbox status plus created date.
- Notification delivery status plus scheduled time.

### Concurrency

Use optimistic concurrency tokens for aggregates:

- Mission.
- GrowthMemoryItem.
- UserProfile.
- Subscription.
- NotificationPreference.

Conflict handling should be user-safe: retry where automatic, return clear conflict where user action is needed.

### Soft Delete

Use soft delete for user-facing domain records where audit and recovery matter:

- Missions.
- Memories.
- Goals.
- Weekly reviews.

Hard delete or anonymization may be required for privacy deletion workflows.

### Auditing

Store:

- Created at/by.
- Updated at/by.
- Deleted at/by.
- Correlation id.
- Causation id.

Sensitive fields should support redaction/anonymization.

### Versioning

Version:

- Prompt templates.
- Structured output schemas.
- Memory revisions.
- Mission plan generation algorithm/prompt.
- Weekly review generation.
- Public API versions.

### Data Retention

Define retention policies:

- AI audit raw prompt/output.
- Voice recordings.
- Transcripts.
- Notification delivery logs.
- Operational logs.

MVP should be conservative: do not retain raw voice longer than required unless user consent and product need are clear.

## 10. API Design

### API Style

REST over HTTPS with JSON. Use SignalR for live AI response streaming and in-app notification updates where appropriate.

Base path:

`/api/v1`

### Endpoint Groups

Authentication:

- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/logout`

Onboarding/Profile:

- `GET /api/v1/onboarding`
- `POST /api/v1/onboarding/start`
- `PATCH /api/v1/onboarding/steps/{stepKey}`
- `POST /api/v1/onboarding/baseline-sample`
- `POST /api/v1/onboarding/complete`
- `GET /api/v1/profile`
- `PATCH /api/v1/profile/preferences`

Journeys:

- `GET /api/v1/journeys`
- `GET /api/v1/journeys/active`
- `POST /api/v1/journeys/{journeyId}/start`

Goals:

- `GET /api/v1/goals/active`
- `POST /api/v1/goals`
- `PATCH /api/v1/goals/{goalId}`
- `POST /api/v1/goals/{goalId}/complete`

Missions:

- `GET /api/v1/missions/today`
- `POST /api/v1/missions/today/request`
- `POST /api/v1/missions/{missionId}/start`
- `POST /api/v1/missions/{missionId}/responses`
- `POST /api/v1/missions/{missionId}/complete`
- `POST /api/v1/missions/{missionId}/skip`
- `POST /api/v1/missions/{missionId}/rate`
- `POST /api/v1/missions/{missionId}/busy-day`
- `GET /api/v1/missions`

Reflections:

- `POST /api/v1/missions/{missionId}/reflection`

Memory:

- `GET /api/v1/memory`
- `GET /api/v1/memory/{memoryId}`
- `POST /api/v1/memory/{memoryId}/flag`

Progress:

- `GET /api/v1/progress`
- `GET /api/v1/progress/weekly-review/current`
- `POST /api/v1/progress/weekly-review/request`

Coach:

- `GET /api/v1/coach/context`
- `POST /api/v1/coach/messages`

Notifications:

- `GET /api/v1/notifications`
- `PATCH /api/v1/notifications/preferences`
- `POST /api/v1/notifications/{notificationId}/dismiss`

Billing:

- `GET /api/v1/billing/subscription`
- `GET /api/v1/billing/entitlements`

### Versioning

Use URL versioning for public API. Internal module contracts version independently where needed.

### Error Format

Use RFC 7807 Problem Details:

- `type`
- `title`
- `status`
- `detail`
- `instance`
- `traceId`
- `errors` for validation
- `code` for stable client handling

### Authorization

JWT Bearer for authenticated endpoints. Resource ownership checks in application layer. Future tenant claims added without changing endpoint shape.

### Naming

Use nouns for resources and action endpoints only when modeling commands that are not simple CRUD:

- `/complete`
- `/skip`
- `/flag`
- `/request`

### Pagination, Filtering, Sorting

Use cursor pagination for time-ordered lists:

- Missions.
- Notifications.
- Memory revisions.
- Audit/admin views.

Filtering:

- Status.
- Date range.
- Journey id.
- Memory type.

Sorting:

- Created date descending default.
- Explicit allow-list only.

## 11. Security

### Authentication

- ASP.NET Identity.
- JWT access tokens.
- Refresh token rotation.
- Account lockout.
- Email verification policy if required.

### Authorization

- Policy-based authorization.
- Ownership checks on all user data.
- Entitlement checks for paid features.
- Future tenant boundary readiness.

### OWASP

Mitigations:

- Input validation with FluentValidation.
- Output encoding in frontend.
- CSRF protection where cookies are used.
- Rate limits on auth and AI endpoints.
- Secure headers.
- File upload validation for voice.
- Protection against injection through EF parameterization.
- Logging without sensitive payloads.

### Secrets

Secrets stored in managed secret store or deployment environment. Never commit provider keys, JWT signing keys, storage keys, or email credentials.

### Encryption

- TLS in transit.
- SQL Server encryption at rest where available.
- Application-level encryption for highly sensitive fields if required.
- Voice recordings encrypted in object storage.

### PII And Sensitive Data

Sensitive:

- Email.
- Native language/country.
- Reflections.
- Mission responses.
- Voice recordings/transcripts.
- Growth Memory.

Classify fields by privacy level. Redact from logs and AI audit unless needed and consented.

### Privacy

Users must be able to inspect important memories and flag incorrect ones. Future deletion/export flows should be planned from schema design.

### GDPR Considerations

Plan for:

- Right of access.
- Right to rectification.
- Right to deletion.
- Data portability.
- Consent for voice processing.
- Purpose limitation for Growth Memory.
- Retention policy.

### Audit Logs

Audit:

- Sign-in events.
- Profile changes.
- Memory creation/correction.
- AI requests affecting domain state.
- Notification preference changes.
- Subscription changes.
- Admin access.

Audit logs must be tamper-resistant enough for operational trust.

## 12. Folder Structure

Solution root:

- `GrowthOS.sln`
- `src/`
- `tests/`
- `docs/`

Backend:

- `src/GrowthOS.Api`
- `src/GrowthOS.Bootstrapper`
- `src/GrowthOS.SharedKernel`
- `src/GrowthOS.BuildingBlocks`

Module structure:

- `src/Modules/Identity/GrowthOS.Identity.Domain`
- `src/Modules/Identity/GrowthOS.Identity.Application`
- `src/Modules/Identity/GrowthOS.Identity.Infrastructure`
- `src/Modules/Identity/GrowthOS.Identity.Presentation`

Repeat for:

- `Profile`
- `Journeys`
- `Goals`
- `Missions`
- `Reflections`
- `Memory`
- `AI`
- `Progress`
- `Notifications`
- `Billing`
- `Audit`

Shared Kernel:

- Truly shared primitives only.
- `Entity`
- `AggregateRoot`
- `ValueObject`
- `DomainEvent`
- `Result`
- `Error`
- `StronglyTypedId`
- `Clock`
- `CorrelationContext`

Building Blocks:

- MediatR behaviors.
- Outbox abstractions.
- EF Core base configurations.
- API error handling.
- Authentication helpers.
- Observability helpers.

API Host:

- Composes modules.
- Configures middleware.
- Configures auth.
- Configures OpenAPI.
- Configures SignalR.
- Does not contain business logic.

Frontend:

- `src/Web/growthos-web`
- `app/core`
- `app/shell`
- `app/features/today`
- `app/features/onboarding`
- `app/features/missions`
- `app/features/memory`
- `app/features/progress`
- `app/features/coach`
- `app/features/notifications`
- `app/features/settings`
- `app/shared`

Frontend rules:

- Feature-first organization.
- Standalone components.
- Signals for state.
- API clients by feature.
- No business rules that must be enforced server-side only.

Tests:

- `tests/Unit`
- `tests/Architecture`
- `tests/Integration`
- `tests/Functional`
- `tests/Contract`

Architecture tests should enforce module boundaries.

## 13. Architectural Decisions

### ADR-001: Modular Monolith First

Decision:

Build a modular monolith with strict module boundaries.

Why:

The product needs rapid iteration and strong consistency within a small team. Microservices would add operational cost before product-market fit.

Rejected:

- Big ball of mud monolith: fast early, expensive later.
- Microservices now: premature distributed complexity.

### ADR-002: Schema Per Module

Decision:

Each module owns its SQL schema and DbContext.

Why:

Clarifies ownership and preserves extraction path.

Trade-off:

Some cross-module queries require projections and eventual consistency.

### ADR-003: AI As Dedicated Module

Decision:

All provider access, prompts, output validation, cost, and audit live in AI module.

Why:

Prevents prompt logic from contaminating domain modules and enables provider changes.

Rejected:

- Calling AI directly from Mission handlers.
- Treating prompts as business logic.

### ADR-004: Growth Memory As Domain, Not AI Artifact

Decision:

Growth Memory is its own bounded context.

Why:

It is the strategic asset and requires evidence, correction, lifecycle, and trust.

Rejected:

- Storing memory as chat summaries.
- Letting AI write memories directly.

### ADR-005: Eventual Consistency Across Modules

Decision:

Cross-module reactions occur through domain events/outbox.

Why:

Supports modularity and future service extraction.

Trade-off:

Requires careful UX for pending states.

### ADR-006: CQRS With MediatR

Decision:

Use command/query handlers and pipeline behaviors.

Why:

Matches module boundaries, validation, transactions, authorization, logging, and idempotency.

Rejected:

- Thin controllers directly using DbContext.

### ADR-007: Problem Details For API Errors

Decision:

Use RFC 7807 Problem Details.

Why:

Consistent client handling and production support.

### ADR-008: Optional Voice With Storage Abstraction

Decision:

Architecture supports voice but does not require voice as a core invariant.

Why:

Voice is strategically important but still an MVP decision.

Trade-off:

Additional abstractions now avoid painful retrofit later.

### ADR-009: No Cross-Schema EF Navigation

Decision:

Use ids and contracts across modules.

Why:

Prevents hidden coupling and extraction pain.

Trade-off:

Requires read models and explicit integration.

## 14. Risks

### Scalability Risks

- AI operations may dominate latency and cost.
- Mission generation spikes around common practice times.
- Weekly review jobs may create batch load.
- Memory retrieval may become expensive as memory grows.

Mitigations:

- Background processing.
- Context snapshots.
- Indexing and confidence filters.
- Cost budgets and rate limits.

### AI Risks

- Generic feedback weakens differentiation.
- Hallucinated progress damages trust.
- Memory candidates may be noisy.
- Provider outages affect core experience.

Mitigations:

- Structured outputs.
- Evidence requirements.
- Provider failover.
- Fallback missions.
- Audit and prompt versioning.

### Business Risks

- B2C users may churn after interviews.
- Willingness to pay may be lower than AI costs require.
- GrowthOS vision may expand too early.

Mitigations:

- Track cost per completed mission.
- Keep MVP wedge narrow.
- Entitlement system ready for pricing experiments.

### Architecture Risks

- Too many modules can slow early development.
- Eventual consistency may complicate simple workflows.
- Shared Kernel can become dumping ground.

Mitigations:

- Enforce architecture tests.
- Keep modules pragmatic.
- Shared Kernel governance.
- Start with clear contracts and projections.

### Operational Risks

- Hangfire jobs may silently fail.
- Logs may leak sensitive data.
- AI audit storage may become expensive.

Mitigations:

- Job dashboards and alerts.
- Redaction policies.
- Retention policies.
- Cost aggregation.

## 15. Future Evolution

### Extraction Principles

The modular monolith should evolve into services only when module scale, team ownership, deployment cadence, or reliability needs justify it.

Extraction candidates:

- AI Orchestration.
- Notifications.
- Billing.
- Analytics/Audit.
- Progress reporting.

### How Extraction Works

Preparation already in architecture:

- Schema per module.
- Public contracts.
- Outbox events.
- No cross-module EF navigation.
- Module-owned application layer.
- Explicit integration through events/queries.

Extraction steps:

1. Move module schema to separate database if needed.
2. Replace in-process event handlers with broker consumers.
3. Replace direct module contract calls with HTTP/gRPC/message contracts.
4. Deploy extracted service independently.
5. Keep API gateway or BFF stable for frontend.

### What Must Not Happen

- Do not split services around technical layers.
- Do not extract before boundaries are stable.
- Do not share database tables after extraction.
- Do not let AI service own mission or memory domain decisions.

## Principal Review

### Martin Fowler Lens

Strong:

- Modular monolith is appropriate before product-market fit.
- Schema-per-module and outbox preserve future extraction.
- CQRS is used for clear application boundaries, not for architectural theater.

Concern:

- Too many modules may create ceremony. Keep implementation slices vertical and pragmatic.

Improvement:

- Add architecture tests early to prevent boundary erosion.

### Eric Evans Lens

Strong:

- Ubiquitous language is centered on Journey, Mission, Reflection, Growth Memory, and Progress.
- Growth Memory is correctly modeled as a domain, not infrastructure.

Concern:

- AI terms can overwhelm domain language. Keep prompt/model/provider language inside AI context.

Improvement:

- Run event storming before coding to validate aggregate boundaries.

### Jimmy Bogard Lens

Strong:

- MediatR pipeline behaviors fit validation, authorization, transactions, logging, and idempotency.
- Handlers are orchestration points, not dumping grounds for business rules.

Concern:

- Overuse of generic repositories could hide useful query capabilities.

Improvement:

- Use repositories for aggregates and query services/read models for complex reads.

### Principal Microsoft Engineer Lens

Strong:

- ASP.NET Core 8, Identity, EF Core, SQL Server, Hangfire, SignalR, Serilog are coherent.
- Security, privacy, and AI audit are present early.

Concern:

- Voice and AI audit storage can become privacy and cost liabilities.

Improvement:

- Define retention defaults before enabling voice.
- Add operational runbooks for AI provider outage, job failure, and data deletion.

## Architecture Approval Criteria

This architecture is ready for implementation planning when:

- Module boundaries are accepted.
- Growth Memory ownership is approved.
- AI isolation rules are accepted.
- Eventual consistency trade-offs are accepted.
- Voice storage and retention policy are decided before voice implementation.
- Architecture tests are planned.
- MVP slices are mapped to modules without redesigning product or UX.
