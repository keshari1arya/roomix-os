using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Housekeeping.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Housekeeping;

public class HousekeepingRequestConfiguration : IEntityTypeConfiguration<HousekeepingRequest>
{
    public void Configure(EntityTypeBuilder<HousekeepingRequest> builder)
    {
        builder.ToTable("HousekeepingRequests", "housekeeping");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HotelId)
            .IsRequired();

        builder.Property(x => x.RoomId)
            .IsRequired();

        builder.Property(x => x.RequestType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Priority)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Housekeeping.Enums.RequestPriority.Normal)
            .HasSentinel((Domain.Housekeeping.Enums.RequestPriority)(-1)); // Sentinel value to distinguish unset from default

        builder.Property(x => x.UrgencyLevel)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Housekeeping.Enums.UrgencyLevel.NextDay)
            .HasSentinel((Domain.Housekeeping.Enums.UrgencyLevel)(-1)); // Sentinel value to distinguish unset from default

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Housekeeping.Enums.RequestStatus.Pending)
            .HasSentinel((Domain.Housekeeping.Enums.RequestStatus)(-1)); // Sentinel value to distinguish unset from default

        builder.Property(x => x.RequestedUtc)
            .IsRequired();

        builder.Property(x => x.ScheduledForUtc);

        builder.Property(x => x.CompletedAtUtc);

        builder.Property(x => x.AssignedToUserId);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.IsRecurring)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.RecurrencePattern);

        builder.Property(x => x.EstimatedDurationMinutes)
            .IsRequired();

        builder.Property(x => x.ActualDurationMinutes);

        // Status transition timestamps
        builder.Property(x => x.AssignedAtUtc);
        builder.Property(x => x.InProgressAtUtc);
        builder.Property(x => x.EscalatedAtUtc);
        builder.Property(x => x.AssignedByUserId);
        builder.Property(x => x.StatusChangedByUserId);

        // Structured rating & feedback
        builder.Property(x => x.Rating);
        builder.Property(x => x.FeedbackComments)
            .HasMaxLength(1000);
        builder.Property(x => x.RatedAtUtc);
        builder.Property(x => x.RatedByUserId);

        // Performance metrics
        builder.Property(x => x.TimeToAssignMinutes);
        builder.Property(x => x.TimeToStartMinutes);
        builder.Property(x => x.TimeToCompleteMinutes);
        builder.Property(x => x.TotalCycleTimeMinutes);

        // Bottleneck flags
        builder.Property(x => x.IsStuckInPending)
            .IsRequired()
            .HasDefaultValue(false);
        builder.Property(x => x.IsStuckInAssigned)
            .IsRequired()
            .HasDefaultValue(false);
        builder.Property(x => x.IsStuckInProgress)
            .IsRequired()
            .HasDefaultValue(false);
        builder.Property(x => x.LastStatusChangeUtc);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Indexes
        builder.HasIndex(x => x.RoomId)
            .HasDatabaseName("IX_HousekeepingRequests_RoomId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_HousekeepingRequests_Status");

        builder.HasIndex(x => new { x.HotelId, x.Status })
            .HasDatabaseName("IX_HousekeepingRequests_HotelId_Status");

        builder.HasIndex(x => x.AssignedToUserId)
            .HasDatabaseName("IX_HousekeepingRequests_AssignedToUserId");

        builder.HasIndex(x => x.HotelId)
            .HasDatabaseName("IX_HousekeepingRequests_HotelId");

        // Indexes for bottleneck detection
        builder.HasIndex(x => new { x.TenantId, x.Status, x.IsStuckInPending })
            .HasDatabaseName("IX_HousekeepingRequests_Status_StuckPending")
            .HasFilter("\"IsStuckInPending\" = true");

        builder.HasIndex(x => new { x.TenantId, x.Status, x.IsStuckInAssigned })
            .HasDatabaseName("IX_HousekeepingRequests_Status_StuckAssigned")
            .HasFilter("\"IsStuckInAssigned\" = true");

        builder.HasIndex(x => new { x.TenantId, x.Status, x.IsStuckInProgress })
            .HasDatabaseName("IX_HousekeepingRequests_Status_StuckProgress")
            .HasFilter("\"IsStuckInProgress\" = true");

        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.LastStatusChangeUtc })
            .HasDatabaseName("IX_HousekeepingRequests_LastStatusChange");

        // Index for rating queries
        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.Rating })
            .HasDatabaseName("IX_HousekeepingRequests_Rating")
            .HasFilter("\"Rating\" IS NOT NULL");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

