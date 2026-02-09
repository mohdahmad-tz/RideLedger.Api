# Feature Specification: Dual-Entry Accounting & Invoicing Service

**Feature Branch**: `001-dual-entry-accounting`  
**Created**: 2026-02-09  
**Status**: Draft  
**Input**: Product Requirements Document (PRD) for financial system of record supporting ride-based billing and invoicing

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Record Ride Charges to Ledger (Priority: P1) 🎯 MVP

When a ride is completed and fare is calculated, the system must record the charge to the customer's account using double-entry bookkeeping, creating an accounts receivable debit and service revenue credit.

**Why this priority**: This is the foundation of the accounting system. Without the ability to record ride charges, no financial tracking is possible. This establishes the core ledger functionality and ensures all billable services are captured.

**Independent Test**: Can be fully tested by creating an account, posting a ride charge, and verifying two ledger entries are created (AR debit and Revenue credit) with matching amounts. The feature delivers immediate value by ensuring all ride charges are captured in an immutable, auditable ledger.

**Acceptance Scenarios**:

1. **Given** an active account exists, **When** a completed ride charge is posted with Ride ID, Account ID, Fare Amount, Service Date, and Fleet ID, **Then** the system creates two ledger entries: one debiting Accounts Receivable for the fare amount and one crediting Service Revenue for the same amount, both linked to the Ride ID
2. **Given** a ride charge has already been posted, **When** the same Ride ID is posted again for the same account, **Then** the system rejects the duplicate with an idempotency error and no new ledger entries are created
3. **Given** multiple rides are completed for the same account, **When** each ride charge is posted separately, **Then** each creates independent pairs of ledger entries, all appended to the account's ledger in chronological order
4. **Given** a ride charge is posted, **When** the ledger entries are queried, **Then** each entry includes complete audit metadata: source type (Ride), source reference ID (Ride ID), created timestamp, and created by user
5. **Given** an inactive account exists, **When** a ride charge is attempted to be posted, **Then** the system rejects the transaction with an appropriate error

---

### User Story 2 - Record Payment Receipts to Ledger (Priority: P1) 🎯 MVP

When a payment is received from a customer, the system must record the payment using double-entry bookkeeping, creating a cash/bank debit and accounts receivable credit to reduce the outstanding balance.

**Why this priority**: This completes the basic accounting cycle. Without payment recording, balances cannot be settled and the ledger remains one-sided. Together with User Story 1, this forms a minimal viable financial system.

**Independent Test**: Can be fully tested by creating an account, posting a payment, and verifying two ledger entries are created (Cash debit and AR credit) with audit trail. Works independently of ride charges, though most valuable when combined with Story 1.

**Acceptance Scenarios**:

1. **Given** an account has outstanding charges, **When** a payment is recorded with Payment Reference ID, Account ID, Amount, Payment Date, and optional Payment Mode, **Then** the system creates two ledger entries: one debiting Cash/Bank for the payment amount and one crediting Accounts Receivable for the same amount
2. **Given** a payment reference ID has been used, **When** the same payment reference is posted again, **Then** the system rejects the duplicate payment with an idempotency error
3. **Given** an account has a $100 outstanding balance, **When** a $50 partial payment is recorded, **Then** the ledger entries are created correctly and the system allows the partial payment without error
4. **Given** an account has a $100 outstanding balance, **When** a $150 over-payment is recorded, **Then** the ledger entries are created correctly and the account balance becomes negative (credit balance in favor of customer)
5. **Given** an account has no charges (zero balance), **When** an advance payment is recorded, **Then** the system accepts the payment and creates the ledger entries, resulting in a negative balance (advance payment)

---

### User Story 3 - Calculate Account Balances (Priority: P2)

The system must calculate current account balances on-demand by summing all debits and credits in the account's ledger, following the formula: Balance = Total Debits - Total Credits.

