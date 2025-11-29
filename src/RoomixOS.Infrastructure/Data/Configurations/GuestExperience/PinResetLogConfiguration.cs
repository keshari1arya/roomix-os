using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

/// <summary>
/// Entity configuration for PinResetLog entity
/// </summary>
public class PinResetLogConfiguration : IEntityTypeConfiguration<PinResetLog>
{
    public void Configure(EntityTypeBuilder<PinResetLog> builder)
    {
        // Table configuration
        builder.ToTable("PinResetLogs", "guestexperience");
        
        // Primary key
        builder.HasKey(x => x.Id);
        
        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();
            
        builder.Property(x => x.HotelId)
            .IsRequired();
            
        builder.Property(x => x.GuestId)
            .IsRequired();
            
        builder.Property(x => x.RoomNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.ResetType)
            .IsRequired()
            .HasConversion<int>();
            
        builder.Property(x => x.ResetBy)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.ResetByUserId)
            .IsRequired(false);
            
        builder.Property(x => x.Reason)
            .HasMaxLength(500);
            
        builder.Property(x => x.IsTemporaryPin)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.ResetAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.IpAddress)
            .HasMaxLength(50);
            
        builder.Property(x => x.UserAgent)
            .HasMaxLength(500);
            
        builder.Property(x => x.DeviceType)
            .HasMaxLength(50);
            
        builder.Property(x => x.Success)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(x => x.ErrorMessage)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Metadata)
            .HasMaxLength(2000);
            
        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.GuestId, x.ResetAt })
            .HasDatabaseName("IX_PinResetLogs_Tenant_Hotel_Guest_ResetAt");
            
        builder.HasIndex(x => x.ResetAt)
            .HasDatabaseName("IX_PinResetLogs_ResetAt");
            
        builder.HasIndex(x => x.ResetType)
            .HasDatabaseName("IX_PinResetLogs_ResetType");
            
        builder.HasIndex(x => x.ResetByUserId)
            .HasDatabaseName("IX_PinResetLogs_ResetByUserId");

        // Global query filter for soft delete
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

