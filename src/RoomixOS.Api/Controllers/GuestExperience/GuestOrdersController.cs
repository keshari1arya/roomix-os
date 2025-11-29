using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Controller for guest order history and tracking
/// </summary>
[ApiController]
[Route("api/guest-experience/orders")]
[Authorize] // Uses JWT authentication
[Produces("application/json")]
[Tags("Guest Orders")]
public class GuestOrdersController : ControllerBase
{
    private readonly IGuestOrderService _orderService;

    public GuestOrdersController(IGuestOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Get all orders for the authenticated guest
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of guest orders</returns>
    [HttpGet]
    [RequirePermission("Menus", "View")] // Guest permission for viewing orders
    [ProducesResponseType(typeof(List<GuestOrderResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<List<GuestOrderResponse>>> GetOrders(
        CancellationToken cancellationToken = default)
    {
        var result = await _orderService.GetCurrentGuestOrdersAsync(cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific order for the authenticated guest
    /// </summary>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest order details</returns>
    [HttpGet("{orderId:guid}")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestOrderResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<GuestOrderResponse>> GetOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var result = await _orderService.GetCurrentGuestOrderAsync(orderId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get the current status of an order in guest-friendly format
    /// </summary>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current order status message</returns>
    [HttpGet("{orderId:guid}/status")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<string>> GetOrderStatus(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var result = await _orderService.GetCurrentGuestOrderStatusAsync(orderId, cancellationToken);
        return result.ToActionResult();
    }
}
