# API Contract: Invoices

**Base Path**: `/api/v1/invoices`

## POST /api/v1/invoices

**Description**: Generate an invoice for an account and date range

**User Story**: User Story 4 (Generate Basic Invoices - P2)

**Request**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "billingPeriod": {
    "start": "2026-02-01T00:00:00Z",
    "end": "2026-02-28T23:59:59Z"
  },
  "frequency": "Monthly"
}
```

**Request Schema**:
```csharp
public record GenerateInvoiceRequest
{
    public Guid AccountId { get; init; }           // Required
    public DateRangeDto BillingPeriod { get; init; } // Required
    public string Frequency { get; init; }         // Optional: "PerRide" | "Daily" | "Weekly" | "Monthly"
}

public record DateRangeDto
{
    public DateTime Start { get; init; }  // Required
    public DateTime End { get; init; }    // Required, must be >= Start
}
```

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (201 Created)**:
```json
{
  "invoiceId": "8f3e7d6c-5b4a-3928-1e0d-9c8b7a6f5e4d",
  "invoiceNumber": "INV-2026-02-001",
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "accountName": "City General Hospital",
  "billingPeriod": {
    "start": "2026-02-01T00:00:00Z",
    "end": "2026-02-28T23:59:59Z"
  },
  "lines": [
    {
      "rideId": "RIDE-2026-0205-001",
      "serviceDate": "2026-02-05T08:30:00Z",
      "amount": 45.50,
      "ledgerEntryId": "1e4d9e7f-8c3b-4e5d-9a2b-7c8e6f5d4e3c"
    },
    {
      "rideId": "RIDE-2026-0210-002",
      "serviceDate": "2026-02-10T14:15:00Z",
      "amount": 52.00,
      "ledgerEntryId": "2f5e0f8g-9d4c-5f6e-0b3c-8d9f7g6e5f4d"
    }
  ],
  "subtotal": 97.50,
  "paymentsApplied": [
    {
      "paymentReferenceId": "PAY-2026-0209-001",
      "paymentDate": "2026-02-09T09:00:00Z",
      "amount": 45.50
    }
  ],
  "outstandingBalance": 52.00,
  "generatedAt": "2026-02-09T10:30:00Z"
}
```

**Response Schema**:
```csharp
public record GenerateInvoiceResponse
{
    public Guid InvoiceId { get; init; }
    public string InvoiceNumber { get; init; }
    public Guid AccountId { get; init; }
    public string AccountName { get; init; }
    public DateRangeDto BillingPeriod { get; init; }
    public List<InvoiceLineDto> Lines { get; init; }
    public decimal Subtotal { get; init; }
    public List<PaymentAppliedDto> PaymentsApplied { get; init; }
    public decimal OutstandingBalance { get; init; }
    public DateTime GeneratedAt { get; init; }
}

public record InvoiceLineDto
{
    public string RideId { get; init; }
    public DateTime ServiceDate { get; init; }
    public decimal Amount { get; init; }
    public Guid LedgerEntryId { get; init; }
}

public record PaymentAppliedDto
{
    public string PaymentReferenceId { get; init; }
    public DateTime PaymentDate { get; init; }
    public decimal Amount { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid input (end date before start date, empty billing period)
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9457",
    "title": "Validation Error",
    "status": 400,
    "errors": {
      "BillingPeriod.End": ["Must be greater than or equal to Start"]
    }
  }
  ```
- `404 Not Found`: Account not found or tenant mismatch
- `422 Unprocessable Entity`: No charges in the specified period
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9457",
    "title": "Unprocessable Entity",
    "status": 422,
    "detail": "No ride charges found for the specified billing period"
  }
  ```
- `500 Internal Server Error`: Unexpected infrastructure failure

**Performance SLA**: p95 < 2 seconds for invoices with up to 100 line items

**Business Rules**:
- Invoice numbers are auto-generated sequentially per tenant (INV-YYYY-MM-###)
- Only ride charges (AR debits) within the period are included as line items
- Payments (AR credits) within the period reduce outstanding balance
- Invoice is immutable after generation
- Empty periods (no charges) return 422 error

---

## GET /api/v1/invoices/{invoiceId}

**Description**: Get invoice details by ID

**Request**: No body

**Path Parameters**:
- `invoiceId` (UUID): Invoice identifier

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (200 OK)**: Same schema as POST response

**Error Responses**:
- `404 Not Found`: Invoice not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

---

## GET /api/v1/invoices

**Description**: List invoices for an account

**Request**: No body

**Query Parameters**:
- `accountId` (UUID, required): Account identifier
- `startDate` (DateTime ISO 8601, optional): Filter invoices with billing period starting >= this date
- `endDate` (DateTime ISO 8601, optional): Filter invoices with billing period ending <= this date
- `pageNumber` (int, optional, default 1): Page number for pagination
- `pageSize` (int, optional, default 50, max 200): Items per page

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (200 OK)**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "invoices": [
    {
      "invoiceId": "8f3e7d6c-5b4a-3928-1e0d-9c8b7a6f5e4d",
      "invoiceNumber": "INV-2026-02-001",
      "billingPeriodStart": "2026-02-01T00:00:00Z",
      "billingPeriodEnd": "2026-02-28T23:59:59Z",
      "subtotal": 97.50,
      "outstandingBalance": 52.00,
      "generatedAt": "2026-02-09T10:30:00Z"
    }
  ],
  "pagination": {
    "pageNumber": 1,
    "pageSize": 50,
    "totalCount": 1,
    "totalPages": 1
  }
}
```

**Response Schema**:
```csharp
public record ListInvoicesResponse
{
    public Guid AccountId { get; init; }
    public List<InvoiceSummaryDto> Invoices { get; init; }
    public PaginationDto Pagination { get; init; }
}

public record InvoiceSummaryDto
{
    public Guid InvoiceId { get; init; }
    public string InvoiceNumber { get; init; }
    public DateTime BillingPeriodStart { get; init; }
    public DateTime BillingPeriodEnd { get; init; }
    public decimal Subtotal { get; init; }
    public decimal OutstandingBalance { get; init; }
    public DateTime GeneratedAt { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid query parameters
- `404 Not Found`: Account not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

---

## Multi-Frequency Invoice Generation (User Story 6 - P3)

**Note**: Frequency parameter in POST /api/v1/invoices controls grouping:

- **PerRide**: Generate one invoice per ride (one line item per invoice)
- **Daily**: Group all rides for each day into separate invoices
- **Weekly**: Group rides by week (Monday-Sunday)
- **Monthly**: Group rides by calendar month

**Implementation Note**: For MVP (P1/P2), only manual invoice generation with explicit date ranges is required. Multi-frequency automation is P3.

---

## Authentication & Authorization

**All endpoints require**:
- JWT Bearer token in `Authorization` header
- `X-Tenant-Id` header (extracted from JWT claims for validation)

**Tenant Isolation**:
- All operations filtered by tenant_id
- Invoice numbers unique per tenant
