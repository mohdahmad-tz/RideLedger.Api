# Data Model: Dual-Entry Accounting & Invoicing Service

**Feature**: 001-dual-entry-accounting  
**Date**: 2026-02-09

## Overview

This document defines the domain model (entities, value objects, aggregates) and their mapping to PostgreSQL persistence entities. Per constitution, domain and persistence entities are **separate** with explicit mappers.

## Domain Model

### Aggregate Root: Account

**Purpose**: Main aggregate managing ledger and account state

**Domain Entity** (`Domain/Accounts/Account.cs`):
```csharp
public sealed class Account
{
    // Identity
    public AccountId Id { get; private init; }
    public TenantId TenantId { get; private init; }
    
    // Properties
    public string Name { get; private set; }
    public AccountType Type { get; private set; }
    public AccountStatus Status { get; private set; }
    public Currency Currency { get; private init; }
    
    // Audit
    public DateTime CreatedAt { get; private init; }
    public string CreatedBy { get; private init; }
    public DateTime UpdatedAt { get; private set; }
    public string UpdatedBy { get; private set; }
    
    // Factory method
    public static Result<Account> Create(
        AccountId id,
        TenantId tenantId,
        string name,
        AccountType type,
        string createdBy)
    
    // Invariants
    private Account() { } // EF Core compat - never used directly
    
    // Behavior
    public Result UpdateName(string newName, string updatedBy)
    public Result Activate(string updatedBy)
    public Result Deactivate(string updatedBy)
}
```

**Invariants**:
- Name required, max 200 characters
- Type must be valid enum value
- Status defaults to Active
- Currency immutable (USD only for MVP)
- Cannot modify once deactivated except to reactivate

### Value Object: LedgerEntry

**Purpose**: Immutable record of a single side of double-entry transaction

**Domain Value Object** (`Domain/Ledger/LedgerEntry.cs`):
```csharp
public sealed record LedgerEntry
{
    public LedgerEntryId Id { get; init; }
    public AccountId AccountId { get; init; }
    public TenantId TenantId { get; init; }
    public LedgerAccountType LedgerAccount { get; init; }
    public Money DebitAmount { get; init; }
    public Money CreditAmount { get; init; }
    public DateTime TransactionDate { get; init; }
    public SourceType SourceType { get; init; }
    public string SourceReferenceId { get; init; }
    public string Description { get; init; }
    public DateTime CreatedAt { get; init; }
    public string CreatedBy { get; init; }
    
    // Factory methods
    public static Result<LedgerEntry> CreateDebit(...)
    public static Result<LedgerEntry> CreateCredit(...)
    
    // Invariants validation
    private static Result Validate(...)
}
```

**Invariants**:
- Either DebitAmount OR CreditAmount must be non-zero (never both)
- Amount must be positive
- LedgerAccount must match entry type (Debit: AR/Cash, Credit: AR/Revenue)
- SourceReferenceId required
- Description max 500 characters
- TransactionDate cannot be future

### Entity: RideCharge

**Purpose**: Records ride service charge transaction with idempotency

**Domain Entity** (`Domain/Ledger/RideCharge.cs`):
```csharp
public sealed class RideCharge
{
    public RideChargeId Id { get; private init; }
    public TenantId TenantId { get; private init; }
    public AccountId AccountId { get; private init; }
    public string RideId { get; private init; } // Idempotency key
    public Money FareAmount { get; private init; }
    public DateTime ServiceDate { get; private init; }
    public string FleetId { get; private init; } // Metadata
    public LedgerEntryId AccountsReceivableEntryId { get; private init; }
    public LedgerEntryId ServiceRevenueEntryId { get; private init; }
    public DateTime CreatedAt { get; private init; }
    public string CreatedBy { get; private init; }
    
    public static Result<(RideCharge, LedgerEntry, LedgerEntry)> Create(
        TenantId tenantId,
        AccountId accountId,
        string rideId,
        Money fareAmount,
        DateTime serviceDate,
        string fleetId,
        string createdBy)
}
```

**Invariants**:
- RideId unique per (tenant, account)
- FareAmount must be positive
- ServiceDate cannot be future
- Must create exactly 2 ledger entries (AR debit, Revenue credit) with equal amounts

### Entity: Payment

**Purpose**: Records payment receipt transaction with idempotency

