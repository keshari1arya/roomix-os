using System.Linq;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Application.Restaurant.Abstractions;

/// <summary>
/// Read-only database context interface for the Restaurant module
/// </summary>
public interface IRestaurantReadDbContext : IBaseReadDbContext
{
    IQueryable<RoomixOS.Domain.Restaurant.Entities.Restaurant> Restaurants { get; }
    IQueryable<Menu> Menus { get; }
    IQueryable<MenuCategory> MenuCategories { get; }
    IQueryable<MenuItem> MenuItems { get; }
    IQueryable<RestaurantOrder> RestaurantOrders { get; }
    IQueryable<RestaurantOrderItem> RestaurantOrderItems { get; }
    IQueryable<OrderStatusHistory> OrderStatusHistories { get; }

    // Analytics and logging entities
    IQueryable<RestaurantEvent> RestaurantEvents { get; }
    IQueryable<RestaurantOrderFeedback> RestaurantOrderFeedbacks { get; }
    IQueryable<MenuChangeLog> MenuChangeLogs { get; }
    IQueryable<InventoryEventLog> InventoryEventLogs { get; }
    IQueryable<RestaurantDataRetentionPolicy> RestaurantDataRetentionPolicies { get; }
}
