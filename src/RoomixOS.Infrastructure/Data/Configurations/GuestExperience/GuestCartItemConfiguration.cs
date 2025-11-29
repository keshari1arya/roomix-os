using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

public class GuestCartItemConfiguration : IEntityTypeConfiguration<GuestCartItem>
{
    public void Configure(EntityTypeBuilder<GuestCartItem> builder)
    {
        builder.ToTable("GuestCartItems", "guestexperience");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.GuestCartId).IsRequired();
        builder.Property(i => i.MenuItemId).IsRequired();
        builder.Property(i => i.NameSnapshot).IsRequired().HasMaxLength(200);
        builder.Property(i => i.PriceSnapshot).HasColumnType("decimal(18,2)");
        builder.Property(i => i.Quantity).IsRequired();
        builder.Property(i => i.SpecialInstructions).HasMaxLength(500);

        builder.HasIndex(i => i.TenantId);
        builder.HasIndex(i => new { i.TenantId, i.GuestCartId });
        builder.HasIndex(i => new { i.TenantId, i.MenuItemId });

        builder.HasOne(i => i.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.GuestCartId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}









