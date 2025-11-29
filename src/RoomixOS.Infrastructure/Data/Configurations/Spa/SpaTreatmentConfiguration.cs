using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class SpaTreatmentConfiguration : IEntityTypeConfiguration<SpaTreatment>
{
    public void Configure(EntityTypeBuilder<SpaTreatment> builder)
    {
        builder.ToTable("SpaTreatments", "spa");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.HotelId).IsRequired();
        builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.DurationMinutes).IsRequired();
        builder.Property(t => t.BasePrice).HasColumnType("decimal(18,2)");
        builder.Property(t => t.CurrencyCode).IsRequired().HasMaxLength(3);
        builder.Property(t => t.TreatmentType).IsRequired().HasConversion<int>();
        builder.Property(t => t.IsActive).HasDefaultValue(true);
        builder.Property(t => t.PrimaryImageAssetId);
        builder.Property(t => t.ImageAssetIds).HasMaxLength(2000); // JSON array of GUIDs

        builder.HasIndex(t => t.TenantId);
        builder.HasIndex(t => new { t.TenantId, t.HotelId, t.Name });
        builder.HasIndex(t => new { t.TenantId, t.HotelId, t.IsActive });
    }
}
