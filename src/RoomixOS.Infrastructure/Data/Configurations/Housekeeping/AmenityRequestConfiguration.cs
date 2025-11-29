using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Housekeeping.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Housekeeping;

public class AmenityRequestConfiguration : IEntityTypeConfiguration<AmenityRequest>
{
    public void Configure(EntityTypeBuilder<AmenityRequest> builder)
    {
        builder.ToTable("AmenityRequests", "housekeeping");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HousekeepingRequestId)
            .IsRequired();

        builder.Property(x => x.RoomId)
            .IsRequired();

        builder.Property(x => x.RequestedItems)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.DeliveredItems)
            .HasMaxLength(2000);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Indexes
        builder.HasIndex(x => x.HousekeepingRequestId)
            .HasDatabaseName("IX_AmenityRequests_HousekeepingRequestId");

        builder.HasIndex(x => x.RoomId)
            .HasDatabaseName("IX_AmenityRequests_RoomId");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

