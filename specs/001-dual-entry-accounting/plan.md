# Implementation Plan: Dual-Entry Accounting & Invoicing Service

**Branch**: `001-dual-entry-accounting` | **Date**: 2026-02-09 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/001-dual-entry-accounting/spec.md`

## Summary

Implement a production-grade, multi-tenant dual-entry accounting service that serves as the financial system of record for ride-based billing. The system records ride charges and payment receipts using immutable double-entry ledger, calculates balances on-demand, and generates invoices at multiple frequencies (per-ride, daily, weekly, monthly). Core capabilities include idempotent transaction recording, complete audit trails, tenant isolation, and sub-100ms ledger append performance with strong consistency guarantees.

**Technical Approach**: Microservice built with .NET 10 using Clean Architecture/DDD tactical patterns. Domain layer enforces double-entry invariants and idempotency. PostgreSQL stores ledger as append-only event log with JSONB for metadata. EF Core with separate persistence entities. RESTful API with Result pattern for all operations. OpenTelemetry for observability. All code production-grade from first implementation per constitution requirements.

## Technical Context

**Language/Version**: C# / .NET 10  
**Primary Dependencies**: ASP.NET Core 10 (Minimal APIs), Entity Framework Core 10, FluentValidation, Polly, Serilog, OpenTelemetry  
**Storage**: PostgreSQL 17+ (ledger entries append-only, JSONB for metadata, strong consistency)  
**Testing**: xUnit, Testcontainers (PostgreSQL), FluentAssertions  
**Target Platform**: Linux containers (Docker), Kubernetes-ready with health endpoints  
**Project Type**: Single microservice (backend API only)  
**Performance Goals**: <100ms p95 ledger append latency, <500ms p95 balance calculation for 10K entries, <2s invoice generation for 100 line items  
**Constraints**: Fixed-point decimal arithmetic mandatory (no double/float), immutable ledger (no updates/deletes), tenant isolation enforced at database level  
**Scale/Scope**: 10K+ accounts per tenant, 1M+ ledger entries per account annually, 100 concurrent transactions/second per tenant

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### ✅ PASS - All Gates Clear

**I. Production-Grade Code**
- ✅ No placeholders or "TODO" implementations allowed
- ✅ Task.WhenAll for bulk invoice generation and statement queries
- ✅ Polly resilience policies configured for PostgreSQL connections
- ✅ CancellationToken propagated through all async operations
- ✅ Result pattern replaces exceptions for business logic
- ✅ Structured logging with [LoggerMessage] attribute
- ✅ AsNoTracking() for all read queries (balance, invoices, statements)

**II. Domain-Driven Design & Clean Architecture**
- ✅ Account aggregate root enforces ledger invariants
- ✅ LedgerEntry value object immutable with private setters
- ✅ Domain layer has zero infrastructure dependencies
- ✅ Separate domain entities from EF Core persistence entities
- ✅ Repository abstractions in domain, implementations in infrastructure
- ✅ Application layer uses explicit handlers (no MediatR)

**III. Result Pattern Over Exceptions**
- ✅ All command handlers return Result<T>
- ✅ Validation errors return Result.Failure(ValidationError)
- ✅ Idempotency violations return Result.Failure(ConflictError)
- ✅ Inactive account rejections return Result.Failure(ValidationError)
- ✅ Query failures return Result<T> with NotFoundError

**IV. Resilience & Fault Tolerance**
- ✅ Polly retry policy for transient PostgreSQL failures (5 retries, exponential backoff)
- ✅ Circuit breaker not required (single database, no external APIs)
- ✅ Database timeout set to 30s per constitution
- ✅ Health endpoints: /health/live, /health/ready (checks PostgreSQL)

**V. Observability & Performance**
- ✅ OpenTelemetry configured for traces, metrics, logs
- ✅ Correlation IDs on all API requests
- ✅ Structured logging with event IDs (1-999: Info, 2000-2999: Error)
- ✅ Performance targets specified (<100ms ledger, <500ms balance, <2s invoices)

**VI. Data Consistency & Event-Driven Architecture**
- ✅ CQRS: Commands modify ledger, queries return projections
- ✅ Strong consistency within account aggregate (single transaction)
- ✅ No distributed transactions (single bounded context)
- ✅ Outbox pattern NOT required (no integration events in MVP)
- ✅ Idempotency enforced via unique constraints on ride_id and payment_reference_id

**Technology Stack Compliance**
- ✅ .NET 10 runtime
- ✅ PostgreSQL 17+ database
- ✅ EF Core 10 ORM  
- ✅ FluentValidation for input validation
- ✅ Polly for resilience
- ✅ Serilog for logging
- ✅ OpenTelemetry for tracing

**No Violations** — Design fully compliant with constitution.

## Project Structure

### Documentation (this feature)

```text
specs/001-dual-entry-accounting/
├── plan.md              # This file
├── research.md          # Technology decisions and patterns
├── data-model.md        # Entity designs and database schema
├── quickstart.md        # Implementation scenarios
├── contracts/           # API endpoint specifications
│   ├── accounts.md
│   ├── ledger.md
│   ├── invoices.md
│   └── statements.md
└── spec.md              # Feature specification (already exists)
```

### Source Code (repository root)

```text
src/
├── RideLedger.Domain/
│   ├── Accounts/
│   │   ├── Account.cs                    # Aggregate root
│   │   ├── AccountId.cs                  # Value object
│   │   ├── AccountType.cs                # Enum
│   │   ├── AccountStatus.cs              # Enum
│   │   └── IAccountRepository.cs         # Repository abstraction
│   ├── Ledger/
│   │   ├── LedgerEntry.cs                # Value object (immutable)
│   │   ├── LedgerEntryId.cs              # Value object
│   │   ├── LedgerAccountType.cs          # Enum (AR, Cash, Revenue)
│   │   ├── Money.cs                      # Value object (decimal wrapper)
│   │   ├── RideCharge.cs                 # Entity
│   │   ├── Payment.cs                    # Entity
│   │   └── ILedgerRepository.cs          # Repository abstraction
│   ├── Invoices/
│   │   ├── Invoice.cs                    # Entity
│   │   ├── InvoiceNumber.cs              # Value object
│   │   ├── InvoiceLine.cs                # Value object
│   │   ├── BillingFrequency.cs           # Enum
│   │   └── IInvoiceRepository.cs         # Repository abstraction
│   ├── Common/
│   │   ├── Result.cs                     # Result pattern implementation
│   │   ├── Error.cs                      # Error types
│   │   ├── IAuditableEntity.cs           # Audit metadata interface
│   │   └── DomainException.cs            # For unexpected failures only
│   └── RideLedger.Domain.csproj
│
├── RideLedger.Application/
│   ├── Accounts/
│   │   ├── Commands/
│   │   │   ├── CreateAccountCommand.cs
│   │   │   ├── CreateAccountHandler.cs
│   │   │   └── CreateAccountValidator.cs
│   │   └── Queries/
│   │       ├── GetAccountBalanceQuery.cs
│   │       ├── GetAccountBalanceHandler.cs
│   │       └── AccountBalanceDto.cs
│   ├── Ledger/
│   │   ├── Commands/
│   │   │   ├── RecordRideChargeCommand.cs
│   │   │   ├── RecordRideChargeHandler.cs
│   │   │   ├── RecordPaymentCommand.cs
│   │   │   ├── RecordPaymentHandler.cs
│   │   │   └── LedgerCommandValidators.cs
│   │   └── Queries/
│   │       ├── GetLedgerEntriesQuery.cs
│   │       ├── GetLedgerEntriesHandler.cs
│   │       └── LedgerEntryDto.cs
│   ├── Invoices/
│   │   ├── Commands/
│   │   │   ├── GenerateInvoiceCommand.cs
│   │   │   ├── GenerateInvoiceHandler.cs
│   │   │   └── GenerateInvoiceValidator.cs
│   │   └── Queries/
│   │       ├── GetInvoiceQuery.cs
│   │       ├── GetInvoiceHandler.cs
│   │       └── InvoiceDto.cs
│   ├── Statements/
│   │   └── Queries/
│   │       ├── GetAccountStatementQuery.cs
│   │       ├── GetAccountStatementHandler.cs
│   │       └── AccountStatementDto.cs
│   └── RideLedger.Application.csproj
│
├── RideLedger.Infrastructure/
│   ├── Persistence/
│   │   ├── RideLedgerDbContext.cs
│   │   ├── Configurations/
│   │   │   ├── AccountEntityConfiguration.cs
│   │   │   ├── LedgerEntryEntityConfiguration.cs
│   │   │   ├── RideChargeEntityConfiguration.cs
│   │   │   ├── PaymentEntityConfiguration.cs
│   │   │   └── InvoiceEntityConfiguration.cs
│   │   ├── Entities/                     # Persistence entities (EF models)
│   │   │   ├── AccountEntity.cs
│   │   │   ├── LedgerEntryEntity.cs
│   │   │   ├── RideChargeEntity.cs
│   │   │   ├── PaymentEntity.cs
│   │   │   └── InvoiceEntity.cs
│   │   ├── Mappers/                      # Domain <-> Persistence mapping
│   │   │   ├── AccountMapper.cs
│   │   │   ├── LedgerMapper.cs
│   │   │   └── InvoiceMapper.cs
│   │   └── Repositories/
│   │       ├── AccountRepository.cs
│   │       ├── LedgerRepository.cs
│   │       └── InvoiceRepository.cs
│   ├── Migrations/                       # EF Core migrations
│   └── RideLedger.Infrastructure.csproj
│
├── RideLedger.Api/
│   ├── Endpoints/
│   │   ├── AccountEndpoints.cs
│   │   ├── LedgerEndpoints.cs
│   │   ├── InvoiceEndpoints.cs
│   │   └── StatementEndpoints.cs
│   ├── Middleware/
│   │   ├── GlobalExceptionHandler.cs
│   │   └── TenantIsolationMiddleware.cs
│   ├── Extensions/
│   │   ├── ResultExtensions.cs           # Maps Result -> IResult
│   │   └── ServiceCollectionExtensions.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Program.cs
│   └── RideLedger.Api.csproj
│
└── RideLedger.sln

