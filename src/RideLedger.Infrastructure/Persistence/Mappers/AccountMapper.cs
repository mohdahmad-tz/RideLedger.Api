using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;
using RideLedger.Infrastructure.Persistence.Entities;

namespace RideLedger.Infrastructure.Persistence.Mappers;

/// <summary>
/// Maps between Account domain entity and AccountEntity persistence model.
/// </summary>
public static class AccountMapper
{
    /// <summary>
    /// Maps from AccountEntity (persistence) to Account (domain).
    /// </summary>
    public static Account ToDomain(AccountEntity entity)
    {
        // Use reflection to create Account with private constructor (workaround for mapping)
        var account = (Account)Activator.CreateInstance(typeof(Account), nonPublic: true)!;

        typeof(Account).GetProperty(nameof(Account.Id))!
            .SetValue(account, AccountId.Create(entity.Id));

        typeof(Account).GetProperty(nameof(Account.TenantId))!
            .SetValue(account, TenantId.Create(entity.TenantId));

        typeof(Account).GetProperty(nameof(Account.CustomerId))!
            .SetValue(account, entity.CustomerId);

        typeof(Account).GetProperty(nameof(Account.CustomerName))!
            .SetValue(account, entity.CustomerName);

        typeof(Account).GetProperty(nameof(Account.Email))!
            .SetValue(account, entity.Email);

        typeof(Account).GetProperty(nameof(Account.AccountType))!
            .SetValue(account, (AccountType)entity.AccountType);

        typeof(Account).GetProperty(nameof(Account.Currency))!
            .SetValue(account, (Currency)entity.Currency);

        typeof(Account).GetProperty(nameof(Account.Status))!
            .SetValue(account, (AccountStatus)entity.Status);

        typeof(Account).GetProperty(nameof(Account.CreatedAt))!
            .SetValue(account, entity.CreatedAt);

        typeof(Account).GetProperty(nameof(Account.UpdatedAt))!
            .SetValue(account, entity.UpdatedAt);

        return account;
    }

    /// <summary>
    /// Maps from Account (domain) to AccountEntity (persistence).
    /// </summary>
    public static AccountEntity ToEntity(Account account)
    {
        return new AccountEntity
        {
            Id = account.Id.Value,
            TenantId = account.TenantId.Value,
            CustomerId = account.CustomerId,
            CustomerName = account.CustomerName,
            Email = account.Email,
            AccountType = (int)account.AccountType,
            Currency = (int)account.Currency,
            Status = (int)account.Status,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt
        };
    }

    /// <summary>
    /// Updates an existing entity with values from domain model.
    /// </summary>
    public static void UpdateEntity(Account account, AccountEntity entity)
    {
        entity.CustomerName = account.CustomerName;
        entity.Email = account.Email;
        entity.Status = (int)account.Status;
        entity.UpdatedAt = account.UpdatedAt;
    }
}
