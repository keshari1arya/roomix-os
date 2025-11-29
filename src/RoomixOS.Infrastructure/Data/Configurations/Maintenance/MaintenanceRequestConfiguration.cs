using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Maintenance.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Maintenance;

public class MaintenanceRequestConfiguration : IEntityTypeConfiguration<MaintenanceRequest>
{
    public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
    {
        builder.ToTable("MaintenanceRequests", "maintenance");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HotelId)
            .IsRequired();

        builder.Property(x => x.RoomId);

        builder.Property(x => x.LocationDescription)
            .HasMaxLength(200);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.RequestType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Priority)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Maintenance.Enums.MaintenancePriority.Normal)
            .HasSentinel((Domain.Maintenance.Enums.MaintenancePriority)(-1));

        builder.Property(x => x.Urgency)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Maintenance.Enums.MaintenanceUrgency.NextDay)
            .HasSentinel((Domain.Maintenance.Enums.MaintenanceUrgency)(-1));

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Maintenance.Enums.MaintenanceStatus.Pending)
            .HasSentinel((Domain.Maintenance.Enums.MaintenanceStatus)(-1));

        builder.Property(x => x.RequestedBy);

        builder.Property(x => x.AssignedToUserId);

        builder.Property(x => x.PhotoAssetIds)
            .HasMaxLength(1000); // JSON array of GUIDs

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.RequestedAt)
            .IsRequired();

        builder.Property(x => x.ScheduledForUtc);

        builder.Property(x => x.AssignedAt);

        builder.Property(x => x.StartedAt);

        builder.Property(x => x.CompletedAt);

        builder.Property(x => x.EstimatedDurationMinutes);

        builder.Property(x => x.ActualDurationMinutes);

        builder.Property(x => x.CompletionNotes)
            .HasMaxLength(1000);

        builder.Property(x => x.ResolutionDetails)
            .HasMaxLength(2000);

        builder.Property(x => x.SatisfactionRating);

        builder.Property(x => x.GuestFeedback)
            .HasMaxLength(1000);

        builder.Property(x => x.IsEscalated)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.EscalatedAt);

        builder.Property(x => x.EscalationReason)
            .HasMaxLength(500);

        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);

        builder.Property(x => x.CancelledAt);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Indexes
        builder.HasIndex(x => x.HotelId)
            .HasDatabaseName("IX_MaintenanceRequests_HotelId");

        builder.HasIndex(x => x.RoomId)
            .HasDatabaseName("IX_MaintenanceRequests_RoomId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_MaintenanceRequests_Status");

        builder.HasIndex(x => new { x.HotelId, x.Status })
            .HasDatabaseName("IX_MaintenanceRequests_HotelId_Status");

        builder.HasIndex(x => x.AssignedToUserId)
            .HasDatabaseName("IX_MaintenanceRequests_AssignedToUserId");

        builder.HasIndex(x => x.RequestedBy)
            .HasDatabaseName("IX_MaintenanceRequests_RequestedBy");

        builder.HasIndex(x => x.Priority)
            .HasDatabaseName("IX_MaintenanceRequests_Priority");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

