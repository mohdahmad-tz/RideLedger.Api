using RideLedger.Domain.Common;

namespace RideLedger.Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementation wrapping DbContext.SaveChanges.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly RideLedgerDbContext _context;

    public UnitOfWork(RideLedgerDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
