using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class MenuChangeLogConfiguration : IEntityTypeConfiguration<MenuChangeLog>
{
    public void Configure(EntityTypeBuilder<MenuChangeLog> builder)
    {
        builder.ToTable("MenuChangeLog", "restaurant");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.HotelId).IsRequired();
        builder.Property(m => m.MenuId);
        builder.Property(m => m.MenuItemId);
        builder.Property(m => m.RestaurantId);
        builder.Property(m => m.ChangeType).IsRequired();
        builder.Property(m => m.EntityType).IsRequired().HasMaxLength(50);
        builder.Property(m => m.FieldName).IsRequired().HasMaxLength(100);
        builder.Property(m => m.OldValue).HasMaxLength(1000);
        builder.Property(m => m.NewValue).HasMaxLength(1000);
        builder.Property(m => m.ChangedByStaffId).IsRequired();
        builder.Property(m => m.ChangedAt).IsRequired();
        builder.Property(m => m.ChangeReason).HasMaxLength(500);

        // Indexes for common queries
        builder.HasIndex(m => m.TenantId);
        builder.HasIndex(m => new { m.TenantId, m.HotelId, m.ChangedAt });
        builder.HasIndex(m => new { m.TenantId, m.RestaurantId, m.ChangedAt });
        builder.HasIndex(m => new { m.TenantId, m.MenuId, m.ChangedAt });
        builder.HasIndex(m => new { m.TenantId, m.MenuItemId, m.ChangedAt });
        builder.HasIndex(m => new { m.TenantId, m.ChangeType });
        builder.HasIndex(m => new { m.TenantId, m.ChangedByStaffId, m.ChangedAt });
    }
}
