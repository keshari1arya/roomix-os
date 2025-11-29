using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Controller for guest-facing restaurant operations
/// </summary>
[ApiController]
[Route("api/guest/restaurants")]
[Authorize(Policy = "GuestServices")]
[Produces("application/json")]
public class GuestRestaurantController : ControllerBase
{
    private readonly IRestaurantManagementService _restaurantService;
    private readonly IMenuService _menuService;
    private readonly IOrderService _orderService;

    public GuestRestaurantController(
        IRestaurantManagementService restaurantService,
        IMenuService menuService,
        IOrderService orderService)
    {
        _restaurantService = restaurantService;
        _menuService = menuService;
        _orderService = orderService;
    }

    /// <summary>
    /// Get all active restaurants for a hotel (guest-facing view)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GuestRestaurantResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<IEnumerable<GuestRestaurantResponse>>> GetRestaurants(
        [FromQuery] Guid hotelId, 
        CancellationToken cancellationToken)
    {
        if (hotelId == Guid.Empty)
        {
            return BadRequest("Hotel ID is required");
        }

        var result = await _restaurantService.GetActiveRestaurantsForGuestAsync(hotelId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific restaurant details for guests
    /// </summary>
    [HttpGet("{restaurantId:guid}")]
    [ProducesResponseType(typeof(GuestRestaurantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<GuestRestaurantResponse>> GetRestaurant(
        [FromRoute] Guid restaurantId,
        [FromQuery] Guid hotelId,
        CancellationToken cancellationToken)
    {
        if (hotelId == Guid.Empty)
        {
            return BadRequest("Hotel ID is required");
        }

        var result = await _restaurantService.GetRestaurantForGuestAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get menus for a specific restaurant (guest view)
    /// </summary>
    [HttpGet("{restaurantId:guid}/menus")]
    [ProducesResponseType(typeof(IEnumerable<GuestMenuResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IEnumerable<GuestMenuResponse>>> GetRestaurantMenus(
        [FromRoute] Guid restaurantId,
        [FromQuery] Guid hotelId,
        CancellationToken cancellationToken)
    {
        if (hotelId == Guid.Empty)
        {
            return BadRequest("Hotel ID is required");
        }

        var result = await _menuService.GetActiveMenusForGuestAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Place an order at a specific restaurant
    /// </summary>
    [HttpPost("{restaurantId:guid}/orders")]
    [ProducesResponseType(typeof(RestaurantOrderResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    public async Task<ActionResult<RestaurantOrderResponse>> PlaceOrder(
        [FromRoute] Guid restaurantId,
        [FromQuery] Guid hotelId,
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (hotelId == Guid.Empty)
        {
            return BadRequest("Hotel ID is required");
        }

        var result = await _orderService.CreateOrderAsync(hotelId, restaurantId, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        return CreatedAtAction(nameof(GetOrder), 
            new { hotelId, restaurantId, orderId = result.Value!.Id }, 
            result.Value);
    }

    /// <summary>
    /// Get order details for a guest
    /// </summary>
    [HttpGet("{restaurantId:guid}/orders/{orderId:guid}")]
    [ProducesResponseType(typeof(RestaurantOrderResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    public async Task<ActionResult<RestaurantOrderResponse>> GetOrder(
        [FromRoute] Guid restaurantId,
        [FromRoute] Guid orderId,
        [FromQuery] Guid hotelId,
        CancellationToken cancellationToken)
    {
        if (hotelId == Guid.Empty)
        {
            return BadRequest("Hotel ID is required");
        }

        var result = await _orderService.GetOrderAsync(hotelId, restaurantId, orderId, cancellationToken);
        return result.ToActionResult();
    }
}