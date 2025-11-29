using FluentValidation;
using System.Net;
using System.Text.Json;

namespace RoomixOS.Api.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Instance = context.Request.Path,
            Detail = GetErrorMessage(exception),
            Title = GetErrorTitle(exception)
        };

        // Set status code and type based on exception type
        switch (exception)
        {
            case ValidationException validationEx:
                problemDetails.Status = (int)HttpStatusCode.UnprocessableEntity;
                problemDetails.Title = "Validation Error";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc4918#section-11.2";
                problemDetails.Extensions.Add("errors", GetValidationErrors(validationEx));
                break;

            case UnauthorizedAccessException:
                problemDetails.Status = (int)HttpStatusCode.Unauthorized;
                problemDetails.Title = "Unauthorized";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7235#section-3.1";
                break;

            case InvalidOperationException invalidOpEx when invalidOpEx.Message.Contains("not found"):
                problemDetails.Status = (int)HttpStatusCode.NotFound;
                problemDetails.Title = "Not Found";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4";
                break;

            case InvalidOperationException invalidOpEx when invalidOpEx.Message.Contains("already exists"):
                problemDetails.Status = (int)HttpStatusCode.Conflict;
                problemDetails.Title = "Conflict";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.8";
                break;

            case InvalidOperationException:
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Title = "Bad Request";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1";
                break;

            case ArgumentException: // This covers ArgumentNullException as well since it inherits from ArgumentException
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                problemDetails.Title = "Bad Request";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1";
                break;

            case NotImplementedException:
                problemDetails.Status = (int)HttpStatusCode.NotImplemented;
                problemDetails.Title = "Not Implemented";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.2";
                break;

            default:
                problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                problemDetails.Title = "Internal Server Error";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1";
                problemDetails.Detail = _environment.IsDevelopment() 
                    ? exception.Message 
                    : "An unexpected error occurred. Please try again later.";
                break;
        }

        response.StatusCode = problemDetails.Status.Value;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var jsonResponse = JsonSerializer.Serialize(problemDetails, options);
        await response.WriteAsync(jsonResponse);
    }

    private static string GetErrorMessage(Exception exception)
    {
        return exception switch
        {
            ValidationException => "One or more validation errors occurred.",
            UnauthorizedAccessException => "Access denied. Please authenticate and try again.",
            NotImplementedException => "This feature is not yet implemented.",
            _ => exception.Message
        };
    }

    private static string GetErrorTitle(Exception exception)
    {
        return exception switch
        {
            ValidationException => "Validation Error",
            UnauthorizedAccessException => "Unauthorized",
            ArgumentException => "Bad Request",
            InvalidOperationException => "Invalid Operation",
            NotImplementedException => "Not Implemented",
            _ => "Internal Server Error"
        };
    }

    private static Dictionary<string, string[]> GetValidationErrors(ValidationException validationException)
    {
        return validationException.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                g => ToCamelCase(g.Key),
                g => g.Select(x => x.ErrorMessage).ToArray()
            );
    }

    private static string ToCamelCase(string str)
    {
        if (string.IsNullOrEmpty(str) || char.IsLower(str, 0))
            return str;

        return char.ToLowerInvariant(str[0]) + str[1..];
    }
}

/// <summary>
/// Problem details class for error responses
/// </summary>
public class ProblemDetails
{
    public string? Type { get; set; }
    public string? Title { get; set; }
    public int? Status { get; set; }
    public string? Detail { get; set; }
    public string? Instance { get; set; }
    public Dictionary<string, object> Extensions { get; set; } = new();
}

/// <summary>
/// Extension methods for adding the global exception handler middleware
/// </summary>
public static class GlobalExceptionHandlerExtensions
{
    /// <summary>
    /// Adds the global exception handler middleware to the pipeline
    /// </summary>
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    }
}
