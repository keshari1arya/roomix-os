using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.UserPreferences;
using RoomixOS.Application.Auth.UserPreferences.Request;
using RoomixOS.Application.Auth.UserPreferences.Response;
using RoomixOS.Application.Common;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;
using RoomixOS.Tests.Helpers.Builders;

namespace RoomixOS.Application.Tests.Auth.UserPreferences;

/// <summary>
/// Unit tests for UserPreferencesService
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class UserPreferencesServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly UserPreferencesService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<IHotelService> _mockHotelService;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly Guid _testHotelId = Guid.NewGuid();

    public UserPreferencesServiceTests(UnitTestDatabaseFixture databaseFixture)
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
        _mockHotelService = new Mock<IHotelService>();

        // Setup current user context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Create service instance with real database context
        _service = new UserPreferencesService(
            _testContext,
            _testContext,
            _mockCurrentUserContext.Object,
            _mockHotelService.Object);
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

    #region GetUserPreferencesAsync Tests

    [Fact]
    public async Task GetUserPreferencesAsync_WithExistingPreferences_ReturnsSuccess()
    {
        // Arrange
        await SetupTestUserPreferencesAsync();

        // Setup mock to return failure for the hotel (since we're not setting up a hotel)
        _mockHotelService.Setup(x => x.GetHotelAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.NotFound("Hotel not found"));

        // Act
        var result = await _service.GetUserPreferencesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.UserId.Should().Be(_testUserId);
        result.Value.Language.Should().Be(UserPreferencesLanguagesConst.Default);
        result.Value.Theme.Should().Be(UserPreferencesThemesConst.Default);
        result.Value.DefaultHotelName.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task GetUserPreferencesAsync_WithNoPreferences_CreatesDefaultPreferences()
    {
        // Act
        var result = await _service.GetUserPreferencesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.UserId.Should().Be(_testUserId);
        result.Value.Language.Should().Be(UserPreferencesLanguagesConst.Default);
        result.Value.Theme.Should().Be(UserPreferencesThemesConst.Default);
        result.Value.DefaultHotelId.Should().BeNull();

        // Verify preferences were created in database
        var preferences = await _testContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == _testUserId);
        preferences.Should().NotBeNull();
    }

    [Fact]
    public async Task GetUserPreferencesAsync_WithDefaultHotel_IncludesHotelName()
    {
        // Arrange
        await SetupTestUserPreferencesAsync();
        await SetupTestHotelAsync();

        // Act
        var result = await _service.GetUserPreferencesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelId.Should().Be(_testHotelId);
        result.Value.DefaultHotelName.Should().Be("Test Hotel");
    }

    [Fact]
    public async Task GetUserPreferencesAsync_WithNonExistentHotel_ReturnsEmptyHotelName()
    {
        // Arrange
        var nonExistentHotelId = Guid.NewGuid();
        var preferences = new UserPreferenceBuilder()
            .WithUserId(_testUserId)
            .WithTenantId(_testTenantId)
            .WithDefaultHotelId(nonExistentHotelId) // Non-existent hotel
            .Build();
        _testContext.UserPreferences.Add(preferences);
        await _testContext.SaveChangesAsync();

        // Setup mock to return failure for non-existent hotel
        _mockHotelService.Setup(x => x.GetHotelAsync(nonExistentHotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.NotFound("Hotel not found"));

        // Act
        var result = await _service.GetUserPreferencesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelName.Should().BeNullOrEmpty();
    }

    #endregion

    #region UpdateUserPreferencesAsync Tests

    [Fact]
    public async Task UpdateUserPreferencesAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        await SetupTestHotelAsync();
        var request = new UpdateUserPreferencesRequest
        {
            DefaultHotelId = _testHotelId,
            Language = "es",
            Theme = "dark"
        };

        // Act
        var result = await _service.UpdateUserPreferencesAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelId.Should().Be(_testHotelId);
        result.Value.Language.Should().Be("es");
        result.Value.Theme.Should().Be("dark");
        result.Value.DefaultHotelName.Should().Be("Test Hotel");
    }

    [Fact]
    public async Task UpdateUserPreferencesAsync_WithNonExistentHotel_ReturnsFailure()
    {
        // Arrange
        var nonExistentHotelId = Guid.NewGuid();
        var request = new UpdateUserPreferencesRequest
        {
            DefaultHotelId = nonExistentHotelId, // Non-existent hotel
            Language = "es",
            Theme = "dark"
        };

        // Setup mock to return failure for non-existent hotel
        _mockHotelService.Setup(x => x.GetHotelAsync(nonExistentHotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.NotFound("Hotel not found"));

        // Act
        var result = await _service.UpdateUserPreferencesAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Hotel not found");
    }

    [Fact]
    public async Task UpdateUserPreferencesAsync_WithExistingPreferences_UpdatesPreferences()
    {
        // Arrange
        await SetupTestUserPreferencesAsync();
        await SetupTestHotelAsync();
        var request = new UpdateUserPreferencesRequest
        {
            DefaultHotelId = _testHotelId,
            Language = "fr",
            Theme = "light"
        };

        // Act
        var result = await _service.UpdateUserPreferencesAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Language.Should().Be("fr");
        result.Value.Theme.Should().Be("light");

        // Verify preferences were updated in database
        var preferences = await _testContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == _testUserId);
        preferences.Should().NotBeNull();
        preferences!.Language.Should().Be("fr");
        preferences.Theme.Should().Be("light");
    }

    [Fact]
    public async Task UpdateUserPreferencesAsync_WithNullHotelId_ReturnsSuccess()
    {
        // Arrange
        var request = new UpdateUserPreferencesRequest
        {
            DefaultHotelId = null,
            Language = "en",
            Theme = "light"
        };

        // Act
        var result = await _service.UpdateUserPreferencesAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelId.Should().BeNull();
        result.Value.DefaultHotelName.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateUserPreferencesAsync_WithHotelServiceFailure_ReturnsFailure()
    {
        // Arrange
        _mockHotelService.Setup(x => x.GetHotelAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.Failure("Database error"));

        var request = new UpdateUserPreferencesRequest
        {
            DefaultHotelId = _testHotelId,
            Language = "en",
            Theme = "light"
        };

        // Act
        var result = await _service.UpdateUserPreferencesAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Hotel not found");
    }

    #endregion

    #region SetDefaultHotelIdAsync Tests

    [Fact]
    public async Task SetDefaultHotelIdAsync_WithValidHotel_ReturnsSuccess()
    {
        // Arrange
        await SetupTestHotelAsync();
        var request = new SetDefaultHotelIdRequest
        {
            DefaultHotelId = _testHotelId
        };

        // Act
        var result = await _service.SetDefaultHotelIdAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelId.Should().Be(_testHotelId);
        result.Value.DefaultHotelName.Should().Be("Test Hotel");
    }

    [Fact]
    public async Task SetDefaultHotelIdAsync_WithNonExistentHotel_ReturnsFailure()
    {
        // Arrange
        var nonExistentHotelId = Guid.NewGuid();
        var request = new SetDefaultHotelIdRequest
        {
            DefaultHotelId = nonExistentHotelId // Non-existent hotel
        };

        // Setup mock to return failure for non-existent hotel
        _mockHotelService.Setup(x => x.GetHotelAsync(nonExistentHotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.NotFound("Hotel not found"));

        // Act
        var result = await _service.SetDefaultHotelIdAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Hotel not found");
    }

    [Fact]
    public async Task SetDefaultHotelIdAsync_WithExistingPreferences_UpdatesPreferences()
    {
        // Arrange
        await SetupTestUserPreferencesAsync();
        await SetupTestHotelAsync();
        var request = new SetDefaultHotelIdRequest
        {
            DefaultHotelId = _testHotelId
        };

        // Act
        var result = await _service.SetDefaultHotelIdAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelId.Should().Be(_testHotelId);

        // Verify preferences were updated in database
        var preferences = await _testContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == _testUserId);
        preferences.Should().NotBeNull();
        preferences!.DefaultHotelId.Should().Be(_testHotelId);
    }

    [Fact]
    public async Task SetDefaultHotelIdAsync_WithNoExistingPreferences_CreatesNewPreferences()
    {
        // Arrange
        await SetupTestHotelAsync();
        var request = new SetDefaultHotelIdRequest
        {
            DefaultHotelId = _testHotelId
        };

        // Act
        var result = await _service.SetDefaultHotelIdAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DefaultHotelId.Should().Be(_testHotelId);
        result.Value.Language.Should().Be(UserPreferencesLanguagesConst.Default);
        result.Value.Theme.Should().Be(UserPreferencesThemesConst.Default);

        // Verify preferences were created in database
        var preferences = await _testContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == _testUserId);
        preferences.Should().NotBeNull();
        preferences!.DefaultHotelId.Should().Be(_testHotelId);
    }

    [Fact]
    public async Task SetDefaultHotelIdAsync_WithHotelServiceFailure_ReturnsFailure()
    {
        // Arrange
        _mockHotelService.Setup(x => x.GetHotelAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.Failure("Database error"));

        var request = new SetDefaultHotelIdRequest
        {
            DefaultHotelId = _testHotelId
        };

        // Act
        var result = await _service.SetDefaultHotelIdAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Hotel not found");
    }

    #endregion

    #region Helper Methods

    private async Task SeedTestDatabaseAsync()
    {
        // No specific seeding needed for UserPreferencesService tests
        await _testContext.SaveChangesAsync();
    }

    private async Task<UserPreference> SetupTestUserPreferencesAsync()
    {
        var preferences = new UserPreferenceBuilder()
            .WithUserId(_testUserId)
            .WithTenantId(_testTenantId)
            .WithDefaultHotelId(_testHotelId)
            .WithLanguage(UserPreferencesLanguagesConst.Default)
            .WithTheme(UserPreferencesThemesConst.Default)
            .Build();

        _testContext.UserPreferences.Add(preferences);
        await _testContext.SaveChangesAsync();

        return preferences;
    }

    private async Task SetupTestHotelAsync()
    {
        var hotel = new HotelBuilder()
            .WithId(_testHotelId)
            .WithTenantId(_testTenantId)
            .WithName("Test Hotel")
            .Build();

        _testContext.Hotels.Add(hotel);
        await _testContext.SaveChangesAsync();

        // Setup mock to return the hotel
        _mockHotelService.Setup(x => x.GetHotelAsync(_testHotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.Success(new HotelResponse
            {
                Id = _testHotelId,
                Name = "Test Hotel",
                TenantId = _testTenantId,
                Code = "TEST",
                Type = HotelType.Hotel,
                TypeName = "Hotel",
                StarRating = 4,
                Status = HotelStatus.Active,
                StatusName = "Active",
                IsActive = true,
                FullAddress = "123 Test Street, Test City, Test State 12345, Test Country",
                AddressLine1 = "123 Test Street",
                City = "Test City",
                State = "Test State",
                Country = "Test Country",
                PostalCode = "12345",
                Phone = "+1234567890",
                Email = "test@hotel.com",
                CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
                CheckInTimeFormatted = "3:00 PM",
                CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
                CheckOutTimeFormatted = "11:00 AM",
                Currency = "USD",
                TimeZone = "UTC",
                Services = ServiceDepartments.None,
                ServicesList = new List<string>(),
                CreatedAt = DateTime.UtcNow
            }));
    }

    #endregion
}
