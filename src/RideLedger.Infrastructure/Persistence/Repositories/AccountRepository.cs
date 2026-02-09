using Microsoft.EntityFrameworkCore;
using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;
using RideLedger.Infrastructure.Persistence.Mappers;

namespace RideLedger.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Account aggregate with tenant isolation.
/// </summary>
public sealed class AccountRepository : IAccountRepository
{
    private readonly RideLedgerDbContext _context;
    private readonly TenantId _tenantId;

    public AccountRepository(RideLedgerDbContext context, TenantId tenantId)
    {
        _context = context;
        _tenantId = tenantId;
    }

    public async Task<Account?> GetByIdAsync(AccountId accountId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.Id == accountId.Value && a.TenantId == _tenantId.Value,
                cancellationToken);

        return entity is not null ? AccountMapper.ToDomain(entity) : null;
    }

    public async Task<Account?> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.CustomerId == customerId && a.TenantId == _tenantId.Value,
                cancellationToken);

        return entity is not null ? AccountMapper.ToDomain(entity) : null;
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        var entity = AccountMapper.ToEntity(account);
        await _context.Accounts.AddAsync(entity, cancellationToken);
    }

    public void Update(Account account)
    {
        var entity = _context.Accounts
            .Local
            .FirstOrDefault(a => a.Id == account.Id.Value);

        if (entity is null)
        {
            entity = AccountMapper.ToEntity(account);
            _context.Accounts.Attach(entity);
        }
        else
        {
            AccountMapper.UpdateEntity(account, entity);
        }

        _context.Entry(entity).State = EntityState.Modified;
    }

    public async Task<bool> CustomerIdExistsAsync(string customerId, CancellationToken cancellationToken = default)
    {
        return await _context.Accounts
            .AnyAsync(
                a => a.CustomerId == customerId && a.TenantId == _tenantId.Value,
                cancellationToken);
    }
}
