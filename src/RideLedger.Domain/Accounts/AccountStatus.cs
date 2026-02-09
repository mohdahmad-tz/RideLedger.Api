namespace RideLedger.Domain.Accounts;

/// <summary>
/// Account status for controlling whether transactions are allowed.
/// </summary>
public enum AccountStatus
{
    /// <summary>
    /// Account is newly created and not yet active
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Account is active and can accept transactions
    /// </summary>
    Active = 2,

    /// <summary>
    /// Account is suspended (read-only, no new transactions)
    /// </summary>
    Suspended = 3,

    /// <summary>
    /// Account is closed permanently
    /// </summary>
    Closed = 4
}
