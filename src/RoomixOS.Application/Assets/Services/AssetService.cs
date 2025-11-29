using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Abstractions;
using RoomixOS.Application.Assets.Extensions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Assets.Request;
using RoomixOS.Application.Assets.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Assets.Constants;
using RoomixOS.Domain.Assets.Entities;

namespace RoomixOS.Application.Assets.Services;

/// <summary>
/// Asset service implementation for business logic operations
/// </summary>
public class AssetService : IAssetService
{
    private readonly IAssetReadDbContext _readContext;
    private readonly IAssetWriteDbContext _writeContext;
    private readonly IS3StorageService _storageService;
    private readonly IImageProcessingService _imageProcessingService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<AssetService> _logger;

    public AssetService(
        IAssetReadDbContext readContext,
        IAssetWriteDbContext writeContext,
        IS3StorageService storageService,
        IImageProcessingService imageProcessingService,
        ICurrentUserContext currentUserContext,
        ILogger<AssetService> logger)
    {
        _readContext = readContext;
        _writeContext = writeContext;
        _storageService = storageService;
        _imageProcessingService = imageProcessingService;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    public async Task<Result<AssetResponse>> UploadAssetAsync(UploadAssetRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;
        _logger.LogInformation("Uploading asset {Type} for tenant {TenantId}, category {Category}",
            request.Type, tenantId, request.Category);

        // Create asset entity using mapping extension
        var asset = request.ToEntity(tenantId, userId);

        // Calculate content hash and get dimensions
        using var fileStream = request.File.OpenReadStream();
        asset.ContentHash = await AssetMappingExtensions.CalculateContentHashAsync(fileStream);
        fileStream.Position = 0;

        // Extract image dimensions if it's an image
        if (_imageProcessingService.IsSupportedImageFormat(request.File.ContentType))
        {
            var dimensionsResult = await _imageProcessingService.GetImageDimensionsAsync(fileStream, request.File.ContentType, cancellationToken);
            if (dimensionsResult.IsSuccess && dimensionsResult.Value.HasValue)
            {
                var (width, height) = dimensionsResult.Value.Value;
                asset.Width = width;
                asset.Height = height;
            }
        }

        fileStream.Position = 0;

        // Upload to S3
        var uploadResult = await _storageService.UploadAsync(asset.StorageKey, fileStream, request.File.ContentType, cancellationToken);
        if (!uploadResult.IsSuccess)
        {
            _logger.LogError("Failed to upload asset to S3: {Error}", uploadResult.Error);
            return Result<AssetResponse>.Failure($"Failed to upload file: {uploadResult.Error}");
        }

        // Update status to active
        asset.Status = AssetConstants.Status.Active;

        // Save to database
        _writeContext.Assets.Add(asset);
        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Asset {AssetId} uploaded successfully for tenant {TenantId}", asset.Id, tenantId);

        return Result<AssetResponse>.Success(asset.ToResponse(), "CREATED");
    }

    public async Task<Result<AssetResponse>> GetAssetByIdAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogDebug("Getting asset {AssetId} for tenant {TenantId}", assetId, tenantId);

        var asset = await _readContext.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.TenantId == tenantId, cancellationToken);

        if (asset == null)
        {
            _logger.LogWarning("Asset {AssetId} not found for tenant {TenantId}", assetId, tenantId);
            return Result<AssetResponse>.NotFound("Asset not found");
        }

