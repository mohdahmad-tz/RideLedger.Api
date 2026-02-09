# Tasks: Dual-Entry Accounting & Invoicing Service

**Input**: Design documents from `specs/001-dual-entry-accounting/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

Paths assume single project structure from plan.md:
- **Domain**: `src/RideLedger.Domain/`
- **Application**: `src/RideLedger.Application/`
- **Infrastructure**: `src/RideLedger.Infrastructure/`
- **API**: `src/RideLedger.Api/`
- **Tests**: `tests/RideLedger.*.Tests/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create solution file RideLedger.sln at repository root
- [ ] T002 [P] Create RideLedger.Domain class library project (net10.0) in src/
- [ ] T003 [P] Create RideLedger.Application class library project (net10.0) in src/
- [ ] T004 [P] Create RideLedger.Infrastructure class library project (net10.0) in src/
- [ ] T005 [P] Create RideLedger.Api web project (net10.0) in src/
- [ ] T006 [P] Create RideLedger.Domain.Tests xunit project in tests/
- [ ] T007 [P] Create RideLedger.Application.Tests xunit project in tests/
- [ ] T008 [P] Create RideLedger.Integration.Tests xunit project in tests/
- [ ] T009 Add project references per plan.md dependency graph
- [ ] T010 [P] Add NuGet packages to RideLedger.Application (FluentValidation)
- [ ] T011 [P] Add NuGet packages to RideLedger.Infrastructure (EF Core, Npgsql, Polly)
- [ ] T012 [P] Add NuGet packages to RideLedger.Api (Serilog, OpenTelemetry)
- [ ] T013 [P] Add NuGet packages to test projects (xUnit, FluentAssertions, Testcontainers)
- [ ] T014 [P] Create .editorconfig at repository root with StyleCop rules
- [ ] T015 [P] Create Directory.Build.props with common build properties
- [ ] T016 [P] Create .gitignore for .NET projects (bin/, obj/, *.user)
- [ ] T017 [P] Create .dockerignore for containerization

