using RoomixOS.Application.Common;

namespace RoomixOS.Application.Assets.Interfaces;

/// <summary>
/// Interface for image processing operations
/// </summary>
public interface IImageProcessingService
{
    /// <summary>
    /// Process uploaded image: resize, optimize, and generate thumbnails
    /// </summary>
    /// <param name="imageStream">Original image stream</param>
    /// <param name="originalFileName">Original file name</param>
    /// <param name="maxWidth">Maximum width for resizing</param>
    /// <param name="maxHeight">Maximum height for resizing</param>
    /// <param name="quality">JPEG quality (1-100)</param>
    /// <param name="generateThumbnails">Whether to generate thumbnail variants</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with processed image data and thumbnails</returns>
    Task<Result<ProcessedImageResult>> ProcessImageAsync(
        Stream imageStream, 
        string originalFileName, 
        int maxWidth = 2048, 
        int maxHeight = 2048, 
        int quality = 85, 
        bool generateThumbnails = true, 
        CancellationToken cancellationToken = default);
        
    /// <summary>
    /// Extract image dimensions without processing
    /// </summary>
    /// <param name="imageStream">Image stream</param>
    /// <param name="contentType">Content type</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Image dimensions or null if not an image</returns>
    Task<Result<(int Width, int Height)?>> GetImageDimensionsAsync(Stream imageStream, string contentType, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Validate if file is a supported image format
    /// </summary>
    /// <param name="contentType">MIME content type</param>
    /// <returns>True if supported image format</returns>
    bool IsSupportedImageFormat(string contentType);
}

/// <summary>
/// Result of image processing operation
/// </summary>
public class ProcessedImageResult
{
    /// <summary>
    /// Processed main image stream
    /// </summary>
    public required Stream MainImage { get; set; }
    
    /// <summary>
    /// Main image file name
    /// </summary>
    public required string MainImageFileName { get; set; }
    
    /// <summary>
    /// Main image content type
    /// </summary>
    public required string MainImageContentType { get; set; }
    
    /// <summary>
    /// Main image width
    /// </summary>
    public required int Width { get; set; }
    
    /// <summary>
    /// Main image height
    /// </summary>
    public required int Height { get; set; }
    
    /// <summary>
    /// Generated thumbnails with different sizes
    /// </summary>
    public Dictionary<string, ThumbnailInfo> Thumbnails { get; set; } = new();
}

/// <summary>
/// Information about a generated thumbnail
/// </summary>
public class ThumbnailInfo
{
    /// <summary>
    /// Thumbnail image stream
    /// </summary>
    public required Stream Stream { get; set; }
    
    /// <summary>
    /// Thumbnail file name
    /// </summary>
    public required string FileName { get; set; }
    
    /// <summary>
    /// Thumbnail width
    /// </summary>
    public required int Width { get; set; }
    
    /// <summary>
    /// Thumbnail height
    /// </summary>
    public required int Height { get; set; }
    
    /// <summary>
    /// Thumbnail content type
    /// </summary>
    public required string ContentType { get; set; }
}