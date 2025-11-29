using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("Menus", "restaurant");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.HotelId).IsRequired();
        builder.Property(m => m.RestaurantId).IsRequired();
        builder.Property(m => m.Name).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Description).HasMaxLength(1000);
        builder.Property(m => m.Type).IsRequired();
        builder.Property(m => m.CurrencyCode).IsRequired().HasMaxLength(3);
        builder.Property(m => m.ImageUrl).HasMaxLength(500);
        builder.Property(m => m.AvailableDays).HasMaxLength(200);

        builder.HasIndex(m => m.TenantId);
        builder.HasIndex(m => new { m.TenantId, m.HotelId, m.RestaurantId });
        builder.HasIndex(m => new { m.TenantId, m.RestaurantId, m.Name });

        // Configure relationship with Restaurant
        builder.HasOne(m => m.Restaurant)
            .WithMany(r => r.Menus)
            .HasForeignKey(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Categories)
            .WithOne(c => c.Menu)
            .HasForeignKey(c => c.MenuId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Items)
            .WithOne(i => i.Menu)
            .HasForeignKey(i => i.MenuId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Orders)
            .WithOne(o => o.Menu)
            .HasForeignKey(o => o.MenuId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}