**Why this priority**: While ledger entries (P1) capture all transactions, stakeholders need to see the current financial position. This enables accounts receivable tracking and identifies which accounts need payment collection.

**Independent Test**: Can be fully tested by creating an account, posting various transactions (or using mock ledger data), and verifying the balance calculation matches the double-entry formula. Delivers value by providing real-time financial visibility without needing invoices.

**Acceptance Scenarios**:

1. **Given** an account has no ledger entries, **When** the balance is calculated, **Then** the system returns a balance of $0.00
2. **Given** an account has only ride charges (AR debits, Revenue credits), **When** the balance is calculated, **Then** the system returns a positive balance equal to the sum of all charges
3. **Given** an account has ride charges totaling $500 and payments totaling $300, **When** the balance is calculated, **Then** the system returns $200 as the outstanding balance
4. **Given** an account has payments exceeding charges, **When** the balance is calculated, **Then** the system returns a negative balance indicating a credit in favor of the customer
5. **Given** an account has multiple types of ledger entries, **When** the balance is calculated, **Then** the system ensures total debits equals total credits for all double-entry pairs and returns the correct accounts receivable balance

---

### User Story 4 - Generate Basic Invoices (Priority: P2)

Users must be able to generate invoices on-demand for a specific account and date range, with each invoice showing ride line items, applied payments, and outstanding balance.

**Why this priority**: Invoices are the customer-facing financial documents required for billing and payment collection. While ledger entries (P1) provide the system of record, invoices translate that into understandable billing documents. This is essential for B2B accounts and regulatory compliance.

**Independent Test**: Can be fully tested by creating an account with ledger entries, generating an invoice for a date range, and verifying the invoice structure, calculations, and ledger traceability. Delivers value as the primary billing artifact for customers.

**Acceptance Scenarios**:

1. **Given** an account has ride charges for a specific period, **When** an invoice is generated for that date range, **Then** the system creates an invoice with a unique invoice number, account details, billing period, line items (each showing Ride ID, service date, fare), subtotal, and outstanding balance
2. **Given** an account has both charges and payments in a period, **When** an invoice is generated, **Then** the invoice shows all ride line items, lists payments applied with dates and amounts, calculates the correct outstanding balance, and includes the billing period dates
3. **Given** an invoice has been generated, **When** the invoice is queried, **Then** each line item references the specific ledger entry IDs for complete traceability from invoice back to the ledger
4. **Given** an invoice has been generated, **When** an attempt is made to modify the invoice, **Then** the system prevents any modifications, maintaining invoice immutability
5. **Given** multiple invoices are generated for different periods, **When** querying invoices for an account, **Then** each invoice has a unique invoice number per tenant and invoices are returned in chronological order

---

### User Story 5 - Generate Account Statements (Priority: P3)

Users must be able to generate detailed account statements for any date range, showing opening balance, all transactions (charges and payments), and closing balance.

**Why this priority**: Statements provide detailed transaction history useful for reconciliation and customer service. While invoices (P2) focus on billing, statements offer complete financial transparency. This is valuable but not essential for MVP operations.

**Independent Test**: Can be fully tested by creating an account with various transactions, generating a statement for a date range, and verifying it includes opening balance, transaction details, and closing balance. Works independently of invoice generation.

**Acceptance Scenarios**:

1. **Given** an account has transactions across multiple months, **When** a statement is generated for a specific date range, **Then** the system produces a statement showing the opening balance at the start of the period, all charges and payments within the period with dates and descriptions, and the closing balance at the end of the period
2. **Given** an account has no transactions in a requested period, **When** a statement is generated, **Then** the system returns a statement showing the opening and closing balances as equal with no transaction lines
3. **Given** an account has both ride charges and payments, **When** a statement is generated, **Then** transactions are listed chronologically with clear indication of charges (debits) and payments (credits)
4. **Given** a statement is generated for a date range, **When** the closing balance is verified, **Then** the closing balance matches the calculated balance formula: opening balance + charges - payments = closing balance