**Checkpoint**: Solution compiles, all projects reference correctly

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [ ] T018 [P] [FOUND] Create Result<T> pattern in src/RideLedger.Domain/Common/Result.cs
- [ ] T019 [P] [FOUND] Create Error types in src/RideLedger.Domain/Common/Error.cs (ValidationError, NotFoundError, ConflictError)
- [ ] T020 [P] [FOUND] Create TenantId value object in src/RideLedger.Domain/Common/TenantId.cs
- [ ] T021 [P] [FOUND] Create Currency enum in src/RideLedger.Domain/Common/Currency.cs
- [ ] T022 [P] [FOUND] Create Money value object in src/RideLedger.Domain/Common/Money.cs with validation
- [ ] T023 [P] [FOUND] Create AccountType enum in src/RideLedger.Domain/Accounts/AccountType.cs
- [ ] T024 [P] [FOUND] Create AccountStatus enum in src/RideLedger.Domain/Accounts/AccountStatus.cs
- [ ] T025 [P] [FOUND] Create AccountId value object in src/RideLedger.Domain/Accounts/AccountId.cs
- [ ] T026 [P] [FOUND] Create LedgerAccountType enum in src/RideLedger.Domain/Ledger/LedgerAccountType.cs
- [ ] T027 [P] [FOUND] Create SourceType enum in src/RideLedger.Domain/Ledger/SourceType.cs
- [ ] T028 [FOUND] Create Account aggregate in src/RideLedger.Domain/Accounts/Account.cs with Create factory and Activate/Deactivate methods
- [ ] T029 [FOUND] Create IAccountRepository interface in src/RideLedger.Domain/Accounts/IAccountRepository.cs
- [ ] T030 [P] [FOUND] Create RideLedgerDbContext in src/RideLedger.Infrastructure/Persistence/RideLedgerDbContext.cs
- [ ] T031 [P] [FOUND] Create AccountEntity (persistence model) in src/RideLedger.Infrastructure/Persistence/Entities/AccountEntity.cs
- [ ] T032 [FOUND] Create AccountEntityConfiguration in src/RideLedger.Infrastructure/Persistence/Configurations/AccountEntityConfiguration.cs with indexes
- [ ] T033 [FOUND] Create AccountMapper in src/RideLedger.Infrastructure/Persistence/Mappers/AccountMapper.cs (domain ↔ persistence)
- [ ] T034 [FOUND] Create AccountRepository in src/RideLedger.Infrastructure/Persistence/Repositories/AccountRepository.cs with tenant isolation
- [ ] T035 [FOUND] Create IUnitOfWork interface in src/RideLedger.Domain/Common/IUnitOfWork.cs
- [ ] T036 [FOUND] Implement UnitOfWork in src/RideLedger.Infrastructure/Persistence/UnitOfWork.cs wrapping DbContext.SaveChanges
- [ ] T037 [P] [FOUND] Create CreateAccountCommand in src/RideLedger.Application/Accounts/Commands/CreateAccountCommand.cs
- [ ] T038 [P] [FOUND] Create CreateAccountValidator in src/RideLedger.Application/Accounts/Commands/CreateAccountValidator.cs using FluentValidation
- [ ] T039 [FOUND] Create CreateAccountHandler in src/RideLedger.Application/Accounts/Commands/CreateAccountHandler.cs returning Result
- [ ] T040 [FOUND] Create CreateAccountRequest/Response DTOs in src/RideLedger.Api/Contracts/Accounts/
- [ ] T041 [FOUND] Create AccountEndpoints in src/RideLedger.Api/Endpoints/AccountEndpoints.cs with POST /api/v1/accounts
- [ ] T042 [FOUND] Create ResultExtensions in src/RideLedger.Api/Extensions/ResultExtensions.cs to map Result → IResult
- [ ] T043 [P] [FOUND] Create GlobalExceptionHandler middleware in src/RideLedger.Api/Middleware/GlobalExceptionHandler.cs
- [ ] T044 [P] [FOUND] Create TenantIsolationMiddleware in src/RideLedger.Api/Middleware/TenantIsolationMiddleware.cs to extract tenant_id from JWT
- [ ] T045 [FOUND] Configure Serilog in src/RideLedger.Api/Program.cs with structured logging
- [ ] T046 [FOUND] Configure OpenTelemetry in src/RideLedger.Api/Program.cs (traces, metrics, logs)
- [ ] T047 [FOUND] Configure Polly resilience policies in src/RideLedger.Api/Extensions/ServiceCollectionExtensions.cs for PostgreSQL (5 retries, exponential backoff)
- [ ] T048 [FOUND] Configure health endpoints in src/RideLedger.Api/Program.cs (/health/live, /health/ready with PostgreSQL check)
- [ ] T049 [FOUND] Add connection string to src/RideLedger.Api/appsettings.json for PostgreSQL
- [ ] T050 [FOUND] Create initial EF Core migration in src/RideLedger.Infrastructure/Migrations/ for accounts table
- [ ] T051 [FOUND] Register all services in DI container (repositories, handlers, validators, DbContext)

**Checkpoint**: Foundation ready - API starts, health checks pass, can create accounts

---

## Phase 3: User Story 1 - Record Ride Charges to Ledger (Priority: P1) 🎯 MVP

**Goal**: Record ride service charges using double-entry bookkeeping with idempotency

**Independent Test**: Create account, post ride charge, verify 2 ledger entries created with matching amounts

