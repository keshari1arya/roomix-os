using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Common;

namespace RoomixOS.Api.Extensions;

/// <summary>
/// Extension methods for converting Result objects to HTTP responses
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a Result&lt;T&gt; to an appropriate HTTP response
    /// </summary>
    /// <typeparam name="T">The type of the result value</typeparam>
    /// <param name="result">The result to convert</param>
    /// <returns>An appropriate HTTP response</returns>
    public static ActionResult<T> ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return result.ErrorCode switch
            {
                "NO_CONTENT" => new NoContentResult(),
                "CREATED" => new CreatedResult("", result.Value),
                _ => new OkObjectResult(result.Value)
            };
        }

        return result.ErrorCode switch
        {
            "NOT_FOUND" => new NotFoundObjectResult(CreateErrorResponse(result)),
            "UNAUTHORIZED" => new UnauthorizedObjectResult(CreateErrorResponse(result)),
            "FORBIDDEN" => new ForbiddenObjectResult(CreateErrorResponse(result)),
            "CONFLICT" => new ConflictObjectResult(CreateErrorResponse(result)),
            "BAD_REQUEST" => new BadRequestObjectResult(CreateErrorResponse(result)),
            "TOO_MANY_REQUESTS" => new TooManyRequestsObjectResult(CreateErrorResponse(result)),
            _ when result.ValidationErrors.Any() => new UnprocessableEntityObjectResult(CreateValidationErrorResponse(result)),
            _ => new BadRequestObjectResult(CreateErrorResponse(result))
        };
    }

    /// <summary>
    /// Converts a non-generic Result to an appropriate HTTP response
    /// </summary>
    /// <param name="result">The result to convert</param>
    /// <returns>An appropriate HTTP response</returns>
    public static ActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return result.ErrorCode switch
            {
                "NO_CONTENT" => new NoContentResult(),
                _ => new NoContentResult()
            };
        }

        return result.ErrorCode switch
        {
            "NOT_FOUND" => new NotFoundObjectResult(CreateErrorResponse(result)),
            "UNAUTHORIZED" => new UnauthorizedObjectResult(CreateErrorResponse(result)),
            "FORBIDDEN" => new ForbiddenObjectResult(CreateErrorResponse(result)),
            "CONFLICT" => new ConflictObjectResult(CreateErrorResponse(result)),
            "BAD_REQUEST" => new BadRequestObjectResult(CreateErrorResponse(result)),
            "TOO_MANY_REQUESTS" => new TooManyRequestsObjectResult(CreateErrorResponse(result)),
            _ when result.ValidationErrors.Any() => new UnprocessableEntityObjectResult(CreateValidationErrorResponse(result)),
            _ => new BadRequestObjectResult(CreateErrorResponse(result))
        };
    }

    private static object CreateErrorResponse<T>(Result<T> result)
    {
        return new
        {
            Error = result.Error,
            ErrorCode = result.ErrorCode,
            Timestamp = DateTime.UtcNow
        };
    }

    private static object CreateErrorResponse(Result result)
    {
        return new
        {
            Error = result.Error,
            ErrorCode = result.ErrorCode,
            Timestamp = DateTime.UtcNow
        };
    }

    private static object CreateValidationErrorResponse<T>(Result<T> result)
    {
        return new
        {
            Error = "Validation failed",
            ErrorCode = "VALIDATION_ERROR",
            ValidationErrors = result.ValidationErrors,
            Timestamp = DateTime.UtcNow
        };
    }

    private static object CreateValidationErrorResponse(Result result)
    {
        return new
        {
            Error = "Validation failed",
            ErrorCode = "VALIDATION_ERROR",
            ValidationErrors = result.ValidationErrors,
            Timestamp = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Custom ActionResult for Forbidden responses (403)
/// </summary>
public class ForbiddenObjectResult : ObjectResult
{
    public ForbiddenObjectResult(object value) : base(value)
    {
        StatusCode = 403;
    }
}

/// <summary>
/// Custom ActionResult for Conflict responses (409)
/// </summary>
public class ConflictObjectResult : ObjectResult
{
    public ConflictObjectResult(object value) : base(value)
    {
        StatusCode = 409;
    }
}

/// <summary>
/// Custom ActionResult for Too Many Requests responses (429)
/// </summary>
public class TooManyRequestsObjectResult : ObjectResult
{
    public TooManyRequestsObjectResult(object value) : base(value)
    {
        StatusCode = 429;
    }
}
