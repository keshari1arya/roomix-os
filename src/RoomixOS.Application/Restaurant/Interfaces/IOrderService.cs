using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;

namespace RoomixOS.Application.Restaurant.Interfaces;

public interface IOrderService
{
    Task<Result<RestaurantOrderResponse>> CreateOrderAsync(Guid hotelId, Guid restaurantId, CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<RestaurantOrderResponse>> GetOrderAsync(Guid hotelId, Guid restaurantId, Guid orderId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<RestaurantOrderResponse>>> GetOrdersAsync(Guid hotelId, Guid restaurantId, int page = 1, int pageSize = 10, string? status = null, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
    Task<Result<RestaurantOrderResponse>> UpdateOrderStatusAsync(Guid hotelId, Guid restaurantId, Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a restaurant order from a guest cart
    /// </summary>
    Task<Result<RestaurantOrderResponse>> CreateOrderFromGuestCartAsync(CreateOrderFromCartRequest request, CancellationToken cancellationToken = default);
}



