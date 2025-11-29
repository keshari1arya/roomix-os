using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Hotels.Services;
using RoomixOS.Application.Tests.Hotels.Helpers;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.TestHelpers.Fixtures;
using Xunit;

namespace RoomixOS.Application.Tests.Hotels;

/// <summary>
/// Unit tests for RoomAvailabilityService
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class RoomAvailabilityServiceTests : IClassFixture<UnitTestDatabaseFixture>, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly GuestExperienceTestContext _testContext;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<RoomAvailabilityService>> _mockLogger;
    private readonly RoomAvailabilityService _roomAvailabilityService;

    /// <summary>
    /// Generates a unique email address for testing.
    /// </summary>
    private string GenerateUniqueEmail(string? prefix = null)
    {
        return $"{prefix ?? "guest"}-{Guid.NewGuid():N}@example.com";
    }

    public RoomAvailabilityServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        
        var options = new DbContextOptionsBuilder<GuestExperienceTestContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;

        _testContext = new GuestExperienceTestContext(options);
        _testContext.Database.EnsureCreated();

        _mockCurrentUserContext = new Mock<ICurrentUserContext>();
        _mockLogger = new Mock<ILogger<RoomAvailabilityService>>();

        _roomAvailabilityService = new RoomAvailabilityService(
            _testContext,
            _mockCurrentUserContext.Object,
            _mockLogger.Object);

        // Setup default tenant context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.NewGuid());
    }

    public void Dispose()
    {
        _testContext.Dispose();
    }

    #region IsRoomAvailableAsync Tests

    [Fact]
    public async Task IsRoomAvailableAsync_WithAvailableRoom_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithCheckedInGuest_ReturnsFalse()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithCheckedOutGuest_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-2),
            CheckOutDate = DateTime.UtcNow.AddDays(-1),
            GuestCount = 2,
            Status = GuestStatus.CheckedOut,
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithSoftDeletedGuest_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId, cancellationTokenSource.Token));
    }

    #endregion

    #region IsRoomAvailableForDatesAsync Tests

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithAvailableRoom_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var checkInDate = DateTime.UtcNow.AddDays(1);
        var checkOutDate = DateTime.UtcNow.AddDays(3);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithOverlappingDates_ReturnsFalse()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var checkInDate = DateTime.UtcNow.AddDays(2); // Overlaps with existing
        var checkOutDate = DateTime.UtcNow.AddDays(4);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithNonOverlappingDates_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var checkInDate = DateTime.UtcNow.AddDays(4); // No overlap
        var checkOutDate = DateTime.UtcNow.AddDays(6);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithAdjacentDates_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var checkInDate = DateTime.UtcNow.AddDays(3); // Adjacent (same day as checkout)
        var checkOutDate = DateTime.UtcNow.AddDays(5);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var checkInDate = DateTime.UtcNow.AddDays(1);
        var checkOutDate = DateTime.UtcNow.AddDays(3);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var checkInDate = DateTime.UtcNow.AddDays(1);
        var checkOutDate = DateTime.UtcNow.AddDays(3);
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate, cancellationTokenSource.Token));
    }

    #endregion

    #region GetCurrentRoomGuestAsync Tests

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithCheckedInGuest_ReturnsGuest()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            SpecialPreferences = "Non-smoking",
            SpecialRequests = "Late checkout",
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(guest.Id, result.Value!.Id);
        Assert.Equal("John", result.Value.FirstName);
        Assert.Equal("Doe", result.Value.LastName);
        Assert.Equal(guest.Email, result.Value.Email);
        Assert.Equal("1234567890", result.Value.PhoneNumber);
        Assert.Equal("101", result.Value.RoomNumber);
        Assert.Equal(2, result.Value.GuestCount);
        Assert.Equal("Non-smoking", result.Value.SpecialPreferences);
        Assert.Equal("Late checkout", result.Value.SpecialRequests);
        Assert.Equal(GuestStatus.CheckedIn, result.Value.Status);
        Assert.True(result.Value.IsCheckedIn);
        Assert.Equal("1234", result.Value.CheckinPin);
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithNoGuest_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithCheckedOutGuest_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-2),
            CheckOutDate = DateTime.UtcNow.AddDays(-1),
            GuestCount = 2,
            Status = GuestStatus.CheckedOut,
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithSoftDeletedGuest_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithDifferentTenant_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var differentTenantId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = differentTenantId, // Different tenant
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId, cancellationTokenSource.Token));
    }

    #endregion

    #region Additional Edge Cases for IsRoomAvailableAsync

    [Fact]
    public async Task IsRoomAvailableAsync_WithNoShowGuest_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.NoShow, // NoShow status
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Room should be available for NoShow guest
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithCancelledGuest_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.Cancelled, // Cancelled status
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Room should be available for Cancelled guest
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithCheckedInStatusButNotCheckedInFlag_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = false, // Not checked in flag
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Room should be available because IsCheckedIn is false
    }

    [Fact]
    public async Task IsRoomAvailableAsync_WithCheckedInFlagButCheckedOutStatus_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-2),
            CheckOutDate = DateTime.UtcNow.AddDays(-1),
            GuestCount = 2,
            Status = GuestStatus.CheckedOut, // Checked out status
            IsCheckedIn = true, // But still marked as checked in (data inconsistency)
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Room should be available because Status is CheckedOut
    }

    #endregion

    #region Additional Edge Cases for IsRoomAvailableForDatesAsync

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithSameDayBooking_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var sameDay = DateTime.UtcNow.AddDays(1);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, sameDay, sameDay);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Same day booking should be available
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithExactCheckoutDate_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        // New booking starts exactly when existing guest checks out
        var checkInDate = DateTime.UtcNow.AddDays(3); // Same as existing checkout
        var checkOutDate = DateTime.UtcNow.AddDays(5);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Should be available - exact checkout date is OK
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithPastDates_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var pastDate = DateTime.UtcNow.AddDays(-5);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, pastDate, pastDate.AddDays(1));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Past dates should be available
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithNoShowGuest_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.NoShow, // NoShow status
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        var checkInDate = DateTime.UtcNow.AddDays(2); // Overlaps with NoShow guest
        var checkOutDate = DateTime.UtcNow.AddDays(4);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Should be available because guest is NoShow
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithCancelledGuest_ReturnsTrue()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.Cancelled, // Cancelled status
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        var checkInDate = DateTime.UtcNow.AddDays(2); // Overlaps with Cancelled guest
        var checkOutDate = DateTime.UtcNow.AddDays(4);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // Should be available because guest is Cancelled
    }

    [Fact]
    public async Task IsRoomAvailableForDatesAsync_WithMultipleGuestsDifferentStatuses_ReturnsFalse()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Add a checked-in guest
        var checkedInGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Add a cancelled guest (should not affect availability)
        var cancelledGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            PhoneNumber = "0987654321",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(1),
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 1,
            Status = GuestStatus.Cancelled,
            IsCheckedIn = false,
            CheckinPin = "5678",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(checkedInGuest);
        _testContext.Guests.Add(cancelledGuest);
        await _testContext.SaveChangesAsync();

        var checkInDate = DateTime.UtcNow.AddDays(2); // Overlaps with checked-in guest
        var checkOutDate = DateTime.UtcNow.AddDays(4);

        // Act
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value); // Should be false because of checked-in guest
    }

    #endregion

    #region Additional Edge Cases for GetCurrentRoomGuestAsync

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithNoShowGuest_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.NoShow, // NoShow status
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value); // Should return null for NoShow guest
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithCancelledGuest_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.Cancelled, // Cancelled status
            IsCheckedIn = false,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value); // Should return null for Cancelled guest
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithCheckedInStatusButNotCheckedInFlag_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = false, // Not checked in flag
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value); // Should return null because IsCheckedIn is false
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithCheckedInFlagButCheckedOutStatus_ReturnsNull()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-2),
            CheckOutDate = DateTime.UtcNow.AddDays(-1),
            GuestCount = 2,
            Status = GuestStatus.CheckedOut, // Checked out status
            IsCheckedIn = true, // But still marked as checked in (data inconsistency)
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value); // Should return null because Status is CheckedOut
    }

    [Fact]
    public async Task GetCurrentRoomGuestAsync_WithMultipleGuests_ReturnsFirstCheckedInGuest()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Add a checked-in guest
        var checkedInGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 2,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Add a cancelled guest (should not be returned)
        var cancelledGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            PhoneNumber = "0987654321",
            RoomNumber = "101",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1,
            Status = GuestStatus.Cancelled,
            IsCheckedIn = false,
            CheckinPin = "5678",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _testContext.Guests.Add(checkedInGuest);
        _testContext.Guests.Add(cancelledGuest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(checkedInGuest.Id, result.Value!.Id);
        Assert.Equal("John", result.Value.FirstName);
        Assert.Equal("Doe", result.Value.LastName);
    }

    #endregion
}
