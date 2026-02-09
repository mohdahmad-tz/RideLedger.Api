using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;

namespace RideLedger.Application.Accounts.Commands;

/// <summary>
/// Command to create a new account.
/// </summary>
public sealed record CreateAccountCommand(
    string CustomerId,
    string CustomerName,
    string Email,
    AccountType AccountType,
    Currency Currency);
