using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class RestaurantOrderConfiguration : IEntityTypeConfiguration<RestaurantOrder>
{
    public void Configure(EntityTypeBuilder<RestaurantOrder> builder)
    {
        builder.ToTable("RestaurantOrders", "restaurant");
        builder.HasKey(o => o.Id);

        // Basic properties
        builder.Property(o => o.HotelId).IsRequired();
        builder.Property(o => o.MenuId).IsRequired();
        builder.Property(o => o.OrderType).IsRequired();
        builder.Property(o => o.Status).IsRequired();
        builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
        builder.Property(o => o.CurrencyCode).IsRequired().HasMaxLength(3);
        builder.Property(o => o.Notes).HasMaxLength(2000);

        // Analytics enhancement: lifecycle timestamps
        builder.Property(o => o.KitchenReceivedAt);
        builder.Property(o => o.PreparationStartedAt);
        builder.Property(o => o.PreparationCompletedAt);
        builder.Property(o => o.PickedUpAt);
        builder.Property(o => o.OutForDeliveryAt);
        builder.Property(o => o.RejectedAt);
        builder.Property(o => o.CancelledAt);

        // Analytics enhancement: performance metrics
        builder.Property(o => o.KitchenWaitTimeSeconds);
        builder.Property(o => o.PreparationTimeSeconds);
        builder.Property(o => o.DeliveryTimeSeconds);
        builder.Property(o => o.TotalFulfillmentTimeSeconds);

        // Analytics enhancement: staff tracking
        builder.Property(o => o.AssignedKitchenStaffId);
        builder.Property(o => o.AssignedDeliveryStaffId);

        // Analytics enhancement: guest reference
        builder.Property(o => o.GuestId);

        // Indexes
        builder.HasIndex(o => o.TenantId);
        builder.HasIndex(o => new { o.TenantId, o.HotelId, o.Status });
        builder.HasIndex(o => new { o.TenantId, o.GuestId });
        builder.HasIndex(o => new { o.TenantId, o.PlacedAt });

        // Relationships
        builder.HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.RestaurantOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(o => o.StatusHistory)
            .WithOne(h => h.Order)
            .HasForeignKey(h => h.RestaurantOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(o => o.Events)
            .WithOne(e => e.Order)
            .HasForeignKey(e => e.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}