---

### User Story 6 - Multi-Frequency Invoice Generation (Priority: P3)

The system must support multiple invoice generation frequencies (per ride, daily, weekly, monthly) to accommodate different billing preferences and customer types.

**Why this priority**: Different customer segments require different billing cadences. Organizations prefer consolidated monthly invoices while individuals may need per-ride billing. This enhances flexibility but is not required for basic operations.

**Independent Test**: Can be fully tested by posting multiple rides across different dates, generating invoices using different frequency settings (per-ride, daily, weekly, monthly), and verifying each produces correctly grouped line items. The feature works independently by simply controlling how transactions are grouped into invoices.

**Acceptance Scenarios**:

1. **Given** an account is configured for per-ride billing, **When** three rides are completed on different days, **Then** the system generates three separate invoices, each with a single line item for one ride
2. **Given** an account is configured for daily billing, **When** multiple rides occur on the same day, **Then** the system generates one invoice per day with all rides for that day as separate line items
3. **Given** an account is configured for weekly billing, **When** rides occur across a 7-day period, **Then** the system generates one invoice covering the week with all rides as line items, using appropriate week start/end dates
4. **Given** an account is configured for monthly billing, **When** rides occur throughout a calendar month, **Then** the system generates one invoice for the month showing all rides, with billing period matching the calendar month boundaries
5. **Given** invoices are generated with different frequencies for different accounts, **When** querying invoices, **Then** each account's invoices correctly reflect their configured billing frequency without interference between accounts

---

### Edge Cases

- **Concurrent transactions**: What happens when multiple ride charges or payments are posted simultaneously for the same account? System must maintain ledger consistency and prevent race conditions.
- **Timezone handling**: How does the system handle service dates and timestamps across different timezones? Must consistently record timestamps in UTC with clear timezone handling rules.
- **Zero-amount transactions**: How does the system handle a ride with $0 fare or a $0 payment? Should reject or accept with validation rules clearly defined.
- **Large volume queries**: What happens when generating an invoice or statement for an account with thousands of ledger entries? Must implement pagination or query optimization to prevent timeout.
- **Deleted/archived accounts**: How does the system handle invoice or statement requests for archived accounts? Must preserve historical data access while preventing new transactions.
- **Multi-tenant data leakage**: What happens if a request incorrectly specifies tenant context? Must enforce strict tenant isolation to prevent cross-tenant data access under all conditions.
- **Decimal precision**: How does the system handle monetary calculations to prevent precision errors? Must use fixed-point decimal arithmetic (not floating point) for all currency values.
- **Negative payment amounts**: What happens if a payment with a negative amount is posted? Must validate payment amounts are positive and reject invalid inputs.
- **Invoice number exhaustion**: What happens if invoice numbering approaches maximum value? Must implement appropriate number range management or reset strategy per tenant.
- **Ledger entry volume**: How does the system perform as ledger entries grow to millions of records per account? Must implement indexing strategy and query optimization for historical data access.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST allow creation of accounts with Account ID, Account Name, Account Type (Organization or Individual), and Status (Active or Inactive)
- **FR-002**: System MUST maintain a separate ledger for each account with append-only, immutable entries
- **FR-003**: System MUST record ride charges using double-entry bookkeeping with Accounts Receivable debit and Service Revenue credit
- **FR-004**: System MUST enforce idempotency for ride charges ensuring the same Ride ID cannot be posted more than once per account
- **FR-005**: System MUST record payment receipts using double-entry bookkeeping with Cash/Bank debit and Accounts Receivable credit
- **FR-006**: System MUST enforce idempotency for payments ensuring the same Payment Reference ID cannot be posted more than once
- **FR-007**: System MUST support partial payments, over-payments, and advance payments resulting in positive, zero, or negative account balances
- **FR-008**: System MUST calculate account balance using formula: Balance = Total Debits - Total Credits
- **FR-009**: System MUST generate invoices on-demand for specified account and date range
- **FR-010**: System MUST support multiple invoice frequencies: per ride, daily, weekly, and monthly
- **FR-011**: System MUST create invoices with unique invoice number (per tenant), account details, billing period, line items with Ride ID and service date, subtotal, applied payments, and outstanding balance
- **FR-012**: System MUST ensure every invoice line item references specific ledger entry IDs for traceability
- **FR-013**: System MUST enforce invoice immutability preventing any modifications after generation
- **FR-014**: System MUST generate account statements for any date range showing opening balance, all transactions, and closing balance
- **FR-015**: System MUST enforce tenant isolation for all ledger data preventing cross-tenant data access
- **FR-016**: System MUST store audit metadata for each ledger entry: source type (Ride or Payment), source reference ID, created timestamp, and created by user
- **FR-017**: System MUST use USD as the fixed currency for all monetary values (no currency conversion)
- **FR-018**: System MUST validate all monetary amounts using fixed-point decimal arithmetic to prevent precision errors
- **FR-019**: System MUST ensure total debits equal total credits across all ledger entries maintaining double-entry integrity
- **FR-020**: System MUST reject transactions for inactive accounts

