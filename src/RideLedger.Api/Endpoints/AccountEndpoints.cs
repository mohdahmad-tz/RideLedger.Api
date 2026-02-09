using RideLedger.Api.Contracts.Accounts;
using RideLedger.Api.Extensions;
using RideLedger.Application.Accounts.Commands;
using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;

namespace RideLedger.Api.Endpoints;

/// <summary>
/// Account management endpoints.
/// </summary>
public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/accounts")
            .WithTags("Accounts")
            .WithOpenApi();

        group.MapPost("/", CreateAccount)
            .WithName("CreateAccount")
            .WithSummary("Create a new account")
            .Produces<CreateAccountResponse>(200)
            .ProducesProblem(400)
            .ProducesProblem(409);

        return app;
    }

    private static async Task<IResult> CreateAccount(
        CreateAccountRequest request,
        CreateAccountHandler handler,
        CancellationToken cancellationToken)
    {
        // Parse enum values
        if (!Enum.TryParse<AccountType>(request.AccountType, true, out var accountType))
        {
            return Results.BadRequest(new
            {
                error = "invalid_account_type",
                message = $"Invalid account type '{request.AccountType}'. Valid values: Individual, Business."
            });
        }

        if (!Enum.TryParse<Currency>(request.Currency, true, out var currency))
        {
            return Results.BadRequest(new
            {
                error = "invalid_currency",
                message = $"Invalid currency '{request.Currency}'. Valid values: USD, EUR, GBP, CAD, AUD."
            });
        }

        var command = new CreateAccountCommand(
            request.CustomerId,
            request.CustomerName,
            request.Email,
            accountType,
            currency);

        var result = await handler.HandleAsync(command, cancellationToken);

        return result.ToApiResult(accountId => new CreateAccountResponse(
            accountId.Value,
            request.CustomerId,
            "Active"));
    }
}
