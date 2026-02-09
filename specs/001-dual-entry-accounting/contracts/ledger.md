# API Contract: Ledger

**Base Path**: `/api/v1/ledger`

## POST /api/v1/ledger/ride-charges

**Description**: Record a ride service charge to customer's account

**User Story**: User Story 1 (Record Ride Charges to Ledger - P1 MVP)

**Request**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "rideId": "RIDE-2026-0209-001",
  "fareAmount": 45.50,
  "serviceDate": "2026-02-09T08:30:00Z",
  "fleetId": "FLEET-NORTH-01"
}
```

**Request Schema**:
```csharp
public record RecordRideChargeRequest
{
    public Guid AccountId { get; init; }       // Required
    public string RideId { get; init; }        // Required, max 100 chars, idempotency key
    public decimal FareAmount { get; init; }   // Required, > 0, max 2 decimals
    public DateTime ServiceDate { get; init; } // Required, cannot be future
    public string FleetId { get; init; }       // Required, max 100 chars
}
```

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (201 Created)**:
```json
{
  "rideChargeId": "9b1deb4d-3b7d-4bad-9bdd-2b0d7b3dcb6d",
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "rideId": "RIDE-2026-0209-001",
  "fareAmount": 45.50,
  "ledgerEntries": [
    {
      "id": "1e4d9e7f-8c3b-4e5d-9a2b-7c8e6f5d4e3c",
      "ledgerAccount": "AccountsReceivable",
      "debitAmount": 45.50,
      "creditAmount": 0
    },
    {
      "id": "2f5e0f8g-9d4c-5f6e-0b3c-8d9f7g6e5f4d",
      "ledgerAccount": "ServiceRevenue",
      "debitAmount": 0,
      "creditAmount": 45.50
    }
  ],
  "createdAt": "2026-02-09T10:00:00Z"
}
```

**Response Schema**:
```csharp
public record RecordRideChargeResponse
{
    public Guid RideChargeId { get; init; }
    public Guid AccountId { get; init; }
    public string RideId { get; init; }
    public decimal FareAmount { get; init; }
    public List<LedgerEntryDto> LedgerEntries { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record LedgerEntryDto
{
    public Guid Id { get; init; }
    public string LedgerAccount { get; init; }
    public decimal DebitAmount { get; init; }
    public decimal CreditAmount { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid input (fare <= 0, missing fields, future service date)
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9457",
    "title": "Validation Error",
    "status": 400,
    "errors": {
      "FareAmount": ["Must be greater than 0"]
    }
  }
  ```
- `404 Not Found`: Account not found or tenant mismatch
- `409 Conflict`: Duplicate ride ID (idempotency violation)
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9457",
    "title": "Conflict",
    "status": 409,
    "detail": "Ride RIDE-2026-0209-001 already recorded for this account"
  }
  ```
- `422 Unprocessable Entity`: Account inactive
- `500 Internal Server Error`: Unexpected infrastructure failure

**Performance SLA**: p95 < 100ms

**Idempotency**: Duplicate rideId returns 409 Conflict

---

## POST /api/v1/ledger/payments

**Description**: Record a payment receipt from customer

**User Story**: User Story 2 (Record Payment Receipts to Ledger - P1 MVP)

**Request**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "paymentReferenceId": "PAY-2026-0209-001",
  "amount": 100.00,
  "paymentDate": "2026-02-09T09:00:00Z",
  "paymentMode": "Check"
}
```

**Request Schema**:
```csharp
public record RecordPaymentRequest
{
    public Guid AccountId { get; init; }              // Required
    public string PaymentReferenceId { get; init; }   // Required, max 100 chars, idempotency key
    public decimal Amount { get; init; }              // Required, > 0, max 2 decimals
    public DateTime PaymentDate { get; init; }        // Required, cannot be future
    public string PaymentMode { get; init; }          // Optional, max 50 chars
}
```

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (201 Created)**:
```json
{
  "paymentId": "3c5f1e9d-6a8b-4d2c-8e7f-9b3d6c5e4f3a",
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "paymentReferenceId": "PAY-2026-0209-001",
  "amount": 100.00,
  "ledgerEntries": [
    {
      "id": "4d6g2f0e-7b9c-5e3d-9f8g-0c4e7d6f5g4e",
      "ledgerAccount": "Cash",
      "debitAmount": 100.00,
      "creditAmount": 0
    },
    {
      "id": "5e7h3g1f-8c0d-6f4e-0g9h-1d5f8e7g6h5f",
      "ledgerAccount": "AccountsReceivable",
      "debitAmount": 0,
      "creditAmount": 100.00
    }
  ],
  "createdAt": "2026-02-09T10:05:00Z"
}
```

**Response Schema**:
```csharp
public record RecordPaymentResponse
{
    public Guid PaymentId { get; init; }
    public Guid AccountId { get; init; }
    public string PaymentReferenceId { get; init; }
    public decimal Amount { get; init; }
    public List<LedgerEntryDto> LedgerEntries { get; init; }
    public DateTime CreatedAt { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid input (amount <= 0, missing fields, future payment date)
- `404 Not Found`: Account not found or tenant mismatch
- `409 Conflict`: Duplicate payment reference ID (idempotency violation)
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9457",
    "title": "Conflict",
    "status": 409,
    "detail": "Payment PAY-2026-0209-001 already recorded"
  }
  ```
- `422 Unprocessable Entity`: Account inactive
- `500 Internal Server Error`: Unexpected infrastructure failure

**Performance SLA**: p95 < 100ms

**Idempotency**: Duplicate paymentReferenceId returns 409 Conflict

**Note**: Partial payments, over-payments, and advance payments are all supported. The system does not validate that payment amount matches outstanding balance.

---

## GET /api/v1/ledger/entries

**Description**: Get ledger entries for an account

**Request**: No body

**Query Parameters**:
- `accountId` (UUID, required): Account identifier
- `startDate` (DateTime ISO 8601, optional): Filter entries >= this date
- `endDate` (DateTime ISO 8601, optional): Filter entries <= this date
- `pageNumber` (int, optional, default 1): Page number for pagination
- `page Size` (int, optional, default 50, max 200): Items per page

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (200 OK)**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "entries": [
    {
      "id": "1e4d9e7f-8c3b-4e5d-9a2b-7c8e6f5d4e3c",
      "ledgerAccount": "AccountsReceivable",
      "debitAmount": 45.50,
      "creditAmount": 0,
      "transactionDate": "2026-02-09T08:30:00Z",
      "sourceType": "Ride",
      "sourceReferenceId": "RIDE-2026-0209-001",
      "description": "Ride service charge",
      "createdAt": "2026-02-09T10:00:00Z"
    },
    {
      "id": "4d6g2f0e-7b9c-5e3d-9f8g-0c4e7d6f5g4e",
      "ledgerAccount": "Cash",
      "debitAmount": 100.00,
      "creditAmount": 0,
      "transactionDate": "2026-02-09T09:00:00Z",
      "sourceType": "Payment",
      "sourceReferenceId": "PAY-2026-0209-001",
      "description": "Payment received",
      "createdAt": "2026-02-09T10:05:00Z"
    }
  ],
  "pagination": {
    "pageNumber": 1,
    "pageSize": 50,
    "totalCount": 2,
    "totalPages": 1
  }
}
```

**Response Schema**:
```csharp
public record GetLedgerEntriesResponse
{
    public Guid AccountId { get; init; }
    public List<LedgerEntryDetailDto> Entries { get; init; }
    public PaginationDto Pagination { get; init; }
}

public record LedgerEntryDetailDto
{
    public Guid Id { get; init; }
    public string LedgerAccount { get; init; }
    public decimal DebitAmount { get; init; }
    public decimal CreditAmount { get; init; }
    public DateTime TransactionDate { get; init; }
    public string SourceType { get; init; }
    public string SourceReferenceId { get; init; }
    public string Description { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record PaginationDto
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid query parameters
- `404 Not Found`: Account not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

---

## Authentication & Authorization

**All endpoints require**:
- JWT Bearer token in `Authorization` header
- `X-Tenant-Id` header (extracted from JWT claims for validation)

**Tenant Isolation**:
- All operations filtered by tenant_id
- Attempts to access other tenant's data return 404
