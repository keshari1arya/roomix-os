using RoomixOS.Application.Assets.Request;
using RoomixOS.Application.Assets.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Assets.Interfaces;

/// <summary>
/// Interface for Asset business logic operations
/// </summary>
public interface IAssetService
{
    /// <summary>
    /// Upload a new asset
    /// </summary>
    /// <param name="request">Upload asset request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with asset response</returns>
    Task<Result<AssetResponse>> UploadAssetAsync(UploadAssetRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get asset by ID
    /// </summary>
    /// <param name="assetId">Asset ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with asset response</returns>
    Task<Result<AssetResponse>> GetAssetByIdAsync(Guid assetId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Delete an asset
    /// </summary>
    /// <param name="assetId">Asset ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> DeleteAssetAsync(Guid assetId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Generate presigned URL for asset download
    /// </summary>
    /// <param name="assetId">Asset ID</param>
    /// <param name="expirationMinutes">URL expiration time in minutes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with presigned URL</returns>
    Task<Result<string>> GetAssetDownloadUrlAsync(Guid assetId, int expirationMinutes = 60, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get asset file stream for direct download
    /// </summary>
    /// <param name="assetId">Asset ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with file stream and metadata</returns>
    Task<Result<(Stream Content, string ContentType, string FileName, long ContentLength)>> GetAssetStreamAsync(Guid assetId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Replace an existing asset with a new file (for updates)
    /// </summary>
    /// <param name="assetId">Asset ID to replace</param>
    /// <param name="request">New upload request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with updated asset response</returns>
    Task<Result<AssetResponse>> ReplaceAssetAsync(Guid assetId, UploadAssetRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Upload a temporary asset that expires after 24 hours
    /// </summary>
    /// <param name="request">Temporary asset upload request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with temporary asset response</returns>
    Task<Result<AssetResponse>> UploadTempAssetAsync(UploadTempAssetRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Promote a temporary asset to permanent storage
    /// </summary>
    /// <param name="assetId">Temporary asset ID</param>
    /// <param name="entityId">Entity ID to associate with (Hotel, User, etc.)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with promoted asset response</returns>
    Task<Result<AssetResponse>> PromoteAssetAsync(Guid assetId, Guid entityId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Cleanup expired temporary assets (used by background service)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result with number of assets cleaned up</returns>
    Task<Result<int>> CleanupExpiredAssetsAsync(CancellationToken cancellationToken = default);
}