namespace RideLedger.Domain.Accounts;

/// <summary>
/// Represents a unique identifier for an account.
/// </summary>
public sealed record AccountId
{
    public Guid Value { get; }

    private AccountId(Guid value)
    {
        Value = value;
    }

    public static AccountId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Account ID cannot be empty.", nameof(value));
        }

        return new AccountId(value);
    }

    public static AccountId CreateNew() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(AccountId accountId) => accountId.Value;
}
