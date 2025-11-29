using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.ToTable("ServiceRequests", "guestexperience");
        
        builder.HasKey(sr => sr.Id);
        
        // Indexes
        builder.HasIndex(sr => sr.HotelId).HasDatabaseName("IX_ServiceRequests_HotelId");
        builder.HasIndex(sr => sr.GuestId).HasDatabaseName("IX_ServiceRequests_GuestId");
        builder.HasIndex(sr => sr.GuestSessionId).HasDatabaseName("IX_ServiceRequests_GuestSessionId");
        builder.HasIndex(sr => sr.AssignedToStaffId).HasDatabaseName("IX_ServiceRequests_AssignedToStaffId");
        builder.HasIndex(sr => sr.Status).HasDatabaseName("IX_ServiceRequests_Status");
        builder.HasIndex(sr => sr.Type).HasDatabaseName("IX_ServiceRequests_Type");
        builder.HasIndex(sr => sr.Priority).HasDatabaseName("IX_ServiceRequests_Priority");
        builder.HasIndex(sr => sr.CreatedAt).HasDatabaseName("IX_ServiceRequests_CreatedAt");
        
        // Required properties
        builder.Property(sr => sr.HotelId).IsRequired();
        builder.Property(sr => sr.RoomNumber).IsRequired().HasMaxLength(20);
        builder.Property(sr => sr.Type).IsRequired().HasConversion<int>();
        builder.Property(sr => sr.Title).IsRequired().HasMaxLength(200);
        builder.Property(sr => sr.Description).IsRequired().HasMaxLength(2000);
        builder.Property(sr => sr.Status).IsRequired().HasConversion<int>();
        builder.Property(sr => sr.Priority).IsRequired().HasConversion<int>();
        
        // Optional properties
        builder.Property(sr => sr.AssignedToStaffId).IsRequired(false);
        builder.Property(sr => sr.AssignedAt).IsRequired(false);
        builder.Property(sr => sr.StartedAt).IsRequired(false);
        builder.Property(sr => sr.CompletedAt).IsRequired(false);
        builder.Property(sr => sr.ExpectedCompletionAt).IsRequired(false);
        builder.Property(sr => sr.EstimatedDurationMinutes).IsRequired(false);
        builder.Property(sr => sr.ActualDurationMinutes).IsRequired(false);
        builder.Property(sr => sr.SatisfactionRating).IsRequired(false);
        builder.Property(sr => sr.GuestFeedback).IsRequired(false).HasMaxLength(2000);
        builder.Property(sr => sr.StaffNotes).IsRequired(false).HasMaxLength(2000);
        builder.Property(sr => sr.FollowUpDate).IsRequired(false);
        builder.Property(sr => sr.CancellationReason).IsRequired(false).HasMaxLength(500);
        
        // Boolean properties
        builder.Property(sr => sr.RequiresFollowUp).IsRequired().HasDefaultValue(false);
        builder.Property(sr => sr.IsUrgent).IsRequired().HasDefaultValue(false);
        builder.Property(sr => sr.IsConfidential).IsRequired().HasDefaultValue(false);
        
        // Navigation properties
        builder.HasOne(sr => sr.Guest)
            .WithMany(g => g.ServiceRequests)
            .HasForeignKey(sr => sr.GuestId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(sr => sr.GuestSession)
            .WithMany(gs => gs.ServiceRequests)
            .HasForeignKey(sr => sr.GuestSessionId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasMany(sr => sr.Updates)
            .WithOne(sru => sru.ServiceRequest)
            .HasForeignKey(sru => sru.ServiceRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
