using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Restaurant;

/// <summary>
/// Controller for managing restaurant orders
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/restaurants/{restaurantId:guid}/orders")]
[Authorize(Policy = "RestaurantServices")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Create a new restaurant order
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="request">Order creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created order information</returns>
    [HttpPost]
    [RequirePermission("Restaurants", "Orders")]
    [ProducesResponseType(typeof(RestaurantOrderResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<RestaurantOrderResponse>> CreateOrder([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _orderService.CreateOrderAsync(hotelId, restaurantId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get all orders for a restaurant with optional filtering and pagination
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <param name="status">Optional order status filter</param>
    /// <param name="startDate">Optional start date filter</param>
    /// <param name="endDate">Optional end date filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of orders</returns>
    [HttpGet]
    [RequirePermission("Restaurants", "Orders")]
    [ProducesResponseType(typeof(IEnumerable<RestaurantOrderResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<RestaurantOrderResponse>>> GetOrders([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null, CancellationToken cancellationToken = default)
    {
        // Convert DateTime parameters to UTC to avoid PostgreSQL issues
        var utcStartDate = startDate?.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc) : startDate;
        var utcEndDate = endDate?.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc) : endDate;

        var result = await _orderService.GetOrdersAsync(hotelId, restaurantId, page, pageSize, status, utcStartDate, utcEndDate, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific order by ID
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="orderId">Order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order details</returns>
    [HttpGet("{orderId:guid}")]
    [RequirePermission("Restaurants", "Orders")]
    [ProducesResponseType(typeof(RestaurantOrderResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<RestaurantOrderResponse>> GetOrder([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _orderService.GetOrderAsync(hotelId, restaurantId, orderId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update the status of an order
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="orderId">Order ID</param>
    /// <param name="request">Status update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated order information</returns>
    [HttpPut("{orderId:guid}/status")]
    [RequirePermission("Restaurants", "Orders")]
    [ProducesResponseType(typeof(RestaurantOrderResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<RestaurantOrderResponse>> UpdateOrderStatus([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid orderId, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _orderService.UpdateOrderStatusAsync(hotelId, restaurantId, orderId, request, cancellationToken);
        return result.ToActionResult();
    }
}
