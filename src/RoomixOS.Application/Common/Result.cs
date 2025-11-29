using System.Text.Json.Serialization;

namespace RoomixOS.Application.Common;

/// <summary>
/// Generic result wrapper for service operations
/// </summary>
/// <typeparam name="T">The type of the result value</typeparam>
public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public string? Error { get; set; }
    public List<string> ValidationErrors { get; set; } = new List<string>();
    public string? ErrorCode { get; set; }

    // Parameterless constructor for JSON deserialization
    public Result()
    {
        IsSuccess = false;
        Value = default;
        Error = null;
        ValidationErrors = new List<string>();
        ErrorCode = null;
    }

    [JsonConstructor]
    public Result(bool isSuccess, T? value, string? error, List<string>? validationErrors, string? errorCode = null)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ValidationErrors = validationErrors ?? new List<string>();
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Creates a successful result with a value
    /// </summary>
    public static Result<T> Success(T value) => new(true, value, null, null);

    /// <summary>
    /// Creates a successful result with a value and error code
    /// </summary>
    public static Result<T> Success(T value, string? errorCode) => new(true, value, null, null, errorCode);

    /// <summary>
    /// Creates a failed result with an error message
    /// </summary>
    public static Result<T> Failure(string error, string? errorCode = null) => new(false, default, error, null, errorCode);

    /// <summary>
    /// Creates a validation failure result with validation errors
    /// </summary>
    public static Result<T> ValidationFailure(List<string> errors) => new(false, default, "Validation failed", errors);

    /// <summary>
    /// Creates a not found result
    /// </summary>
    public static Result<T> NotFound(string message = "Resource not found") => new(false, default, message, null, "NOT_FOUND");

    /// <summary>
    /// Creates an unauthorized result
    /// </summary>
    public static Result<T> Unauthorized(string message = "Unauthorized access") => new(false, default, message, null, "UNAUTHORIZED");

    /// <summary>
    /// Creates a forbidden result
    /// </summary>
    public static Result<T> Forbidden(string message = "Access forbidden") => new(false, default, message, null, "FORBIDDEN");

    /// <summary>
    /// Creates a conflict result
    /// </summary>
    public static Result<T> Conflict(string message = "Resource conflict") => new(false, default, message, null, "CONFLICT");

    /// <summary>
    /// Creates a bad request result
    /// </summary>
    public static Result<T> BadRequest(string message = "Bad request") => new(false, default, message, null, "BAD_REQUEST");

    /// <summary>
    /// Creates a too many requests result
    /// </summary>
    public static Result<T> TooManyRequests(string message = "Too many requests") => new(false, default, message, null, "TOO_MANY_REQUESTS");

    /// <summary>
    /// Creates a no content result (successful operation with no return value)
    /// </summary>
    public static Result<T> NoContent() => new(true, default, null, null, "NO_CONTENT");

    /// <summary>
    /// Creates a Created result
    /// </summary>
    public static Result<T> Created(T value) => new(true, value, null, null, "CREATED");

    /// <summary>
    /// Creates a result from an error message and code
    /// </summary>
    public static Result<T> FromFailure(string error, string? errorCode = null) => new(false, default, error, null, errorCode);
}

/// <summary>
/// Non-generic result for operations that don't return a value
/// </summary>
public class Result
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public List<string> ValidationErrors { get; set; } = new List<string>();
    public string? ErrorCode { get; set; }

    // Parameterless constructor for JSON deserialization
    public Result()
    {
        IsSuccess = false;
        Error = null;
        ValidationErrors = new List<string>();
        ErrorCode = null;
    }

    private Result(bool isSuccess, string? error, List<string>? validationErrors, string? errorCode = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        ValidationErrors = validationErrors ?? new List<string>();
        ErrorCode = errorCode;
    }

    public string GetError() => this.Error ?? throw new InvalidOperationException("No error message provided");

    /// <summary>
    /// Creates a successful result
    /// </summary>
    public static Result Success() => new(true, null, null);

    /// <summary>
    /// Creates a failed result with an error message
    /// </summary>
    public static Result Failure(string error, string? errorCode = null) => new(false, error, null, errorCode);

    /// <summary>
    /// Creates a validation failure result with validation errors
    /// </summary>
    public static Result ValidationFailure(List<string> errors) => new(false, "Validation failed", errors);

    /// <summary>
    /// Creates a not found result
    /// </summary>
    public static Result NotFound(string message = "Resource not found") => new(false, message, null, "NOT_FOUND");

    /// <summary>
    /// Creates an unauthorized result
    /// </summary>
    public static Result Unauthorized(string message = "Unauthorized access") => new(false, message, null, "UNAUTHORIZED");

    /// <summary>
    /// Creates a forbidden result
    /// </summary>
    public static Result Forbidden(string message = "Access forbidden") => new(false, message, null, "FORBIDDEN");

    /// <summary>
    /// Creates a conflict result
    /// </summary>
    public static Result Conflict(string message = "Resource conflict") => new(false, message, null, "CONFLICT");

    /// <summary>
    /// Creates a bad request result
    /// </summary>
    public static Result BadRequest(string message = "Bad request") => new(false, message, null, "BAD_REQUEST");

    /// <summary>
    /// Creates a too many requests result
    /// </summary>
    public static Result TooManyRequests(string message = "Too many requests") => new(false, message, null, "TOO_MANY_REQUESTS");

    /// <summary>
    /// Creates a no content result (successful operation with no return value)
    /// </summary>
    public static Result NoContent() => new(true, null, null, "NO_CONTENT");
}
