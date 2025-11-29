using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Application.GuestExperience.Mappers;

public static class GuestCartMappingExtensions
{
    public static GuestCartItemResponse ToResponse(this GuestCartItem item)
    {
        return new GuestCartItemResponse
        {
            Id = item.Id,
            MenuItemId = item.MenuItemId,
            Name = item.NameSnapshot,
            Price = item.PriceSnapshot,
            Quantity = item.Quantity,
            SpecialInstructions = item.SpecialInstructions,
            TotalPrice = item.TotalPrice
        };
    }

    public static GuestCartResponse ToResponse(this GuestCart cart)
    {
        return new GuestCartResponse
        {
            Id = cart.Id,
            GuestId = cart.GuestId,
            HotelId = cart.HotelId,
            MenuId = cart.MenuId,
            SpecialInstructions = cart.SpecialInstructions,
            LastUpdatedAt = cart.LastUpdatedAt,
            ExpiresAt = cart.ExpiresAt,
            IsExpired = cart.ExpiresAt.HasValue && cart.ExpiresAt < DateTime.UtcNow,
            TotalItemCount = cart.Items.Sum(i => i.Quantity),
            TotalPrice = cart.Items.Sum(i => i.TotalPrice),
            Items = cart.Items.Select(i => i.ToResponse()).ToList()
        };
    }
}
