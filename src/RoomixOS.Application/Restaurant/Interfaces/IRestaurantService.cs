using RoomixOS.Application.Restaurant.Interfaces;

namespace RoomixOS.Application.Restaurant.Interfaces;

/// <summary>
/// Facade for Restaurant workflows; composes Menu, Order, and Kitchen services.
/// </summary>
public interface IRestaurantService : IMenuService, IOrderService, IKitchenService
{
}



