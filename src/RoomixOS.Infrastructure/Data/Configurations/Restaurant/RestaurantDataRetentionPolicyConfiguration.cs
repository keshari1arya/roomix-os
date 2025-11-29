using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class RestaurantDataRetentionPolicyConfiguration : IEntityTypeConfiguration<RestaurantDataRetentionPolicy>
{
    public void Configure(EntityTypeBuilder<RestaurantDataRetentionPolicy> builder)
    {
        builder.ToTable("RestaurantDataRetentionPolicy", "restaurant");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.HotelId).IsRequired();
        builder.Property(r => r.OrderRetentionDays);
        builder.Property(r => r.EventLogRetentionDays);
        builder.Property(r => r.FeedbackRetentionDays);
        builder.Property(r => r.InventoryLogRetentionDays);
        builder.Property(r => r.MenuChangeLogRetentionDays);
        builder.Property(r => r.StatusHistoryRetentionDays);
        builder.Property(r => r.EnableArchiving);
        builder.Property(r => r.ArchiveAfterDays);
        builder.Property(r => r.ArchiveStorageLocation).HasMaxLength(500);
        builder.Property(r => r.RequiresGDPRCompliance);
        builder.Property(r => r.RequiresDataAnonymization);
        builder.Property(r => r.AnonymizeAfterDays);
        builder.Property(r => r.EnableAutoCleanup);
        builder.Property(r => r.CleanupScheduleTime);
        builder.Property(r => r.LastCleanupAt);
        builder.Property(r => r.Metadata).HasColumnType("jsonb");

        // Indexes for common queries
        builder.HasIndex(r => r.TenantId);
        builder.HasIndex(r => new { r.TenantId, r.HotelId }).IsUnique();
        builder.HasIndex(r => new { r.TenantId, r.EnableAutoCleanup, r.LastCleanupAt });
    }
}
