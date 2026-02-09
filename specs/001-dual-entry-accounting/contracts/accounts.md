# API Contract: Accounts

**Base Path**: `/api/v1/accounts`

## POST /api/v1/accounts

**Description**: Create a new account

**User Story**: Foundational (prerequisite for all other operations)

**Request**:
```json
{
  "name": "City General Hospital",
  "type": "Organization",
  "tenantId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

**Request Schema**:
```csharp
public record CreateAccountRequest
{
    public string Name { get; init; }           // Required, max 200 chars
    public string Type { get; init; }           // Required: "Organization" | "Individual"
    public Guid TenantId { get; init; }        // Required
}
```

**Response (201 Created)**:
```json
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "name": "City General Hospital",
  "type": "Organization",
  "status": "Active",
  "currency": "USD",
  "createdAt": "2026-02-09T10:00:00Z"
}
```

**Response Schema**:
```csharp
public record AccountResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Type { get; init; }
    public string Status { get; init; }
    public string Currency { get; init; }
    public DateTime CreatedAt { get; init; }
}
```

**Error Responses**:
- `400 Bad Request`: Invalid input (name empty, type invalid)
- `500 Internal Server Error`: Unexpected infrastructure failure

---

## GET /api/v1/accounts/{accountId}

**Description**: Get account details

**Request**: No body

**Path Parameters**:
- `accountId` (UUID): Account identifier

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context

**Response (200 OK)**:
```json
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "name": "City General Hospital",
  "type": "Organization",
  "status": "Active",
  "currency": "USD",
  "createdAt": "2026-02-09T10:00:00Z",
  "updatedAt": "2026-02-09T10:00:00Z"
}
```

**Error Responses**:
- `404 Not Found`: Account not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

---

## GET /api/v1/accounts/{accountId}/balance

**Description**: Get current account balance

**User Story**: User Story 3 (Calculate Account Balances - P2)

**Request**: No body

**Path Parameters**:
- `accountId` (UUID): Account identifier

**Headers**:
- `X-Tenant-Id` (UUID): Tenant context

**Response (200 OK)**:
```json
{
  "accountId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "balance": 1250.00,
  "currency": "USD",
  "asOfDate": "2026-02-09T10:30:00Z"
}
```

**Response Schema**:
```csharp
public record AccountBalanceResponse
{
    public Guid AccountId { get; init; }
    public decimal Balance { get; init; }
    public string Currency { get; init; }
    public DateTime AsOfDate { get; init; }
}
```

**Error Responses**:
- `404 Not Found`: Account not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

**Performance SLA**: p95 < 500ms for accounts with up to 10K ledger entries

---

## PATCH /api/v1/accounts/{accountId}/status

**Description**: Activate or deactivate account

**Request**:
```json
{
  "status": "Inactive"
}
```

**Request Schema**:
```csharp
public record UpdateAccountStatusRequest
{
    public string Status { get; init; }  // Required: "Active" | "Inactive"
}
```

**Response (200 OK)**:
```json
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "status": "Inactive",
  "updatedAt": "2026-02-09T10:35:00Z"
}
```

**Error Responses**:
- `400 Bad Request`: Invalid status value
- `404 Not Found`: Account not found or tenant mismatch
- `500 Internal Server Error`: Unexpected infrastructure failure

---

## Authentication & Authorization

**All endpoints require**:
- JWT Bearer token in `Authorization` header
- `X-Tenant-Id` header (extracted from JWT claims for validation)

**Tenant Isolation**:
- All queries filtered by tenant_id
- Cross-tenant access returns 404 (not 403 to prevent tenant enumeration)
