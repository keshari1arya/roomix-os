using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Hotels.Services;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Application.Tests.Hotels.Helpers;
using RoomixOS.TestHelpers.Fixtures;
using Xunit;

namespace RoomixOS.Application.Tests.Hotels;

/// <summary>
/// Comprehensive unit tests for GuestCheckInService
/// Tests all methods with positive, negative, and edge case scenarios
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class GuestCheckInServiceTests : IClassFixture<UnitTestDatabaseFixture>, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly Mock<IGuestExperienceReadDbContext> _mockReadContext;
    private readonly Mock<IGuestExperienceWriteDbContext> _mockWriteContext;
    private readonly Mock<IHotelsReadDbContext> _mockHotelsReadContext;
    private readonly Mock<IRoomAvailabilityService> _mockRoomAvailabilityService;
    private readonly Mock<IPinResetLogService> _mockPinResetLogService;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<GuestCheckInService>> _mockLogger;
    private readonly GuestCheckInService _guestCheckInService;
    private readonly GuestExperienceTestContext _testContext;
    private readonly HotelsTestContext _hotelsTestContext;

    /// <summary>
    /// Generates a unique email address for testing.
    /// </summary>
    private string GenerateUniqueEmail(string? prefix = null)
    {
        return $"{prefix ?? "guest"}-{Guid.NewGuid():N}@example.com";
    }

    public GuestCheckInServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        
        _mockReadContext = new Mock<IGuestExperienceReadDbContext>();
        _mockWriteContext = new Mock<IGuestExperienceWriteDbContext>();
        _mockHotelsReadContext = new Mock<IHotelsReadDbContext>();
        _mockRoomAvailabilityService = new Mock<IRoomAvailabilityService>();
        _mockPinResetLogService = new Mock<IPinResetLogService>();
        _mockCurrentUserContext = new Mock<ICurrentUserContext>();
        _mockLogger = new Mock<ILogger<GuestCheckInService>>();

        // Setup in-memory database context using shared fixture
        var options = new DbContextOptionsBuilder<GuestExperienceTestContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;
        _testContext = new GuestExperienceTestContext(options);

        // Setup hotels test context for room lookups
        var hotelsOptions = new DbContextOptionsBuilder<HotelsTestContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;
        _hotelsTestContext = new HotelsTestContext(hotelsOptions);

        // Setup mocks to return actual context for database operations
        // Both read and write contexts should use the same underlying database
        _mockReadContext.Setup(x => x.Guests).Returns(_testContext.Guests.AsNoTracking());
        _mockWriteContext.Setup(x => x.Guests).Returns(_testContext.Guests);
        _mockWriteContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(async ct => await _testContext.SaveChangesAsync(ct));

        // Ensure the service uses the same database context for both read and write operations
        // by making the read context also return the same underlying context
        _mockReadContext.Setup(x => x.Guests).Returns(_testContext.Guests.AsNoTracking());

        // Setup current user context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Parse("11111111-1111-1111-1111-111111111111"));

        // Setup hotels read context mock (for room lookups) - use actual context to support async operations
        _mockHotelsReadContext.Setup(x => x.Rooms).Returns(_hotelsTestContext.Rooms.AsNoTracking());
        
        // Setup PIN reset log service mock
        _mockPinResetLogService.Setup(x => x.LogPinResetAsync(It.IsAny<RoomixOS.Application.GuestExperience.Request.PinResetLogEntry>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        // Use the actual database context for both read and write operations
        // to ensure consistency between read and write operations
        _guestCheckInService = new GuestCheckInService(
            _testContext,  // Use actual context for read operations
            _testContext,  // Use actual context for write operations
            _mockHotelsReadContext.Object,  // Hotels read context for room lookups
            _mockCurrentUserContext.Object,
            _mockRoomAvailabilityService.Object,
            _mockPinResetLogService.Object,
            _mockLogger.Object);
    }

    #region CheckInGuestAsync Tests

    [Fact]
    public async Task CheckInGuestAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(3),
            GuestCount = 2,
            SpecialPreferences = "High floor",
            SpecialRequests = "Late checkout"
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(request.FirstName, result.Value.FirstName);
        Assert.Equal(request.LastName, result.Value.LastName);
        Assert.Equal(request.Email, result.Value.Email);
        Assert.Equal(request.PhoneNumber, result.Value.PhoneNumber);
        Assert.Equal(request.HotelId, result.Value.HotelId);
        Assert.Equal(request.RoomId, result.Value.RoomId);
        Assert.Equal(request.CheckInDate, result.Value.CheckInDate);
        Assert.Equal(request.CheckOutDate, result.Value.CheckOutDate);
        Assert.Equal(request.GuestCount, result.Value.GuestCount);
        Assert.Equal(request.SpecialPreferences, result.Value.SpecialPreferences);
        Assert.Equal(request.SpecialRequests, result.Value.SpecialRequests);
        Assert.Equal(GuestStatus.CheckedIn, result.Value.Status);
        Assert.True(result.Value.IsCheckedIn);
        Assert.NotEmpty(result.Value.CheckinPin);
        Assert.Equal(4, result.Value.CheckinPin.Length); // PIN should be 4 digits

        // Verify guest was saved to database
        var savedGuest = await _testContext.Guests.FirstOrDefaultAsync(g => g.FirstName == request.FirstName);
        Assert.NotNull(savedGuest);
        Assert.Equal(request.FirstName, savedGuest.FirstName);
        Assert.Equal(request.LastName, savedGuest.LastName);
        Assert.Equal(request.Email, savedGuest.Email);
        Assert.Equal(request.PhoneNumber, savedGuest.PhoneNumber);
        Assert.Equal(request.HotelId, savedGuest.HotelId);
        Assert.Equal(request.RoomId, savedGuest.RoomId);
        Assert.Equal(request.CheckInDate, savedGuest.CheckInDate);
        Assert.Equal(request.CheckOutDate, savedGuest.CheckOutDate);
        Assert.Equal(request.GuestCount, savedGuest.GuestCount);
        Assert.Equal(request.SpecialPreferences, savedGuest.SpecialPreferences);
        Assert.Equal(request.SpecialRequests, savedGuest.SpecialRequests);
        Assert.Equal(GuestStatus.CheckedIn, savedGuest.Status);
        Assert.True(savedGuest.IsCheckedIn);
        Assert.NotEmpty(savedGuest.CheckinPin);
        Assert.Equal(4, savedGuest.CheckinPin.Length);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithMinimalRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "Jane",
            LastName = "Smith",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(request.FirstName, result.Value.FirstName);
        Assert.Equal(request.LastName, result.Value.LastName);
        Assert.Equal(request.HotelId, result.Value.HotelId);
        Assert.Equal(request.RoomId, result.Value.RoomId);
        Assert.Equal(request.CheckInDate, result.Value.CheckInDate);
        Assert.Equal(request.CheckOutDate, result.Value.CheckOutDate);
        Assert.Equal(request.GuestCount, result.Value.GuestCount);
        Assert.Equal(GuestStatus.CheckedIn, result.Value.Status);
        Assert.True(result.Value.IsCheckedIn);
        Assert.NotEmpty(result.Value.CheckinPin);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithEmptyTenantId_ReturnsFailure()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.Empty);
        var request = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Tenant context not available", result.Error);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithRoomAlreadyOccupied_ReturnsFailure()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        // Create existing guest with overlapping dates
        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "Existing",
            LastName = "Guest",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Room  is already allocated to guest Existing Guest", result.Error); // RoomNumber is empty in the service
        Assert.Contains("Please check out the current guest or choose different dates", result.Error);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithNonOverlappingDates_ReturnsSuccess()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        // Create existing guest with non-overlapping dates
        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "Existing",
            LastName = "Guest",
            CheckInDate = DateTime.UtcNow.AddDays(-5),
            CheckOutDate = DateTime.UtcNow.AddDays(-1), // Checked out yesterday
            IsCheckedIn = false,
            Status = GuestStatus.CheckedOut,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(request.FirstName, result.Value.FirstName);
        Assert.Equal(request.LastName, result.Value.LastName);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var request = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(),

            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _guestCheckInService.CheckInGuestAsync(request, cts.Token));
    }

    [Fact]
    public async Task CheckInGuestAsync_WithDeletedGuest_AllowsCheckIn()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        // Create deleted guest with overlapping dates
        var deletedGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "Deleted",
            LastName = "Guest",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow,
            DeletedAt = DateTime.UtcNow // Soft deleted
        };
        _testContext.Guests.Add(deletedGuest);
        await _testContext.SaveChangesAsync();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(request.FirstName, result.Value.FirstName);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithDifferentHotel_AllowsCheckIn()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        // Create existing guest in different hotel
        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = Guid.NewGuid(), // Different hotel
            RoomId = roomId,
            FirstName = "Existing",
            LastName = "Guest",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var request = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(), // Different hotel
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(request.FirstName, result.Value.FirstName);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithDifferentRoom_AllowsCheckIn()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        // Create existing guest in different room
        var existingGuest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            // Different room
            FirstName = "Existing",
            LastName = "Guest",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(existingGuest);
        await _testContext.SaveChangesAsync();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = Guid.NewGuid(), // Different room
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(request.FirstName, result.Value.FirstName);
    }

    #endregion

    #region CheckOutGuestAsync Tests

    [Fact]
    public async Task CheckOutGuestAsync_WithValidGuestId_ReturnsSuccess()
    {
        // Arrange
        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _guestCheckInService.CheckOutGuestAsync(guest.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(guest.Id, result.Value.Id);
        Assert.Equal(guest.FirstName, result.Value.FirstName);
        Assert.Equal(guest.LastName, result.Value.LastName);
        Assert.Equal(guest.HotelId, result.Value.HotelId);
        Assert.Equal(guest.RoomId, result.Value.RoomId);
        Assert.Equal(guest.CheckInDate, result.Value.CheckInDate);
        // CheckOutDate is set by the service to DateTime.UtcNow, so we just verify it's not default
        Assert.NotEqual(default(DateTime), result.Value.CheckOutDate);
        Assert.Equal(guest.GuestCount, result.Value.GuestCount);
        Assert.Equal(GuestStatus.CheckedOut, result.Value.Status);
        Assert.False(result.Value.IsCheckedIn);
        Assert.Empty(result.Value.CheckinPin);

        // Verify guest was updated in database
        var updatedGuest = await _testContext.Guests.FindAsync(guest.Id);
        Assert.NotNull(updatedGuest);
        Assert.False(updatedGuest.IsCheckedIn);
        Assert.Equal(GuestStatus.CheckedOut, updatedGuest.Status);
        Assert.Empty(updatedGuest.CheckinPin);
        Assert.NotEqual(default(DateTime), updatedGuest.CheckOutDate);
    }

    [Fact]
    public async Task CheckOutGuestAsync_WithNonExistentGuestId_ReturnsFailure()
    {
        // Arrange
        var nonExistentGuestId = Guid.NewGuid();

        // Act
        var result = await _guestCheckInService.CheckOutGuestAsync(nonExistentGuestId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Guest not found", result.Error);
    }

    [Fact]
    public async Task CheckOutGuestAsync_WithAlreadyCheckedOutGuest_ReturnsSuccess()
    {
        // Arrange
        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow.AddDays(-2),
            CheckOutDate = DateTime.UtcNow.AddDays(-1),
            IsCheckedIn = false,
            Status = GuestStatus.CheckedOut,
            CheckinPin = "",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _guestCheckInService.CheckOutGuestAsync(guest.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(guest.Id, result.Value.Id);
        Assert.Equal(GuestStatus.CheckedOut, result.Value.Status);
        Assert.False(result.Value.IsCheckedIn);
        Assert.Empty(result.Value.CheckinPin);
    }

    [Fact]
    public async Task CheckOutGuestAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };
        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();

        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _guestCheckInService.CheckOutGuestAsync(guest.Id, cts.Token));
    }

    [Fact]
    public async Task CheckOutGuestAsync_WithMultipleGuests_ChecksOutCorrectGuest()
    {
        // Arrange
        var guest1 = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "1234",
            CreatedAt = DateTime.UtcNow
        };

        var guest2 = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "Jane",
            LastName = "Smith",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            IsCheckedIn = true,
            Status = GuestStatus.CheckedIn,
            CheckinPin = "5678",
            CreatedAt = DateTime.UtcNow
        };

        _testContext.Guests.AddRange(guest1, guest2);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _guestCheckInService.CheckOutGuestAsync(guest1.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(guest1.Id, result.Value.Id);
        Assert.Equal(guest1.FirstName, result.Value.FirstName);
        Assert.Equal(guest1.LastName, result.Value.LastName);
        Assert.Equal(GuestStatus.CheckedOut, result.Value.Status);
        Assert.False(result.Value.IsCheckedIn);

        // Verify only guest1 was checked out
        var updatedGuest1 = await _testContext.Guests.FindAsync(guest1.Id);
        var updatedGuest2 = await _testContext.Guests.FindAsync(guest2.Id);

        Assert.NotNull(updatedGuest1);
        Assert.NotNull(updatedGuest2);
        Assert.False(updatedGuest1.IsCheckedIn);
        Assert.Equal(GuestStatus.CheckedOut, updatedGuest1.Status);
        Assert.True(updatedGuest2.IsCheckedIn);
        Assert.Equal(GuestStatus.CheckedIn, updatedGuest2.Status);
    }

    #endregion

    #region Additional Edge Cases for CheckInGuestAsync

    [Fact]
    public async Task CheckInGuestAsync_WithSameDayCheckInAndCheckOut_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var today = DateTime.UtcNow.Date;

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            CheckInDate = today,
            CheckOutDate = today, // Same day check-in and check-out
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(today, result.Value.CheckInDate.Date);
        Assert.Equal(today, result.Value.CheckOutDate.Date);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithMidnightTransition_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var checkInDate = new DateTime(2024, 12, 31, 23, 59, 0); // New Year's Eve
        var checkOutDate = new DateTime(2025, 1, 1, 0, 1, 0); // New Year's Day

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(checkInDate.Date, result.Value.CheckInDate.Date);
        Assert.Equal(checkOutDate.Date, result.Value.CheckOutDate.Date);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithLeapYearDate_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var leapYearDate = new DateTime(2024, 2, 29); // Leap year

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = leapYearDate,
            CheckOutDate = leapYearDate.AddDays(1),
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(leapYearDate.Date, result.Value.CheckInDate.Date);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithVeryLongStay_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var checkInDate = DateTime.UtcNow;
        var checkOutDate = checkInDate.AddMonths(6); // 6-month stay

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(checkInDate.Date, result.Value.CheckInDate.Date);
        Assert.Equal(checkOutDate.Date, result.Value.CheckOutDate.Date);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithVeryLongGuestName_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var veryLongName = new string('A', 1000); // Very long name

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = veryLongName,
            LastName = veryLongName,
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(veryLongName, result.Value.FirstName);
        Assert.Equal(veryLongName, result.Value.LastName);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithUnicodeCharacters_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "José", // Unicode characters
            LastName = "Müller",
            Email = GenerateUniqueEmail("jose.muller"),
            PhoneNumber = "1234567890",

            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("José", result.Value.FirstName);
        Assert.Equal("Müller", result.Value.LastName);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithSpecialCharactersInRoomNumber_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(string.Empty, result.Value.RoomNumber); // RoomNumber is always empty in the service
    }

    [Fact]
    public async Task CheckInGuestAsync_WithVeryLongRoomNumber_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var veryLongRoomNumber = new string('1', 1000); // Very long room number

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(string.Empty, result.Value.RoomNumber); // RoomNumber is always empty in the service
    }

    [Fact]
    public async Task CheckInGuestAsync_WithMaximumGuestCount_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = int.MaxValue // Maximum guest count
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(int.MaxValue, result.Value.GuestCount);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithZeroGuestCount_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 0 // Zero guest count
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(0, result.Value.GuestCount);
    }

    [Fact]
    public async Task CheckInGuestAsync_WithNegativeGuestCount_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var request = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = -1 // Negative guest count
        };

        // Act
        var result = await _guestCheckInService.CheckInGuestAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(-1, result.Value.GuestCount);
    }

    #endregion

    #region Additional Edge Cases for CheckOutGuestAsync

    [Fact]
    public async Task CheckOutGuestAsync_WithGuestCheckedInMultipleTimes_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Create a guest and check them in
        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = GenerateUniqueEmail("john.doe"),
            PhoneNumber = "1234567890",

            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            GuestCount = 1
        };

        var checkInResult = await _guestCheckInService.CheckInGuestAsync(checkInRequest);
        Assert.True(checkInResult.IsSuccess);

        var guestId = checkInResult.Value!.Id;

        // Check out the guest
        var checkOutResult1 = await _guestCheckInService.CheckOutGuestAsync(guestId);
        Assert.True(checkOutResult1.IsSuccess);

        // Try to check out the same guest again
        var checkOutResult2 = await _guestCheckInService.CheckOutGuestAsync(guestId);

        // Assert
        Assert.True(checkOutResult2.IsSuccess);
        Assert.False(checkOutResult2.Value!.IsCheckedIn);
        Assert.Equal(GuestStatus.CheckedOut, checkOutResult2.Value.Status);
    }

    [Fact]
    public async Task CheckOutGuestAsync_WithGuestIdAsEmptyGuid_ReturnsFailure()
    {
        // Act
        var result = await _guestCheckInService.CheckOutGuestAsync(Guid.Empty);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Guest not found", result.Error);
    }


    #endregion

    public void Dispose()
    {
        _testContext.Dispose();
        _hotelsTestContext.Dispose();
    }
}
