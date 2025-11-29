using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating RestaurantOrder test instances
/// </summary>
public class RestaurantOrderBuilder
{
    private readonly RestaurantOrder _order;

    public RestaurantOrderBuilder()
    {
        _order = new RestaurantOrder
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            MenuId = Guid.NewGuid(),
            OrderType = OrderType.RoomService,
            Status = OrderStatus.Pending,
            Priority = 0,
            TotalAmount = 0m,
            CurrencyCode = "USD",
            Notes = null,
            EstimatedPrepMinutes = 0,
            PlacedAt = DateTime.UtcNow,
            AcceptedAt = null,
            ReadyAt = null,
            DeliveredAt = null,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public RestaurantOrderBuilder WithId(Guid id)
    {
        _order.Id = id;
        return this;
    }

    public RestaurantOrderBuilder WithTenantId(Guid tenantId)
    {
        _order.TenantId = tenantId;
        return this;
    }

    public RestaurantOrderBuilder WithHotelId(Guid hotelId)
    {
        _order.HotelId = hotelId;
        return this;
    }

    public RestaurantOrderBuilder WithRestaurantId(Guid restaurantId)
    {
        _order.RestaurantId = restaurantId;
        return this;
    }

    public RestaurantOrderBuilder WithMenuId(Guid menuId)
    {
        _order.MenuId = menuId;
        return this;
    }

    public RestaurantOrderBuilder WithOrderType(OrderType orderType)
    {
        _order.OrderType = orderType;
        return this;
    }

    public RestaurantOrderBuilder WithStatus(OrderStatus status)
    {
        _order.Status = status;
        return this;
    }

    public RestaurantOrderBuilder WithPriority(int priority)
    {
        _order.Priority = priority;
        return this;
    }

    public RestaurantOrderBuilder WithTotalAmount(decimal totalAmount)
    {
        _order.TotalAmount = totalAmount;
        return this;
    }

    public RestaurantOrderBuilder WithCurrencyCode(string currencyCode)
    {
        _order.CurrencyCode = currencyCode;
        return this;
    }

    public RestaurantOrderBuilder WithNotes(string? notes)
    {
        _order.Notes = notes;
        return this;
    }

    public RestaurantOrderBuilder WithEstimatedPrepMinutes(int minutes)
    {
        _order.EstimatedPrepMinutes = minutes;
        return this;
    }

    public RestaurantOrderBuilder WithPlacedAt(DateTime placedAt)
    {
        _order.PlacedAt = placedAt;
        return this;
    }

    public RestaurantOrderBuilder WithAcceptedAt(DateTime? acceptedAt)
    {
        _order.AcceptedAt = acceptedAt;
        return this;
    }

    public RestaurantOrderBuilder WithReadyAt(DateTime? readyAt)
    {
        _order.ReadyAt = readyAt;
        return this;
    }

    public RestaurantOrderBuilder WithDeliveredAt(DateTime? deliveredAt)
    {
        _order.DeliveredAt = deliveredAt;
        return this;
    }

    public RestaurantOrderBuilder WithCreatedBy(Guid createdBy)
    {
        _order.CreatedBy = createdBy;
        return this;
    }

    public RestaurantOrderBuilder WithUpdatedBy(Guid updatedBy)
    {
        _order.UpdatedBy = updatedBy;
        return this;
    }

    public RestaurantOrderBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _order.DeletedAt = deletedAt;
        return this;
    }

    public RestaurantOrderBuilder WithDeletedBy(Guid? deletedBy)
    {
        _order.DeletedBy = deletedBy;
        return this;
    }

    public RestaurantOrder Build()
    {
        return _order;
    }
}
