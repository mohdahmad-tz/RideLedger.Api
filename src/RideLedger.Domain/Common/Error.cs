namespace RideLedger.Domain.Common;

/// <summary>
/// Represents an error that occurred during an operation.
/// </summary>
public abstract record Error(string Code, string Message);

/// <summary>
/// Represents a validation error.
/// </summary>
public sealed record ValidationError(string Code, string Message) : Error(Code, Message)
{
    public static ValidationError Create(string code, string message) =>
        new(code, message);
}

/// <summary>
/// Represents a not found error.
/// </summary>
public sealed record NotFoundError(string Code, string Message) : Error(Code, Message)
{
    public static NotFoundError Create(string code, string message) =>
        new(code, message);
}

/// <summary>
/// Represents a conflict error (e.g., duplicate resource, idempotency violation).
/// </summary>
public sealed record ConflictError(string Code, string Message) : Error(Code, Message)
{
    public static ConflictError Create(string code, string message) =>
        new(code, message);
}

/// <summary>
/// Represents an internal server error.
/// </summary>
public sealed record InternalError(string Code, string Message) : Error(Code, Message)
{
    public static InternalError Create(string code, string message) =>
        new(code, message);
}

/// <summary>
/// Represents an authorization error.
/// </summary>
public sealed record UnauthorizedError(string Code, string Message) : Error(Code, Message)
{
    public static UnauthorizedError Create(string code, string message) =>
        new(code, message);
}
