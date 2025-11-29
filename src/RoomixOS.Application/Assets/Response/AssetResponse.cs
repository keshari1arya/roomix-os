namespace RoomixOS.Application.Assets.Response;

/// <summary>
/// Response DTO for Asset entities
/// </summary>
public class AssetResponse
{
    /// <summary>
    /// Unique identifier for the asset
    /// </summary>
    public required Guid Id { get; set; }
    
    /// <summary>
    /// Original filename as uploaded by user
    /// </summary>
    public required string FileName { get; set; }
    
    /// <summary>
    /// MIME content type
    /// </summary>
    public required string ContentType { get; set; }
    
    /// <summary>
    /// File size in bytes
    /// </summary>
    public required long SizeInBytes { get; set; }
    
    /// <summary>
    /// Asset type identifier
    /// </summary>
    public required string Type { get; set; }
    
    /// <summary>
    /// Asset category
    /// </summary>
    public required string Category { get; set; }
    
    /// <summary>
    /// ID of the related entity
    /// </summary>
    public Guid? EntityId { get; set; }
    
    /// <summary>
    /// Alternative text for accessibility
    /// </summary>
    public string? AltText { get; set; }
    
    /// <summary>
    /// Whether the asset is publicly accessible
    /// </summary>
    public required bool IsPublic { get; set; }
    
    /// <summary>
    /// Asset processing status
    /// </summary>
    public required string Status { get; set; }
    
    /// <summary>
    /// Image width in pixels (null for non-image assets)
    /// </summary>
    public int? Width { get; set; }
    
    /// <summary>
    /// Image height in pixels (null for non-image assets)
    /// </summary>
    public int? Height { get; set; }
    
    /// <summary>
    /// Whether thumbnail variants are available
    /// </summary>
    public required bool HasThumbnail { get; set; }
    
    /// <summary>
    /// URL to access the asset (presigned or direct URL)
    /// </summary>
    public required string Url { get; set; }
    
    /// <summary>
    /// URL to access the thumbnail (if available)
    /// </summary>
    public string? ThumbnailUrl { get; set; }
    
    /// <summary>
    /// When the asset was created
    /// </summary>
    public required DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// When the asset was last updated
    /// </summary>
    public required DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// When the asset expires (for temporary assets)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}