        return Result<AssetResponse>.Success(asset.ToResponse());
    }

    public async Task<Result> DeleteAssetAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Deleting asset {AssetId} for tenant {TenantId}", assetId, tenantId);

        var asset = await _writeContext.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.TenantId == tenantId, cancellationToken);

        if (asset == null)
        {
            _logger.LogWarning("Asset {AssetId} not found for tenant {TenantId}", assetId, tenantId);
            return Result.NotFound("Asset not found");
        }

        // Delete from S3
        var deleteResult = await _storageService.DeleteAsync(asset.StorageKey, cancellationToken);
        if (!deleteResult.IsSuccess)
        {
            _logger.LogError("Failed to delete asset from S3: {Error}", deleteResult.Error);
            return Result.Failure($"Failed to delete file from storage: {deleteResult.Error}");
        }

        // Soft delete in database
        asset.DeletedAt = DateTime.UtcNow;
        asset.DeletedBy = userId;
        asset.UpdatedAt = DateTime.UtcNow;
        asset.UpdatedBy = userId;

        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Asset {AssetId} deleted successfully for tenant {TenantId}", assetId, tenantId);
        return Result.Success();
    }

    public async Task<Result<string>> GetAssetDownloadUrlAsync(Guid assetId, int expirationMinutes = 60, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogDebug("Generating download URL for asset {AssetId}, tenant {TenantId}", assetId, tenantId);

        var asset = await _readContext.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.TenantId == tenantId, cancellationToken);

        if (asset == null)
        {
            _logger.LogWarning("Asset {AssetId} not found for tenant {TenantId}", assetId, tenantId);
            return Result<string>.NotFound("Asset not found");
        }

        var urlResult = await _storageService.GeneratePresignedUrlAsync(asset.StorageKey, expirationMinutes, asset.IsPublic, cancellationToken);
        if (!urlResult.IsSuccess)
        {
            _logger.LogError("Failed to generate download URL for asset {AssetId}: {Error}", assetId, urlResult.Error);
            return Result<string>.Failure($"Failed to generate download URL: {urlResult.Error}");
        }

        return Result<string>.Success(urlResult.Value!);
    }

    public async Task<Result<(Stream Content, string ContentType, string FileName, long ContentLength)>> GetAssetStreamAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogDebug("Getting asset stream for {AssetId}, tenant {TenantId}", assetId, tenantId);

        var asset = await _readContext.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.TenantId == tenantId, cancellationToken);

        if (asset == null)
        {
            _logger.LogWarning("Asset {AssetId} not found for tenant {TenantId}", assetId, tenantId);
            return Result<(Stream, string, string, long)>.NotFound("Asset not found");
        }

        var downloadResult = await _storageService.DownloadAsync(asset.StorageKey, cancellationToken);
        if (!downloadResult.IsSuccess)
        {
            _logger.LogError("Failed to download asset {AssetId} from S3: {Error}", assetId, downloadResult.Error);
            return Result<(Stream, string, string, long)>.Failure($"Failed to download file: {downloadResult.Error}");
        }

        var (content, contentType, contentLength) = downloadResult.Value;
        return Result<(Stream, string, string, long)>.Success((content, contentType, asset.FileName, contentLength));
    }

    public async Task<Result<AssetResponse>> ReplaceAssetAsync(Guid assetId, UploadAssetRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Replacing asset {AssetId} for tenant {TenantId}", assetId, tenantId);

        var existingAsset = await _writeContext.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.TenantId == tenantId, cancellationToken);

        if (existingAsset == null)
        {
            _logger.LogWarning("Asset {AssetId} not found for tenant {TenantId}", assetId, tenantId);
            return Result<AssetResponse>.NotFound("Asset not found");
        }

        // Delete old file from S3
        var deleteResult = await _storageService.DeleteAsync(existingAsset.StorageKey, cancellationToken);
        if (!deleteResult.IsSuccess)
        {
            _logger.LogWarning("Failed to delete old asset from S3 during replace: {Error}", deleteResult.Error);
            // Continue with replacement - old file cleanup can be handled separately
        }

        // Generate new storage key
        var newStorageKey = AssetMappingExtensions.GenerateStorageKey(
            request.Category,
            request.Type,
            tenantId,
            request.EntityId,
            request.File.FileName,
            assetId);

        // Calculate new content hash
        using var fileStream = request.File.OpenReadStream();
        var newContentHash = await AssetMappingExtensions.CalculateContentHashAsync(fileStream);
        fileStream.Position = 0;

        // Extract new image dimensions if supported
        int? width = null, height = null;
        if (_imageProcessingService.IsSupportedImageFormat(request.File.ContentType))
        {
            var dimensionsResult = await _imageProcessingService.GetImageDimensionsAsync(
                fileStream, request.File.ContentType, cancellationToken);

            if (dimensionsResult.IsSuccess && dimensionsResult.Value.HasValue)
            {
                var (imgWidth, imgHeight) = dimensionsResult.Value.Value;
                width = imgWidth;
                height = imgHeight;
            }
        }
        fileStream.Position = 0;

        // Upload new file to S3
        var uploadResult = await _storageService.UploadAsync(newStorageKey, fileStream, request.File.ContentType, cancellationToken);
        if (!uploadResult.IsSuccess)
        {
            _logger.LogError("Failed to upload replacement asset to S3: {Error}", uploadResult.Error);
            return Result<AssetResponse>.Failure($"Failed to upload replacement file: {uploadResult.Error}");
        }

        // Update asset properties
        existingAsset.FileName = request.File.FileName;
        existingAsset.StorageKey = newStorageKey;
        existingAsset.ContentType = request.File.ContentType;
        existingAsset.SizeInBytes = request.File.Length;
        existingAsset.Type = request.Type;
        existingAsset.Category = request.Category;
        existingAsset.EntityId = request.EntityId;
        existingAsset.AltText = request.AltText;
        existingAsset.IsPublic = request.IsPublic;
        existingAsset.Width = width;
        existingAsset.Height = height;
        existingAsset.ContentHash = newContentHash;
        existingAsset.HasThumbnail = false; // Will be regenerated in Phase 2
        existingAsset.Variants = null; // Clear old variants
        existingAsset.UpdatedAt = DateTime.UtcNow;
        existingAsset.UpdatedBy = userId;

        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Asset {AssetId} replaced successfully for tenant {TenantId}", assetId, tenantId);

        return Result<AssetResponse>.Success(existingAsset.ToResponse());
    }

    public async Task<Result<AssetResponse>> UploadTempAssetAsync(UploadTempAssetRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;
        var sessionId = request.SessionId ?? Guid.NewGuid().ToString("N")[..8]; // Generate short session ID if not provided
        _logger.LogInformation("Uploading temporary asset {Type} for tenant {TenantId}, session {SessionId}",
            request.Type, tenantId, sessionId);

        // Create temporary asset entity using mapping extension
        var asset = request.ToTempEntity(tenantId, userId, sessionId);
        asset.StorageKey = AssetMappingExtensions.GenerateTempStorageKey(tenantId, sessionId, request.File.FileName, asset.Id);

        Stream uploadStream = request.File.OpenReadStream();

        // Process image if requested and supported
        if (request.ProcessImage && _imageProcessingService.IsSupportedImageFormat(request.File.ContentType))
        {
            _logger.LogDebug("Processing image for temporary upload: {FileName}", request.File.FileName);

            var processingResult = await _imageProcessingService.ProcessImageAsync(
                uploadStream, request.File.FileName, generateThumbnails: true, cancellationToken: cancellationToken);

            if (processingResult.IsSuccess)
            {
                var processedImage = processingResult.Value!;
                uploadStream = processedImage.MainImage;

                // Update asset properties with processed image info
                asset.FileName = processedImage.MainImageFileName;
                asset.ContentType = processedImage.MainImageContentType;
                asset.Width = processedImage.Width;
                asset.Height = processedImage.Height;
                asset.HasThumbnail = processedImage.Thumbnails.Count > 0;

                // Store thumbnail information as JSON
                if (processedImage.Thumbnails.Count > 0)
                {
                    var thumbnailPaths = new Dictionary<string, string>();
                    foreach (var (variant, thumbnailInfo) in processedImage.Thumbnails)
                    {
                        var thumbnailKey = asset.StorageKey.Replace(Path.GetFileName(asset.StorageKey),
                            $"thumbnails/{thumbnailInfo.FileName}");
                        thumbnailPaths[variant] = thumbnailKey;

                        // Upload thumbnail to S3
                        await _storageService.UploadAsync(thumbnailKey, thumbnailInfo.Stream,
                            thumbnailInfo.ContentType, cancellationToken);
                    }

                    asset.Variants = System.Text.Json.JsonSerializer.Serialize(thumbnailPaths);
                }

                // Update storage key with processed file extension
                asset.StorageKey = AssetMappingExtensions.GenerateTempStorageKey(
                    tenantId, sessionId, asset.FileName, asset.Id);
            }
        }
        else
        {
            // Get dimensions for unprocessed images (for display purposes)
            if (_imageProcessingService.IsSupportedImageFormat(request.File.ContentType))
            {
                uploadStream.Position = 0;
                var dimensionsResult = await _imageProcessingService.GetImageDimensionsAsync(
                    uploadStream, request.File.ContentType, cancellationToken);

                if (dimensionsResult.IsSuccess && dimensionsResult.Value.HasValue)
                {
                    var (width, height) = dimensionsResult.Value.Value;
                    asset.Width = width;
                    asset.Height = height;
                }
                uploadStream.Position = 0;
            }
        }

        uploadStream.Position = 0;

        // Calculate content hash
        asset.ContentHash = await AssetMappingExtensions.CalculateContentHashAsync(uploadStream);
        uploadStream.Position = 0;

        // Upload to S3 temporary location
        var uploadResult = await _storageService.UploadAsync(asset.StorageKey, uploadStream, asset.ContentType, cancellationToken);
        if (!uploadResult.IsSuccess)
        {
            _logger.LogError("Failed to upload temporary asset to S3: {Error}", uploadResult.Error);
            return Result<AssetResponse>.Failure($"Failed to upload temporary file: {uploadResult.Error}");
        }

        // Update status to active
        asset.Status = AssetConstants.Status.Active;

        // Save to database
        _writeContext.Assets.Add(asset);
        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Temporary asset {AssetId} uploaded successfully for tenant {TenantId}, expires at {ExpiresAt}",
            asset.Id, tenantId, asset.ExpiresAt);

        return Result<AssetResponse>.Success(asset.ToResponse());
    }

    public async Task<Result<AssetResponse>> PromoteAssetAsync(Guid assetId, Guid entityId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Promoting temporary asset {AssetId} to permanent for entity {EntityId}, tenant {TenantId}",
            assetId, entityId, tenantId);

        var asset = await _writeContext.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.TenantId == tenantId, cancellationToken);

        if (asset == null)
        {
            _logger.LogWarning("Asset {AssetId} not found for tenant {TenantId}", assetId, tenantId);
            return Result<AssetResponse>.NotFound("Asset not found");
        }

        // Verify it's a temporary asset that hasn't expired
        if (!asset.ExpiresAt.HasValue)
        {
            _logger.LogWarning("Asset {AssetId} is not a temporary asset", assetId);
            return Result<AssetResponse>.BadRequest("Asset is not a temporary asset");
        }

        if (asset.ExpiresAt.Value <= DateTime.UtcNow)
        {
            _logger.LogWarning("Temporary asset {AssetId} has expired", assetId);
            return Result<AssetResponse>.BadRequest("Temporary asset has expired");
        }

        // Generate new permanent storage key
        var newStorageKey = AssetMappingExtensions.GenerateStorageKey(
            asset.Category, asset.Type, tenantId, entityId, asset.FileName, assetId);

        // Move file from temp to permanent location in S3 using server-side operation
        var moveResult = await _storageService.MoveAsync(asset.StorageKey, newStorageKey, cancellationToken);
        if (!moveResult.IsSuccess)
        {
            _logger.LogError("Failed to move asset from temp to permanent storage: {Error}", moveResult.Error);
            return Result<AssetResponse>.Failure($"Failed to promote asset: {moveResult.Error}");
        }

        // Move thumbnails if they exist
        if (asset.HasThumbnail && !string.IsNullOrEmpty(asset.Variants))
        {
            var thumbnailPaths = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(asset.Variants);
            if (thumbnailPaths != null)
            {
                var newThumbnailPaths = new Dictionary<string, string>();

                foreach (var (variant, oldPath) in thumbnailPaths)
                {
                    var newThumbnailKey = newStorageKey.Replace(Path.GetFileName(newStorageKey),
                        $"thumbnails/{Path.GetFileName(oldPath)}");

                    // Move thumbnail using server-side operation
                    var thumbMoveResult = await _storageService.MoveAsync(oldPath, newThumbnailKey, cancellationToken);
                    if (thumbMoveResult.IsSuccess)
                    {
                        newThumbnailPaths[variant] = newThumbnailKey;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to move thumbnail {OldPath} to {NewPath}: {Error}",
                            oldPath, newThumbnailKey, thumbMoveResult.Error);
                    }
                }

                asset.Variants = System.Text.Json.JsonSerializer.Serialize(newThumbnailPaths);
            }
        }

        // Note: Original temp file already deleted by MoveAsync operation above

        // Update asset properties
        asset.StorageKey = newStorageKey;
        asset.EntityId = entityId;
        asset.ExpiresAt = null; // Remove expiration
        asset.UpdatedAt = DateTime.UtcNow;
        asset.UpdatedBy = userId;

        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Asset {AssetId} promoted successfully to permanent storage for entity {EntityId}",
            assetId, entityId);

        return Result<AssetResponse>.Success(asset.ToResponse());
    }

    public async Task<Result<int>> CleanupExpiredAssetsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting cleanup of expired temporary assets");

        var cutoffTime = DateTime.UtcNow;
        var expiredAssets = await _readContext.Assets
            .Where(a => a.ExpiresAt.HasValue && a.ExpiresAt.Value <= cutoffTime)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Found {Count} expired assets to cleanup", expiredAssets.Count);

        var cleanedCount = 0;
        foreach (var asset in expiredAssets)
        {
            // Delete from S3
            await _storageService.DeleteAsync(asset.StorageKey, cancellationToken);

            // Delete thumbnails if they exist
            if (asset.HasThumbnail && !string.IsNullOrEmpty(asset.Variants))
            {
                var thumbnailPaths = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(asset.Variants);
                if (thumbnailPaths != null)
                {
                    foreach (var thumbnailPath in thumbnailPaths.Values)
                    {
                        await _storageService.DeleteAsync(thumbnailPath, cancellationToken);
                    }
                }
            }

            // Remove from database
            _writeContext.Assets.Remove(asset);
            cleanedCount++;
        }

        if (cleanedCount > 0)
        {
            await _writeContext.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Cleaned up {Count} expired assets", cleanedCount);
        return Result<int>.Success(cleanedCount);
    }
}
