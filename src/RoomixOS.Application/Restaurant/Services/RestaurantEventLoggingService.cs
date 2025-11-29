using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Services;

/// <summary>
/// Service for comprehensive event logging for restaurant analytics
/// </summary>
public class RestaurantEventLoggingService : IRestaurantEventLoggingService
{
    private readonly IRestaurantWriteDbContext _writeDb;
    private readonly IRestaurantReadDbContext _readDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly ILogger<RestaurantEventLoggingService> _logger;

    public RestaurantEventLoggingService(
        IRestaurantWriteDbContext writeDb,
        IRestaurantReadDbContext readDb,
        ICurrentUserContext currentUser,
        ILogger<RestaurantEventLoggingService> logger)
    {
        _writeDb = writeDb;
        _readDb = readDb;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task LogEventAsync(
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
        CancellationToken cancellationToken = default)
    {
        var restaurantEvent = new RestaurantEvent
        {
            TenantId = _currentUser.TenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            OrderId = orderId,
            MenuId = menuId,
            MenuItemId = menuItemId,
            EventType = eventType,
            EventCategory = GetEventCategory(eventType),
            EventAction = GetEventAction(eventType),
            EventTimestamp = DateTime.UtcNow,
            StaffId = staffId,
            GuestId = guestId,
            ActorRole = actorRole,
            EventData = eventData,
            PreviousValue = previousValue,
            NewValue = newValue,
            DurationSeconds = durationSeconds,
            Description = description
        };

        await _writeDb.RestaurantEvents.AddAsync(restaurantEvent, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);
    }

    public async Task LogOrderEventAsync(
        RestaurantOrder order,
        RestaurantEventType eventType,
        Guid? staffId = null,
        string? actorRole = null,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        int? durationSeconds = CalculateEventDuration(order, eventType);

        await LogEventAsync(
            eventType,
            order.HotelId,
            restaurantId: order.RestaurantId,
            orderId: order.Id,
            staffId: staffId,
            guestId: order.GuestId,
            actorRole: actorRole,
            durationSeconds: durationSeconds,
            description: description,
            cancellationToken: cancellationToken);
    }

    public async Task LogMenuChangeAsync(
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
        CancellationToken cancellationToken = default)
    {
        var changeLog = new MenuChangeLog
        {
            TenantId = _currentUser.TenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuItemId = menuItemId,
            ChangeType = changeType,
            EntityType = entityType,
            FieldName = fieldName,
            OldValue = oldValue,
            NewValue = newValue,
            ChangedByStaffId = changedByStaffId,
            ChangedAt = DateTime.UtcNow,
            ChangeReason = reason
        };

        await _writeDb.MenuChangeLogs.AddAsync(changeLog, cancellationToken);

        // Also log as restaurant event for unified event timeline
        var eventType = changeType switch
        {
            MenuChangeType.Created => entityType == "MenuItem" ? RestaurantEventType.MenuItemAdded : RestaurantEventType.MenuCreated,
            MenuChangeType.Updated => entityType == "MenuItem" ? RestaurantEventType.MenuItemUpdated : RestaurantEventType.MenuUpdated,
            MenuChangeType.Deleted => entityType == "MenuItem" ? RestaurantEventType.MenuItemRemoved : RestaurantEventType.MenuDeleted,
            MenuChangeType.PriceChanged => RestaurantEventType.MenuItemPriceChanged,
            MenuChangeType.AvailabilityChanged => RestaurantEventType.MenuItemAvailabilityChanged,
            MenuChangeType.Activated => RestaurantEventType.MenuActivated,
            MenuChangeType.Deactivated => RestaurantEventType.MenuDeactivated,
            _ => RestaurantEventType.MenuUpdated
        };

        await LogEventAsync(
            eventType,
            hotelId,
            restaurantId: restaurantId,
            menuId: menuId,
            menuItemId: menuItemId,
            staffId: changedByStaffId,
            actorRole: "Manager",
            previousValue: oldValue,
            newValue: newValue,
            description: reason,
            cancellationToken: cancellationToken);

        await _writeDb.SaveChangesAsync(cancellationToken);
    }

    public async Task LogInventoryEventAsync(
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
        CancellationToken cancellationToken = default)
    {
        var inventoryEvent = new InventoryEventLog
        {
            TenantId = _currentUser.TenantId,
            MenuItemId = menuItemId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            EventType = eventType,
            PreviousQuantity = previousQuantity,
            NewQuantity = newQuantity,
            QuantityChange = newQuantity - previousQuantity,
            OrderId = orderId,
            StaffId = staffId,
            Reason = reason,
            EventTimestamp = DateTime.UtcNow,
            IsWaste = isWaste,
            WasteReason = wasteReason
        };

        await _writeDb.InventoryEventLogs.AddAsync(inventoryEvent, cancellationToken);

        // Also log as restaurant event
        var restaurantEventType = eventType switch
        {
            InventoryEventType.StockAdded => RestaurantEventType.StockAdjusted,
            InventoryEventType.StockConsumed => RestaurantEventType.StockConsumed,
            InventoryEventType.StockWasted => RestaurantEventType.StockWasted,
            InventoryEventType.LowStockAlert => RestaurantEventType.LowStockAlert,
            InventoryEventType.OutOfStock => RestaurantEventType.OutOfStockAlert,
            _ => RestaurantEventType.StockAdjusted
        };

        await LogEventAsync(
            restaurantEventType,
            hotelId,
            restaurantId: restaurantId,
            menuItemId: menuItemId,
            orderId: orderId,
            staffId: staffId,
            actorRole: staffId.HasValue ? "Staff" : "System",
            previousValue: previousQuantity.ToString(),
            newValue: newQuantity.ToString(),
            description: reason ?? wasteReason,
            cancellationToken: cancellationToken);

        await _writeDb.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateOrderPerformanceMetricsAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await _writeDb.RestaurantOrders
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order == null) return;

        // Calculate kitchen wait time
        if (order.KitchenReceivedAt.HasValue)
        {
            order.KitchenWaitTimeSeconds = (int)(order.KitchenReceivedAt.Value - order.PlacedAt).TotalSeconds;
        }

        // Calculate preparation time
        if (order.PreparationStartedAt.HasValue && order.PreparationCompletedAt.HasValue)
        {
            order.PreparationTimeSeconds = (int)(order.PreparationCompletedAt.Value - order.PreparationStartedAt.Value).TotalSeconds;
        }

        // Calculate delivery time
        if (order.PickedUpAt.HasValue && order.DeliveredAt.HasValue)
        {
            order.DeliveryTimeSeconds = (int)(order.DeliveredAt.Value - order.PickedUpAt.Value).TotalSeconds;
        }

        // Calculate total fulfillment time
        if (order.DeliveredAt.HasValue)
        {
            order.TotalFulfillmentTimeSeconds = (int)(order.DeliveredAt.Value - order.PlacedAt).TotalSeconds;
        }

        await _writeDb.SaveChangesAsync(cancellationToken);
    }

