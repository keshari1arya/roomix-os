using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common.Interfaces;
using RoomixOS.Api.Extensions;

namespace RoomixOS.Api.Filters;

/// <summary>
/// Attribute that validates hotel ownership for the current tenant.
/// Can be applied directly to controllers or actions.
/// Uses TypeFilter to enable dependency injection.
/// </summary>
public class ValidateHotelOwnershipAttribute : TypeFilterAttribute
{
    public ValidateHotelOwnershipAttribute() : base(typeof(HotelOwnershipFilter))
    {
    }
}

/// <summary>
/// Internal filter implementation for hotel ownership validation
/// </summary>
internal class HotelOwnershipFilter : IAsyncActionFilter
{
    private readonly IHotelValidationService _hotelValidationService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<HotelOwnershipFilter> _logger;

    public HotelOwnershipFilter(
        IHotelValidationService hotelValidationService,
        ICurrentUserContext currentUserContext,
        ILogger<HotelOwnershipFilter> logger)
    {
        _hotelValidationService = hotelValidationService;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Extract hotelId from route parameters, query parameters, or request body
        var hotelId = ExtractHotelId(context);

        if (hotelId.HasValue)
        {
            _logger.LogDebug("Validating hotel ownership for hotelId: {HotelId}, tenantId: {TenantId}",
                hotelId, _currentUserContext.TenantId);

            // Validate hotel ownership using optimized validation service
            var validationResult = await _hotelValidationService.ValidateHotelOwnershipAsync(
                hotelId.Value,
                context.HttpContext.RequestAborted);

            if (!validationResult.IsSuccess)
            {
                _logger.LogWarning("Hotel {HotelId} validation failed: {Error}", hotelId, validationResult.Error);

                // Use Result.ToActionResult() extension for consistent error responses
                context.Result = validationResult.ToActionResult();
                return;
            }

            _logger.LogDebug("Hotel ownership validated successfully for hotelId: {HotelId}", hotelId);
        }

        await next();
    }

    private Guid? ExtractHotelId(ActionExecutingContext context)
    {
        // Priority 1: Try to get hotelId from route parameters (standard API pattern: api/hotels/{hotelId}/...)
        if (context.RouteData.Values.TryGetValue("hotelId", out var routeHotelId) &&
            Guid.TryParse(routeHotelId?.ToString(), out var parsedRouteHotelId))
        {
            return parsedRouteHotelId;
        }

        // Priority 2: Try to get hotelId from query parameters (for guest endpoints)
        if (context.HttpContext.Request.Query.TryGetValue("hotelId", out var queryHotelId) &&
            Guid.TryParse(queryHotelId.FirstOrDefault(), out var parsedQueryHotelId))
        {
            return parsedQueryHotelId;
        }

        // Priority 3: Try action parameters (FromRoute, FromQuery)
        var actionArguments = context.ActionArguments;
        if (actionArguments.TryGetValue("hotelId", out var paramHotelId))
        {
            if (paramHotelId is Guid guidHotelId && guidHotelId != Guid.Empty)
            {
                return guidHotelId;
            }
        }

        // Skip validation if hotelId not found (for endpoints that don't require it)
        _logger.LogDebug("No hotelId found in route, query, or action parameters. Skipping validation.");
        return null;
    }
}
