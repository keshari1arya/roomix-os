using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Interfaces;

public interface IKitchenService
{
    /// <summary>
    /// Gets orders for kitchen workflow (Pending -> Ready)
    /// </summary>
    Task<Result<IEnumerable<KitchenOrderResponse>>> GetKitchenOrdersAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets orders for delivery workflow (Ready -> Delivered)
    /// </summary>
    Task<Result<IEnumerable<KitchenOrderResponse>>> GetDeliveryOrdersAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
    
    Task<Result<KitchenOrderResponse>> UpdateOrderStatusAsync(Guid hotelId, Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default);
    
    // Legacy method - still needed for compatibility
    Task<Result<IEnumerable<KitchenOrderResponse>>> GetActiveOrdersAsync(Guid hotelId, OrderStatus? status, CancellationToken cancellationToken = default);
}



