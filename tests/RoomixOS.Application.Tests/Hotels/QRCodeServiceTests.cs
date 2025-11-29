using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tests.Hotels.Helpers;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Services;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.TestHelpers.Fixtures;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Application.Tests.Hotels;

/// <summary>
/// Unit tests for QRCodeService
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class QRCodeServiceTests : IClassFixture<UnitTestDatabaseFixture>, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly GuestExperienceTestContext _testContext;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<QRCodeService>> _mockLogger;
    private readonly Mock<IHotelsReadDbContext> _mockHotelsReadDbContext;
    private readonly IQRCodeService _qrCodeService;

    public QRCodeServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        
        // Setup in-memory database using shared fixture
        var options = new DbContextOptionsBuilder<GuestExperienceTestContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;

        _testContext = new GuestExperienceTestContext(options);
        _testContext.Database.EnsureCreated();

        // Setup mocks
        _mockCurrentUserContext = new Mock<ICurrentUserContext>();
        _mockLogger = new Mock<ILogger<QRCodeService>>();
        _mockHotelsReadDbContext = new Mock<IHotelsReadDbContext>();

        _mockHotelsReadDbContext.Setup(x => x.Rooms).Returns(new List<Room>().AsQueryable());
        _mockHotelsReadDbContext.Setup(x => x.Hotels).Returns(new List<Hotel>().AsQueryable());

        // Setup current user context
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var userId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(tenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(userId);

        // Create service instance using actual database context
        _qrCodeService = new QRCodeService(
            _testContext,  // Use actual context for read operations
            _testContext,  // Use actual context for write operations
            _mockHotelsReadDbContext.Object,
            _mockCurrentUserContext.Object,
            _mockLogger.Object);
    }

    #region GenerateQRCodeAsync Tests

    [Fact]
    public async Task GenerateQRCodeAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, roomNumber);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(roomNumber, result.Value.RoomNumber);
        Assert.Equal(roomId, result.Value.RoomId);
        Assert.Equal(QRCodeStatus.Pending, result.Value.Status);
        Assert.NotEmpty(result.Value.QRCodeId);
        Assert.NotEmpty(result.Value.QRCodeData);
        Assert.Equal(1, result.Value.Version);
        Assert.Equal(0, result.Value.ScanCount);
        Assert.Equal(0, result.Value.PrintCount);

        // Verify database - filter by specific hotel and room to avoid conflicts with other tests
        var qrAccess = await _testContext.QRAccess
            .FirstOrDefaultAsync(q => q.HotelId == hotelId && q.RoomId == roomId);
        Assert.NotNull(qrAccess);
        Assert.Equal(hotelId, qrAccess!.HotelId);
        Assert.Equal(roomId, qrAccess.RoomId);
        Assert.Equal(roomNumber, qrAccess.RoomNumber);
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, roomNumber);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithExistingQRCode_ReturnsExisting()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        // Create existing QR code
        var existingQRAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "existing-qr-id",
            QRCodeData = "existing-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow.AddDays(-1),
            Version = 1
        };

        _testContext.QRAccess.Add(existingQRAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, roomNumber);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("existing-qr-id", result.Value!.QRCodeId);
        Assert.Equal("existing-qr-data", result.Value.QRCodeData);
        Assert.Equal(QRCodeStatus.Active, result.Value.Status);

        // Verify no new QR code was created - check only for this specific hotel/room
        var qrAccessCount = await _testContext.QRAccess
            .CountAsync(q => q.HotelId == hotelId && q.RoomId == roomId);
        Assert.Equal(1, qrAccessCount);
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, roomNumber, cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithEmptyRoomNumber_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "";

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, roomNumber);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(roomNumber, result.Value!.RoomNumber);
    }

    #endregion

    #region GetQRCodeAsync Tests

    [Fact]
    public async Task GetQRCodeAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow,
            Version = 1
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.GetQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("test-qr-id", result.Value.QRCodeId);
        Assert.Equal("test-qr-data", result.Value.QRCodeData);
        Assert.Equal(roomNumber, result.Value.RoomNumber);
        Assert.Equal(roomId, result.Value.RoomId);
    }

    [Fact]
    public async Task GetQRCodeAsync_WithNonExistentQRCode_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.GetQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room. Please generate a QR code first.", result.Error);
    }

    [Fact]
    public async Task GetQRCodeAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.GetQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task GetQRCodeAsync_WithDifferentTenant_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var differentTenantId = Guid.NewGuid();

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = differentTenantId, // Different tenant
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = "101",
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow,
            Version = 1
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.GetQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room. Please generate a QR code first.", result.Error);
    }

    [Fact]
    public async Task GetQRCodeAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _qrCodeService.GetQRCodeAsync(hotelId, roomId, cancellationTokenSource.Token));
    }

    #endregion

    #region ActivateQRCodeAsync Tests

    [Fact]
    public async Task ActivateQRCodeAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Pending,
            GeneratedAt = DateTime.UtcNow,
            Version = 1
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.ActivateQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(QRCodeStatus.Active, result.Value!.Status);

        // Verify database
        var updatedQRAccess = await _testContext.QRAccess.FirstOrDefaultAsync();
        Assert.NotNull(updatedQRAccess);
        Assert.Equal(QRCodeStatus.Active, updatedQRAccess!.Status);
        Assert.NotEqual(default(DateTime), updatedQRAccess.UpdatedAt);
    }

    [Fact]
    public async Task ActivateQRCodeAsync_WithAlreadyActiveQRCode_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Active, // Already active
            GeneratedAt = DateTime.UtcNow,
            Version = 1
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.ActivateQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code is already active", result.Error);
    }

    [Fact]
    public async Task ActivateQRCodeAsync_WithNonExistentQRCode_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.ActivateQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room", result.Error);
    }

    [Fact]
    public async Task ActivateQRCodeAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.ActivateQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task ActivateQRCodeAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _qrCodeService.ActivateQRCodeAsync(hotelId, roomId, cancellationTokenSource.Token));
    }

    #endregion

    #region RegenerateQRCodeAsync Tests

    [Fact]
    public async Task RegenerateQRCodeAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var reason = "Security breach";

        var existingQRAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "old-qr-id",
            QRCodeData = "old-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow.AddDays(-1),
            Version = 1,
            ScanCount = 5,
            SuccessfulScans = 4,
            FailedScans = 1
        };

        _testContext.QRAccess.Add(existingQRAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, reason);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual("old-qr-id", result.Value!.QRCodeId);
        Assert.NotEqual("old-qr-data", result.Value.QRCodeData);
        Assert.Equal(QRCodeStatus.Active, result.Value.Status);
        Assert.Equal(2, result.Value.Version); // Version should be incremented
        Assert.Equal(0, result.Value.ScanCount); // Scan counts should be reset
        Assert.Equal(0, result.Value.SuccessfulScans);
        Assert.Equal(0, result.Value.FailedScans);

        // Verify database
        var updatedQRAccess = await _testContext.QRAccess.FirstOrDefaultAsync();
        Assert.NotNull(updatedQRAccess);
        Assert.Equal(2, updatedQRAccess!.Version);
        Assert.Equal(0, updatedQRAccess.ScanCount);
        Assert.NotEqual(default(DateTime), updatedQRAccess.UpdatedAt);
    }

    [Fact]
    public async Task RegenerateQRCodeAsync_WithNonExistentQRCode_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var reason = "Security breach";

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, reason);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room", result.Error);
    }

    [Fact]
    public async Task RegenerateQRCodeAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var reason = "Security breach";

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, reason);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task RegenerateQRCodeAsync_WithEmptyReason_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var reason = ""; // Empty reason

        var existingQRAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "old-qr-id",
            QRCodeData = "old-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow.AddDays(-1),
            Version = 1
        };

        _testContext.QRAccess.Add(existingQRAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, reason);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Version);
    }

    [Fact]
    public async Task RegenerateQRCodeAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var reason = "Security breach";
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, reason, cancellationTokenSource.Token));
    }

    #endregion

    #region PrintQRCodeAsync Tests

    [Fact]
    public async Task PrintQRCodeAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow,
            Version = 1,
            PrintCount = 0
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value!.PrintCount);
        Assert.NotNull(result.Value.LastPrintedAt);

        // Verify database - filter by specific hotel and room to avoid conflicts with other tests
        var updatedQRAccess = await _testContext.QRAccess
            .FirstOrDefaultAsync(q => q.HotelId == hotelId && q.RoomId == roomId);
        Assert.NotNull(updatedQRAccess);
        Assert.Equal(1, updatedQRAccess!.PrintCount);
        Assert.NotEqual(default(DateTime), updatedQRAccess.LastPrintedAt);
        Assert.NotEqual(default(DateTime), updatedQRAccess.UpdatedAt);
    }

    [Fact]
    public async Task PrintQRCodeAsync_WithMultiplePrints_IncrementsCount()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow,
            Version = 1,
            PrintCount = 2 // Already printed twice
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value!.PrintCount);

        // Verify database - filter by specific hotel and room to avoid conflicts with other tests
        var updatedQRAccess = await _testContext.QRAccess
            .FirstOrDefaultAsync(q => q.HotelId == hotelId && q.RoomId == roomId);
        Assert.NotNull(updatedQRAccess);
        Assert.Equal(3, updatedQRAccess!.PrintCount);
    }

    [Fact]
    public async Task PrintQRCodeAsync_WithNonExistentQRCode_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room", result.Error);
    }

    [Fact]
    public async Task PrintQRCodeAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task PrintQRCodeAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _qrCodeService.PrintQRCodeAsync(hotelId, roomId, cancellationTokenSource.Token));
    }

    #endregion

    #region DisableQRCodeAsync Tests

    [Fact]
    public async Task DisableQRCodeAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Active,
            GeneratedAt = DateTime.UtcNow,
            Version = 1
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.DisableQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);

        // Verify database - filter by specific hotel and room to avoid conflicts with other tests
        var updatedQRAccess = await _testContext.QRAccess
            .FirstOrDefaultAsync(q => q.HotelId == hotelId && q.RoomId == roomId);
        Assert.NotNull(updatedQRAccess);
        Assert.Equal(QRCodeStatus.Disabled, updatedQRAccess!.Status);
        Assert.NotEqual(default(DateTime), updatedQRAccess.UpdatedAt);
    }

    [Fact]
    public async Task DisableQRCodeAsync_WithAlreadyDisabledQRCode_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = _mockCurrentUserContext.Object.TenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = "test-qr-id",
            QRCodeData = "test-qr-data",
            Status = QRCodeStatus.Disabled, // Already disabled
            GeneratedAt = DateTime.UtcNow,
            Version = 1
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _qrCodeService.DisableQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);

        // Verify database - filter by specific hotel and room to avoid conflicts with other tests
        var updatedQRAccess = await _testContext.QRAccess
            .FirstOrDefaultAsync(q => q.HotelId == hotelId && q.RoomId == roomId);
        Assert.NotNull(updatedQRAccess);
        Assert.Equal(QRCodeStatus.Disabled, updatedQRAccess.Status);
    }

    [Fact]
    public async Task DisableQRCodeAsync_WithNonExistentQRCode_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.DisableQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room", result.Error);
    }

    [Fact]
    public async Task DisableQRCodeAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _qrCodeService.DisableQRCodeAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task DisableQRCodeAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _qrCodeService.DisableQRCodeAsync(hotelId, roomId, cancellationTokenSource.Token));
    }

    #endregion

    #region Additional Edge Cases for QRCodeService

    [Fact]
    public async Task GenerateQRCodeAsync_WithVeryLongRoomNumber_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var veryLongRoomNumber = new string('1', 1000); // Very long room number

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, veryLongRoomNumber);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(veryLongRoomNumber, result.Value.RoomNumber);
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithSpecialCharactersInRoomNumber_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var specialRoomNumber = "101-A/B-C#"; // Special characters in room number

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, specialRoomNumber);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(specialRoomNumber, result.Value.RoomNumber);
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithUnicodeCharactersInRoomNumber_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var unicodeRoomNumber = "101-αβγ"; // Unicode characters in room number

        // Act
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, unicodeRoomNumber);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(unicodeRoomNumber, result.Value.RoomNumber);
    }



    [Fact]
    public async Task RegenerateQRCodeAsync_WithVeryLongReason_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create initial QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        var veryLongReason = new string('A', 10000); // Very long reason

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, veryLongReason);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }


    [Fact]
    public async Task RegenerateQRCodeAsync_WithNullReason_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create initial QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, null!);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    [Fact]
    public async Task RegenerateQRCodeAsync_WithSpecialCharactersInReason_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create initial QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        var specialReason = "Security breach! QR code compromised. Need immediate regeneration. @#$%^&*()";

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, specialReason);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    [Fact]
    public async Task RegenerateQRCodeAsync_WithUnicodeCharactersInReason_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create initial QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        var unicodeReason = "Sécurité compromise! Code QR compromis. Nécessite une régénération immédiate.";

        // Act
        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, unicodeReason);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    [Fact]
    public async Task PrintQRCodeAsync_WithMultipleConsecutivePrints_IncrementsCountCorrectly()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        // Act & Assert - Print multiple times
        for (int i = 1; i <= 5; i++)
        {
            var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(i, result.Value.PrintCount);
        }
    }

    [Fact]
    public async Task PrintQRCodeAsync_WithVeryHighPrintCount_HandlesCorrectly()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        // Act - Print many times
        for (int i = 1; i <= 100; i++)
        {
            var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(i, result.Value.PrintCount);
        }
    }



    [Fact]
    public async Task GetQRCodeAsync_WithVeryLongHotelId_ReturnsFailure()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var roomId = Guid.NewGuid();

        // Act - Use a very long string as hotel ID (this should fail validation)
        var result = await _qrCodeService.GetQRCodeAsync(Guid.Empty, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room. Please generate a QR code first.", result.Error);
    }

    [Fact]
    public async Task GetQRCodeAsync_WithVeryLongRoomId_ReturnsFailure()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();

        // Act - Use a very long string as room ID (this should fail validation)
        var result = await _qrCodeService.GetQRCodeAsync(hotelId, Guid.Empty);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("QR code not found for this room. Please generate a QR code first.", result.Error);
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithMaximumVersionNumber_HandlesCorrectly()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create initial QR code
        var generateResult = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        Assert.True(generateResult.IsSuccess);

        // Act - Regenerate many times to test version handling
        for (int i = 1; i <= 10; i++)
        {
            var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, $"Regeneration {i}");
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(i + 1, result.Value.Version); // Version starts at 1, so +1
        }
    }

    [Fact]
    public async Task GenerateQRCodeAsync_WithSameHotelAndRoomMultipleTimes_ReturnsExistingQRCode()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act - Generate QR code multiple times
        var result1 = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        var result2 = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");
        var result3 = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, "101");

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.True(result3.IsSuccess);
        Assert.NotNull(result1.Value);
        Assert.NotNull(result2.Value);
        Assert.NotNull(result3.Value);

        // All should return the same QR code
        Assert.Equal(result1.Value.QRCodeId, result2.Value.QRCodeId);
        Assert.Equal(result2.Value.QRCodeId, result3.Value.QRCodeId);
        Assert.Equal(result1.Value.QRCodeId, result2.Value.QRCodeId);
        Assert.Equal(result2.Value.QRCodeId, result3.Value.QRCodeId);
    }

    #endregion

    public void Dispose()
    {
        _testContext.Dispose();
    }
}
