using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Transport.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Transport;

public class TransportRequestConfiguration : IEntityTypeConfiguration<TransportRequest>
{
    public void Configure(EntityTypeBuilder<TransportRequest> builder)
    {
        builder.ToTable("TransportRequests", "transport");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HotelId)
            .IsRequired();

        builder.Property(x => x.RequestedBy)
            .IsRequired();

        builder.Property(x => x.TransportType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.PickupLocation)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PickupDateTime)
            .IsRequired();

        builder.Property(x => x.DropoffLocation)
            .HasMaxLength(200);

        builder.Property(x => x.PassengerCount)
            .IsRequired();

        builder.Property(x => x.SpecialRequests)
            .HasMaxLength(500);

        builder.Property(x => x.EstimatedPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.ActualPrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Transport.Enums.TransportStatus.Pending)
            .HasSentinel((Domain.Transport.Enums.TransportStatus)(-1));

        builder.Property(x => x.AssignedToDriverId);

        builder.Property(x => x.EstimatedDurationMinutes)
            .HasDefaultValue(0);

        builder.Property(x => x.ActualDurationMinutes);

        builder.Property(x => x.VehicleType)
            .HasMaxLength(50);

        builder.Property(x => x.VehicleNumber)
            .HasMaxLength(20);

        builder.Property(x => x.DriverNotes)
            .HasMaxLength(1000);

        builder.Property(x => x.RequestedUtc)
            .IsRequired();

        builder.Property(x => x.AssignedAtUtc);

        builder.Property(x => x.StartedAtUtc);

        builder.Property(x => x.CompletedAtUtc);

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
        builder.HasIndex(x => x.HotelId)
            .HasDatabaseName("IX_TransportRequests_HotelId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_TransportRequests_Status");

        builder.HasIndex(x => new { x.HotelId, x.Status })
            .HasDatabaseName("IX_TransportRequests_HotelId_Status");

        builder.HasIndex(x => x.AssignedToDriverId)
            .HasDatabaseName("IX_TransportRequests_AssignedToDriverId");

        builder.HasIndex(x => x.RequestedBy)
            .HasDatabaseName("IX_TransportRequests_RequestedBy");

        builder.HasIndex(x => x.PickupDateTime)
            .HasDatabaseName("IX_TransportRequests_PickupDateTime");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
