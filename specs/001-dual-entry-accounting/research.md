# Research: Dual-Entry Accounting & Invoicing Service

**Feature**: 001-dual-entry-accounting  
**Date**: 2026-02-09

## Technology Decisions

### Decision 1: .NET 10 with Clean Architecture

**Chosen**: .NET 10 with Clean Architecture (Domain → Application → Infrastructure → API)

**Rationale**:
- Constitution mandates .NET 10 as runtime
- Clean Architecture enforces domain isolation (zero infrastructure dependencies)
- Enables independent evolution of business logic
- Supports Domain-Driven Design tactical patterns (aggregates, value objects, domain events)
- Well-established pattern for financial systems requiring strong invariants

**Alternatives Considered**:
- **.NET 8 LTS**: Rejected because constitution specifies .NET 10
- **Vertical Slice Architecture**: Rejected because constitution mandates DDD with strict layer separation
- **Modular Monolith**: Rejected because single bounded context doesn't require module boundaries yet

### Decision 2: PostgreSQL 17 with Append-Only Ledger

**Chosen**: PostgreSQL 17 with ledger entries stored in append-only table, no UPDATE/DELETE operations

**Rationale**:
- Constitution mandates PostgreSQL 17+ as database
- Append-only aligns with immutability requirement (FR-002)
- JSONB support for flexible metadata storage (audit fields, fleet IDs)
- ACID transactions ensure double-entry integrity within account
- Strong consistency for financial data (no eventual consistency needed)
- Excellent performance for sequential writes (ledger appends)

**Alternatives Considered**:
- **Event Sourcing**: Rejected as over-engineering for MVP; ledger itself is already event log
- **Time-series Database**: Rejected; ledger needs full ACID, not time-series optimizations
- **NoSQL (MongoDB)**: Rejected; constitution mandates PostgreSQL; need strong consistency

### Decision 3: Separate Domain and Persistence Entities

**Chosen**: Domain entities in Domain layer, separate EF Core persistence entities in Infrastructure layer with explicit mappers

**Rationale**:
- Constitution MANDATES separation (NON-NEGOTIABLE)
- Domain entities enforce invariants with private setters
- EF Core requires public setters for materialization
- Separation prevents EF concerns (change tracking, navigation properties) from polluting domain
- Enables domain evolution independent of database schema
- Mappers provide explicit control over data transformations

**Alternatives Considered**:
- **Single Entity Model**: Rejected; constitution explicitly forbids this
- **Anemic Domain Model**: Rejected; violates DDD principles in constitution

### Decision 4: Result Pattern for All Command/Query Handlers

**Chosen**: All handlers return `Result<T>` with typed errors (ValidationError, NotFoundError, ConflictError)

**Rationale**:
- Constitution mandates Result pattern over exceptions (NON-NEGOTIABLE)
- Business rule violations (idempotency, inactive accounts) are expected outcomes, not exceptions
- Explicit error handling visible in code signatures
- Controllers map Result to HTTP status codes via middleware
- Improves debugging by making failure paths explicit

**Alternatives Considered**:
- **Exceptions for Business Logic**: Rejected; constitution explicitly forbids
- **OneOf Library**: Rejected; custom Result type provides better control and error semantics

### Decision 5: Fixed-Point Decimal for Money

**Chosen**: Custom `Money` value object wrapping `decimal` with validation

**Rationale**:
- Financial calculations require exact precision (no floating-point rounding errors)
- C# `decimal` is 128-bit fixed-point, ideal for currency
- Money value object encapsulates validation (non-negative, max 2 decimal places for USD)
- Prevents primitive obsession
- Constitution requires fixed-point arithmetic (FR-018)

**Alternatives Considered**:
- **double/float**: Rejected; precision errors are unacceptable for financial data
- **long (cents)**: Rejected; decimal is idiomatic in .NET and avoids manual conversion

### Decision 6: Idempotency via Unique Constraints

**Chosen**: Database-level unique constraints on (tenant_id, ride_id) and (tenant_id, payment_reference_id) plus application-level idempotency checks

**Rationale**:
- Database constraints provide ultimate safety net (prevents duplicates even under race conditions)
- Application checks provide fast feedback with meaningful error messages
- Aligns with constitution's resilience requirements
- Cost: negligible; unique index overhead minimal

