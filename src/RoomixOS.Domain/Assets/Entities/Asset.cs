using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Assets.Entities;

/// <summary>
/// Represents a digital asset (image, document, etc.) in the system
/// Supports multi-tenant isolation and various asset types
/// </summary>
public class Asset : BaseTenantEntity
{
    /// <summary>
    /// Original filename as uploaded by user (e.g., "hotel-logo.jpg")
    /// </summary>
    public required string FileName { get; set; } = string.Empty;
    
    /// <summary>
    /// Unique storage key in S3 bucket (e.g., "tenants/123/hotels/456/logo.jpg")
    /// </summary>
    public required string StorageKey { get; set; } = string.Empty;
    
    /// <summary>
    /// MIME content type (e.g., "image/jpeg", "image/png")
    /// </summary>
    public required string ContentType { get; set; } = string.Empty;
    
    /// <summary>
    /// File size in bytes
    /// </summary>
    public required long SizeInBytes { get; set; }
    
    /// <summary>
    /// Asset type identifier (e.g., "hotel-logo", "user-profile", "menu-item", "hotel-background")
    /// </summary>
    public required string Type { get; set; } = string.Empty;
    
    /// <summary>
    /// Asset category for organizational purposes (e.g., "hotel", "user", "restaurant")
    /// </summary>
    public required string Category { get; set; } = string.Empty;
    
    /// <summary>
    /// ID of the related entity (Hotel, User, MenuItem, etc.)
    /// Null for system-wide assets
    /// </summary>
    public Guid? EntityId { get; set; }
    
    /// <summary>
    /// Alternative text for accessibility and SEO
    /// </summary>
    public string? AltText { get; set; }
    
    /// <summary>
    /// Whether the asset is publicly accessible (for caching and CDN decisions)
    /// </summary>
    public required bool IsPublic { get; set; } = false;
    
    /// <summary>
    /// Asset processing/availability status (e.g., "uploading", "active", "processing", "archived")
    /// </summary>
    public required string Status { get; set; } = "uploading";
    
    /// <summary>
    /// When the asset expires (for temporary uploads)
    /// Null means no expiration
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
    
    // Image-specific metadata
    /// <summary>
    /// Image width in pixels (null for non-image assets)
    /// </summary>
    public int? Width { get; set; }
    
    /// <summary>
    /// Image height in pixels (null for non-image assets)
    /// </summary>
    public int? Height { get; set; }
    
    /// <summary>
    /// JSON string containing variant information for different sizes
    /// Example: {"thumbnail": "path/to/thumb.jpg", "medium": "path/to/medium.jpg"}
    /// </summary>
    public string? Variants { get; set; }
    
    /// <summary>
    /// Whether thumbnail variants have been generated
    /// </summary>
    public required bool HasThumbnail { get; set; } = false;
    
    /// <summary>
    /// SHA-256 hash of file content for integrity verification and duplicate detection
    /// </summary>
    public string? ContentHash { get; set; }
}