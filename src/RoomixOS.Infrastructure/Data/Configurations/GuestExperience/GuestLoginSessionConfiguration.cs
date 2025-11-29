using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

/// <summary>
/// Entity configuration for GuestLoginSession entity
/// </summary>
public class GuestLoginSessionConfiguration : IEntityTypeConfiguration<GuestLoginSession>
{
    public void Configure(EntityTypeBuilder<GuestLoginSession> builder)
    {
        // Table configuration
        builder.ToTable("GuestSessions", "guestexperience");
        
        // Primary key
        builder.HasKey(x => x.Id);
        
        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();
            
        builder.Property(x => x.HotelId)
            .IsRequired();
            
        builder.Property(x => x.GuestId)
            .IsRequired();
            
        builder.Property(x => x.PinCode)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.ExpiresAt)
            .IsRequired()
            .HasConversion(
                v => v.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v, DateTimeKind.Utc) : v.ToUniversalTime(),
                v => v
            );
            
        builder.Property(x => x.LastAccessedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasConversion(
                v => v.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v, DateTimeKind.Utc) : v.ToUniversalTime(),
                v => v
            );
            
        builder.Property(x => x.PinGeneratedAt)
            .IsRequired()
            .HasConversion(
                v => v.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v, DateTimeKind.Utc) : v.ToUniversalTime(),
                v => v
            );
            
        builder.Property(x => x.PinExpiresAt)
            .HasConversion(
                v => v.HasValue ? (v.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v.Value.ToUniversalTime()) : (DateTime?)null,
                v => v
            );
            
        builder.Property(x => x.PinLastUsedAt)
            .HasConversion(
                v => v.HasValue ? (v.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v.Value.ToUniversalTime()) : (DateTime?)null,
                v => v
            );
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();
            
        builder.Property(x => x.IpAddress)
            .HasMaxLength(50);
            
        builder.Property(x => x.UserAgent)
            .HasMaxLength(500);
            
        builder.Property(x => x.DeviceType)
            .HasMaxLength(50);
            
        builder.Property(x => x.RoomNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.ServiceRequestCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(x => x.IsTerminated)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.TerminationReason)
            .HasMaxLength(500);

        // Soft delete configuration
        builder.Property(x => x.DeletedAt)
            .IsRequired(false);
            
        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(x => new { x.TenantId, x.HotelId })
            .HasDatabaseName("IX_GuestSessions_Tenant_Hotel");
            
        builder.HasIndex(x => new { x.GuestId, x.Status })
            .HasDatabaseName("IX_GuestSessions_Guest_Status");
            
        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName("IX_GuestSessions_ExpiresAt");
            
        builder.HasIndex(x => x.DeletedAt)
            .HasDatabaseName("IX_GuestSessions_DeletedAt");

        // Relationships
        builder.HasOne(x => x.Guest)
            .WithMany(x => x.Sessions)
            .HasForeignKey(x => x.GuestId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(x => x.ServiceRequests)
            .WithOne(x => x.GuestSession)
            .HasForeignKey(x => x.GuestSessionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Global query filter for soft delete
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