- [ ] T052 [P] [US1] Create LedgerEntryId value object in src/RideLedger.Domain/Ledger/LedgerEntryId.cs
- [ ] T053 [P] [US1] Create RideChargeId value object in src/RideLedger.Domain/Ledger/RideChargeId.cs
- [ ] T054 [US1] Create LedgerEntry value object (record) in src/RideLedger.Domain/Ledger/LedgerEntry.cs with CreateDebit/CreateCredit factories
- [ ] T055 [US1] Create RideCharge entity in src/RideLedger.Domain/Ledger/RideCharge.cs with Create factory method that returns (RideCharge, LedgerEntry AR, LedgerEntry Revenue)
- [ ] T056 [US1] Create ILedgerRepository interface in src/RideLedger.Domain/Ledger/ILedgerRepository.cs with AddRideChargeAsync, AddLedgerEntryAsync, RideChargeExistsAsync methods
- [ ] T057 [P] [US1] Create LedgerEntryEntity in src/RideLedger.Infrastructure/Persistence/Entities/LedgerEntryEntity.cs
- [ ] T058 [P] [US1] Create RideChargeEntity in src/RideLedger.Infrastructure/Persistence/Entities/RideChargeEntity.cs
- [ ] T059 [US1] Create LedgerEntryEntityConfiguration in src/RideLedger.Infrastructure/Persistence/Configurations/LedgerEntryEntityConfiguration.cs with indexes and check constraint
- [ ] T060 [US1] Create RideChargeEntityConfiguration in src/RideLedger.Infrastructure/Persistence/Configurations/RideChargeEntityConfiguration.cs with unique constraint on (tenant_id, account_id, ride_id)
- [ ] T061 [US1] Create LedgerMapper in src/RideLedger.Infrastructure/Persistence/Mappers/LedgerMapper.cs for LedgerEntry and RideCharge
- [ ] T062 [US1] Implement LedgerRepository in src/RideLedger.Infrastructure/Persistence/Repositories/LedgerRepository.cs with tenant isolation
- [ ] T063 [P] [US1] Create RecordRideChargeCommand in src/RideLedger.Application/Ledger/Commands/RecordRideChargeCommand.cs
- [ ] T064 [P] [US1] Create RecordRideChargeValidator in src/RideLedger.Application/Ledger/Commands/RecordRideChargeValidator.cs (fare > 0, service date not future, etc.)
- [ ] T065 [US1] Create RecordRideChargeHandler in src/RideLedger.Application/Ledger/Commands/RecordRideChargeHandler.cs with idempotency check, account validation, and ledger entry creation
- [ ] T066 [US1] Add [LoggerMessage] attributes to RecordRideChargeHandler for structured logging (events 1001, 2001)
- [ ] T067 [US1] Create RecordRideChargeRequest/Response DTOs in src/RideLedger.Api/Contracts/Ledger/
- [ ] T068 [US1] Create LedgerEndpoints in src/RideLedger.Api/Endpoints/LedgerEndpoints.cs with POST /api/v1/ledger/ride-charges
- [ ] T069 [US1] Map Result errors to HTTP status codes in LedgerEndpoints (400, 404, 409, 422, 500)
- [ ] T070 [US1] Create EF Core migration for ledger_entries and ride_charges tables
- [ ] T071 [P] [US1] Create RideChargeTests in tests/RideLedger.Domain.Tests/Ledger/RideChargeTests.cs testing factory method, invariants, and idempotency key
- [ ] T072 [P] [US1] Create RecordRideChargeHandlerTests in tests/RideLedger.Application.Tests/Ledger/RecordRideChargeHandlerTests.cs with mocked repositories
- [ ] T073 [US1] Create RideChargeIntegrationTests in tests/RideLedger.Integration.Tests/Ledger/RideChargeIntegrationTests.cs with Testcontainers PostgreSQL

**Checkpoint**: User Story 1 complete - Can record ride charges, idempotency enforced, 2 ledger entries created, tests pass

---

## Phase 4: User Story 2 - Record Payment Receipts to Ledger (Priority: P1) 🎯 MVP

**Goal**: Record payment receipts using double-entry bookkeeping with support for partial/over/advance payments

**Independent Test**: Create account, post payment, verify 2 ledger entries created (Cash debit, AR credit)

