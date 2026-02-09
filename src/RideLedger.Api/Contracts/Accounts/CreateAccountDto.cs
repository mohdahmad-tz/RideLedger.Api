namespace RideLedger.Api.Contracts.Accounts;

/// <summary>
/// Request to create a new account.
/// </summary>
public sealed record CreateAccountRequest(
    string CustomerId,
    string CustomerName,
    string Email,
    string AccountType,
    string Currency);

/// <summary>
/// Response after creating an account.
/// </summary>
public sealed record CreateAccountResponse(
    Guid AccountId,
    string CustomerId,
    string Status);
