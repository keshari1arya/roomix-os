using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Assets.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Assets;

/// <summary>
/// EF Core configuration for Asset entity
/// </summary>
public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("Assets", "assets");
        
        // Primary key
        builder.HasKey(a => a.Id);
        
        // Tenant isolation - global query filter will be applied at DbContext level
        builder.HasIndex(a => a.TenantId)
               .HasDatabaseName("IX_Assets_TenantId");
        
        // Indexes for common queries
        builder.HasIndex(a => new { a.TenantId, a.Category, a.EntityId })
               .HasDatabaseName("IX_Assets_TenantId_Category_EntityId");
        
        builder.HasIndex(a => new { a.TenantId, a.Type })
               .HasDatabaseName("IX_Assets_TenantId_Type");
        
        builder.HasIndex(a => a.StorageKey)
               .IsUnique()
               .HasDatabaseName("IX_Assets_StorageKey");
        
        builder.HasIndex(a => a.ContentHash)
               .HasDatabaseName("IX_Assets_ContentHash");
        
        // Required string properties
        builder.Property(a => a.FileName)
               .IsRequired()
               .HasMaxLength(255);
        
        builder.Property(a => a.StorageKey)
               .IsRequired()
               .HasMaxLength(500); // Allow for long S3 keys
        
        builder.Property(a => a.ContentType)
               .IsRequired()
               .HasMaxLength(100);
        
        builder.Property(a => a.Type)
               .IsRequired()
               .HasMaxLength(50);
        
        builder.Property(a => a.Category)
               .IsRequired()
               .HasMaxLength(50);
        
        builder.Property(a => a.Status)
               .IsRequired()
               .HasMaxLength(20);
        
        // Optional string properties
        builder.Property(a => a.AltText)
               .HasMaxLength(500);
        
        builder.Property(a => a.Variants)
               .HasMaxLength(2000); // JSON string for variants
        
        builder.Property(a => a.ContentHash)
               .HasMaxLength(64); // SHA-256 hash
        
        // Numeric properties
        builder.Property(a => a.SizeInBytes)
               .IsRequired();
        
        // Boolean properties
        builder.Property(a => a.IsPublic)
               .IsRequired()
               .HasDefaultValue(false);
        
        builder.Property(a => a.HasThumbnail)
               .IsRequired()
               .HasDefaultValue(false);
        
        // Nullable properties
        builder.Property(a => a.EntityId)
               .IsRequired(false);
        
        builder.Property(a => a.ExpiresAt)
               .IsRequired(false);
        
        builder.Property(a => a.Width)
               .IsRequired(false);
        
        builder.Property(a => a.Height)
               .IsRequired(false);
        
        // Audit properties (inherited from BaseAuditableEntity)
        builder.Property(a => a.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("NOW()");
        
        builder.Property(a => a.UpdatedAt)
               .IsRequired()
               .HasDefaultValueSql("NOW()");
        
        builder.Property(a => a.CreatedBy)
               .IsRequired();
        
        builder.Property(a => a.UpdatedBy)
               .IsRequired();
        
        builder.Property(a => a.DeletedAt)
               .IsRequired(false);
        
        builder.Property(a => a.DeletedBy)
               .IsRequired(false);
        
        // Global query filter for tenant isolation and soft delete
        // This will be applied automatically to all queries
        builder.HasQueryFilter(a => a.DeletedAt == null);
    }
}