- [ ] T074 [P] [US2] Create PaymentId value object in src/RideLedger.Domain/Ledger/PaymentId.cs
- [ ] T075 [US2] Create Payment entity in src/RideLedger.Domain/Ledger/Payment.cs with Create factory method that returns (Payment, LedgerEntry Cash, LedgerEntry AR)
- [ ] T076 [US2] Add AddPaymentAsync and PaymentExistsAsync methods to ILedgerRepository in src/RideLedger.Domain/Ledger/ILedgerRepository.cs
- [ ] T077 [P] [US2] Create PaymentEntity in src/RideLedger.Infrastructure/Persistence/Entities/PaymentEntity.cs
- [ ] T078 [US2] Create PaymentEntityConfiguration in src/RideLedger.Infrastructure/Persistence/Configurations/PaymentEntityConfiguration.cs with unique constraint on (tenant_id, payment_reference_id)
- [ ] T079 [US2] Update LedgerMapper in src/RideLedger.Infrastructure/Persistence/Mappers/LedgerMapper.cs to support Payment mapping
- [ ] T080 [US2] Implement AddPaymentAsync and PaymentExistsAsync in src/RideLedger.Infrastructure/Persistence/Repositories/LedgerRepository.cs
- [ ] T081 [P] [US2] Create RecordPaymentCommand in src/RideLedger.Application/Ledger/Commands/RecordPaymentCommand.cs
- [ ] T082 [P] [US2] Create RecordPaymentValidator in src/RideLedger.Application/Ledger/Commands/RecordPaymentValidator.cs (amount > 0, payment date not future)
- [ ] T083 [US2] Create RecordPaymentHandler in src/RideLedger.Application/Ledger/Commands/RecordPaymentHandler.cs with idempotency check and ledger entry creation
- [ ] T084 [US2] Add [LoggerMessage] attributes to RecordPaymentHandler for structured logging (events 1002, 2002)
- [ ] T085 [US2] Create RecordPaymentRequest/Response DTOs in src/RideLedger.Api/Contracts/Ledger/
- [ ] T086 [US2] Add POST /api/v1/ledger/payments endpoint to src/RideLedger.Api/Endpoints/LedgerEndpoints.cs
- [ ] T087 [US2] Create EF Core migration for payments table
- [ ] T088 [P] [US2] Create PaymentTests in tests/RideLedger.Domain.Tests/Ledger/PaymentTests.cs testing factory method and partial/over/advance payment scenarios
- [ ] T089 [P] [US2] Create RecordPaymentHandlerTests in tests/RideLedger.Application.Tests/Ledger/RecordPaymentHandlerTests.cs
- [ ] T090 [US2] Create PaymentIntegrationTests in tests/RideLedger.Integration.Tests/Ledger/PaymentIntegrationTests.cs testing partial payments, over-payments, advance payments

**Checkpoint**: User Story 2 complete - Can record payments, partial/over/advance payments supported, idempotency enforced, tests pass

---

## Phase 5: User Story 3 - Calculate Account Balances (Priority: P2)

**Goal**: Calculate current account balance on-demand using Balance = Total Debits - Total Credits formula

**Independent Test**: Post charges and payments, calculate balance, verify formula

- [ ] T091 [US3] Add GetAccountBalanceAsync method to ILedgerRepository in src/RideLedger.Domain/Ledger/ILedgerRepository.cs
- [ ] T092 [US3] Implement GetAccountBalanceAsync in src/RideLedger.Infrastructure/Persistence/Repositories/LedgerRepository.cs with optimized SQL (SUM aggregation on AR entries only, AsNoTracking)
- [ ] T093 [P] [US3] Create GetAccountBalanceQuery in src/RideLedger.Application/Accounts/Queries/GetAccountBalanceQuery.cs
- [ ] T094 [US3] Create GetAccountBalanceHandler in src/RideLedger.Application/Accounts/Queries/GetAccountBalanceHandler.cs with balance calculation logic
- [ ] T095 [US3] Create AccountBalanceDto in src/RideLedger.Application/Accounts/Queries/AccountBalanceDto.cs
- [ ] T096 [US3] Add GET /api/v1/accounts/{accountId}/balance endpoint to src/RideLedger.Api/Endpoints/AccountEndpoints.cs
- [ ] T097 [P] [US3] Create GetAccountBalanceHandlerTests in tests/RideLedger.Application.Tests/Accounts/GetAccountBalanceHandlerTests.cs testing various balance scenarios
- [ ] T098 [US3] Create BalanceCalculationIntegrationTests in tests/RideLedger.Integration.Tests/Accounts/ testing p95 < 500ms for 10K entries

**Checkpoint**: User Story 3 complete - Balance calculation works, formula verified, performance targets met

