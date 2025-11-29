using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

public class GuestCartConfiguration : IEntityTypeConfiguration<GuestCart>
{
    public void Configure(EntityTypeBuilder<GuestCart> builder)
    {
        builder.ToTable("GuestCarts", "guestexperience");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.GuestId).IsRequired();
        builder.Property(c => c.HotelId).IsRequired();
        builder.Property(c => c.MenuId).IsRequired(false);
        builder.Property(c => c.SpecialInstructions).HasMaxLength(2000);
        builder.Property(c => c.LastUpdatedAt).IsRequired();
        builder.Property(c => c.ExpiresAt).IsRequired(false);

        builder.HasIndex(c => c.TenantId);
        builder.HasIndex(c => new { c.TenantId, c.GuestId });
        builder.HasIndex(c => new { c.TenantId, c.HotelId });
        builder.HasIndex(c => c.ExpiresAt);

        builder.HasMany(c => c.Items)
            .WithOne(i => i.Cart)
            .HasForeignKey(i => i.GuestCartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Guest)
            .WithMany()
            .HasForeignKey(c => c.GuestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

