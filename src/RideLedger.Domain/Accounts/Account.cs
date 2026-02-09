using RideLedger.Domain.Common;

namespace RideLedger.Domain.Accounts;

/// <summary>
/// Account aggregate root representing a customer account for ride billing.
/// Enforces invariants: Only active accounts can have transactions.
/// </summary>
public sealed class Account
{
    // EF Core constructor
    private Account()
    {
    }

    private Account(
        AccountId id,
        TenantId tenantId,
        string customerId,
        string customerName,
        string email,
        AccountType accountType,
        Currency currency,
        AccountStatus status,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        CustomerId = customerId;
        CustomerName = customerName;
        Email = email;
        AccountType = accountType;
        Currency = currency;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public AccountId Id { get; private set; } = null!;
    public TenantId TenantId { get; private set; } = null!;
    public string CustomerId { get; private set; } = null!;
    public string CustomerName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public AccountType AccountType { get; private set; }
    public Currency Currency { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// Factory method to create a new account in Pending status.
    /// </summary>
    public static Result<Account> Create(
        TenantId tenantId,
        string customerId,
        string customerName,
        string email,
        AccountType accountType,
        Currency currency)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.invalid_customer_id", "Customer ID is required."));
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.invalid_customer_name", "Customer name is required."));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.invalid_email", "Email is required."));
        }

        // Basic email validation
        if (!email.Contains('@'))
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.invalid_email_format", "Email must be a valid email address."));
        }

        var account = new Account(
            AccountId.CreateNew(),
            tenantId,
            customerId,
            customerName,
            email,
            accountType,
            currency,
            AccountStatus.Pending,
            DateTime.UtcNow);

        return Result<Account>.Success(account);
    }

    /// <summary>
    /// Activates the account, allowing transactions to be recorded.
    /// </summary>
    public Result<Account> Activate()
    {
        if (Status == AccountStatus.Closed)
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.cannot_activate_closed", "Cannot activate a closed account."));
        }

        if (Status == AccountStatus.Active)
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.already_active", "Account is already active."));
        }

        Status = AccountStatus.Active;
        UpdatedAt = DateTime.UtcNow;

        return Result<Account>.Success(this);
    }

    /// <summary>
    /// Suspends the account, preventing new transactions.
    /// </summary>
    public Result<Account> Suspend()
    {
        if (Status != AccountStatus.Active)
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.cannot_suspend", "Only active accounts can be suspended."));
        }

        Status = AccountStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;

        return Result<Account>.Success(this);
    }

    /// <summary>
    /// Closes the account permanently.
    /// </summary>
    public Result<Account> Close()
    {
        if (Status == AccountStatus.Closed)
        {
            return Result<Account>.Failure(
                ValidationError.Create("account.already_closed", "Account is already closed."));
        }

        Status = AccountStatus.Closed;
        UpdatedAt = DateTime.UtcNow;

        return Result<Account>.Success(this);
    }

    /// <summary>
    /// Checks if the account can accept new transactions.
    /// </summary>
    public bool CanAcceptTransactions() => Status == AccountStatus.Active;
}
