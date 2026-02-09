using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;

namespace RideLedger.Infrastructure.Persistence.Entities;

/// <summary>
/// Persistence entity for Account (separate from domain model per constitution).
/// </summary>
public sealed class AccountEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string CustomerId { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int AccountType { get; set; }
    public int Currency { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
