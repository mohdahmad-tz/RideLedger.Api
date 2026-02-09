# API Contract: Statements

**Base Path**: `/api/v1/statements`

## GET /api/v1/statements

**Description**: Generate account statement for a date range showing all transactions

**User Story**: User Story 5 (Generate Account Statements - P3)

**Request**: No body

**Query Parameters**:
- `accountId` (UUID, required): Account identifier
- `startDate` (DateTime ISO 8601, required): Statement period start
- `endDate` (DateTime ISO 8601, required): Statement period end (must be >= startDate)

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context
- `Authorization`: Bearer JWT token

**Response (200 OK)**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "accountName": "City General Hospital",
  "period": {
    "start": "2026-02-01T00:00:00Z",
    "end": "2026-02-28T23:59:59Z"
  },
  "openingBalance": 0.00,
  "transactions": [
    {
      "date": "2026-02-05T08:30:00Z",
      "type": "Charge",
      "description": "Ride service - RIDE-2026-0205-001",
      "referenceId": "RIDE-2026-0205-001",
      "amount": 45.50,
      "runningBalance": 45.50
    },
    {
      "date": "2026-02-09T09:00:00Z",
      "type": "Payment",
      "description": "Payment received - PAY-2026-0209-001",
      "referenceId": "PAY-2026-0209-001",
      "amount": -45.50,
      "runningBalance": 0.00
    },
    {
      "date": "2026-02-10T14:15:00Z",
      "type": "Charge",
      "description": "Ride service - RIDE-2026-0210-002",
      "referenceId": "RIDE-2026-0210-002",
      "amount": 52.00,
      "runningBalance": 52.00
    }
  ],
  "closingBalance": 52.00,
  "summary": {
    "totalCharges": 97.50,
    "totalPayments": 45.50,
    "netChange": 52.00
  },
  "generatedAt": "2026-02-09T10:45:00Z"
}
```

**Response Schema**:
```csharp
public record GetAccountStatementResponse
{
    public Guid AccountId { get; init; }
    public string AccountName { get; init; }
    public DateRangeDto Period { get; init; }
    public decimal OpeningBalance { get; init; }
    public List<StatementTransactionDto> Transactions { get; init; }
    public decimal ClosingBalance { get; init; }
    public StatementSummaryDto Summary { get; init; }
    public DateTime GeneratedAt { get; init; }
}

public record StatementTransactionDto
{
    public DateTime Date { get; init; }
    public string Type { get; init; }           // "Charge" | "Payment"
    public string Description { get; init; }
    public string ReferenceId { get; init; }
    public decimal Amount { get; init; }        // Positive for charges, negative for payments
    public decimal RunningBalance { get; init; }
}

public record StatementSummaryDto
{
    public decimal TotalCharges { get; init; }
    public decimal TotalPayments { get; init; }
    public decimal NetChange { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid input (end date before start date, missing parameters)
  ```json
  {
    "type": "https://tools.ietf.org/html/rfc9457",
    "title": "Validation Error",
    "status": 400,
    "errors": {
      "EndDate": ["Must be greater than or equal to StartDate"],
      "AccountId": ["Required"]
    }
  }
  ```
- `404 Not Found`: Account not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

**Business Rules**:
- Opening balance is the account balance as of the start date (before any transactions in the period)
- Transactions are ordered chronologically by transaction date, then by created_at
- Running balance is calculated incrementally throughout the period
- Closing balance equals opening balance + net change
- Closing balance should match: opening + total charges - total payments
- If no transactions in period, returns empty transactions array with opening balance = closing balance

**Performance Considerations**:
- For large date ranges or accounts with many transactions, response may be slow
- Consider pagination if statement exceeds reasonable size (e.g., >1000 transactions)
- Recommend limiting date range to reasonable periods (e.g., 1 year max)

**Validation Formula**:
```
ClosingBalance = OpeningBalance + TotalCharges - TotalPayments
ClosingBalance = OpeningBalance + NetChange
```

---

## Authentication & Authorization

**All endpoints require**:
- JWT Bearer token in `Authorization` header
- `X-Tenant-Id` header (extracted from JWT claims for validation)

**Tenant Isolation**:
- All operations filtered by tenant_id
- Attempts to access other tenant's data return 404

---

## Use Cases

**Reconciliation**: Customer service can generate statements to verify with customer records

**Dispute Resolution**: Statements provide complete transaction history for resolving billing disputes

**Financial Reporting**: Statements show detailed activity for specific periods

**Audit Trail**: Complete transparency of all charges and payments with running balance