**Alternatives Considered**:
- **Application-Only Checks**: Rejected; race conditions could allow duplicates
- **Distributed Lock (Redis)**: Rejected as over-engineering; database constraint sufficient

### Decision 7: Tenant Isolation via Row-Level Filtering

**Chosen**: Every query filtered by tenant_id, enforced at repository level; tenant_id extracted from JWT claims in middleware

**Rationale**:
- Constitution mandates zero tenant data leakage (FR-015, SC-005)
- Repository pattern centralizes tenant filtering logic
- Middleware extracts tenant_id once per request (from JWT)
- Fail-safe: repositories reject queries without tenant context
- PostgreSQL Row-Level Security (RLS) considered but deferred to Phase 2

**Alternatives Considered**:
- **Separate Database Per Tenant**: Rejected; over-engineering for MVP; management complexity too high
- **Schema Per Tenant**: Rejected; migration complexity, connection pooling issues
- **No Tenant Isolation**: Rejected; constitution violation

### Decision 8: Minimal APIs (ASP.NET Core 10)

**Chosen**: ASP.NET Core 10 Minimal APIs for HTTP endpoints

**Rationale**:
- Lightweight, reduces boilerplate compared to MVC controllers
- Constitution aligns with modern .NET patterns
- Result pattern maps naturally to IResult return types
- Sufficient for RESTful API (no complex view rendering needed)

**Alternatives Considered**:
- **MVC Controllers**: Rejected; unnecessary overhead for API-only service
- **gRPC**: Rejected; REST more suitable for HTTP-based invoicing workflows

### Decision 9: OpenTelemetry for Observability

**Chosen**: OpenTelemetry SDK with Serilog for structured logging, distributed tracing enabled

**Rationale**:
- Constitution mandates OpenTelemetry (NON-NEGOTIABLE)
- Vendor-neutral telemetry standard
- Correlation IDs automatic across service boundaries
- Serilog provides structured logging with [LoggerMessage] source generation
- Performance: minimal overhead with proper configuration

**Alternatives Considered**:
- **Application Insights Only**: Rejected; vendor lock-in, constitution specifies OpenTelemetry
- **No Observability**: Rejected; constitution mandate, critical for financial auditing

### Decision 10: Polly for Database Resilience

**Chosen**: Polly retry policy for PostgreSQL transient failures (5 retries, exponential backoff, 30s timeout)

**Rationale**:
- Constitution mandates resilience patterns (NON-NEGOTIABLE)
- Transient database failures (network hiccups, connection pool exhaustion) should retry
- Exponential backoff prevents overwhelming database
- 5 retries per constitution database standards
- 30s timeout per constitution

**Alternatives Considered**:
- **EF Core Built-In Retry**: Rejected; Polly provides more control and circuit breaker capability
- **No Retry**: Rejected; constitution violation

## Best Practices Applied

### Domain-Driven Design
- Account as aggregate root enforcing ledger invariants
- LedgerEntry as value object (immutable)
- Money as value object (encapsulates validation)
- Repository abstractions in domain layer
- Domain events for future extensibility (out of scope for MVP)

### Clean Architecture
- Domain layer: zero dependencies on infrastructure
- Application layer: orchestrates domain operations
- Infrastructure layer: EF Core, PostgreSQL, external concerns
- API layer: HTTP endpoint mapping, middleware

### Performance Optimization
- AsNoTracking() for all read queries
- Projections instead of loading full entities
- Indexed columns: tenant_id, account_id, ride_id, payment_reference_id, created_at
- Pagination for ledger entries, invoices, statements

### Security
- Tenant isolation enforced at repository level
- JWT authentication with tenant_id claim extraction
- Input validation via FluentValidation
- SQL injection prevention via parameterized queries (EF Core default)

## Reference Documentation

- Constitution: `.specify/memory/constitution.md`
- Core Principles: `preRequisites/core-principles-dotnet.md`
- .NET 10 Documentation: https://learn.microsoft.com/en-us/dotnet/
- PostgreSQL 17 Documentation: https://www.postgresql.org/docs/17/
- EF Core 10 Documentation: https://learn.microsoft.com/en-us/ef/core/