**Domain Entity** (`Domain/Ledger/Payment.cs`):
```csharp
public sealed class Payment
{
    public PaymentId Id { get; private init; }
    public TenantId TenantId { get; private init; }
    public AccountId AccountId { get; private init; }
    public string PaymentReferenceId { get; private init; } // Idempotency key
    public Money Amount { get; private init; }
    public DateTime PaymentDate { get; private init; }
    public string PaymentMode { get; private init; } // Optional
    public LedgerEntryId CashEntryId { get; private init; }
    public LedgerEntryId AccountsReceivableEntryId { get; private init; }
    public DateTime CreatedAt { get; private init; }
    public string CreatedBy { get; private init; }
    
    public static Result<(Payment, LedgerEntry, LedgerEntry)> Create(
        TenantId tenantId,
        AccountId accountId,
        string paymentReferenceId,
        Money amount,
        DateTime paymentDate,
        string paymentMode,
        string createdBy)
}
```

**Invariants**:
- PaymentReferenceId unique per tenant
- Amount must be positive
- PaymentDate cannot be future
- Must create exactly 2 ledger entries (Cash debit, AR credit) with equal amounts

### Entity: Invoice

**Purpose**: Immutable billing document

**Domain Entity** (`Domain/Invoices/Invoice.cs`):
```csharp
public sealed class Invoice
{
    public InvoiceId Id { get; private init; }
    public InvoiceNumber Number { get; private init; }
    public TenantId TenantId { get; private init; }
    public AccountId AccountId { get; private init; }
    public DateRange BillingPeriod { get; private init; }
    public IReadOnlyList<InvoiceLine> Lines { get; private init; }
    public Money Subtotal { get; private init; }
    public IReadOnlyList<PaymentApplied> PaymentsApplied { get; private init; }
    public Money OutstandingBalance { get; private init; }
    public DateTime GeneratedAt { get; private init; }
    public string GeneratedBy { get; private init; }
    
    public static Result<Invoice> Generate(
        TenantId tenantId,
        AccountId accountId,
        InvoiceNumber number,
        DateRange period,
        IEnumerable<LedgerEntry> chargeEntries,
        IEnumerable<LedgerEntry> paymentEntries,
        string generatedBy)
}
```

**Invariants**:
- Number unique per tenant
- Lines cannot be empty
- Subtotal = sum of line amounts
- OutstandingBalance = Subtotal - sum of payments applied
- Immutable after creation (no setters)

### Value Objects

#### Money
```csharp
public sealed record Money
{
    public decimal Amount { get; init; }
    public Currency Currency { get; init; }
    
    public static Result<Money> Create(decimal amount, Currency currency)
    
    // Operators: +, -, *, comparison
    // Invariants: >= 0, max 2 decimal places, currency must match for operations
}
```

#### InvoiceLine
```csharp
public sealed record InvoiceLine
{
    public string RideId { get; init; }
    public DateTime ServiceDate { get; init; }
    public Money Amount { get; init; }
    public LedgerEntryId LedgerEntryId { get; init; } // Traceability
}
```

#### PaymentApplied
```csharp
public sealed record PaymentApplied
{
    public string PaymentReferenceId { get; init; }
    public DateTime PaymentDate { get; init; }
    public Money Amount { get; init; }
}
```

### Enums

```csharp
public enum AccountType { Organization = 1, Individual = 2 }
public enum AccountStatus { Active = 1, Inactive = 2 }
public enum LedgerAccountType { AccountsReceivable = 1, Cash = 2, ServiceRevenue = 3 }
public enum SourceType { Ride = 1, Payment = 2 }
public enum Currency { USD = 1 }
public enum BillingFrequency { PerRide = 1, Daily = 2, Weekly = 3, Monthly = 4 }
```

## Persistence Model (PostgreSQL)

### Table: accounts

```sql
CREATE TABLE accounts (
    id UUID PRIMARY KEY,
    tenant_id UUID NOT NULL,
    name VARCHAR(200) NOT NULL,
    type SMALLINT NOT NULL, -- 1=Organization, 2=Individual
    status SMALLINT NOT NULL, -- 1=Active, 2=Inactive
    currency SMALLINT NOT NULL DEFAULT 1, -- 1=USD
    created_at TIMESTAMP WITH TIME ZONE NOT NULL,
    created_by VARCHAR(100) NOT NULL,
    updated_at TIMESTAMP WITH TIME ZONE NOT NULL,
    updated_by VARCHAR(100) NOT NULL,
    CONSTRAINT uq_accounts_tenant_id UNIQUE (tenant_id, id)
);

CREATE INDEX ix_accounts_tenant_id ON accounts(tenant_id);
CREATE INDEX ix_accounts_status ON accounts(tenant_id, status);
```

