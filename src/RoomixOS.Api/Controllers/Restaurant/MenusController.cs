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
/// Controller for managing restaurant menus, categories, and items
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/restaurants/{restaurantId:guid}/menus")]
[Authorize(Policy = "RestaurantServices")]
[Produces("application/json")]
public class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    /// <summary>
    /// Get all menus for a restaurant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of menus</returns>
    [HttpGet]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(IEnumerable<MenuResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<MenuResponse>>> GetMenus([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific menu by ID
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Menu details</returns>
    [HttpGet("{menuId:guid}")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(MenuResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuResponse>> GetMenu([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetMenuAsync(hotelId, restaurantId, menuId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new menu for a restaurant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="request">Menu creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created menu information</returns>
    [HttpPost]
    [RequirePermission("Menus", "Create")]
    [ProducesResponseType(typeof(MenuResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuResponse>> CreateMenu([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromBody] CreateMenuRequest request, CancellationToken cancellationToken)
    {
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }
        return CreatedAtAction(nameof(GetMenu), new { hotelId, restaurantId, menuId = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Update an existing menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="request">Menu update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated menu information</returns>
    [HttpPut("{menuId:guid}")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType(typeof(MenuResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuResponse>> UpdateMenu([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromBody] UpdateMenuRequest request, CancellationToken cancellationToken)
    {
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Set the active status of a menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="isActive">Active status to set</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPatch("{menuId:guid}/status")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> SetMenuActiveStatus([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromQuery] bool isActive, CancellationToken cancellationToken)
    {
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, isActive, cancellationToken);
        return result.ToActionResult();
    }

    // Categories
    /// <summary>
    /// Get all categories for a menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of menu categories</returns>
    [HttpGet("{menuId:guid}/categories")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(IEnumerable<MenuCategoryResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<MenuCategoryResponse>>> GetCategories([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new category in a menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="request">Category creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created category information</returns>
    [HttpPost("{menuId:guid}/categories")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType(typeof(MenuCategoryResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuCategoryResponse>> CreateCategory([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromBody] CreateMenuCategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing menu category
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="categoryId">Category ID</param>
    /// <param name="request">Category update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated category information</returns>
    [HttpPut("{menuId:guid}/categories/{categoryId:guid}")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType(typeof(MenuCategoryResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuCategoryResponse>> UpdateCategory([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromRoute] Guid categoryId, [FromBody] UpdateMenuCategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Remove a category from a menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="categoryId">Category ID to remove</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{menuId:guid}/categories/{categoryId:guid}")]
    [RequirePermission("Menus", "Delete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> RemoveCategory([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromRoute] Guid categoryId, CancellationToken cancellationToken)
    {
        var result = await _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId, cancellationToken);
        return result.ToActionResult();
    }

    // Items
    /// <summary>
    /// Get all items in a menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of menu items</returns>
    [HttpGet("{menuId:guid}/items")]
    [RequirePermission("Menus", "View")]
    [ProducesResponseType(typeof(IEnumerable<MenuItemResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<MenuItemResponse>>> GetItems([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new menu item
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="request">Menu item creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created menu item information</returns>
    [HttpPost("{menuId:guid}/items")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType(typeof(MenuItemResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuItemResponse>> CreateItem([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromBody] CreateMenuItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing menu item
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="itemId">Menu item ID</param>
    /// <param name="request">Menu item update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated menu item information</returns>
    [HttpPut("{menuId:guid}/items/{itemId:guid}")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType(typeof(MenuItemResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuItemResponse>> UpdateItem([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromRoute] Guid itemId, [FromBody] UpdateMenuItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Remove a menu item from a menu
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="itemId">Menu item ID to remove</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{menuId:guid}/items/{itemId:guid}")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> RemoveItem([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromRoute] Guid itemId, CancellationToken cancellationToken)
    {
        var result = await _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Set the availability status of a menu item
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="restaurantId">Restaurant ID</param>
    /// <param name="menuId">Menu ID</param>
    /// <param name="itemId">Menu item ID</param>
    /// <param name="isAvailable">Availability status to set</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated menu item information</returns>
    [HttpPatch("{menuId:guid}/items/{itemId:guid}/availability")]
    [RequirePermission("Menus", "Update")]
    [ProducesResponseType(typeof(MenuItemResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<MenuItemResponse>> SetItemAvailability([FromRoute] Guid hotelId, [FromRoute] Guid restaurantId, [FromRoute] Guid menuId, [FromRoute] Guid itemId, [FromQuery] bool isAvailable, CancellationToken cancellationToken)
    {
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, isAvailable, cancellationToken);
        return result.ToActionResult();
    }
}
