using RideLedger.Domain.Common;

namespace RideLedger.Api.Extensions;

/// <summary>
/// Extension methods to convert Result pattern to ASP.NET Core IResult.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Maps a Result<T> to IResult (ASP.NET Core response).
    /// </summary>
    public static IResult ToApiResult<T>(this Result<T> result, Func<T, object> successMapper)
    {
        return result.Match(
            onSuccess: value => Results.Ok(successMapper(value)),
            onFailure: error => MapErrorToResult(error));
    }

    /// <summary>
    /// Maps a Result to IResult (ASP.NET Core response) for operations without a return value.
    /// </summary>
    public static IResult ToApiResult(this Result result)
    {
        return result.Match(
            onSuccess: () => Results.NoContent(),
            onFailure: error => MapErrorToResult(error));
    }

    private static IResult MapErrorToResult(Error error)
    {
        return error switch
        {
            ValidationError validationError => Results.BadRequest(new
            {
                error = validationError.Code,
                message = validationError.Message
            }),
            NotFoundError notFoundError => Results.NotFound(new
            {
                error = notFoundError.Code,
                message = notFoundError.Message
            }),
            ConflictError conflictError => Results.Conflict(new
            {
                error = conflictError.Code,
                message = conflictError.Message
            }),
            UnauthorizedError unauthorizedError => Results.Unauthorized(),
            InternalError internalError => Results.Problem(
                title: "Internal Server Error",
                detail: internalError.Message,
                statusCode: 500),
            _ => Results.Problem(
                title: "Unknown Error",
                detail: error.Message,
                statusCode: 500)
        };
    }
}
