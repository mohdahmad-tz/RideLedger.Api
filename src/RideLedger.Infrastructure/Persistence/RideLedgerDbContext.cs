using Microsoft.EntityFrameworkCore;
using RideLedger.Infrastructure.Persistence.Entities;

namespace RideLedger.Infrastructure.Persistence;

/// <summary>
/// Database context for RideLedger accounting service.
/// </summary>
public sealed class RideLedgerDbContext : DbContext
{
    public RideLedgerDbContext(DbContextOptions<RideLedgerDbContext> options)
        : base(options)
    {
    }

    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RideLedgerDbContext).Assembly);
    }
}