---

## Phase 6: User Story 4 - Generate Basic Invoices (Priority: P2)

**Goal**: Generate invoices on-demand for date range with line items, payments applied, and ledger traceability

**Independent Test**: Post charges and payments, generate invoice, verify line items, subtotal, outstanding balance

- [ ] T099 [P] [US4] Create InvoiceId value object in src/RideLedger.Domain/Invoices/InvoiceId.cs
- [ ] T100 [P] [US4] Create InvoiceNumber value object in src/RideLedger.Domain/Invoices/InvoiceNumber.cs with generation logic (INV-YYYY-MM-###)
- [ ] T101 [P] [US4] Create InvoiceLine record in src/RideLedger.Domain/Invoices/InvoiceLine.cs
- [ ] T102 [P] [US4] Create PaymentApplied record in src/RideLedger.Domain/Invoices/PaymentApplied.cs
- [ ] T103 [P] [US4] Create DateRange value object in src/RideLedger.Domain/Common/DateRange.cs
- [ ] T104 [US4] Create Invoice entity in src/RideLedger.Domain/Invoices/Invoice.cs with Generate factory method
- [ ] T105 [US4] Create IInvoiceRepository interface in src/RideLedger.Domain/Invoices/IInvoiceRepository.cs with AddAsync, GetByIdAsync, GetNextInvoiceNumberAsync methods
- [ ] T106 [US4] Add GetLedgerEntriesForPeriodAsync method to ILedgerRepository for fetching charge and payment entries by date range
- [ ] T107 [US4] Implement GetLedgerEntriesForPeriodAsync in src/RideLedger.Infrastructure/Persistence/Repositories/LedgerRepository.cs with AsNoTracking and date range filtering
- [ ] T108 [P] [US4] Create InvoiceEntity in src/RideLedger.Infrastructure/Persistence/Entities/InvoiceEntity.cs with JSONB for lines and payments_applied
- [ ] T109 [US4] Create InvoiceEntityConfiguration in src/RideLedger.Infrastructure/Persistence/Configurations/InvoiceEntityConfiguration.cs with unique constraint on (tenant_id, invoice_number)
- [ ] T110 [US4] Create InvoiceMapper in src/RideLedger.Infrastructure/Persistence/Mappers/InvoiceMapper.cs (serialize lines and payments to JSONB)
- [ ] T111 [US4] Implement InvoiceRepository in src/RideLedger.Infrastructure/Persistence/Repositories/InvoiceRepository.cs
- [ ] T112 [P] [US4] Create GenerateInvoiceCommand in src/RideLedger.Application/Invoices/Commands/GenerateInvoiceCommand.cs
- [ ] T113 [P] [US4] Create GenerateInvoiceValidator in src/RideLedger.Application/Invoices/Commands/GenerateInvoiceValidator.cs (end >= start, date range valid)
- [ ] T114 [US4] Create GenerateInvoiceHandler in src/RideLedger.Application/Invoices/Commands/GenerateInvoiceHandler.cs with ledger entry aggregation and invoice generation
- [ ] T115 [US4] Add [LoggerMessage] attributes to GenerateInvoiceHandler (events 1003, 2003)
- [ ] T116 [US4] Create GenerateInvoiceRequest/Response DTOs in src/RideLedger.Api/Contracts/Invoices/
- [ ] T117 [US4] Create InvoiceEndpoints in src/RideLedger.Api/Endpoints/InvoiceEndpoints.cs with POST /api/v1/invoices and GET /api/v1/invoices/{id}
- [ ] T118 [US4] Create EF Core migration for invoices table
- [ ] T119 [P] [US4] Create InvoiceTests in tests/RideLedger.Domain.Tests/Invoices/InvoiceTests.cs testing generation logic, immutability, and calculations
- [ ] T120 [P] [US4] Create GenerateInvoiceHandlerTests in tests/RideLedger.Application.Tests/Invoices/GenerateInvoiceHandlerTests.cs
- [ ] T121 [US4] Create InvoiceGenerationIntegrationTests in tests/RideLedger.Integration.Tests/Invoices/ testing p95 < 2s for 100 line items and ledger traceability

**Checkpoint**: User Story 4 complete - Can generate invoices with correct calculations, ledger traceability verified, immutability enforced, tests pass

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] T122 [P] [POLISH] Create GET /api/v1/ledger/entries endpoint to query ledger entries with pagination and date filtering
- [ ] T123 [P] [POLISH] Create GetLedgerEntriesQuery and Handler in src/RideLedger.Application/Ledger/Queries/
- [ ] T124 [P] [POLISH] Create GET /api/v1/invoices endpoint to list invoices for an account with pagination
- [ ] T125 [P] [POLISH] Create ListInvoicesQuery and Handler in src/RideLedger.Application/Invoices/Queries/
- [ ] T126 [P] [POLISH] Add XML documentation comments to all public APIs in Domain layer
- [ ] T127 [P] [POLISH] Add XML documentation to all DTOs in API layer
- [ ] T128 [P] [POLISH] Create seed data script for development/testing in src/RideLedger.Api/SeedData/
- [ ] T129 [P] [POLISH] Add API versioning support (Microsoft.AspNetCore.Mvc.Versioning)
- [ ] T130 [P] [POLISH] Add Swagger/OpenAPI documentation with examples
- [ ] T131 [POLISH] Performance profiling: verify p95 latencies meet targets (<100ms ledger, <500ms balance, <2s invoice)
- [ ] T132 [POLISH] Security audit: verify tenant isolation in all queries, no SQL injection vectors
- [ ] T133 [POLISH] Create docker-compose.yml for local development (API + PostgreSQL)
- [ ] T134 [POLISH] Create Dockerfile for API with multi-stage build
- [ ] T135 [POLISH] Create README.md at repository root with setup instructions, API examples, and architecture overview
- [ ] T136 [POLISH] Run all integration tests with Testcontainers to verify end-to-end functionality

