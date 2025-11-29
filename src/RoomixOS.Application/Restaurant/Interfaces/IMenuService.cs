using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;

namespace RoomixOS.Application.Restaurant.Interfaces;

public interface IMenuService
{
    Task<Result<IEnumerable<MenuResponse>>> GetMenusAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
    Task<Result<MenuResponse>> GetMenuAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default);

    Task<Result<MenuResponse>> CreateMenuAsync(Guid hotelId, Guid restaurantId, CreateMenuRequest request, CancellationToken cancellationToken = default);
    Task<Result<MenuResponse>> UpdateMenuAsync(Guid hotelId, Guid restaurantId, Guid menuId, UpdateMenuRequest request, CancellationToken cancellationToken = default);
    Task<Result> SetMenuActiveStatusAsync(Guid hotelId, Guid restaurantId, Guid menuId, bool isActive, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MenuCategoryResponse>>> GetCategoriesAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default);
    Task<Result<MenuCategoryResponse>> CreateCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, CreateMenuCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<MenuCategoryResponse>> UpdateCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid categoryId, UpdateMenuCategoryRequest request, CancellationToken cancellationToken = default);
    Task<Result> RemoveCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid categoryId, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<MenuItemResponse>>> GetItemsAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default);
    Task<Result<MenuItemResponse>> CreateItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, CreateMenuItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<MenuItemResponse>> UpdateItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, UpdateMenuItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<MenuItemResponse>> SetItemAvailabilityAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, bool isAvailable, CancellationToken cancellationToken = default);
    Task<Result> RemoveItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets active menus for guest view
    /// </summary>
    Task<Result<IEnumerable<GuestMenuResponse>>> GetActiveMenusForGuestAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
}



