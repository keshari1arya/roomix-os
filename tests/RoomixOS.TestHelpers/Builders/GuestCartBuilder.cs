using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating GuestCart test instances
/// </summary>
public class GuestCartBuilder
{
    private readonly GuestCart _cart;

    public GuestCartBuilder()
    {
        _cart = new GuestCart
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            GuestId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            MenuId = Guid.NewGuid(),
            IsOrdered = false,
            RestaurantOrderId = null,
            OrderedAt = null,
            OrderNumber = null,
            SpecialInstructions = null,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public GuestCartBuilder WithId(Guid id)
    {
        _cart.Id = id;
        return this;
    }

    public GuestCartBuilder WithTenantId(Guid tenantId)
    {
        _cart.TenantId = tenantId;
        return this;
    }

    public GuestCartBuilder WithGuestId(Guid guestId)
    {
        _cart.GuestId = guestId;
        return this;
    }

    public GuestCartBuilder WithHotelId(Guid hotelId)
    {
        _cart.HotelId = hotelId;
        return this;
    }

    public GuestCartBuilder WithMenuId(Guid menuId)
    {
        _cart.MenuId = menuId;
        return this;
    }

    public GuestCartBuilder WithIsOrdered(bool isOrdered)
    {
        _cart.IsOrdered = isOrdered;
        return this;
    }

    public GuestCartBuilder WithRestaurantOrderId(Guid? restaurantOrderId)
    {
        _cart.RestaurantOrderId = restaurantOrderId;
        return this;
    }

    public GuestCartBuilder WithOrderedAt(DateTime? orderedAt)
    {
        _cart.OrderedAt = orderedAt;
        return this;
    }

    public GuestCartBuilder WithOrderNumber(string? orderNumber)
    {
        _cart.OrderNumber = orderNumber;
        return this;
    }

    public GuestCartBuilder WithSpecialInstructions(string? specialInstructions)
    {
        _cart.SpecialInstructions = specialInstructions;
        return this;
    }

    public GuestCartBuilder WithExpiresAt(DateTime? expiresAt)
    {
        _cart.ExpiresAt = expiresAt;
        return this;
    }

    public GuestCartBuilder WithCreatedBy(Guid createdBy)
    {
        _cart.CreatedBy = createdBy;
        return this;
    }

    public GuestCartBuilder WithUpdatedBy(Guid updatedBy)
    {
        _cart.UpdatedBy = updatedBy;
        return this;
    }

    public GuestCartBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _cart.DeletedAt = deletedAt;
        return this;
    }

    public GuestCartBuilder WithDeletedBy(Guid? deletedBy)
    {
        _cart.DeletedBy = deletedBy;
        return this;
    }

    public GuestCart Build()
    {
        return _cart;
    }
}
