using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

/// <summary>
/// Entity configuration for QRAccess entity
/// </summary>
public class QRAccessConfiguration : IEntityTypeConfiguration<QRAccess>
{
    public void Configure(EntityTypeBuilder<QRAccess> builder)
    {
        // Table configuration
        builder.ToTable("QRAccess", "guestexperience");
        
        // Primary key
        builder.HasKey(x => x.Id);
        
        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();
            
        builder.Property(x => x.HotelId)
            .IsRequired();
            
        builder.Property(x => x.RoomId)
            .IsRequired();
            
        builder.Property(x => x.RoomNumber)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.QRCodeId)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(x => x.QRCodeData)
            .IsRequired();
            
        builder.Property(x => x.QRCodeUrl)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(x => x.SecretKey)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(x => x.GeneratedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();
            
        builder.Property(x => x.ScanCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(x => x.SuccessfulScans)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(x => x.FailedScans)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(x => x.LastScannedAt)
            .IsRequired(false);
            
        builder.Property(x => x.LastScanIpAddress)
            .HasMaxLength(50);
        
        builder.Property(x => x.Version)
            .IsRequired()
            .HasDefaultValue(1);
        
        builder.Property(x => x.LastRegeneratedAt);
        
        builder.Property(x => x.RegeneratedBy);
        
        builder.Property(x => x.RegenerationReason)
            .HasMaxLength(500);
        
        builder.Property(x => x.PrintCount)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(x => x.LastPrintedAt);
        
        builder.Property(x => x.PrintedBy);
            
        builder.Property(x => x.SecuritySettings)
            .HasMaxLength(2000);

        // Soft delete configuration
        builder.Property(x => x.DeletedAt)
            .IsRequired(false);
            
        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(x => x.QRCodeId)
            .IsUnique()
            .HasDatabaseName("IX_QRAccess_QRCodeId");
            
        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.RoomNumber })
            .IsUnique()
            .HasDatabaseName("IX_QRAccess_Tenant_Hotel_Room");
            
        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_QRAccess_Status");
        
        builder.HasIndex(x => x.Version)
            .HasDatabaseName("IX_QRAccess_Version");
            
        builder.HasIndex(x => x.DeletedAt)
            .HasDatabaseName("IX_QRAccess_DeletedAt");

        // Relationships
        builder.HasMany(x => x.ScanLogs)
            .WithOne(x => x.QRAccess)
            .HasForeignKey(x => x.QRAccessId)
            .OnDelete(DeleteBehavior.Cascade);

        // Global query filter for soft delete
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