    #region Private Helper Methods

    private static string GetEventCategory(RestaurantEventType eventType)
    {
        return ((int)eventType) switch
        {
            >= 100 and < 200 => "Order",
            >= 200 and < 300 => "Menu",
            >= 300 and < 400 => "Inventory",
            >= 400 and < 500 => "Staff",
            >= 500 and < 600 => "Feedback",
            >= 600 and < 700 => "System",
            >= 700 and < 800 => "Restaurant",
            _ => "Unknown"
        };
    }

    private static string GetEventAction(RestaurantEventType eventType)
    {
        return eventType.ToString().Replace("Order", "")
                                   .Replace("Menu", "")
                                   .Replace("Item", "")
                                   .Replace("Restaurant", "")
                                   .Trim();
    }

    private static int? CalculateEventDuration(RestaurantOrder order, RestaurantEventType eventType)
    {
        DateTime? previousTimestamp = eventType switch
        {
            RestaurantEventType.OrderAccepted => order.PlacedAt,
            RestaurantEventType.PreparationStarted => order.AcceptedAt ?? order.PlacedAt,
            RestaurantEventType.PreparationCompleted => order.PreparationStartedAt ?? order.AcceptedAt,
            RestaurantEventType.OrderReady => order.PreparationCompletedAt ?? order.AcceptedAt,
            RestaurantEventType.OrderPickedUp => order.ReadyAt,
            RestaurantEventType.OrderOutForDelivery => order.PickedUpAt,
            RestaurantEventType.OrderDelivered => order.OutForDeliveryAt ?? order.PickedUpAt ?? order.ReadyAt,
            _ => null
        };

        if (previousTimestamp.HasValue)
        {
            return (int)(DateTime.UtcNow - previousTimestamp.Value).TotalSeconds;
        }

        return null;
    }

    #endregion
}
