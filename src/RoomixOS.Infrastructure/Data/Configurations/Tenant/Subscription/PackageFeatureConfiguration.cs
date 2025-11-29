using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Tenant.Subscription.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Tenant.Subscription;

public sealed class PackageFeatureConfiguration : IEntityTypeConfiguration<PackageFeature>
{
    public void Configure(EntityTypeBuilder<PackageFeature> builder)
    {
        builder.ToTable("PackageFeatures", "subscription");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PackageId)
            .IsRequired();

        builder.Property(x => x.FeatureType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.Configuration)
            .HasMaxLength(2000);

        // Indexes
        builder.HasIndex(x => x.PackageId)
            .HasDatabaseName("IX_PackageFeatures_PackageId");

        builder.HasIndex(x => x.FeatureType)
            .HasDatabaseName("IX_PackageFeatures_FeatureType");

        builder.HasIndex(x => new { x.PackageId, x.FeatureType })
            .IsUnique()
            .HasDatabaseName("IX_PackageFeatures_PackageId_FeatureType");

        // Relationships
        builder.HasOne(x => x.Package)
            .WithMany(x => x.PackageFeatures)
            .HasForeignKey(x => x.PackageId)
            .OnDelete(DeleteBehavior.Cascade);

        // Audit fields
        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.CreatedBy)
            .IsRequired();

        builder.Property(x => x.UpdatedBy)
            .IsRequired();
    }
}