tests/
├── RideLedger.Domain.Tests/
│   ├── Accounts/
│   │   └── AccountTests.cs
│   ├── Ledger/
│   │   ├── LedgerEntryTests.cs
│   │   ├── RideChargeTests.cs
│   │   └── PaymentTests.cs
│   └── RideLedger.Domain.Tests.csproj
│
├── RideLedger.Application.Tests/
│   ├── Accounts/
│   │   └── CreateAccountHandlerTests.cs
│   ├── Ledger/
│   │   ├── RecordRideChargeHandlerTests.cs
│   │   └── RecordPaymentHandlerTests.cs
│   └── RideLedger.Application.Tests.csproj
│
└── RideLedger.Integration.Tests/
    ├── Setup/
    │   └── PostgreSqlContainer.cs         # Testcontainers setup
    ├── Ledger/
    │   ├── RideChargeIntegrationTests.cs
    │   └── PaymentIntegrationTests.cs
    ├── Invoices/
    │   └── InvoiceGenerationTests.cs
    └── RideLedger.Integration.Tests.csproj
```

**Structure Decision**: Selected single microservice (Option 1) as this is a single bounded context (Accounting). Clean Architecture with explicit layer separation: Domain → Application → Infrastructure → API. Tests mirror source structure. No frontend in this feature (API only).

## Complexity Tracking

**No Violations** — All implementation choices comply with constitution principles. No complexity tracking required.
