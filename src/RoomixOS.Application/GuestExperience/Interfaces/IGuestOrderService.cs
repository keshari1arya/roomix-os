using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Response;

namespace RoomixOS.Application.GuestExperience.Interfaces;

/// <summary>
/// Service interface for managing guest order history and status
/// </summary>
public interface IGuestOrderService
{
    /// <summary>
    /// Get orders by guest ID (internal use)
    /// </summary>
    /// <param name="guestId">Guest ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of guest orders</returns>
    Task<Result<List<GuestOrderResponse>>> GetOrdersByGuestIdAsync(
        Guid guestId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get a specific order for a guest (JWT-based)
    /// </summary>
    /// <param name="guestId">Guest ID from JWT</param>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest order details</returns>
    Task<Result<GuestOrderResponse>> GetGuestOrderByGuestAsync(
        Guid guestId,
        Guid orderId,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get order status in guest-friendly format (JWT-based)
    /// </summary>
    /// <param name="guestId">Guest ID from JWT</param>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current order status</returns>
    Task<Result<string>> GetOrderStatusByGuestAsync(
        Guid guestId,
        Guid orderId,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get all orders for the current authenticated guest (uses ICurrentUserContext)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of guest orders</returns>
    Task<Result<List<GuestOrderResponse>>> GetCurrentGuestOrdersAsync(
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get a specific order for the current authenticated guest (uses ICurrentUserContext)
    /// </summary>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest order details</returns>
    Task<Result<GuestOrderResponse>> GetCurrentGuestOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get order status for the current authenticated guest (uses ICurrentUserContext)
    /// </summary>
    /// <param name="orderId">Restaurant order ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current order status</returns>
    Task<Result<string>> GetCurrentGuestOrderStatusAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}