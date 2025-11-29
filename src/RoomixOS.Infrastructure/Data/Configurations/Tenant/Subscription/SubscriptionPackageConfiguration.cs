using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Tenant.Subscription.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Tenant.Subscription;

public sealed class SubscriptionPackageConfiguration : IEntityTypeConfiguration<SubscriptionPackage>
{
    public void Configure(EntityTypeBuilder<SubscriptionPackage> builder)
    {
        builder.ToTable("SubscriptionPackages", "subscription");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Tier)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.MonthlyPrice)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(x => x.Tier)
            .IsUnique()
            .HasDatabaseName("IX_SubscriptionPackages_Tier");

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName("IX_SubscriptionPackages_Name");

        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("IX_SubscriptionPackages_IsActive");

        // Relationships
        builder.HasMany(x => x.PackageFeatures)
            .WithOne(x => x.Package)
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
