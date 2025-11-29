using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating RestaurantOrderItem test instances
/// </summary>
public class RestaurantOrderItemBuilder
{
    private readonly RestaurantOrderItem _item;

    public RestaurantOrderItemBuilder()
    {
        _item = new RestaurantOrderItem
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            RestaurantOrderId = Guid.NewGuid(),
            MenuItemId = Guid.NewGuid(),
            NameSnapshot = "Test Item",
            UnitPrice = 0m,
            Quantity = 1,
            LineTotal = 0m,
            Notes = null,
            EstimatedPrepMinutes = 0,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public RestaurantOrderItemBuilder WithId(Guid id)
    {
        _item.Id = id;
        return this;
    }

    public RestaurantOrderItemBuilder WithTenantId(Guid tenantId)
    {
        _item.TenantId = tenantId;
        return this;
    }

    public RestaurantOrderItemBuilder WithHotelId(Guid hotelId)
    {
        _item.HotelId = hotelId;
        return this;
    }

    public RestaurantOrderItemBuilder WithRestaurantOrderId(Guid restaurantOrderId)
    {
        _item.RestaurantOrderId = restaurantOrderId;
        return this;
    }

    public RestaurantOrderItemBuilder WithMenuItemId(Guid menuItemId)
    {
        _item.MenuItemId = menuItemId;
        return this;
    }

    public RestaurantOrderItemBuilder WithNameSnapshot(string nameSnapshot)
    {
        _item.NameSnapshot = nameSnapshot;
        return this;
    }

    public RestaurantOrderItemBuilder WithUnitPrice(decimal unitPrice)
    {
        _item.UnitPrice = unitPrice;
        return this;
    }

    public RestaurantOrderItemBuilder WithQuantity(int quantity)
    {
        _item.Quantity = quantity;
        return this;
    }

    public RestaurantOrderItemBuilder WithLineTotal(decimal lineTotal)
    {
        _item.LineTotal = lineTotal;
        return this;
    }

    public RestaurantOrderItemBuilder WithNotes(string? notes)
    {
        _item.Notes = notes;
        return this;
    }

    public RestaurantOrderItemBuilder WithEstimatedPrepMinutes(int minutes)
    {
        _item.EstimatedPrepMinutes = minutes;
        return this;
    }

    public RestaurantOrderItemBuilder WithCreatedBy(Guid createdBy)
    {
        _item.CreatedBy = createdBy;
        return this;
    }

    public RestaurantOrderItemBuilder WithUpdatedBy(Guid updatedBy)
    {
        _item.UpdatedBy = updatedBy;
        return this;
    }

    public RestaurantOrderItemBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _item.DeletedAt = deletedAt;
        return this;
    }

    public RestaurantOrderItemBuilder WithDeletedBy(Guid? deletedBy)
    {
        _item.DeletedBy = deletedBy;
        return this;
    }

    public RestaurantOrderItem Build()
    {
        return _item;
    }
}
