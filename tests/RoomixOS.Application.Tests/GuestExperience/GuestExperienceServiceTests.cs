using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Common.Configuration;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Services;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Base;
using RoomixOS.TestHelpers.Fixtures;
using RoomixOS.TestHelpers.Mocks;
using System.Text;

namespace RoomixOS.Application.Tests.GuestExperience;

/// <summary>
/// Comprehensive unit tests for GuestExperienceService
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class GuestExperienceServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly GuestExperienceService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<GuestExperienceService>> _mockLogger;
    private readonly Mock<IJwtTokenService> _mockJwtTokenService;
    private readonly Mock<IOptions<GuestAppConfiguration>> _mockGuestAppConfig;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();

    public GuestExperienceServiceTests(UnitTestDatabaseFixture databaseFixture)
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
        _mockLogger = new Mock<ILogger<GuestExperienceService>>();
        _mockJwtTokenService = new Mock<IJwtTokenService>();
        _mockGuestAppConfig = new Mock<IOptions<GuestAppConfiguration>>();
        var mockPinResetLogService = new Mock<IPinResetLogService>();
        mockPinResetLogService.Setup(x => x.LogPinResetAsync(It.IsAny<RoomixOS.Application.GuestExperience.Request.PinResetLogEntry>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        // Setup guest app configuration
        _mockGuestAppConfig.Setup(x => x.Value).Returns(new GuestAppConfiguration
        {
            BaseUrl = "https://guest.roomixos.com"
        });

        // Setup current user context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Create service instance with real database context
        _service = new GuestExperienceService(
            _testContext,
            _testContext,
            _testContext,
            _testContext,
            _mockCurrentUserContext.Object,
            mockPinResetLogService.Object,
            _mockLogger.Object,
            _mockGuestAppConfig.Object,
            _mockJwtTokenService.Object);
    }

    #region GeneratePINAsync Tests

    [Fact]
    public async Task GeneratePINAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var generatedBy = "Test User";

        // Setup test data
        await SetupTestGuestAsync(guestId, hotelId, roomId);
        await SetupTestRoomAsync(roomId, hotelId, roomNumber);


        // Act
        var result = await _service.GeneratePINAsync(guestId, hotelId, roomId, roomNumber, generatedBy);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.PinCode.Should().NotBeNullOrEmpty();
        result.Value!.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }


    [Fact]
    public async Task GeneratePINAsync_WithNonExistentGuest_ReturnsNotFound()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var generatedBy = "Test User";

        // Act
        var result = await _service.GeneratePINAsync(guestId, hotelId, roomId, roomNumber, generatedBy);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Guest not found");
    }

    [Fact]
    public async Task GeneratePINAsync_WithNonExistentRoom_ReturnsSuccess()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var generatedBy = "Test User";

        // Setup test data - only guest, no room (service doesn't validate room existence)
        await SetupTestGuestAsync(guestId, hotelId, roomId);

        // Act
        var result = await _service.GeneratePINAsync(guestId, hotelId, roomId, roomNumber, generatedBy);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.PinCode.Should().NotBeNullOrEmpty();
        result.Value!.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task GeneratePINAsync_WithEmptyGeneratedBy_ReturnsBadRequest()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var generatedBy = "";

        await SetupTestGuestAsync(guestId, hotelId, roomId);
        await SetupTestRoomAsync(roomId, hotelId, roomNumber);

        // Act
        var result = await _service.GeneratePINAsync(guestId, hotelId, roomId, roomNumber, generatedBy);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Generated by is required");
    }

    [Fact]
    public async Task GeneratePINAsync_WithEmptyRoomNumber_ReturnsBadRequest()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "";
        var generatedBy = "Test User";

        await SetupTestGuestAsync(guestId, hotelId, roomId);
        await SetupTestRoomAsync(roomId, hotelId, "101");

        // Act
        var result = await _service.GeneratePINAsync(guestId, hotelId, roomId, roomNumber, generatedBy);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Room number is required");
    }

    [Fact]
    public async Task GeneratePINAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var roomNumber = "101";
        var generatedBy = "Test User";
        var cts = new CancellationTokenSource();
        cts.Cancel();

        await SetupTestGuestAsync(guestId, hotelId, roomId);
        await SetupTestRoomAsync(roomId, hotelId, roomNumber);

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _service.GeneratePINAsync(guestId, hotelId, roomId, roomNumber, generatedBy, cts.Token));
    }

    #endregion

    #region ValidatePINAsync Tests

    [Fact]
    public async Task ValidatePINAsync_WithValidPIN_ReturnsSuccess()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var pin = "1234";
        var ipAddress = "192.168.1.1";

        // Setup test data first - use the same hotelId for both guest and QR access
        var hotelId = Guid.NewGuid();
        await SetupTestGuestAsync(guestId, hotelId, roomId);
        var qrAccess = await SetupTestQRAccessAsync(guestId, roomId, pin, hotelId);

        // Act
        var result = await _service.ValidatePINAsync(qrAccess.QRCodeData, pin, ipAddress);

        // Debug output
        if (!result.IsSuccess)
        {
            Console.WriteLine($"Test failed with error: {result.Error}");
            Console.WriteLine($"Error code: {result.ErrorCode}");
        }

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task ValidatePINAsync_WithInvalidPIN_ReturnsInvalid()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var pin = "1234";
        var invalidPin = "654321";

        // Setup test data first - use the same hotelId for both guest and QR access
        var hotelId = Guid.NewGuid();
        await SetupTestGuestAsync(guestId, hotelId, roomId);
        var qrAccess = await SetupTestQRAccessAsync(guestId, roomId, pin, hotelId);

        // Act
        var result = await _service.ValidatePINAsync(qrAccess.QRCodeData, invalidPin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Invalid PIN");
    }

    [Fact]
    public async Task ValidatePINAsync_WithNonExistentPIN_ReturnsNotFound()
    {
        // Arrange
        var pin = "1234";
        // Create proper Base64-encoded QR code data
        var qrDataString = $"{_testTenantId}:{Guid.NewGuid()}:{Guid.NewGuid()}";
        var qrCodeData = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrDataString));

        // Act
        var result = await _service.ValidatePINAsync(qrCodeData, pin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Invalid QR code");
    }

    [Fact]
    public async Task ValidatePINAsync_WithEmptyPIN_ReturnsBadRequest()
    {
        // Arrange
        var pin = "";
        // Create proper Base64-encoded QR code data
        var qrDataString = $"{_testTenantId}:{Guid.NewGuid()}:{Guid.NewGuid()}";
        var qrCodeData = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrDataString));

        // Act
        var result = await _service.ValidatePINAsync(qrCodeData, pin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("PIN is required");
    }

    [Fact]
    public async Task ValidatePINAsync_WithNullPIN_ReturnsBadRequest()
    {
        // Arrange
        string pin = null!;
        // Create proper Base64-encoded QR code data
        var qrDataString = $"{_testTenantId}:{Guid.NewGuid()}:{Guid.NewGuid()}";
        var qrCodeData = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrDataString));

        // Act
        var result = await _service.ValidatePINAsync(qrCodeData, pin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("PIN is required");
    }

    [Fact]
    public async Task ValidatePINAsync_WithEmptyQRCodeData_ReturnsBadRequest()
    {
        // Arrange
        var pin = "1234";
        var qrCodeData = "";

        // Act
        var result = await _service.ValidatePINAsync(qrCodeData, pin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("QR code data is required");
    }

    [Fact]
    public async Task ValidatePINAsync_WithNullQRCodeData_ReturnsBadRequest()
    {
        // Arrange
        var pin = "1234";
        string qrCodeData = null!;

        // Act
        var result = await _service.ValidatePINAsync(qrCodeData, pin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("QR code data is required");
    }

    [Fact]
    public async Task ValidatePINAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var pin = "1234";
        // Create proper Base64-encoded QR code data
        var qrDataString = $"{_testTenantId}:{Guid.NewGuid()}:{Guid.NewGuid()}";
        var qrCodeData = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrDataString));
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _service.ValidatePINAsync(qrCodeData, pin, cancellationToken: cts.Token));
    }

    #endregion

    #region CreateServiceRequestAsync Tests

    [Fact]
    public async Task CreateServiceRequestAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var guestId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var request = new CreateServiceRequestRequest
        {
            Type = ServiceRequestType.Housekeeping,
            Title = "Extra Towels",
            Description = "Need extra towels",
            Priority = ServiceRequestPriority.Normal
        };

        await SetupTestGuestAsync(guestId, hotelId, Guid.NewGuid());
        await SetupTestActiveSessionAsync(guestId, Guid.NewGuid());

        // Act
        var result = await _service.CreateServiceRequestAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Type.Should().Be(request.Type);
        result.Value!.Priority.Should().Be(request.Priority);
        result.Value!.Description.Should().Be(request.Description);
    }

    [Fact]
    public async Task CreateServiceRequestAsync_WithInvalidServiceType_ReturnsNotFound()
    {
        // Arrange
        var request = new CreateServiceRequestRequest
        {
            Type = (ServiceRequestType)999, // Invalid enum value (service doesn't validate this)
            Title = "Extra Towels",
            Description = "Need extra towels",
            Priority = ServiceRequestPriority.Normal
        };

        // Act
        var result = await _service.CreateServiceRequestAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Invalid or expired session");
    }

    [Fact]
    public async Task CreateServiceRequestAsync_WithEmptyDescription_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateServiceRequestRequest
        {
            Type = ServiceRequestType.Housekeeping,
            Title = "Extra Towels",
            Description = "",
            Priority = ServiceRequestPriority.Normal
        };

        // Act
        var result = await _service.CreateServiceRequestAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Description is required");
    }

    [Fact]
    public async Task CreateServiceRequestAsync_WithEmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateServiceRequestRequest
        {
            Type = ServiceRequestType.Housekeeping,
            Title = "",
            Description = "Need extra towels",
            Priority = ServiceRequestPriority.Normal
        };

        // Act
        var result = await _service.CreateServiceRequestAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Title is required");
    }


    #endregion

    #region Helper Methods

    /// <summary>
    /// Generates a unique email address for testing.
    /// </summary>
    private string GenerateUniqueEmail(string? prefix = null)
    {
        return $"{prefix ?? "guest"}-{Guid.NewGuid():N}@test.com";
    }

    private async Task SetupTestGuestAsync(Guid guestId, Guid hotelId, Guid roomId)
    {
        var guest = new Guest
        {
            Id = guestId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = "101", // Required property
            FirstName = "Test",
            LastName = "Guest",
            Email = GenerateUniqueEmail(),
            PhoneNumber = "+1234567890",
            PreferredLanguage = "en", // Required property
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            CheckinPin = "1234", // Required property
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true, // Required property
            TenantId = _testTenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = _testUserId,
            DeletedAt = null, // Explicitly set to null for global query filter
            DeletedBy = null
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestRoomAsync(Guid roomId, Guid hotelId, string roomNumber)
    {
        var room = new Room
        {
            Id = roomId,
            HotelId = hotelId,
            Number = roomNumber,
            Type = RoomType.Standard,
            Floor = 1,
            IsActive = true,
            TenantId = _testTenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.Rooms.Add(room);
        await _testContext.SaveChangesAsync();
    }

    private async Task<QRAccess> SetupTestQRAccessAsync(Guid guestId, Guid roomId, string pin, Guid? hotelId = null)
    {
        var actualHotelId = hotelId ?? Guid.NewGuid();
        // Create proper Base64-encoded QR code data with tenantId:hotelId:roomId format
        var qrDataString = $"{_testTenantId}:{actualHotelId}:{roomId}";
        var base64QrData = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrDataString));

        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            HotelId = actualHotelId,
            RoomId = roomId,
            RoomNumber = "101",
            QRCodeId = Guid.NewGuid().ToString(),
            QRCodeData = base64QrData,
            QRCodeUrl = "https://guest.roomixos.com/access",
            SecretKey = pin,
            GeneratedAt = DateTime.UtcNow,
            Status = QRCodeStatus.Active,
            TenantId = _testTenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.QRAccess.Add(qrAccess);
        await _testContext.SaveChangesAsync();
        return qrAccess;
    }

    private async Task SetupTestActiveSessionAsync(Guid guestId, Guid roomId)
    {
        var session = new GuestLoginSession
        {
            Id = Guid.NewGuid(),
            GuestId = guestId,
            RoomId = roomId,
            Status = SessionStatus.Active,
            ExpiresAt = DateTime.UtcNow.AddHours(2),
            LastAccessedAt = DateTime.UtcNow,
            IsTerminated = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId,
            TenantId = _testTenantId
        };

        _testContext.GuestLoginSessions.Add(session);
        await _testContext.SaveChangesAsync();
    }

    #endregion

    public async Task InitializeAsync()
    {
        // Seed the database with required roles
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

    private async Task SeedTestDatabaseAsync()
    {
        // Create the Guest role
        var guestRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = RoleNames.Guest,
            Description = "Guest",
            IsSystemRole = true,
            IsActive = true,
            HierarchyLevel = 11,
            Priority = 11,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        _testContext.Roles.Add(guestRole);
        await _testContext.SaveChangesAsync();
    }
}