### Key Entities *(include if feature involves data)*

- **Account**: Financial entity (organization or individual) with unique ID, name, type, status, currency (USD), and associated ledger. Owns all transactions and invoices.

- **Ledger Entry**: Immutable record in append-only ledger with entry ID, account ID, ledger account type (AR, Cash, Revenue), debit amount, credit amount, transaction date, source type (Ride/Payment), source reference ID, description, created timestamp, and created by. Always created in pairs for double-entry integrity.

- **Ride Charge**: Business transaction recording billable service with Ride ID (idempotency key), Account ID, Fare Amount, Service Date, Fleet ID (metadata), and references to created ledger entries (AR debit, Revenue credit).

- **Payment**: Business transaction recording money received with Payment Reference ID (idempotency key), Account ID, Amount, Payment Date, Payment Mode (optional), and references to created ledger entries (Cash debit, AR credit).

- **Invoice**: Immutable billing document with Invoice Number (unique per tenant), Account ID, Billing Period (start/end dates), generation date, line items (Ride ID, service date, fare, ledger entry reference), subtotal, applied payments, and outstanding balance. Created on-demand based on date range or explicit ride IDs.

- **Account Statement**: Report showing financial activity over a date range with Account ID, period (start/end dates), opening balance, transaction list (chronological charges and payments), and closing balance. Generated on-demand for reconciliation and transparency.

- **Ledger Account Type**: Classification of double-entry accounts (Accounts Receivable, Cash/Bank, Service Revenue) used to categorize ledger entries and enforce double-entry rules.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: System achieves 100% ledger accuracy with zero instances where total debits do not equal total credits across all accounts
- **SC-002**: System prevents 100% of duplicate charge incidents through idempotency enforcement (zero duplicate Ride IDs processed per account)
- **SC-003**: Invoice generation completes in under 2 seconds for 95th percentile of requests with up to 100 line items
- **SC-004**: System maintains 100% traceability with every invoice line item correctly referencing its source ledger entries
- **SC-005**: System achieves zero tenant data leakage incidents with 100% isolation of ledger data across tenants verified through security testing
- **SC-006**: Ledger append operations complete with p95 latency under 100ms for single transaction writes
- **SC-007**: System correctly handles 100% of edge cases including partial payments, over-payments, advance payments, and concurrent transactions without data corruption
- **SC-008**: Balance calculation queries return results in under 500ms for accounts with up to 10,000 ledger entries
- **SC-009**: System maintains immutability of 100% of invoices and ledger entries with zero modification incidents detected in audit logs
- **SC-010**: System supports concurrent transaction recording with throughput of at least 100 transactions per second per tenant without consistency violations
