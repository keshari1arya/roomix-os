using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Restaurant.Abstractions;
using System.Text.Json;

namespace RoomixOS.Infrastructure.Middleware;

/// <summary>
/// Middleware to validate restaurant existence and accessibility for restaurant-scoped API endpoints
/// </summary>
public class RestaurantValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RestaurantValidationMiddleware> _logger;

    public RestaurantValidationMiddleware(RequestDelegate next, ILogger<RestaurantValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IRestaurantReadDbContext restaurantDb, ICurrentUserContext currentUser)
    {
        // Only validate for restaurant-specific routes
        if (!ShouldValidateRestaurant(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Extract hotelId and restaurantId from path
        var path = context.Request.Path.Value;
        if (string.IsNullOrEmpty(path))
        {
            await _next(context);
            return;
        }

        var (hotelId, restaurantId) = ExtractIdsFromPath(path);
        if (restaurantId == Guid.Empty)
        {
            await WriteErrorResponse(context, StatusCodes.Status400BadRequest, "Invalid restaurant ID format");
            return;
        }

        // For guest endpoints, try to get hotelId from query string if not in path
        if (hotelId == Guid.Empty && path.Contains("/guest/restaurants/"))
        {
            if (context.Request.Query.TryGetValue("hotelId", out var hotelIdQuery) &&
                Guid.TryParse(hotelIdQuery.FirstOrDefault(), out hotelId))
            {
                // hotelId found in query string
            }
            else
            {
                await WriteErrorResponse(context, StatusCodes.Status400BadRequest, "Hotel ID is required for guest endpoints");
                return;
            }
        }
        else if (hotelId == Guid.Empty)
        {
            await WriteErrorResponse(context, StatusCodes.Status400BadRequest, "Invalid hotel ID format");
            return;
        }

        // Validate restaurant exists and belongs to hotel
        var restaurantExists = await restaurantDb.Restaurants
            .AnyAsync(r => r.Id == restaurantId && 
                          r.HotelId == hotelId && 
                          r.TenantId == currentUser.TenantId && 
                          r.DeletedAt == null);

        if (!restaurantExists)
        {
            _logger.LogWarning("Restaurant validation failed: Restaurant {RestaurantId} not found for hotel {HotelId} and tenant {TenantId}", 
                restaurantId, hotelId, currentUser.TenantId);
            
            await WriteErrorResponse(context, StatusCodes.Status404NotFound, "Restaurant not found");
            return;
        }

        // Restaurant validation passed, continue to next middleware
        await _next(context);
    }

    /// <summary>
    /// Determines if the request path requires restaurant validation
    /// </summary>
    private static bool ShouldValidateRestaurant(PathString path)
    {
        var pathValue = path.Value?.ToLowerInvariant();
        
        if (string.IsNullOrEmpty(pathValue))
            return false;

        // Validate for admin restaurant endpoints
        if (pathValue.Contains("/hotels/") && pathValue.Contains("/restaurants/") && 
            (pathValue.Contains("/menus") || pathValue.Contains("/orders")))
        {
            return true;
        }

        // Validate for guest restaurant endpoints
        if (pathValue.StartsWith("/api/guest/restaurants/") && pathValue.Contains("/"))
        {
            // Don't validate the base restaurant list endpoint
            var segments = pathValue.Split('/', StringSplitOptions.RemoveEmptyEntries);
            return segments.Length > 3; // /api/guest/restaurants/{id}/something
        }

        return false;
    }

    /// <summary>
    /// Extracts hotelId and restaurantId from the request path
    /// </summary>
    private static (Guid hotelId, Guid restaurantId) ExtractIdsFromPath(string path)
    {
        try
        {
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            
            // For paths like: /api/hotels/{hotelId}/restaurants/{restaurantId}/...
            var hotelIndex = Array.FindIndex(segments, s => s.Equals("hotels", StringComparison.OrdinalIgnoreCase));
            var restaurantIndex = Array.FindIndex(segments, s => s.Equals("restaurants", StringComparison.OrdinalIgnoreCase));
            
            if (hotelIndex >= 0 && hotelIndex + 1 < segments.Length &&
                restaurantIndex >= 0 && restaurantIndex + 1 < segments.Length)
            {
                if (Guid.TryParse(segments[hotelIndex + 1], out var hotelId) &&
                    Guid.TryParse(segments[restaurantIndex + 1], out var restaurantId))
                {
                    return (hotelId, restaurantId);
                }
            }
            
            // For guest paths like: /api/guest/restaurants/{restaurantId}/...
            if (path.Contains("/guest/restaurants/", StringComparison.OrdinalIgnoreCase))
            {
                var guestRestaurantIndex = Array.FindIndex(segments, s => s.Equals("restaurants", StringComparison.OrdinalIgnoreCase));
                if (guestRestaurantIndex >= 0 && guestRestaurantIndex + 1 < segments.Length)
                {
                    if (Guid.TryParse(segments[guestRestaurantIndex + 1], out var guestRestaurantId))
                    {
                        // For guest endpoints, we need to get hotelId from query string
                        return (Guid.Empty, guestRestaurantId); // Hotel validation will be handled differently for guest endpoints
                    }
                }
            }
        }
        catch
        {
            // Ignore parsing errors
        }
        
        return (Guid.Empty, Guid.Empty);
    }

    /// <summary>
    /// Writes an error response to the HTTP context
    /// </summary>
    private static async Task WriteErrorResponse(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            Title = GetStatusTitle(statusCode),
            Status = statusCode,
            Detail = message,
            TraceId = context.TraceIdentifier
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }

    /// <summary>
    /// Gets the title for the given HTTP status code
    /// </summary>
    private static string GetStatusTitle(int statusCode)
    {
        return statusCode switch
        {
            400 => "Bad Request",
            404 => "Not Found",
            500 => "Internal Server Error",
            _ => "Error"
        };
    }
}