### Table: ledger_entries

```sql
CREATE TABLE ledger_entries (
    id UUID PRIMARY KEY,
    tenant_id UUID NOT NULL,
    account_id UUID NOT NULL,
    ledger_account SMALLINT NOT NULL, -- 1=AR, 2=Cash, 3=Revenue
    debit_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    credit_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    transaction_date TIMESTAMP WITH TIME ZONE NOT NULL,
    source_type SMALLINT NOT NULL, -- 1=Ride, 2=Payment
    source_reference_id VARCHAR(100) NOT NULL,
    description VARCHAR(500) NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL,
    created_by VARCHAR(100) NOT NULL,
    CONSTRAINT ck_ledger_entries_amount CHECK (
        (debit_amount > 0 AND credit_amount = 0) OR 
        (debit_amount = 0 AND credit_amount > 0)
    ),
    CONSTRAINT fk_ledger_entries_account FOREIGN KEY (tenant_id, account_id) 
        REFERENCES accounts(tenant_id, id)
);

CREATE INDEX ix_ledger_entries_tenant_account ON ledger_entries(tenant_id, account_id);
CREATE INDEX ix_ledger_entries_transaction_date ON ledger_entries(tenant_id, account_id, transaction_date);
CREATE INDEX ix_ledger_entries_source ON ledger_entries(tenant_id, source_type, source_reference_id);
CREATE INDEX ix_ledger_entries_created_at ON ledger_entries(tenant_id, account_id, created_at);
```

### Table: ride_charges

```sql
CREATE TABLE ride_charges (
    id UUID PRIMARY KEY,
    tenant_id UUID NOT NULL,
    account_id UUID NOT NULL,
    ride_id VARCHAR(100) NOT NULL,
    fare_amount DECIMAL(18,2) NOT NULL,
    service_date TIMESTAMP WITH TIME ZONE NOT NULL,
    fleet_id VARCHAR(100) NOT NULL,
    accounts_receivable_entry_id UUID NOT NULL,
    service_revenue_entry_id UUID NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL,
    created_by VARCHAR(100) NOT NULL,
    CONSTRAINT uq_ride_charges_ride_id UNIQUE (tenant_id, account_id, ride_id),
    CONSTRAINT fk_ride_charges_account FOREIGN KEY (tenant_id, account_id) 
        REFERENCES accounts(tenant_id, id),
    CONSTRAINT fk_ride_charges_ar_entry FOREIGN KEY (accounts_receivable_entry_id) 
        REFERENCES ledger_entries(id),
    CONSTRAINT fk_ride_charges_revenue_entry FOREIGN KEY (service_revenue_entry_id) 
        REFERENCES ledger_entries(id)
);

CREATE INDEX ix_ride_charges_tenant_account ON ride_charges(tenant_id, account_id);
CREATE INDEX ix_ride_charges_service_date ON ride_charges(tenant_id, service_date);
```

### Table: payments

```sql
CREATE TABLE payments (
    id UUID PRIMARY KEY,
    tenant_id UUID NOT NULL,
    account_id UUID NOT NULL,
    payment_reference_id VARCHAR(100) NOT NULL,
    amount DECIMAL(18,2) NOT NULL,
    payment_date TIMESTAMP WITH TIME ZONE NOT NULL,
    payment_mode VARCHAR(50),
    cash_entry_id UUID NOT NULL,
    accounts_receivable_entry_id UUID NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL,
    created_by VARCHAR(100) NOT NULL,
    CONSTRAINT uq_payments_reference_id UNIQUE (tenant_id, payment_reference_id),
    CONSTRAINT fk_payments_account FOREIGN KEY (tenant_id, account_id) 
        REFERENCES accounts(tenant_id, id),
    CONSTRAINT fk_payments_cash_entry FOREIGN KEY (cash_entry_id) 
        REFERENCES ledger_entries(id),
    CONSTRAINT fk_payments_ar_entry FOREIGN KEY (accounts_receivable_entry_id) 
        REFERENCES ledger_entries(id)
);

CREATE INDEX ix_payments_tenant_account ON payments(tenant_id, account_id);
CREATE INDEX ix_payments_payment_date ON payments(tenant_id, payment_date);
```

