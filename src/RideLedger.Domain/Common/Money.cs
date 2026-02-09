namespace RideLedger.Domain.Common;

/// <summary>
/// Represents a monetary amount with a specific currency.
/// Uses fixed-point decimal arithmetic (no float/double allowed per constitution).
/// </summary>
public sealed record Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Creates a Money instance. Amount must be non-negative and have at most 2 decimal places.
    /// </summary>
    public static Result<Money> Create(decimal amount, Currency currency)
    {
        if (amount < 0)
        {
            return Result<Money>.Failure(
                ValidationError.Create("money.invalid_amount", "Amount cannot be negative."));
        }

        if (decimal.Round(amount, 2) != amount)
        {
            return Result<Money>.Failure(
                ValidationError.Create("money.invalid_precision", "Amount must have at most 2 decimal places."));
        }

        return Result<Money>.Success(new Money(amount, currency));
    }

    /// <summary>
    /// Creates a Money instance without validation (for internal use when amount is guaranteed valid).
    /// </summary>
    public static Money CreateUnsafe(decimal amount, Currency currency) => new(amount, currency);

    /// <summary>
    /// Creates a zero Money instance for the specified currency.
    /// </summary>
    public static Money Zero(Currency currency) => new(0, currency);

    /// <summary>
    /// Adds two Money instances. Both must have the same currency.
    /// </summary>
    public Result<Money> Add(Money other)
    {
        if (Currency != other.Currency)
        {
            return Result<Money>.Failure(
                ValidationError.Create("money.currency_mismatch", "Cannot add amounts with different currencies."));
        }

        return Result<Money>.Success(new Money(Amount + other.Amount, Currency));
    }

    /// <summary>
    /// Subtracts one Money instance from another. Both must have the same currency.
    /// </summary>
    public Result<Money> Subtract(Money other)
    {
        if (Currency != other.Currency)
        {
            return Result<Money>.Failure(
                ValidationError.Create("money.currency_mismatch", "Cannot subtract amounts with different currencies."));
        }

        var result = Amount - other.Amount;
        if (result < 0)
        {
            return Result<Money>.Failure(
                ValidationError.Create("money.negative_result", "Result cannot be negative."));
        }

        return Result<Money>.Success(new Money(result, Currency));
    }

    /// <summary>
    /// Multiplies the Money instance by a scalar.
    /// </summary>
    public Money Multiply(decimal multiplier)
    {
        if (multiplier < 0)
        {
            throw new ArgumentException("Multiplier cannot be negative.", nameof(multiplier));
        }

        return new Money(decimal.Round(Amount * multiplier, 2), Currency);
    }

    /// <summary>
    /// Checks if this Money value is greater than another.
    /// </summary>
    public bool IsGreaterThan(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new InvalidOperationException("Cannot compare amounts with different currencies.");
        }

        return Amount > other.Amount;
    }

    /// <summary>
    /// Checks if this Money value is zero.
    /// </summary>
    public bool IsZero() => Amount == 0;

    public override string ToString() => $"{Amount:F2} {Currency}";
}
