using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

/// <summary>
/// Entity configuration for QRScanLog entity
/// </summary>
public class QRScanLogConfiguration : IEntityTypeConfiguration<QRScanLog>
{
    public void Configure(EntityTypeBuilder<QRScanLog> builder)
    {
        // Table configuration
        builder.ToTable("QRScanLogs", "guestexperience");
        
        // Primary key
        builder.HasKey(x => x.Id);
        
        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();
            
        builder.Property(x => x.HotelId)
            .IsRequired();
            
        builder.Property(x => x.QRAccessId)
            .IsRequired();
            
        builder.Property(x => x.GuestSessionId)
            .IsRequired(false);
            
        builder.Property(x => x.RoomNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.QRCodeId)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.ScannedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.Result)
            .IsRequired()
            .HasConversion<int>();
            
        builder.Property(x => x.IpAddress)
            .HasMaxLength(50);
            
        builder.Property(x => x.UserAgent)
            .HasMaxLength(500);
            
        builder.Property(x => x.DeviceType)
            .HasMaxLength(50);
            
        builder.Property(x => x.ErrorMessage)
            .HasMaxLength(1000);
            
        builder.Property(x => x.Metadata)
            .HasMaxLength(2000);
            
        builder.Property(x => x.CreatedSession)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(x => x.Location)
            .HasMaxLength(200);
            
        builder.Property(x => x.Referrer)
            .HasMaxLength(2000);

        // Soft delete configuration (scan logs are usually kept for audit)
        builder.Property(x => x.DeletedAt)
            .IsRequired(false);
            
        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.ScannedAt })
            .HasDatabaseName("IX_QRScanLogs_Tenant_Hotel_ScannedAt");
            
        builder.HasIndex(x => new { x.QRAccessId, x.ScannedAt })
            .HasDatabaseName("IX_QRScanLogs_QRAccess_ScannedAt");
            
        builder.HasIndex(x => new { x.Result, x.ScannedAt })
            .HasDatabaseName("IX_QRScanLogs_Result_ScannedAt");
            
        builder.HasIndex(x => x.GuestSessionId)
            .HasDatabaseName("IX_QRScanLogs_GuestSessionId");
            
        builder.HasIndex(x => x.IpAddress)
            .HasDatabaseName("IX_QRScanLogs_IpAddress");

        // Relationships
        builder.HasOne(x => x.QRAccess)
            .WithMany(x => x.ScanLogs)
            .HasForeignKey(x => x.QRAccessId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(x => x.GuestSession)
            .WithMany()
            .HasForeignKey(x => x.GuestSessionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Global query filter for soft delete
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
