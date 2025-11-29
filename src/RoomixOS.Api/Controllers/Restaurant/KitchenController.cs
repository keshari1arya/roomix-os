using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Restaurant;

/// <summary>
/// Controller for kitchen-related operations in the restaurant module
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/restaurant/kitchen")] 
[Authorize(Policy = "RestaurantServices")]
[Produces("application/json")]
public class KitchenController : ControllerBase
{
    private readonly IKitchenService _kitchenService;

    public KitchenController(IKitchenService kitchenService)
    {
        _kitchenService = kitchenService;
    }

    /// <summary>
    /// Gets orders for kitchen workflow (Pending -> Ready)
    /// </summary>
    [HttpGet("orders")]
    [RequirePermission("Restaurants", "Kitchen")]
    [ProducesResponseType(typeof(IEnumerable<KitchenOrderResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<KitchenOrderResponse>>> GetKitchenOrders(
        [FromRoute] Guid hotelId, 
        [FromQuery] Guid restaurantId, 
        CancellationToken cancellationToken)
    {
        var result = await _kitchenService.GetKitchenOrdersAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Gets orders for delivery workflow (Ready -> Delivered)
    /// </summary>
    [HttpGet("delivery/orders")]
    [RequirePermission("Restaurants", "Delivery")]
    [ProducesResponseType(typeof(IEnumerable<KitchenOrderResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<KitchenOrderResponse>>> GetDeliveryOrders(
        [FromRoute] Guid hotelId, 
        [FromQuery] Guid restaurantId, 
        CancellationToken cancellationToken)
    {
        var result = await _kitchenService.GetDeliveryOrdersAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("orders/{orderId:guid}/status")]
    [RequirePermission("Restaurants", "Kitchen")]
    [ProducesResponseType(typeof(KitchenOrderResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<KitchenOrderResponse>> UpdateOrderStatus([FromRoute] Guid hotelId, [FromRoute] Guid orderId, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _kitchenService.UpdateOrderStatusAsync(hotelId, orderId, request, cancellationToken);
        return result.ToActionResult();
    }
}
