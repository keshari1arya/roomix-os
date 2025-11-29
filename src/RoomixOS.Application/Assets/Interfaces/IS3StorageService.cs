using RoomixOS.Application.Common;

namespace RoomixOS.Application.Assets.Interfaces;

/// <summary>
/// Interface for AWS S3 storage operations with tenant isolation
/// </summary>
public interface IS3StorageService
{
    /// <summary>
    /// Upload a file to S3 with tenant isolation
    /// </summary>
    /// <param name="storageKey">S3 key for the file (includes tenant path)</param>
    /// <param name="content">File content stream</param>
    /// <param name="contentType">MIME content type</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with the S3 URL</returns>
    Task<Result<string>> UploadAsync(string storageKey, Stream content, string contentType, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Download a file from S3
    /// </summary>
    /// <param name="storageKey">S3 key for the file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with file stream and metadata</returns>
    Task<Result<(Stream Content, string ContentType, long ContentLength)>> DownloadAsync(string storageKey, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Delete a file from S3
    /// </summary>
    /// <param name="storageKey">S3 key for the file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Check if a file exists in S3
    /// </summary>
    /// <param name="storageKey">S3 key for the file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with boolean indicating existence</returns>
    Task<Result<bool>> ExistsAsync(string storageKey, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Generate a presigned URL for secure file access
    /// </summary>
    /// <param name="storageKey">S3 key for the file</param>
    /// <param name="expirationMinutes">URL expiration time in minutes (default: 60)</param>
    /// <param name="isPublic">Whether the asset is publicly accessible</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with presigned URL</returns>
    Task<Result<string>> GeneratePresignedUrlAsync(string storageKey, int expirationMinutes = 60, bool isPublic = false, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get file metadata without downloading the file
    /// </summary>
    /// <param name="storageKey">S3 key for the file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with file metadata</returns>
    Task<Result<(string ContentType, long ContentLength, DateTime LastModified)>> GetMetadataAsync(string storageKey, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Move a file from one S3 location to another (server-side operation)
    /// This is equivalent to aws s3 mv - copies the object then deletes the source
    /// </summary>
    /// <param name="sourceKey">Source S3 key</param>
    /// <param name="destinationKey">Destination S3 key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> MoveAsync(string sourceKey, string destinationKey, CancellationToken cancellationToken = default);
}
