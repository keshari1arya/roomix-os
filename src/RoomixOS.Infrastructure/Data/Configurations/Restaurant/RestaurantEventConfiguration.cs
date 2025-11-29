using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class RestaurantEventConfiguration : IEntityTypeConfiguration<RestaurantEvent>
{
    public void Configure(EntityTypeBuilder<RestaurantEvent> builder)
    {
        builder.ToTable("RestaurantEvent", "restaurant");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.HotelId).IsRequired();
        builder.Property(e => e.RestaurantId);
        builder.Property(e => e.OrderId);
        builder.Property(e => e.MenuId);
        builder.Property(e => e.MenuItemId);
        builder.Property(e => e.EventType).IsRequired();
        builder.Property(e => e.EventCategory).IsRequired().HasMaxLength(100);
        builder.Property(e => e.EventAction).IsRequired().HasMaxLength(200);
        builder.Property(e => e.EventTimestamp).IsRequired();
        builder.Property(e => e.StaffId);
        builder.Property(e => e.GuestId);
        builder.Property(e => e.ActorRole).HasMaxLength(50);
        builder.Property(e => e.EventData).HasColumnType("jsonb");
        builder.Property(e => e.PreviousValue).HasMaxLength(500);
        builder.Property(e => e.NewValue).HasMaxLength(500);
        builder.Property(e => e.DurationSeconds);
        builder.Property(e => e.Metadata).HasColumnType("jsonb");
        builder.Property(e => e.Description).HasMaxLength(2000);

        // Indexes for common queries
        builder.HasIndex(e => e.TenantId);
        builder.HasIndex(e => new { e.TenantId, e.HotelId, e.EventTimestamp });
        builder.HasIndex(e => new { e.TenantId, e.RestaurantId, e.EventTimestamp });
        builder.HasIndex(e => new { e.TenantId, e.OrderId });
        builder.HasIndex(e => new { e.TenantId, e.EventType });
        builder.HasIndex(e => new { e.TenantId, e.EventCategory });
        builder.HasIndex(e => new { e.TenantId, e.StaffId, e.EventTimestamp });
    }
}
