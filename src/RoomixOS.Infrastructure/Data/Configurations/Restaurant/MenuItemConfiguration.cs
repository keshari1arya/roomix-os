using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.ToTable("MenuItems", "restaurant");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.MenuId).IsRequired();
        builder.Property(i => i.MenuCategoryId).IsRequired();
        builder.Property(i => i.HotelId).IsRequired();
        builder.Property(i => i.Name).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Description).HasMaxLength(2000);
        builder.Property(i => i.Ingredients).HasMaxLength(2000);
        builder.Property(i => i.BasePrice).HasColumnType("decimal(18,2)");
        builder.Property(i => i.RoomServicePrice).HasColumnType("decimal(18,2)");
        builder.Property(i => i.CurrencyCode).IsRequired().HasMaxLength(3);
        builder.Property(i => i.ImageAssetId);
        builder.Property(i => i.ThumbnailAssetId);
        builder.Property(i => i.Tags).HasMaxLength(500);

        builder.HasIndex(i => i.TenantId);
        builder.HasIndex(i => new { i.TenantId, i.MenuId, i.Name });

        builder.HasOne(i => i.Menu)
            .WithMany(m => m.Items)
            .HasForeignKey(i => i.MenuId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Category)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.MenuCategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}



