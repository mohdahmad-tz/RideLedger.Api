<!--
═══════════════════════════════════════════════════════════════════════════
SYNC IMPACT REPORT - Constitution v1.0.0
Generated: 2026-02-09
═══════════════════════════════════════════════════════════════════════════

VERSION CHANGE: INITIAL → 1.0.0 (MAJOR - Initial constitution establishment)

RATIONALE: First formal constitution for RideLedger project. Captures production-grade
principles from core-principles-dotnet.md to ensure consistent architectural decisions
across all features and implementations.

PRINCIPLES ESTABLISHED:
  ✓ I. Production-Grade Code (NON-NEGOTIABLE)
  ✓ II. Domain-Driven Design & Clean Architecture
  ✓ III. Result Pattern Over Exceptions (NON-NEGOTIABLE)
  ✓ IV. Resilience & Fault Tolerance (NON-NEGOTIABLE)
  ✓ V. Observability & Performance
  ✓ VI. Data Consistency & Event-Driven Architecture

SECTIONS ADDED:
  ✓ Technology Stack & Standards
  ✓ Architecture Guardrails

TEMPLATE CONSISTENCY STATUS:
  ✅ .specify/templates/plan-template.md - Constitution Check section validated
  ✅ .specify/templates/spec-template.md - Requirements alignment confirmed
  ✅ .specify/templates/tasks-template.md - Task categorization aligns with principles
  ⚠️  .specify/templates/commands/*.md - No command files exist yet (expected for new project)

FOLLOW-UP ITEMS:
  - All templates confirmed to align with constitution principles
  - Core principles document (preRequisites/core-principles-dotnet.md) serves as detailed
    implementation guide referenced by this constitution

═══════════════════════════════════════════════════════════════════════════
-->

# RideLedger Constitution

## Core Principles

### I. Production-Grade Code (NON-NEGOTIABLE)

ALL code MUST be production-ready from first implementation. Zero tolerance for "works for now" implementations.

**Mandatory Requirements**:
- Parallel processing for bulk operations (`Task.WhenAll`, controlled concurrency)
- Resilience patterns configured (retry, circuit breaker, timeout, bulkhead via Polly)
- Proper cancellation support (`CancellationToken` propagation throughout)
- Thread-safe concurrent operations with appropriate synchronization
- Resource disposal patterns (`using`, `IDisposable`, `ConfigureAwait(false)`)
- Performance-optimized queries (projections, `AsNoTracking()`, indexed columns)
- Structured logging with correlation IDs using `[LoggerMessage]` attribute
- Comprehensive error handling using Result pattern

**Forbidden Anti-Patterns**:
- Sequential async operations where parallel execution is possible
- Placeholder comments like "TODO: Add retry logic later" or "In production, use Task.WhenAll"
- Synchronous blocking calls (`Task.Result`, `.Wait()`)
- Swallowing exceptions with empty catch blocks
- Public setters on domain entities
- Loading full entities when projections suffice

**Rationale**: Systems are built for production from day one. Iterative improvements add NEW features, not fix fundamental architectural issues that should never have existed.

### II. Domain-Driven Design & Clean Architecture

Architecture MUST follow DDD tactical patterns with strict layer separation.

**Layer Rules**:
- **Domain Layer**: Contains aggregates, entities, value objects, domain events, repository abstractions. ZERO infrastructure dependencies (no EF Core, ASP.NET, HTTP, messaging, cloud SDKs). Private setters only, encapsulated state.
- **Application Layer**: Commands, queries, handlers, validators, DTOs. NO MediatR—use explicit handler classes with constructor injection. FluentValidation for validation.
- **Infrastructure Layer**: DbContext, EF configurations, repositories, messaging, outbox, external services. Domain entities SEPARATE from persistence entities (mandatory). Outbox pattern mandatory for integration events.
- **Presentation Layer**: Controllers, middleware, request/response models. Global exception handling MUST be first in middleware pipeline. NO try-catch in controllers.

**Aggregate Rules**:
1. Only aggregate root can modify internal state
2. One aggregate = one transaction
3. Reference other aggregates by ID only (never object references)
4. Keep aggregates small for better concurrency
5. Cross-aggregate changes use domain events (eventual consistency)

**Bounded Context Rules**:
- Each bounded context = one deployable microservice
- No shared domain entities across contexts
- Cross-context interaction via contracts/events only
- No shared databases between services
- Each context has its own ubiquitous language

**Rationale**: Clean separation ensures maintainability, testability, and enables independent evolution of business logic without infrastructure coupling.

### III. Result Pattern Over Exceptions (NON-NEGOTIABLE)

Business logic MUST use Result types. Exceptions ONLY for unexpected infrastructure failures.

**Result Pattern Usage**:
- Business rule violations → `Result.Failure(ValidationError)`
- Validation errors → `Result.Failure(ValidationError)`
- Resource not found → `Result.Failure(NotFoundError)`
- Conflict states → `Result.Failure(ConflictError)`
- Expected failures → `Result.Failure()`

**Exception Usage** (Infrastructure Only):
- Database connection failures
- Network timeouts
- Out of memory errors
- Unexpected infrastructure failures

**HTTP Status Mapping**:
| Error Type | HTTP Status |
|------------|-------------|
| Validation | 400 Bad Request |
| NotFound | 404 Not Found |
| Conflict | 409 Conflict |
| Failure | 500 Internal Server Error |

**Implementation Requirements**:
- All command handlers return `Result` or `Result<T>`
- Controllers map Result to HTTP responses via middleware
- Domain methods return Result (no exceptions for business rules)
- Exception handling middleware catches and formats infrastructure exceptions

**Rationale**: Explicit error handling via Result types makes failure cases visible in code, improves debugging, and eliminates control flow via exceptions.

### IV. Resilience & Fault Tolerance (NON-NEGOTIABLE)

ALL external interactions MUST implement resilience patterns using Polly.

**Mandatory Resilience Configuration**:

| Scenario | Retry Count | Retry Delay | Circuit Breaker | Timeout |
|----------|-------------|-------------|-----------------|---------|
| HTTP APIs | 3 | Exponential + jitter | 5 failures / 30s | 10s |
| Database | 5 | Exponential | N/A | 30s |
| Message Broker | 5 | Exponential | 10 failures / 60s | 30s |
| Cache | 2 | Fixed 100ms | 3 failures / 10s | 2s |

**Distributed System Principles**:
- Service isolation: Each service fails independently; database-per-service; no sync chains >2 hops
- Data consistency: Eventual consistency via Saga pattern and events; NO distributed transactions (2PC)
- Idempotent operations: Every write operation MUST be safely repeatable
- Reliable messaging: At-least-once delivery via Outbox pattern; dead-letter queues for failures
- Graceful degradation: Partial functionality over complete outage

**Container Requirements**:
- `/health/live` — Liveness probe
- `/health/ready` — Readiness probe (checks dependencies)
- `/health/startup` — Startup probe

**Rationale**: Failures are inevitable in distributed systems. Resilience patterns prevent cascading failures and ensure system stability under adverse conditions.

### V. Observability & Performance

Systems MUST be fully observable and meet defined performance standards.

**Observability via OpenTelemetry**:
- **Traces**: Distributed tracing across service boundaries with context propagation
- **Metrics**: Request rates, error rates, duration histograms, resource utilization
- **Structured Logs**: Correlation IDs, strongly-typed parameters, event IDs, never log secrets

**High-Performance Logging**:
- Use `[LoggerMessage]` attribute with source generators (.NET 6+)
- Use strongly-typed parameters (avoid boxing)
- Named placeholders with PascalCase (`{OrderId}`, `{CustomerId}`)
- Assign unique event IDs with semantic names
- Guard expensive operations with `ILogger.IsEnabled(LogLevel)`

**Event ID Ranges**:
| Range | Purpose |
|-------|---------|
| 1-999 | Information (normal operation) |
| 1000-1999 | Warning (degraded operation) |
| 2000-2999 | Error (recoverable failures) |
| 3000+ | Critical (system failures) |

**Performance Standards**:
| Metric | Target | Critical |
|--------|--------|----------|
| API p50 latency | < 50ms | < 100ms |
| API p95 latency | < 200ms | < 500ms |

**Query Optimization Requirements**:
- Use `AsNoTracking()` for all read queries
- Use projections (Select) instead of loading full entities
- Implement pagination for all list queries
- Cache frequently accessed reference data
- Index all columns used in WHERE, JOIN, ORDER BY clauses

**Rationale**: You cannot fix what you cannot observe. Performance is a feature, not an afterthought.

### VI. Data Consistency & Event-Driven Architecture

Distributed data consistency via event-driven patterns with strict consistency rules.

**CQRS Pattern** (Mandatory):
- **Commands**: Modify state through aggregates; return `Result` or `Result<T>`
- **Queries**: Return read-optimized DTOs/projections; use `AsNoTracking()`; NO IQueryable exposure

**Event Types**:
- **Domain Events** (Internal): Raised within aggregate operations; processed in same transaction or via Outbox
- **Integration Events** (External): Published via Outbox pattern (mandatory); MUST be versioned; new fields with defaults; never remove fields

**Consistency Patterns**:
| Pattern | Use Case |
|---------|----------|
| Saga (Choreography) | Simple workflows, few steps |
| Saga (Orchestration) | Complex workflows, many steps |
| Outbox Pattern | Reliable event publishing (MANDATORY) |
| Event Sourcing | Audit requirements, temporal queries |

**Messaging Guarantees**:
- Assume at-least-once delivery
- All consumers MUST be idempotent (use idempotency keys)
- Implement dead-letter queues for failed messages
- No distributed transactions (2PC)—use Saga + eventual consistency

**EF Core & PostgreSQL Standards**:
- Domain entities SEPARATE from persistence entities (mandatory)
- PostgreSQL naming: `lowercase_snake_case` for tables/columns; tables plural; columns singular
- Primary key always `id`; foreign keys `<table_singular>_id`
- Indexes: `ix_<table>_<columns>`; Unique constraints: `uq_<table>_<columns>`
- Idempotent migration scripts; reversible Up/Down; deploy migrations FIRST, then application

**Rationale**: Event-driven architecture enables loose coupling, scalability, and audit trails while maintaining data consistency without distributed transactions.

## Technology Stack & Standards

**Mandatory Technology Choices**:

| Component | Technology | Version |
|-----------|------------|---------|
| Runtime | .NET | 10+ |
| Database | PostgreSQL | 17+ |
| ORM | Entity Framework Core | 10+ |
| Validation | FluentValidation | Latest |
| Resilience | Polly | Latest |
| Logging | Serilog | Latest |
| Tracing | OpenTelemetry | Latest |
| Messaging | Apache Kafka | Latest |
| Caching | Redis | Latest |
| API Gateway | YARP | Latest |
| Authentication | Keycloak | Latest |
| Scheduling | Quartz | Latest |

**Code Quality Standards**:
- `.editorconfig` at repository root only (`root = true`)
- `stylecop.json` for analyzer configuration
- `Directory.Build.props` for common build properties
- `Directory.Packages.props` for centralized package versions
- All suppressions in `GlobalSuppressions.cs` with justification (NO inline `#pragma`)
- XML documentation REQUIRED on ALL members (public, private, protected, internal)

**Security Standards**:
- Authentication via JWT/Keycloak with proper token validation
- Authorization via policy-based claims (not role strings)
- Input validation via FluentValidation at API boundary
- Never store secrets in code/config—use Key Vault/Secrets Manager
- Mask sensitive data in logs (PII, credentials, tokens)

**Rationale**: Standardized technology stack ensures consistency, reduces cognitive load, and leverages team expertise across all services.

## Architecture Guardrails

**Hard Rules** (Violations require explicit justification and approval):

### Domain Layer Guardrails
- ❌ No reference to Infrastructure or Presentation layers
- ❌ No EF Core, HTTP, or cloud SDK dependencies
- ❌ No public setters on domain entities
- ❌ No repositories for non-aggregate entities
- ✅ All business rules enforced within aggregates
- ✅ Domain events for cross-aggregate coordination

### Infrastructure Layer Guardrails
- ❌ No direct DbContext usage outside Infrastructure layer
- ❌ No IQueryable exposure from repositories
- ✅ Outbox pattern mandatory for integration events
- ✅ Mappers translate between domain and persistence models

### Application Layer Guardrails
- ❌ No MediatR—explicit handlers with constructor injection
- ✅ Handlers return Result types
- ✅ Domain methods return Result (no exceptions for business rules)

### Presentation Layer Guardrails
- ❌ No try-catch blocks in controllers
- ✅ Controllers map Result errors to HTTP status codes
- ✅ Exception handling middleware first in pipeline
- ✅ All responses follow RFC 9457 Problem Details format

### Cross-Service Guardrails
- ❌ No shared database across services
- ❌ No direct assembly references between services
- ❌ No distributed transactions (2PC) across services
- ✅ Cross-context changes via events or Anti-Corruption Layer (ACL)
- ✅ Each service has independent deployment pipeline

**Class Member Ordering**:
1. Constants
2. Static fields
3. Instance fields (by access modifier: public → private)
4. Constructors
5. Finalizers
6. Properties
7. Events
8. Methods (public static → public instance → private)
9. Nested types

**Naming Conventions**:
| Element | Convention | Example |
|---------|------------|---------|
| Interfaces | Prefix with I | `IOrderRepository` |
| Classes | PascalCase | `OrderService` |
| Methods/Properties | PascalCase | `PlaceOrder()` |
| Local variables | camelCase | `orderTotal` |
| Private fields | _camelCase | `_orderRepository` |
| Constants | PascalCase | `MaxRetryCount` |

**Rationale**: Guardrails prevent architectural drift and ensure all code adheres to defined patterns, reducing technical debt and enabling long-term maintainability.

## Governance

**Authority Hierarchy**:
1. This Constitution supersedes all other practices, guidelines, and local decisions
2. Amendments require: (a) documented rationale, (b) impact analysis, (c) approval from architecture review, (d) migration plan for existing code
3. Constitution violations MUST be explicitly justified in the "Complexity Tracking" section of implementation plans with explanation of why simpler alternatives are insufficient

**Compliance & Enforcement**:
- All pull requests MUST verify compliance with constitution principles
- Code reviews MUST check for anti-patterns listed in this document
- Complexity must be justified—no "because it's convenient" reasoning
- Automated static analysis enforces code quality standards (`.editorconfig`, `stylecop.json`)
- Architecture Decision Records (ADRs) required for deviations from standard patterns

**Amendment Process**:
1. Propose change with rationale and impact analysis
2. Architecture review evaluates against project goals
3. If approved, update constitution with incremented version
4. Create migration plan for existing code (if applicable)
5. Update all dependent templates and documentation
6. Communicate changes to all team members

**Version Semantics**:
- **MAJOR**: Backward incompatible governance/principle removals or redefinitions
- **MINOR**: New principle/section added or materially expanded guidance
- **PATCH**: Clarifications, wording, typo fixes, non-semantic refinements

**Reference Documentation**:
- Detailed implementation guidance: `preRequisites/core-principles-dotnet.md`
- All AI agents and developers MUST consult core principles for implementation details

**Rationale**: Clear governance ensures consistent application of principles, prevents erosion of architectural standards, and provides a mechanism for controlled evolution.

**Version**: 1.0.0 | **Ratified**: 2026-02-09 | **Last Amended**: 2026-02-09
