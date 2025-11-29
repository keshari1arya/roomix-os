using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Assets.Request;
using RoomixOS.Application.Assets.Response;
using RoomixOS.Application.Assets.Services;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Assets.Entities;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Builders;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.Application.Tests.Assets;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class AssetServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly AssetService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<AssetService>> _mockLogger;
    private readonly Mock<IS3StorageService> _mockStorageService;
    private readonly Mock<IImageProcessingService> _mockImageProcessingService;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly Guid _testAssetId = Guid.NewGuid();
    private readonly Guid _testEntityId = Guid.NewGuid();

    public AssetServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        
        // Setup in-memory database using shared fixture
        var options = new DbContextOptionsBuilder<RoomixDbContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;

        // Setup current user context for database context
        var mockCurrentUserContextForDb = new Mock<ICurrentUserContext>();
        mockCurrentUserContextForDb.Setup(x => x.TenantId).Returns(_testTenantId);
        mockCurrentUserContextForDb.Setup(x => x.UserId).Returns(_testUserId);
        mockCurrentUserContextForDb.Setup(x => x.IsAuthenticated).Returns(true);

        _testContext = new RoomixDbContext(options, mockCurrentUserContextForDb.Object);

        // Setup mocks
        _mockCurrentUserContext = new Mock<ICurrentUserContext>();
        _mockLogger = new Mock<ILogger<AssetService>>();
        _mockStorageService = new Mock<IS3StorageService>();
        _mockImageProcessingService = new Mock<IImageProcessingService>();

        // Setup current user context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Create service instance with real database context
        _service = new AssetService(
            _testContext,
            _testContext,
            _mockStorageService.Object,
            _mockImageProcessingService.Object,
            _mockCurrentUserContext.Object,
            _mockLogger.Object);
    }

    public async Task InitializeAsync()
    {
        // Seed the database with required data
        await SeedTestDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _testContext.Dispose();
    }

    #region UploadAssetAsync Tests

    [Fact]
    public async Task UploadAssetAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = CreateValidUploadRequest();
        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success("https://storage.example.com/file"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat(It.IsAny<string>()))
            .Returns(false);

        // Act
        var result = await _service.UploadAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.FileName.Should().Be(request.File.FileName);
        result.Value.Category.Should().Be(request.Category);
        result.Value.Type.Should().Be(request.Type);
    }

    [Fact]
    public async Task UploadAssetAsync_WithImageFile_ProcessesImageDimensions()
    {
        // Arrange
        var request = CreateValidUploadRequest();
        var mockFile = new Mock<IFormFile>();
        mockFile.Setup(x => x.FileName).Returns("test-image.jpg");
        mockFile.Setup(x => x.ContentType).Returns("image/jpeg");
        mockFile.Setup(x => x.Length).Returns(1024);
        mockFile.Setup(x => x.OpenReadStream()).Returns(new MemoryStream());
        request.File = mockFile.Object;

        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success("https://storage.example.com/file"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat("image/jpeg"))
            .Returns(true);
        _mockImageProcessingService.Setup(x => x.GetImageDimensionsAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<(int, int)?>.Success((1920, 1080)));

        // Act
        var result = await _service.UploadAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Width.Should().Be(1920);
        result.Value.Height.Should().Be(1080);
    }

    [Fact]
    public async Task UploadAssetAsync_WithStorageFailure_ReturnsFailure()
    {
        // Arrange
        var request = CreateValidUploadRequest();
        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Failure("Storage error"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat(It.IsAny<string>()))
            .Returns(false);

        // Act
        var result = await _service.UploadAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to upload file");
    }

    #endregion

    #region GetAssetByIdAsync Tests

    [Fact]
    public async Task GetAssetByIdAsync_WithValidAsset_ReturnsSuccess()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();

        // Act
        var result = await _service.GetAssetByIdAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(asset.Id);
        result.Value.FileName.Should().Be(asset.FileName);
    }

    [Fact]
    public async Task GetAssetByIdAsync_WithNonExistentAsset_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.GetAssetByIdAsync(nonExistentId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    [Fact]
    public async Task GetAssetByIdAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.NewGuid());

        // Act
        var result = await _service.GetAssetByIdAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    #endregion

    #region DeleteAssetAsync Tests

    [Fact]
    public async Task DeleteAssetAsync_WithValidAsset_ReturnsSuccess()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        _mockStorageService.Setup(x => x.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        // Act
        var result = await _service.DeleteAssetAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var deletedAsset = await _testContext.Assets.FindAsync(asset.Id);
        deletedAsset!.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteAssetAsync_WithNonExistentAsset_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.DeleteAssetAsync(nonExistentId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    [Fact]
    public async Task DeleteAssetAsync_WithStorageFailure_ReturnsFailure()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        _mockStorageService.Setup(x => x.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure("Storage error"));

        // Act
        var result = await _service.DeleteAssetAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to delete file from storage");
    }

    #endregion

    #region GetAssetDownloadUrlAsync Tests

    [Fact]
    public async Task GetAssetDownloadUrlAsync_WithValidAsset_ReturnsSuccess()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        var expectedUrl = "https://storage.example.com/presigned-url";
        _mockStorageService.Setup(x => x.GeneratePresignedUrlAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success(expectedUrl));

        // Act
        var result = await _service.GetAssetDownloadUrlAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(expectedUrl);
    }

    [Fact]
    public async Task GetAssetDownloadUrlAsync_WithNonExistentAsset_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.GetAssetDownloadUrlAsync(nonExistentId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    [Fact]
    public async Task GetAssetDownloadUrlAsync_WithStorageFailure_ReturnsFailure()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        _mockStorageService.Setup(x => x.GeneratePresignedUrlAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Failure("Storage error"));

        // Act
        var result = await _service.GetAssetDownloadUrlAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to generate download URL");
    }

    #endregion

    #region GetAssetStreamAsync Tests

    [Fact]
    public async Task GetAssetStreamAsync_WithValidAsset_ReturnsSuccess()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        var mockStream = new MemoryStream();
        _mockStorageService.Setup(x => x.DownloadAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<(Stream, string, long)>.Success((mockStream, "image/jpeg", 1024)));

        // Act
        var result = await _service.GetAssetStreamAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Content.Should().BeSameAs(mockStream);
        result.Value.ContentType.Should().Be("image/jpeg");
        result.Value.FileName.Should().Be(asset.FileName);
        result.Value.ContentLength.Should().Be(1024);
    }

    [Fact]
    public async Task GetAssetStreamAsync_WithNonExistentAsset_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.GetAssetStreamAsync(nonExistentId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    [Fact]
    public async Task GetAssetStreamAsync_WithStorageFailure_ReturnsFailure()
    {
        // Arrange
        var asset = await SetupTestAssetAsync();
        _mockStorageService.Setup(x => x.DownloadAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<(Stream, string, long)>.Failure("Storage error"));

        // Act
        var result = await _service.GetAssetStreamAsync(asset.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to download file");
    }

    #endregion

    #region ReplaceAssetAsync Tests

    [Fact]
    public async Task ReplaceAssetAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var existingAsset = await SetupTestAssetAsync();
        var request = CreateValidUploadRequest();
        _mockStorageService.Setup(x => x.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success("https://storage.example.com/file"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat(It.IsAny<string>()))
            .Returns(false);

        // Act
        var result = await _service.ReplaceAssetAsync(existingAsset.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(existingAsset.Id);
        result.Value.FileName.Should().Be(request.File.FileName);
    }

    [Fact]
    public async Task ReplaceAssetAsync_WithNonExistentAsset_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = CreateValidUploadRequest();

        // Act
        var result = await _service.ReplaceAssetAsync(nonExistentId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    [Fact]
    public async Task ReplaceAssetAsync_WithUploadFailure_ReturnsFailure()
    {
        // Arrange
        var existingAsset = await SetupTestAssetAsync();
        var request = CreateValidUploadRequest();
        _mockStorageService.Setup(x => x.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Failure("Upload error"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat(It.IsAny<string>()))
            .Returns(false);

        // Act
        var result = await _service.ReplaceAssetAsync(existingAsset.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to upload replacement file");
    }

    #endregion

    #region UploadTempAssetAsync Tests

    [Fact]
    public async Task UploadTempAssetAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = CreateValidTempUploadRequest();
        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success("https://storage.example.com/file"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat(It.IsAny<string>()))
            .Returns(false);

        // Act
        var result = await _service.UploadTempAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.FileName.Should().Be(request.File.FileName);
        result.Value.ExpiresAt.Should().NotBeNull();
    }

    [Fact]
    public async Task UploadTempAssetAsync_WithImageProcessing_ProcessesImage()
    {
        // Arrange
        var request = CreateValidTempUploadRequest();
        request.ProcessImage = true;
        var mockFile = new Mock<IFormFile>();
        mockFile.Setup(x => x.FileName).Returns("temp-image.jpg");
        mockFile.Setup(x => x.ContentType).Returns("image/jpeg");
        mockFile.Setup(x => x.Length).Returns(1024);
        mockFile.Setup(x => x.OpenReadStream()).Returns(new MemoryStream());
        request.File = mockFile.Object;

        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Success("https://storage.example.com/file"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat("image/jpeg"))
            .Returns(true);
        _mockImageProcessingService.Setup(x => x.ProcessImageAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ProcessedImageResult>.Success(new ProcessedImageResult
            {
                MainImage = new MemoryStream(),
                MainImageFileName = "processed.jpg",
                MainImageContentType = "image/jpeg",
                Width = 1920,
                Height = 1080,
                Thumbnails = new Dictionary<string, ThumbnailInfo>()
            }));

        // Act
        var result = await _service.UploadTempAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Width.Should().Be(1920);
        result.Value.Height.Should().Be(1080);
    }

    [Fact]
    public async Task UploadTempAssetAsync_WithStorageFailure_ReturnsFailure()
    {
        // Arrange
        var request = CreateValidTempUploadRequest();
        _mockStorageService.Setup(x => x.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<string>.Failure("Storage error"));
        _mockImageProcessingService.Setup(x => x.IsSupportedImageFormat(It.IsAny<string>()))
            .Returns(false);

        // Act
        var result = await _service.UploadTempAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to upload temporary file");
    }

    #endregion

    #region PromoteAssetAsync Tests

    [Fact]
    public async Task PromoteAssetAsync_WithValidTempAsset_ReturnsSuccess()
    {
        // Arrange
        var tempAsset = await SetupTestTempAssetAsync();
        _mockStorageService.Setup(x => x.MoveAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        // Act
        var result = await _service.PromoteAssetAsync(tempAsset.Id, _testEntityId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.EntityId.Should().Be(_testEntityId);
        result.Value.ExpiresAt.Should().BeNull();
    }

    [Fact]
    public async Task PromoteAssetAsync_WithNonExistentAsset_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.PromoteAssetAsync(nonExistentId, _testEntityId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset not found");
    }

    [Fact]
    public async Task PromoteAssetAsync_WithNonTempAsset_ReturnsBadRequest()
    {
        // Arrange
        var permanentAsset = await SetupTestAssetAsync();

        // Act
        var result = await _service.PromoteAssetAsync(permanentAsset.Id, _testEntityId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Asset is not a temporary asset");
    }

    [Fact]
    public async Task PromoteAssetAsync_WithExpiredAsset_ReturnsBadRequest()
    {
        // Arrange
        var expiredAsset = await SetupTestExpiredTempAssetAsync();

        // Act
        var result = await _service.PromoteAssetAsync(expiredAsset.Id, _testEntityId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Temporary asset has expired");
    }

    [Fact]
    public async Task PromoteAssetAsync_WithStorageFailure_ReturnsFailure()
    {
        // Arrange
        var tempAsset = await SetupTestTempAssetAsync();
        _mockStorageService.Setup(x => x.MoveAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure("Storage error"));

        // Act
        var result = await _service.PromoteAssetAsync(tempAsset.Id, _testEntityId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Failed to promote asset");
    }

    #endregion

    #region CleanupExpiredAssetsAsync Tests

    [Fact]
    public async Task CleanupExpiredAssetsAsync_WithNoExpiredAssets_ReturnsZero()
    {
        // Arrange
        var activeAsset1 = await SetupTestTempAssetAsync();
        var activeAsset2 = await SetupTestTempAssetAsync();

        // Act
        var result = await _service.CleanupExpiredAssetsAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0);
    }

    #endregion

    #region Helper Methods

    private async Task SeedTestDatabaseAsync()
    {
        // No specific seeding needed for AssetService tests
        await _testContext.SaveChangesAsync();
    }

    private async Task<Asset> SetupTestAssetAsync(string category = "hotel", Guid? entityId = null, string type = "image")
    {
        var asset = new AssetBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(_testTenantId)
            .WithCategory(category)
            .WithEntityId(entityId ?? _testEntityId)
            .WithType(type)
            .WithFileName("test-file.jpg")
            .WithContentType("image/jpeg")
            .WithStatus("Active")
            .Build();

        _testContext.Assets.Add(asset);
        await _testContext.SaveChangesAsync();
        return asset;
    }

    private async Task<Asset> SetupTestTempAssetAsync()
    {
        var asset = new AssetBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(_testTenantId)
            .WithCategory("temp")
            .WithEntityId(Guid.Empty)
            .WithType("image")
            .WithFileName("temp-file.jpg")
            .WithContentType("image/jpeg")
            .WithStatus("Active")
            .WithExpiresAt(DateTime.UtcNow.AddHours(1))
            .Build();

        _testContext.Assets.Add(asset);
        await _testContext.SaveChangesAsync();
        return asset;
    }

    private async Task<Asset> SetupTestExpiredTempAssetAsync()
    {
        var asset = new AssetBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(_testTenantId)
            .WithCategory("temp")
            .WithEntityId(Guid.Empty)
            .WithType("image")
            .WithFileName("expired-file.jpg")
            .WithContentType("image/jpeg")
            .WithStatus("Active")
            .WithExpiresAt(DateTime.UtcNow.AddHours(-1)) // Expired
            .Build();

        _testContext.Assets.Add(asset);
        await _testContext.SaveChangesAsync();
        return asset;
    }

    private async Task<Asset> SetupTestExpiredTempAssetWithThumbnailsAsync()
    {
        var asset = new AssetBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(_testTenantId)
            .WithCategory("temp")
            .WithEntityId(Guid.Empty)
            .WithType("image")
            .WithFileName("expired-file.jpg")
            .WithContentType("image/jpeg")
            .WithStatus("Active")
            .WithExpiresAt(DateTime.UtcNow.AddHours(-1)) // Expired
            .WithHasThumbnail(true)
            .WithVariants("{\"small\":\"thumbnails/small.jpg\",\"medium\":\"thumbnails/medium.jpg\"}")
            .Build();

        _testContext.Assets.Add(asset);
        await _testContext.SaveChangesAsync();
        return asset;
    }

    private UploadAssetRequest CreateValidUploadRequest()
    {
        var mockFile = new Mock<IFormFile>();
        mockFile.Setup(x => x.FileName).Returns("test-image.jpg");
        mockFile.Setup(x => x.ContentType).Returns("image/jpeg");
        mockFile.Setup(x => x.Length).Returns(1024);
        mockFile.Setup(x => x.OpenReadStream()).Returns(new MemoryStream());

        return new UploadAssetRequest
        {
            File = mockFile.Object,
            Category = "hotel",
            Type = "image",
            EntityId = _testEntityId,
            AltText = "Test image",
            IsPublic = true
        };
    }

    private UploadTempAssetRequest CreateValidTempUploadRequest()
    {
        var mockFile = new Mock<IFormFile>();
        mockFile.Setup(x => x.FileName).Returns("temp-image.jpg");
        mockFile.Setup(x => x.ContentType).Returns("image/jpeg");
        mockFile.Setup(x => x.Length).Returns(1024);
        mockFile.Setup(x => x.OpenReadStream()).Returns(new MemoryStream());

        return new UploadTempAssetRequest
        {
            File = mockFile.Object,
            Category = "temp",
            Type = "image",
            AltText = "Temp image",
            IsPublic = false,
            ProcessImage = false,
            SessionId = "test-session"
        };
    }

    #endregion
}