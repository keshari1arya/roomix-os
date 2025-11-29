using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Application.Tests.Restaurant.Helpers;

public class RestaurantTestContext : DbContext, IRestaurantReadDbContext, IRestaurantWriteDbContext
{
    public RestaurantTestContext(DbContextOptions<RestaurantTestContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<RoomixOS.Domain.Restaurant.Entities.Restaurant> Restaurants { get; set; } = null!;
    public DbSet<Menu> Menus { get; set; } = null!;
    public DbSet<MenuCategory> MenuCategories { get; set; } = null!;
    public DbSet<MenuItem> MenuItems { get; set; } = null!;
    public DbSet<RestaurantOrder> RestaurantOrders { get; set; } = null!;
    public DbSet<RestaurantOrderItem> RestaurantOrderItems { get; set; } = null!;
    public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; } = null!;
    public DbSet<RestaurantEvent> RestaurantEvents { get; set; } = null!;
    public DbSet<RestaurantOrderFeedback> RestaurantOrderFeedbacks { get; set; } = null!;
    public DbSet<MenuChangeLog> MenuChangeLogs { get; set; } = null!;
    public DbSet<InventoryEventLog> InventoryEventLogs { get; set; } = null!;
    public DbSet<RestaurantDataRetentionPolicy> RestaurantDataRetentionPolicies { get; set; } = null!;

    // IQueryable properties for read context
    IQueryable<RoomixOS.Domain.Restaurant.Entities.Restaurant> IRestaurantReadDbContext.Restaurants => Restaurants.AsNoTracking();
    IQueryable<Menu> IRestaurantReadDbContext.Menus => Menus.AsNoTracking();
    IQueryable<MenuCategory> IRestaurantReadDbContext.MenuCategories => MenuCategories.AsNoTracking();
    IQueryable<MenuItem> IRestaurantReadDbContext.MenuItems => MenuItems.AsNoTracking();
    IQueryable<RestaurantOrder> IRestaurantReadDbContext.RestaurantOrders => RestaurantOrders.AsNoTracking();
    IQueryable<RestaurantOrderItem> IRestaurantReadDbContext.RestaurantOrderItems => RestaurantOrderItems.AsNoTracking();
    IQueryable<OrderStatusHistory> IRestaurantReadDbContext.OrderStatusHistories => OrderStatusHistories.AsNoTracking();
    IQueryable<RestaurantEvent> IRestaurantReadDbContext.RestaurantEvents => RestaurantEvents.AsNoTracking();
    IQueryable<RestaurantOrderFeedback> IRestaurantReadDbContext.RestaurantOrderFeedbacks => RestaurantOrderFeedbacks.AsNoTracking();
    IQueryable<MenuChangeLog> IRestaurantReadDbContext.MenuChangeLogs => MenuChangeLogs.AsNoTracking();
    IQueryable<InventoryEventLog> IRestaurantReadDbContext.InventoryEventLogs => InventoryEventLogs.AsNoTracking();
    IQueryable<RestaurantDataRetentionPolicy> IRestaurantReadDbContext.RestaurantDataRetentionPolicies => RestaurantDataRetentionPolicies.AsNoTracking();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Restaurant
        modelBuilder.Entity<RoomixOS.Domain.Restaurant.Entities.Restaurant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.ContactPhone).HasMaxLength(20);
            entity.Property(e => e.ContactEmail).HasMaxLength(100);
            entity.Property(e => e.ImageAssetId);
            entity.Property(e => e.LogoAssetId);
            entity.Property(e => e.OperatingDays).HasMaxLength(100);
            entity.Property(e => e.Metadata).HasColumnType("text");
        });

        // Configure Menu
        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.CurrencyCode).HasMaxLength(3).HasDefaultValue("USD");
            entity.Property(e => e.AvailableDays).HasMaxLength(100);
        });

        // Configure MenuCategory
        modelBuilder.Entity<MenuCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Icon).HasMaxLength(50);
        });

        // Configure MenuItem
        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Ingredients).HasMaxLength(2000);
            entity.Property(e => e.BasePrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.RoomServicePrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CurrencyCode).HasMaxLength(3).HasDefaultValue("USD");
            entity.Property(e => e.DietaryRestrictions).HasMaxLength(500);
            entity.Property(e => e.Allergens).HasMaxLength(500);
            entity.Property(e => e.NutritionalInfo).HasColumnType("text");
            entity.Property(e => e.Tags).HasMaxLength(500);
        });

        // Configure RestaurantOrder
        modelBuilder.Entity<RestaurantOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CurrencyCode).HasMaxLength(3).HasDefaultValue("USD");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Notes).HasMaxLength(1000);
        });

        // Configure RestaurantOrderItem
        modelBuilder.Entity<RestaurantOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NameSnapshot).IsRequired().HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Notes).HasMaxLength(1000);
        });

        // Configure OrderStatusHistory
        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reason).HasMaxLength(1000);
        });
    }
}
