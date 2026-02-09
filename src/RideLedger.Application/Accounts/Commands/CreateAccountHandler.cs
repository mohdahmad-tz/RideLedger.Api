using FluentValidation;
using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;

namespace RideLedger.Application.Accounts.Commands;

/// <summary>
/// Handler for CreateAccountCommand returning Result pattern.
/// </summary>
public sealed class CreateAccountHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TenantId _tenantId;
    private readonly IValidator<CreateAccountCommand> _validator;

    public CreateAccountHandler(
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        TenantId tenantId,
        IValidator<CreateAccountCommand> validator)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _tenantId = tenantId;
        _validator = validator;
    }

    public async Task<Result<AccountId>> HandleAsync(
        CreateAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        // Validate command
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<AccountId>.Failure(
                ValidationError.Create("account.validation_failed", errors));
        }

        // Check for duplicate customer ID
        var customerExists = await _accountRepository.CustomerIdExistsAsync(
            command.CustomerId,
            cancellationToken);

        if (customerExists)
        {
            return Result<AccountId>.Failure(
                ConflictError.Create(
                    "account.customer_id_exists",
                    $"An account with customer ID '{command.CustomerId}' already exists."));
        }

        // Create account
        var accountResult = Account.Create(
            _tenantId,
            command.CustomerId,
            command.CustomerName,
            command.Email,
            command.AccountType,
            command.Currency);

        if (accountResult.IsFailure)
        {
            return Result<AccountId>.Failure(accountResult.Error!);
        }

        var account = accountResult.Value!;

        // Activate account immediately (or keep as Pending based on business rules)
        var activateResult = account.Activate();
        if (activateResult.IsFailure)
        {
            return Result<AccountId>.Failure(activateResult.Error!);
        }

        // Persist
        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AccountId>.Success(account.Id);
    }
}
