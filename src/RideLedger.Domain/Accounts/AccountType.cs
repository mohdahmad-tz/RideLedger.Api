namespace RideLedger.Domain.Accounts;

/// <summary>
/// Account type for customer accounts.
/// </summary>
public enum AccountType
{
    /// <summary>
    /// Individual rider account
    /// </summary>
    Individual = 1,

    /// <summary>
    /// Business/corporate account
    /// </summary>
    Business = 2
}
