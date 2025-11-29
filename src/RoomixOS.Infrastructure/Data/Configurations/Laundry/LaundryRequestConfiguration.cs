using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Laundry.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Laundry;

public class LaundryRequestConfiguration : IEntityTypeConfiguration<LaundryRequest>
{
    public void Configure(EntityTypeBuilder<LaundryRequest> builder)
    {
        builder.ToTable("LaundryRequests", "laundry");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HotelId)
            .IsRequired();

        builder.Property(x => x.RoomId)
            .IsRequired();

        builder.Property(x => x.ServiceType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.ExpressOption)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Laundry.Enums.LaundryRequestStatus.Pending)
            .HasSentinel((Domain.Laundry.Enums.LaundryRequestStatus)(-1));

        builder.Property(x => x.PickupScheduledFor);

        builder.Property(x => x.DeliveryScheduledFor);

        builder.Property(x => x.PickupCompletedAt);

        builder.Property(x => x.DeliveryCompletedAt);

        builder.Property(x => x.AssignedToUserId);

        builder.Property(x => x.SpecialCareInstructions)
            .HasMaxLength(1000);

        builder.Property(x => x.TotalItems)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.DeclaredValue)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.GuestSignature)
            .HasMaxLength(10000);

        builder.Property(x => x.GuestSignatureAt);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Relationships
        builder.HasMany(x => x.Items)
            .WithOne(x => x.LaundryRequest)
            .HasForeignKey(x => x.LaundryRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.ProcessingLogs)
            .WithOne(x => x.LaundryRequest)
            .HasForeignKey(x => x.LaundryRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.HotelId)
            .HasDatabaseName("IX_LaundryRequests_HotelId");

        builder.HasIndex(x => x.RoomId)
            .HasDatabaseName("IX_LaundryRequests_RoomId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_LaundryRequests_Status");

        builder.HasIndex(x => x.PickupScheduledFor)
            .HasDatabaseName("IX_LaundryRequests_PickupScheduledFor");

        builder.HasIndex(x => new { x.HotelId, x.Status })
            .HasDatabaseName("IX_LaundryRequests_HotelId_Status");

        builder.HasIndex(x => x.AssignedToUserId)
            .HasDatabaseName("IX_LaundryRequests_AssignedToUserId");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

