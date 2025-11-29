using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Interfaces;

/// <summary>
/// Service for logging restaurant events for analytics and audit purposes
/// </summary>
public interface IRestaurantEventLoggingService
{
    /// <summary>
    /// Logs a restaurant event asynchronously
    /// </summary>
    Task LogEventAsync(
        RestaurantEventType eventType,
        Guid hotelId,
        Guid? restaurantId = null,
        Guid? orderId = null,
        Guid? menuId = null,
        Guid? menuItemId = null,
        Guid? staffId = null,
        Guid? guestId = null,
        string? actorRole = null,
        string? eventData = null,
        string? previousValue = null,
        string? newValue = null,
        int? durationSeconds = null,
        string? description = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Logs an order lifecycle event with automatic duration calculation
    /// </summary>
    Task LogOrderEventAsync(
        RestaurantOrder order,
        RestaurantEventType eventType,
        Guid? staffId = null,
        string? actorRole = null,
        string? description = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Logs a menu change event
    /// </summary>
    Task LogMenuChangeAsync(
        Guid hotelId,
        Guid? restaurantId,
        Guid? menuId,
        Guid? menuItemId,
        MenuChangeType changeType,
        string entityType,
        string fieldName,
        string? oldValue,
        string? newValue,
        Guid changedByStaffId,
        string? reason = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Logs an inventory event
    /// </summary>
    Task LogInventoryEventAsync(
        Guid menuItemId,
        Guid hotelId,
        Guid restaurantId,
        InventoryEventType eventType,
        int previousQuantity,
        int newQuantity,
        Guid? orderId = null,
        Guid? staffId = null,
        string? reason = null,
        bool isWaste = false,
        string? wasteReason = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates and updates performance metrics for an order
    /// </summary>
    Task UpdateOrderPerformanceMetricsAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}
