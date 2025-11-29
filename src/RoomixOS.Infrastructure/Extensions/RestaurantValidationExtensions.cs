using Microsoft.AspNetCore.Builder;
using RoomixOS.Infrastructure.Middleware;

namespace RoomixOS.Infrastructure.Extensions;

/// <summary>
/// Extension methods for restaurant validation middleware
/// </summary>
public static class RestaurantValidationExtensions
{
    /// <summary>
    /// Adds restaurant validation middleware to the application pipeline
    /// </summary>
    /// <param name="app">The application builder</param>
    /// <returns>The application builder for chaining</returns>
    public static IApplicationBuilder UseRestaurantValidation(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RestaurantValidationMiddleware>();
    }
}