### Table: invoices

```sql
CREATE TABLE invoices (
    id UUID PRIMARY KEY,
    invoice_number VARCHAR(50) NOT NULL,
    tenant_id UUID NOT NULL,
    account_id UUID NOT NULL,
    billing_period_start TIMESTAMP WITH TIME ZONE NOT NULL,
    billing_period_end TIMESTAMP WITH TIME ZONE NOT NULL,
    lines JSONB NOT NULL, -- Array of InvoiceLine objects
    subtotal DECIMAL(18,2) NOT NULL,
    payments_applied JSONB NOT NULL, -- Array of PaymentApplied objects
    outstanding_balance DECIMAL(18,2) NOT NULL,
    generated_at TIMESTAMP WITH TIME ZONE NOT NULL,
    generated_by VARCHAR(100) NOT NULL,
    CONSTRAINT uq_invoices_number UNIQUE (tenant_id, invoice_number),
    CONSTRAINT fk_invoices_account FOREIGN KEY (tenant_id, account_id) 
        REFERENCES accounts(tenant_id, id)
);

CREATE INDEX ix_invoices_tenant_account ON invoices(tenant_id, account_id);
CREATE INDEX ix_invoices_billing_period ON invoices(tenant_id, billing_period_start, billing_period_end);
CREATE INDEX ix_invoices_generated_at ON invoices(tenant_id, generated_at);
```

## Entity Relationships

```
Account (1) ────< (∞) LedgerEntry
Account (1) ────< (∞) RideCharge
Account (1) ────< (∞) Payment
Account (1) ────< (∞) Invoice

RideCharge (1) ──── (1) LedgerEntry [AR Debit]
RideCharge (1) ──── (1) LedgerEntry [Revenue Credit]

Payment (1) ──── (1) LedgerEntry [Cash Debit]
Payment (1) ──── (1) LedgerEntry [AR Credit]

Invoice (∞) ────< (∞) LedgerEntry [via InvoiceLine.LedgerEntryId]
```

## Mapping Strategy

**Mappers** (`Infrastructure/Persistence/Mappers/`):
- `AccountMapper.cs`: Account ↔ AccountEntity
- `LedgerMapper.cs`: LedgerEntry ↔ LedgerEntryEntity, RideCharge ↔ RideChargeEntity, Payment ↔ PaymentEntity
- `InvoiceMapper.cs`: Invoice ↔ InvoiceEntity

**Mapping Rules**:
- Value objects (Money, InvoiceNumber) serialized to primitives
- Enums mapped to SMALLINT
- Collections materialized from JSONB
- DateTime stored as UTC (TIMESTAMP WITH TIME ZONE)
- Guid for all IDs

## Query Patterns

### Balance Calculation (User Story 3)
```sql
SELECT 
    SUM(debit_amount) - SUM(credit_amount) as balance
FROM ledger_entries
WHERE tenant_id = @tenant_id 
  AND account_id = @account_id
  AND ledger_account = 1 -- Accounts Receivable only
```

### Invoice Generation (User Story 4)
```sql
-- Get charge entries
SELECT * FROM ledger_entries
WHERE tenant_id = @tenant_id 
  AND account_id = @account_id
  AND ledger_account = 1 -- AR
  AND debit_amount > 0
  AND transaction_date BETWEEN @start AND @end

-- Get payment entries  
SELECT * FROM ledger_entries
WHERE tenant_id = @tenant_id 
  AND account_id = @account_id
  AND ledger_account = 1 -- AR
  AND credit_amount > 0
  AND transaction_date BETWEEN @start AND @end
```

### Statement Generation (User Story 5)
```sql
SELECT * FROM ledger_entries
WHERE tenant_id = @tenant_id 
  AND account_id = @account_id
  AND transaction_date BETWEEN @start AND @end
ORDER BY transaction_date, created_at
```

## Performance Considerations

- All queries filtered by tenant_id first (indexed)
- Account_id always in WHERE clause (composite index)
- Transaction_date range queries supported (indexed)
- Balance calculation uses indexed columns only
- JSONB used for invoice lines (read-heavy, immutable)
- No N+1 queries (explicit eager loading in repositories)
