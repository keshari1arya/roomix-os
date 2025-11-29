using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;
using System.Security.Claims;

namespace RoomixOS.Api.Controllers.GuestExperience;

[ApiController]
[Route("api/guest-experience/cart")]
[Authorize] // Guest JWT required
[Produces("application/json")]
public class GuestCartController : ControllerBase
{
    private readonly IGuestCartService _cartService;

    public GuestCartController(IGuestCartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Get the current guest's shopping cart
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest cart with all items</returns>
    [HttpGet]
    [RequirePermission("Menus", "View")] // Guest permission for viewing menus
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> GetCart(CancellationToken cancellationToken)
    {
        // Get guest ID from JWT claims (stored in NameIdentifier claim)
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.GetCartAsync(guestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Add an item to the guest's shopping cart
    /// </summary>
    /// <param name="request">Cart item details to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart with the new item</returns>
    [HttpPost("items")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> AddItem([FromBody] AddCartItemRequest request, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.AddItemAsync(guestId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing item in the guest's shopping cart
    /// </summary>
    /// <param name="itemId">Cart item ID to update</param>
    /// <param name="request">Updated cart item details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart with the modified item</returns>
    [HttpPut("items/{itemId:guid}")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> UpdateItem([FromRoute] Guid itemId, [FromBody] UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.UpdateItemAsync(guestId, itemId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Increase the quantity of a menu item in the cart by 1
    /// </summary>
    /// <param name="menuItemId">Menu item ID to increase quantity</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart with increased item quantity</returns>
    [HttpPost("items/{menuItemId:guid}/increase")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> IncreaseItemQuantity([FromRoute] Guid menuItemId, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.IncreaseItemQuantityAsync(guestId, menuItemId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Decrease the quantity of a cart item by 1
    /// </summary>
    /// <param name="itemId">Cart item ID to decrease quantity</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart with decreased item quantity</returns>
    [HttpPost("items/{itemId:guid}/decrease")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> DecreaseItemQuantity([FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.DecreaseItemQuantityAsync(guestId, itemId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Remove an item from the guest's shopping cart
    /// </summary>
    /// <param name="itemId">Cart item ID to remove</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart without the removed item</returns>
    [HttpDelete("items/{itemId:guid}")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> RemoveItem([FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.RemoveItemAsync(guestId, itemId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Clear all items from the guest's shopping cart
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Empty cart</returns>
    [HttpDelete]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> ClearCart(CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.ClearCartAsync(guestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update special instructions for the guest's cart order
    /// </summary>
    /// <param name="request">Special instructions update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart with new special instructions</returns>
    [HttpPut("special-instructions")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> UpdateSpecialInstructions([FromBody] UpdateSpecialInstructionsRequest request, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.UpdateSpecialInstructionsAsync(guestId, request.SpecialInstructions, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Set or change the menu for the guest's cart
    /// </summary>
    /// <param name="request">Menu selection request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated cart with the new menu</returns>
    [HttpPut("menu")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(GuestCartResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<GuestCartResponse>> SetMenu([FromBody] SetMenuRequest request, CancellationToken cancellationToken)
    {
        var guestIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(guestIdClaim) || !Guid.TryParse(guestIdClaim, out var guestId))
        {
            return BadRequest("Invalid guest session");
        }

        var result = await _cartService.SetMenuAsync(guestId, request.MenuId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Place an order from the current guest's cart
    /// </summary>
    /// <param name="request">Order placement request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order placement confirmation</returns>
    [HttpPost("place-order")]
    [RequirePermission("Menus", "View")] // Guest JWT required
    [ProducesResponseType(typeof(OrderPlacedResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult<OrderPlacedResponse>> PlaceOrder(
        [FromBody] PlaceOrderRequest request,
        CancellationToken cancellationToken = default)
    {

        var result = await _cartService.PlaceOrderAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetOrderStatus), new { orderId = result.Value!.OrderId }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get the status of a specific order
    /// </summary>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order status</returns>
    [HttpGet("orders/{orderId:guid}/status")]
    [RequirePermission("Menus", "View")] // Guest JWT required
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public ActionResult<string> GetOrderStatus([FromRoute] Guid orderId, CancellationToken cancellationToken = default)
    {
        // This will be implemented when we add IGuestOrderService to DI
        return Ok($"Order status endpoint - Order ID: {orderId} - to be implemented");
    }
}
