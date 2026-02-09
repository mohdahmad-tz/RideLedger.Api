using RideLedger.Domain.Common;

namespace RideLedger.Domain.Accounts;

/// <summary>
/// Repository abstraction for Account aggregate with tenant isolation.
/// </summary>
public interface IAccountRepository
{
    /// <summary>
    /// Retrieves an account by ID within the current tenant context.
    /// </summary>
    Task<Account?> GetByIdAsync(AccountId accountId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an account by customer ID within the current tenant context.
    /// </summary>
    Task<Account?> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new account.
    /// </summary>
    Task AddAsync(Account account, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing account.
    /// </summary>
    void Update(Account account);

    /// <summary>
    /// Checks if a customer ID already exists within the current tenant.
    /// </summary>
    Task<bool> CustomerIdExistsAsync(string customerId, CancellationToken cancellationToken = default);
}
