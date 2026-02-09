namespace RideLedger.Domain.Common;

/// <summary>
/// Represents a unique identifier for a tenant.
/// </summary>
public sealed record TenantId
{
    public Guid Value { get; }

    private TenantId(Guid value)
    {
        Value = value;
    }

    public static TenantId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Tenant ID cannot be empty.", nameof(value));
        }

        return new TenantId(value);
    }

    public static TenantId CreateNew() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(TenantId tenantId) => tenantId.Value;
}
