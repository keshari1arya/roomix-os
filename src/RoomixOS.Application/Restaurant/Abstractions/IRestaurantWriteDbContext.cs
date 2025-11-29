using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Application.Restaurant.Abstractions;

/// <summary>
/// Write database context interface for the Restaurant module
/// </summary>
public interface IRestaurantWriteDbContext : IBaseWriteDbContext
{
    DbSet<RoomixOS.Domain.Restaurant.Entities.Restaurant> Restaurants { get; }
    DbSet<Menu> Menus { get; }
    DbSet<MenuCategory> MenuCategories { get; }
    DbSet<MenuItem> MenuItems { get; }
    DbSet<RestaurantOrder> RestaurantOrders { get; }
    DbSet<RestaurantOrderItem> RestaurantOrderItems { get; }
    DbSet<OrderStatusHistory> OrderStatusHistories { get; }

    // Analytics and logging entities
    DbSet<RestaurantEvent> RestaurantEvents { get; }
    DbSet<RestaurantOrderFeedback> RestaurantOrderFeedbacks { get; }
    DbSet<MenuChangeLog> MenuChangeLogs { get; }
    DbSet<InventoryEventLog> InventoryEventLogs { get; }
    DbSet<RestaurantDataRetentionPolicy> RestaurantDataRetentionPolicies { get; }
}



