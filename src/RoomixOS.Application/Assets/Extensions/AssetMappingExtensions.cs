using RoomixOS.Application.Assets.Request;
using RoomixOS.Application.Assets.Response;
using RoomixOS.Domain.Assets.Constants;
using RoomixOS.Domain.Assets.Entities;
using System.Text.Json;

namespace RoomixOS.Application.Assets.Extensions;

/// <summary>
/// Mapping extensions for Asset entities
/// </summary>
public static class AssetMappingExtensions
{
    /// <summary>
    /// Convert Asset entity to AssetResponse DTO
    /// </summary>
    /// <param name="asset">Asset entity</param>
    /// <param name="baseUrl">Base URL for asset access</param>
    /// <returns>AssetResponse DTO</returns>
    public static AssetResponse ToResponse(this Asset asset, string baseUrl = "")
    {
        var response = new AssetResponse
        {
            Id = asset.Id,
            FileName = asset.FileName,
            ContentType = asset.ContentType,
            SizeInBytes = asset.SizeInBytes,
            Type = asset.Type,
            Category = asset.Category,
            EntityId = asset.EntityId,
            AltText = asset.AltText,
            IsPublic = asset.IsPublic,
            Status = asset.Status,
            Width = asset.Width,
            Height = asset.Height,
            HasThumbnail = asset.HasThumbnail,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt,
            ExpiresAt = asset.ExpiresAt,
            Url = GenerateAssetUrl(asset, baseUrl),
            ThumbnailUrl = GenerateThumbnailUrl(asset, baseUrl)
        };

        return response;
    }

    /// <summary>
    /// Convert collection of Asset entities to AssetResponse DTOs
    /// </summary>
    /// <param name="assets">Collection of Asset entities</param>
    /// <param name="baseUrl">Base URL for asset access</param>
    /// <returns>Collection of AssetResponse DTOs</returns>
    public static IEnumerable<AssetResponse> ToResponse(this IEnumerable<Asset> assets, string baseUrl = "")
    {
        return assets.Select(asset => asset.ToResponse(baseUrl));
    }

    /// <summary>
    /// Generate asset access URL
    /// </summary>
    private static string GenerateAssetUrl(Asset asset, string baseUrl)
    {
        if (string.IsNullOrEmpty(baseUrl))
        {
            // Return a placeholder URL that will be replaced by the service with presigned URL
            return $"/api/assets/{asset.Id}/download";
        }

        return $"{baseUrl.TrimEnd('/')}/api/assets/{asset.Id}/download";
    }

    /// <summary>
    /// Generate thumbnail URL if thumbnail exists
    /// </summary>
    private static string? GenerateThumbnailUrl(Asset asset, string baseUrl)
    {
        if (!asset.HasThumbnail || string.IsNullOrEmpty(asset.Variants))
        {
            return null;
        }

        try
        {
            var variants = JsonSerializer.Deserialize<Dictionary<string, string>>(asset.Variants);
            if (variants?.ContainsKey(AssetConstants.ImageVariants.Thumbnail) == true)
            {
                if (string.IsNullOrEmpty(baseUrl))
                {
                    return $"/api/assets/{asset.Id}/thumbnail";
                }
                return $"{baseUrl.TrimEnd('/')}/api/assets/{asset.Id}/thumbnail";
            }
        }
        catch (JsonException)
        {
            // If variants JSON is invalid, return null for thumbnail
            return null;
        }

        return null;
    }

    /// <summary>
    /// Generate storage key for asset based on category and entity information
    /// </summary>
    /// <param name="category">Asset category</param>
    /// <param name="type">Asset type</param>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="entityId">Entity ID (optional)</param>
    /// <param name="fileName">Original file name</param>
    /// <param name="assetId">Asset ID for unique naming</param>
    /// <returns>Generated storage key</returns>
    public static string GenerateStorageKey(string category, string type, Guid tenantId, Guid? entityId, string fileName, Guid assetId)
    {
        var fileExtension = Path.GetExtension(fileName);
        var uniqueFileName = $"{type}-{assetId}{fileExtension}";

        return AssetConstants.StoragePaths.GenerateStoragePath(category, type, tenantId, entityId, uniqueFileName);
    }

    /// <summary>
    /// Generate temporary storage key for tenant-specific temporary uploads
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="sessionId">Session ID for grouping temporary uploads</param>
    /// <param name="fileName">Original file name</param>
    /// <param name="assetId">Asset ID for unique naming</param>
    /// <returns>Generated temporary storage key</returns>
    public static string GenerateTempStorageKey(Guid tenantId, string sessionId, string fileName, Guid assetId)
    {
        var fileExtension = Path.GetExtension(fileName);
        var uniqueFileName = $"temp-{assetId}{fileExtension}";

        return $"tenants/{tenantId}/temp/{sessionId}/{uniqueFileName}";
    }

    /// <summary>
    /// Calculate SHA-256 hash of file content
    /// </summary>
    /// <param name="stream">File content stream</param>
    /// <returns>SHA-256 hash as hex string</returns>
    public static async Task<string> CalculateContentHashAsync(Stream stream)
    {
        var originalPosition = stream.CanSeek ? stream.Position : 0;
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hash = await sha256.ComputeHashAsync(stream);
        if (stream.CanSeek)
        {
            stream.Position = originalPosition;
        }
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    /// <summary>
    /// Creates a new Asset entity from upload request
    /// </summary>
    /// <param name="request">Upload asset request</param>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="userId">User ID</param>
    /// <returns>New Asset entity</returns>
    public static Asset ToEntity(this UploadAssetRequest request, Guid tenantId, Guid userId)
    {
        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FileName = request.File.FileName,
            StorageKey = string.Empty, // Will be set after generation
            ContentType = request.File.ContentType,
            SizeInBytes = request.File.Length,
            Type = request.Type,
            Category = request.Category,
            EntityId = request.EntityId,
            AltText = request.AltText,
            IsPublic = request.IsPublic,
            Status = AssetConstants.Status.Uploading,
            HasThumbnail = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedBy = userId
        };

        // Generate storage key
        asset.StorageKey = GenerateStorageKey(
            request.Category,
            request.Type,
            tenantId,
            request.EntityId,
            request.File.FileName,
            asset.Id);

        return asset;
    }

    /// <summary>
    /// Creates a new temporary Asset entity from upload request
    /// </summary>
    /// <param name="request">Upload temporary asset request</param>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="userId">User ID</param>
    /// <param name="sessionId">Session ID</param>
    /// <returns>New temporary Asset entity</returns>
    public static Asset ToTempEntity(this UploadTempAssetRequest request, Guid tenantId, Guid userId, string sessionId)
    {
        var asset = new Asset
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FileName = request.File.FileName,
            StorageKey = string.Empty, // Will be set after generation
            ContentType = request.File.ContentType,
            SizeInBytes = request.File.Length,
            Type = request.Type,
            Category = request.Category,
            EntityId = null, // Temporary assets don't have entity associations
            AltText = request.AltText,
            IsPublic = request.IsPublic,
            Status = AssetConstants.Status.Uploading,
            ExpiresAt = DateTime.UtcNow.AddHours(24), // 24-hour expiration
            HasThumbnail = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedBy = userId
        };

        // Generate temporary storage key
        asset.StorageKey = GenerateTempStorageKey(tenantId, sessionId, request.File.FileName, asset.Id);

        return asset;
    }
}
