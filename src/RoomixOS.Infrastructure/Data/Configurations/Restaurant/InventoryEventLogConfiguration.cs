using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class InventoryEventLogConfiguration : IEntityTypeConfiguration<InventoryEventLog>
{
    public void Configure(EntityTypeBuilder<InventoryEventLog> builder)
    {
        builder.ToTable("InventoryEventLog", "restaurant");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.HotelId).IsRequired();
        builder.Property(i => i.RestaurantId).IsRequired();
        builder.Property(i => i.MenuItemId).IsRequired();
        builder.Property(i => i.EventType).IsRequired();
        builder.Property(i => i.EventTimestamp).IsRequired();
        builder.Property(i => i.PreviousQuantity).IsRequired();
        builder.Property(i => i.NewQuantity).IsRequired();
        builder.Property(i => i.QuantityChange).IsRequired();
        builder.Property(i => i.StaffId);
        builder.Property(i => i.OrderId);
        builder.Property(i => i.Reason).HasMaxLength(500);
        builder.Property(i => i.IsWaste);
        builder.Property(i => i.WasteReason).HasMaxLength(500);
        builder.Property(i => i.WasteCost).HasColumnType("decimal(18,2)");
        builder.Property(i => i.SupplierName).HasMaxLength(200);
        builder.Property(i => i.BatchNumber).HasMaxLength(100);
        builder.Property(i => i.ExpiryDate);
        builder.Property(i => i.Metadata).HasColumnType("jsonb");

        // Indexes for common queries
        builder.HasIndex(i => i.TenantId);
        builder.HasIndex(i => new { i.TenantId, i.HotelId, i.EventTimestamp });
        builder.HasIndex(i => new { i.TenantId, i.RestaurantId, i.EventTimestamp });
        builder.HasIndex(i => new { i.TenantId, i.MenuItemId, i.EventTimestamp });
        builder.HasIndex(i => new { i.TenantId, i.EventType });
        builder.HasIndex(i => new { i.TenantId, i.IsWaste, i.EventTimestamp });
        builder.HasIndex(i => new { i.TenantId, i.OrderId });

        // Relationships
        builder.HasOne(i => i.MenuItem)
            .WithMany()
            .HasForeignKey(i => i.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Order)
            .WithMany()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
