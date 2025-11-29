using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

public class ServiceRequestUpdateConfiguration : IEntityTypeConfiguration<ServiceRequestUpdate>
{
    public void Configure(EntityTypeBuilder<ServiceRequestUpdate> builder)
    {
        builder.ToTable("ServiceRequestUpdates", "guestexperience");
        
        builder.HasKey(sru => sru.Id);
        
        // Indexes
        builder.HasIndex(sru => sru.ServiceRequestId).HasDatabaseName("IX_ServiceRequestUpdates_ServiceRequestId");
        builder.HasIndex(sru => sru.UpdatedByStaffId).HasDatabaseName("IX_ServiceRequestUpdates_UpdatedByStaffId");
        builder.HasIndex(sru => sru.NewStatus).HasDatabaseName("IX_ServiceRequestUpdates_NewStatus");
        builder.HasIndex(sru => sru.CreatedAt).HasDatabaseName("IX_ServiceRequestUpdates_CreatedAt");
        
        // Required properties
        builder.Property(sru => sru.ServiceRequestId).IsRequired();
        builder.Property(sru => sru.NewStatus).IsRequired().HasConversion<int>();
        builder.Property(sru => sru.IsGuestUpdate).IsRequired().HasDefaultValue(false);
        builder.Property(sru => sru.IsSystemUpdate).IsRequired().HasDefaultValue(false);
        
        // Optional properties
        builder.Property(sru => sru.PreviousStatus).IsRequired(false).HasConversion<int>();
        builder.Property(sru => sru.UpdatedByStaffId).IsRequired(false);
        builder.Property(sru => sru.Comments).IsRequired(false).HasMaxLength(1000);
        builder.Property(sru => sru.Metadata).IsRequired(false).HasMaxLength(1000);
        
        // Navigation properties
        builder.HasOne(sru => sru.ServiceRequest)
            .WithMany(sr => sr.Updates)
            .HasForeignKey(sru => sru.ServiceRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