**Checkpoint**: Polish complete - All cross-cutting concerns addressed, documentation complete, performance verified

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3-6)**: All depend on Foundational phase completion
  - User Story 1 (Phase 3): Can start after Foundational
  - User Story 2 (Phase 4): Can start after Foundational (independent of US1, but typically done sequentially)
  - User Story 3 (Phase 5): Depends on US1 and US2 (requires ledger entries to calculate balance)
  - User Story 4 (Phase 6): Depends on US1 and US2 (requires ledger entries to generate invoices)
- **Polish (Phase 7)**: Depends on all desired user stories being complete

### Within Each User Story

- Domain entities before repositories
- Repositories before handlers
- Handlers before endpoints
- Endpoints before migrations
- Tests can be written in parallel with implementation

### Parallel Opportunities

-All Setup tasks marked [P] can run in parallel (T002-T008, T010-T017)
- All Foundational tasks marked [P] can run in parallel within their groups
- Domain work (entities, value objects, enums) can proceed in parallel [P]
- Test creation can proceed in parallel [P] with corresponding implementation

---

## Implementation Strategy

### MVP First (P1 Stories Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1 (Record Ride Charges)
4. Complete Phase 4: User Story 2 (Record Payments)
5. **STOP and VALIDATE**: Deploy/demo MVP with ride charges and payments

### Incremental Delivery (P2)

6. Complete Phase 5: User Story 3 (Calculate Balances)
7. Complete Phase 6: User Story 4 (Generate Invoices)
8. **VALIDATE**: Full accounting cycle works (charges → payments → balance → invoice)

### Enhancement (P3)

9. User Story 5 (Statements) - Not in task list above (deferred to future sprint)
10. User Story 6 (Multi-frequency invoices) - Not in task list above (deferred to future sprint)

### Final Polish

11. Complete Phase 7: Polish & Cross-Cutting Concerns

---

## Notes

- All file paths are absolute and match plan.md structure
- Tasks marked [P] have no dependencies within their phase
- Tasks without [P] must be done sequentially 
- Each checkpoint represents an independently deployable and testable increment
- Constitution compliance verified at each phase boundary
- Commit after each completed task or logical group
- Run tests continuously during development
- Deploy to staging environment after each user story completion
