using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class SpaTreatmentVariantConfiguration : IEntityTypeConfiguration<SpaTreatmentVariant>
{
    public void Configure(EntityTypeBuilder<SpaTreatmentVariant> builder)
    {
        builder.ToTable("SpaTreatmentVariants", "spa");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.TreatmentId).IsRequired();
        builder.Property(v => v.Name).HasMaxLength(100);
        builder.Property(v => v.DurationMinutes).IsRequired();
        builder.Property(v => v.VariantPrice).HasColumnType("decimal(18,2)");
        builder.Property(v => v.IsDefault).HasDefaultValue(false);

        builder.HasIndex(v => v.TenantId);
        builder.HasIndex(v => new { v.TenantId, v.TreatmentId, v.DurationMinutes });

        builder.HasOne(v => v.Treatment)
               .WithMany(t => t.Variants)
               .HasForeignKey(v => v.TreatmentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}