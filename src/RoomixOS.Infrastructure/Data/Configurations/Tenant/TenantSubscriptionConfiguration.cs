using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Infrastructure.Data.Configurations.Tenant.Subscription;

public sealed class TenantSubscriptionConfiguration : IEntityTypeConfiguration<TenantSubscription>
{
    public void Configure(EntityTypeBuilder<TenantSubscription> builder)
    {
        builder.ToTable("TenantSubscriptions", "tenant");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PackageId)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(SubscriptionStatus.Trial);

        builder.Property(x => x.StartDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.MonthlyAmount)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.IsAutoRenewEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.PaymentMethodId)
            .HasMaxLength(100);

        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(x => x.TenantId)
            .HasDatabaseName("IX_TenantSubscriptions_TenantId");

        builder.HasIndex(x => x.PackageId)
            .HasDatabaseName("IX_TenantSubscriptions_PackageId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_TenantSubscriptions_Status");

        builder.HasIndex(x => new { x.TenantId, x.Status })
            .HasDatabaseName("IX_TenantSubscriptions_TenantId_Status");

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

        builder.Property(x => x.PackageTier)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.IsTrial)
            .IsRequired()
            .HasDefaultValue(true);

        // Billing fields
        builder.Property(x => x.BillingFirstName)
            .HasMaxLength(100);

        builder.Property(x => x.BillingLastName)
            .HasMaxLength(100);

        builder.Property(x => x.BillingEmail)
            .HasMaxLength(255);

        builder.Property(x => x.BillingAddress)
            .HasMaxLength(500);

        builder.Property(x => x.BillingCity)
            .HasMaxLength(100);

        builder.Property(x => x.BillingState)
            .HasMaxLength(100);

        builder.Property(x => x.BillingCountry)
            .HasMaxLength(100);

        builder.Property(x => x.BillingPostalCode)
            .HasMaxLength(20);
    }
}
