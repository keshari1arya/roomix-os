using RoomixOS.Domain.Assets.Entities;

namespace RoomixOS.TestHelpers.Builders;

public class AssetBuilder
{
    private Asset _asset;

    public AssetBuilder()
    {
        _asset = new Asset
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Category = "hotel",
            EntityId = Guid.NewGuid(),
            Type = "image",
            FileName = "test-file.jpg",
            StorageKey = "test-storage-key",
            ContentType = "image/jpeg",
            SizeInBytes = 1024,
            AltText = "Test image",
            IsPublic = true,
            Status = "Active",
            Width = 1920,
            Height = 1080,
            ContentHash = "test-hash",
            HasThumbnail = false,
            Variants = null,
            ExpiresAt = null,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public AssetBuilder WithId(Guid id)
    {
        _asset.Id = id;
        return this;
    }

    public AssetBuilder WithTenantId(Guid tenantId)
    {
        _asset.TenantId = tenantId;
        return this;
    }

    public AssetBuilder WithCategory(string category)
    {
        _asset.Category = category;
        return this;
    }

    public AssetBuilder WithEntityId(Guid entityId)
    {
        _asset.EntityId = entityId;
        return this;
    }

    public AssetBuilder WithType(string type)
    {
        _asset.Type = type;
        return this;
    }

    public AssetBuilder WithFileName(string fileName)
    {
        _asset.FileName = fileName;
        return this;
    }

    public AssetBuilder WithStorageKey(string storageKey)
    {
        _asset.StorageKey = storageKey;
        return this;
    }

    public AssetBuilder WithContentType(string contentType)
    {
        _asset.ContentType = contentType;
        return this;
    }

    public AssetBuilder WithSizeInBytes(long sizeInBytes)
    {
        _asset.SizeInBytes = sizeInBytes;
        return this;
    }

    public AssetBuilder WithAltText(string altText)
    {
        _asset.AltText = altText;
        return this;
    }

    public AssetBuilder WithIsPublic(bool isPublic)
    {
        _asset.IsPublic = isPublic;
        return this;
    }

    public AssetBuilder WithStatus(string status)
    {
        _asset.Status = status;
        return this;
    }

    public AssetBuilder WithWidth(int? width)
    {
        _asset.Width = width;
        return this;
    }

    public AssetBuilder WithHeight(int? height)
    {
        _asset.Height = height;
        return this;
    }

    public AssetBuilder WithContentHash(string contentHash)
    {
        _asset.ContentHash = contentHash;
        return this;
    }

    public AssetBuilder WithHasThumbnail(bool hasThumbnail)
    {
        _asset.HasThumbnail = hasThumbnail;
        return this;
    }

    public AssetBuilder WithVariants(string? variants)
    {
        _asset.Variants = variants;
        return this;
    }

    public AssetBuilder WithExpiresAt(DateTime? expiresAt)
    {
        _asset.ExpiresAt = expiresAt;
        return this;
    }

    public AssetBuilder WithCreatedAt(DateTime createdAt)
    {
        _asset.CreatedAt = createdAt;
        return this;
    }

    public AssetBuilder WithCreatedBy(Guid createdBy)
    {
        _asset.CreatedBy = createdBy;
        return this;
    }

    public AssetBuilder WithUpdatedAt(DateTime updatedAt)
    {
        _asset.UpdatedAt = updatedAt;
        return this;
    }

    public AssetBuilder WithUpdatedBy(Guid updatedBy)
    {
        _asset.UpdatedBy = updatedBy;
        return this;
    }

    public AssetBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _asset.DeletedAt = deletedAt;
        return this;
    }

    public AssetBuilder WithDeletedBy(Guid? deletedBy)
    {
        _asset.DeletedBy = deletedBy;
        return this;
    }

    public Asset Build()
    {
        return _asset;
    }
}
