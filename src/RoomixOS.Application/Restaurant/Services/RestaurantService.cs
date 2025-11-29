using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Services;

// TODO: Remove this service if we will not use it instead of using the interfaces directly
public class RestaurantService : IRestaurantService
{
    private readonly IMenuService _menuService;
    private readonly IOrderService _orderService;
    private readonly IKitchenService _kitchenService;

    public RestaurantService(IMenuService menuService, IOrderService orderService, IKitchenService kitchenService)
    {
        _menuService = menuService;
        _orderService = orderService;
        _kitchenService = kitchenService;
    }

    // IMenuService
    public Task<Result<IEnumerable<MenuResponse>>> GetMenusAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default) => _menuService.GetMenusAsync(hotelId, restaurantId, cancellationToken);
    public Task<Result<MenuResponse>> GetMenuAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default) => _menuService.GetMenuAsync(hotelId, restaurantId, menuId, cancellationToken);
    public Task<Result<MenuResponse>> CreateMenuAsync(Guid hotelId, Guid restaurantId, CreateMenuRequest request, CancellationToken cancellationToken = default) => _menuService.CreateMenuAsync(hotelId, restaurantId, request, cancellationToken);
    public Task<Result<MenuResponse>> UpdateMenuAsync(Guid hotelId, Guid restaurantId, Guid menuId, UpdateMenuRequest request, CancellationToken cancellationToken = default) => _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request, cancellationToken);
    public Task<Result> SetMenuActiveStatusAsync(Guid hotelId, Guid restaurantId, Guid menuId, bool isActive, CancellationToken cancellationToken = default) => _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, isActive, cancellationToken);
    public Task<Result<IEnumerable<MenuCategoryResponse>>> GetCategoriesAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default) => _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId, cancellationToken);
    public Task<Result<MenuCategoryResponse>> CreateCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, CreateMenuCategoryRequest request, CancellationToken cancellationToken = default) => _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request, cancellationToken);
    public Task<Result<MenuCategoryResponse>> UpdateCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid categoryId, UpdateMenuCategoryRequest request, CancellationToken cancellationToken = default) => _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request, cancellationToken);
    public Task<Result> RemoveCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid categoryId, CancellationToken cancellationToken = default) => _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId, cancellationToken);
    public Task<Result<IEnumerable<MenuItemResponse>>> GetItemsAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default) => _menuService.GetItemsAsync(hotelId, restaurantId, menuId, cancellationToken);
    public Task<Result<MenuItemResponse>> CreateItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, CreateMenuItemRequest request, CancellationToken cancellationToken = default) => _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request, cancellationToken);
    public Task<Result<MenuItemResponse>> UpdateItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, UpdateMenuItemRequest request, CancellationToken cancellationToken = default) => _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request, cancellationToken);
    public Task<Result> RemoveItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, CancellationToken cancellationToken = default) => _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId, cancellationToken);
    public Task<Result<MenuItemResponse>> SetItemAvailabilityAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, bool isAvailable, CancellationToken cancellationToken = default) => _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, isAvailable, cancellationToken);
    public Task<Result<IEnumerable<GuestMenuResponse>>> GetActiveMenusForGuestAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default) => _menuService.GetActiveMenusForGuestAsync(hotelId, restaurantId, cancellationToken);

    // IOrderService
    public Task<Result<RestaurantOrderResponse>> CreateOrderAsync(Guid hotelId, Guid restaurantId, CreateOrderRequest request, CancellationToken cancellationToken = default) => _orderService.CreateOrderAsync(hotelId, restaurantId, request, cancellationToken);
    public Task<Result<RestaurantOrderResponse>> GetOrderAsync(Guid hotelId, Guid restaurantId, Guid orderId, CancellationToken cancellationToken = default) => _orderService.GetOrderAsync(hotelId, restaurantId, orderId, cancellationToken);
    public Task<Result<IEnumerable<RestaurantOrderResponse>>> GetOrdersAsync(Guid hotelId, Guid restaurantId, int page = 1, int pageSize = 10, string? status = null, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default) => _orderService.GetOrdersAsync(hotelId, restaurantId, page, pageSize, status, startDate, endDate, cancellationToken);
    public Task<Result<RestaurantOrderResponse>> UpdateOrderStatusAsync(Guid hotelId, Guid restaurantId, Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default) => _orderService.UpdateOrderStatusAsync(hotelId, restaurantId, orderId, request, cancellationToken);
    public Task<Result<RestaurantOrderResponse>> CreateOrderFromGuestCartAsync(CreateOrderFromCartRequest request, CancellationToken cancellationToken = default) => _orderService.CreateOrderFromGuestCartAsync(request, cancellationToken);

    // IKitchenService
    public Task<Result<IEnumerable<KitchenOrderResponse>>> GetKitchenOrdersAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default) => _kitchenService.GetKitchenOrdersAsync(hotelId, restaurantId, cancellationToken);
    public Task<Result<IEnumerable<KitchenOrderResponse>>> GetDeliveryOrdersAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default) => _kitchenService.GetDeliveryOrdersAsync(hotelId, restaurantId, cancellationToken);
    public Task<Result<KitchenOrderResponse>> UpdateOrderStatusAsync(Guid hotelId, Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default) => _kitchenService.UpdateOrderStatusAsync(hotelId, orderId, request, cancellationToken);
    
    // Legacy method
    public Task<Result<IEnumerable<KitchenOrderResponse>>> GetActiveOrdersAsync(Guid hotelId, OrderStatus? status, CancellationToken cancellationToken = default) => _kitchenService.GetActiveOrdersAsync(hotelId, status, cancellationToken);
}


