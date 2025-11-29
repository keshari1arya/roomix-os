using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Restaurant;

/// <summary>
/// Controller for managing restaurants within hotels
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/restaurants")]
[Authorize(Policy = "RestaurantServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantManagementService _restaurantService;

    public RestaurantsController(IRestaurantManagementService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    /// <summary>
    /// Gets all restaurants for a specific hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of restaurants</returns>
    [HttpGet]
    [RequirePermission("Restaurants", "View")]
    [ProducesResponseType(typeof(IEnumerable<RestaurantResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<RestaurantResponse>>> GetRestaurants([FromRoute] Guid hotelId, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.GetRestaurantsAsync(hotelId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Gets a specific restaurant by ID
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Restaurant details</returns>
    [HttpGet("{restaurantId:guid}")]
    [RequirePermission("Restaurants", "View")]
    [ProducesResponseType(typeof(RestaurantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<RestaurantResponse>> GetRestaurant([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.GetRestaurantAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Creates a new restaurant in the specified hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Restaurant creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created restaurant information</returns>
    [HttpPost]
    [RequirePermission("Restaurants", "Create")]
    [ProducesResponseType(typeof(RestaurantResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<RestaurantResponse>> CreateRestaurant([FromRoute] Guid hotelId, [FromBody] CreateRestaurantRequest request, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.CreateRestaurantAsync(hotelId, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        return CreatedAtAction(nameof(GetRestaurant), new { hotelId, restaurantId = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Updates an existing restaurant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="request">Restaurant update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated restaurant information</returns>
    [HttpPut("{restaurantId:guid}")]
    [RequirePermission("Restaurants", "Update")]
    [ProducesResponseType(typeof(RestaurantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<RestaurantResponse>> UpdateRestaurant([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromBody] UpdateRestaurantRequest request, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.UpdateRestaurantAsync(hotelId, restaurantId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Sets the active status of a restaurant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="isActive">Active status to set</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPatch("{restaurantId:guid}/status")]
    [RequirePermission("Restaurants", "Update")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> SetRestaurantActiveStatus([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromQuery] bool isActive, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.SetRestaurantActiveStatusAsync(hotelId, restaurantId, isActive, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Soft deletes a restaurant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{restaurantId:guid}")]
    [RequirePermission("Restaurants", "Delete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> DeleteRestaurant([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.DeleteRestaurantAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Gets restaurants that are currently open
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of open restaurants</returns>
    [HttpGet("open")]
    [RequirePermission("Restaurants", "View")]
    [ProducesResponseType(typeof(IEnumerable<RestaurantResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<RestaurantResponse>>> GetOpenRestaurants([FromRoute] Guid hotelId, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.GetOpenRestaurantsAsync(hotelId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Gets restaurants by cuisine type
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cuisineType">Cuisine type filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of restaurants matching the cuisine type</returns>
    [HttpGet("by-cuisine/{cuisineType}")]
    [RequirePermission("Restaurants", "View")]
    [ProducesResponseType(typeof(IEnumerable<RestaurantResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<RestaurantResponse>>> GetRestaurantsByCuisine([FromRoute] Guid hotelId, [FromRoute] CuisineType cuisineType, CancellationToken cancellationToken)
    {
        var result = await _restaurantService.GetRestaurantsByCuisineAsync(hotelId, cuisineType, cancellationToken);
        return result.ToActionResult();
    }
}