using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Housekeeping.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Housekeeping;

public class HousekeepingRequestStatusLogConfiguration : IEntityTypeConfiguration<HousekeepingRequestStatusLog>
{
    public void Configure(EntityTypeBuilder<HousekeepingRequestStatusLog> builder)
    {
        builder.ToTable("HousekeepingRequestStatusLogs", "housekeeping");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HousekeepingRequestId)
            .IsRequired();

        builder.Property(x => x.PreviousStatus)
            .HasConversion<int>();

        builder.Property(x => x.NewStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.ChangedByUserId)
            .IsRequired();

        builder.Property(x => x.ChangedAtUtc)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.DurationInPreviousStatusMinutes);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .IsRequired();

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Indexes
        builder.HasIndex(x => x.HousekeepingRequestId)
            .HasDatabaseName("IX_StatusLog_RequestId");

        builder.HasIndex(x => new { x.TenantId, x.ChangedAtUtc })
            .HasDatabaseName("IX_StatusLog_TenantId_ChangedAt");

        builder.HasIndex(x => new { x.NewStatus, x.ChangedAtUtc })
            .HasDatabaseName("IX_StatusLog_Status_ChangedAt");

        builder.HasIndex(x => new { x.TenantId, x.HousekeepingRequestId, x.ChangedAtUtc })
            .HasDatabaseName("IX_StatusLog_TenantId_RequestId_ChangedAt");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

