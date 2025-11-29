using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.Application.Tests.Restaurant;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class RestaurantManagementServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly RestaurantManagementService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ISubscriptionService> _mockSubscriptionService;
    private readonly Mock<IAssetService> _mockAssetService;
    private readonly Mock<ILogger<RestaurantManagementService>> _mockLogger;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly Guid _testHotelId = Guid.NewGuid();

    public RestaurantManagementServiceTests(UnitTestDatabaseFixture databaseFixture)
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
        _mockSubscriptionService = new Mock<ISubscriptionService>();
        _mockAssetService = new Mock<IAssetService>();
        _mockLogger = new Mock<ILogger<RestaurantManagementService>>();

        // Setup current user context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Setup subscription service to return success by default
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        // Create service instance with real database context
        _service = new RestaurantManagementService(
            _testContext,
            _testContext,
            _mockCurrentUserContext.Object,
            _mockSubscriptionService.Object,
            _mockAssetService.Object,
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

    #region GetRestaurantsAsync Tests

    [Fact]
    public async Task GetRestaurantsAsync_WithValidHotelId_ReturnsSuccess()
    {
        // Arrange
        await SetupTestRestaurantAsync();

        // Act
        var result = await _service.GetRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1);
        // Name will be unique, so just verify it exists
        result.Value!.First().Name.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetRestaurantsAsync_WithNoRestaurants_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRestaurantsAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
        result.Error.Should().Contain("Restaurant services not available");
    }

    [Fact]
    public async Task GetRestaurantsAsync_WithSubscriptionServiceError_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Subscription service error"));

        // Act
        var result = await _service.GetRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region GetRestaurantAsync Tests

    [Fact]
    public async Task GetRestaurantAsync_WithValidIds_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();

        // Act
        var result = await _service.GetRestaurantAsync(_testHotelId, restaurant.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be(restaurant.Name);
    }

    [Fact]
    public async Task GetRestaurantAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Act
        var result = await _service.GetRestaurantAsync(_testHotelId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found");
    }

    [Fact]
    public async Task GetRestaurantAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        var wrongHotelId = Guid.NewGuid();

        // Act
        var result = await _service.GetRestaurantAsync(wrongHotelId, restaurant.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task GetRestaurantAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetRestaurantAsync(_testHotelId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region CreateRestaurantAsync Tests

    [Fact]
    public async Task CreateRestaurantAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var uniqueName = GenerateUniqueRestaurantName("New");
        var uniqueCode = GenerateUniqueRestaurantCode("NEW");
        var request = new CreateRestaurantRequest
        {
            Name = uniqueName,
            Code = uniqueCode,
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            SeatingCapacity = 50,
            DisplayOrder = 1
        };

        // Act
        var result = await _service.CreateRestaurantAsync(_testHotelId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be(uniqueName);
        result.Value!.Code.Should().Be(uniqueCode);
    }

    [Fact]
    public async Task CreateRestaurantAsync_WithDuplicateCode_ReturnsConflict()
    {
        // Arrange
        var duplicateCode = GenerateUniqueRestaurantCode("DUP");
        await SetupTestRestaurantAsync(code: duplicateCode);
        var request = new CreateRestaurantRequest
        {
            Name = GenerateUniqueRestaurantName("Another"),
            Code = duplicateCode, // Same code as existing restaurant
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            SeatingCapacity = 50,
            DisplayOrder = 1
        };

        // Act
        var result = await _service.CreateRestaurantAsync(_testHotelId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("CONFLICT");
        result.Error.Should().Contain($"Restaurant with code '{duplicateCode}' already exists");
    }

    [Fact]
    public async Task CreateRestaurantAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var duplicateName = GenerateUniqueRestaurantName("Duplicate");
        await SetupTestRestaurantAsync(name: duplicateName);
        var request = new CreateRestaurantRequest
        {
            Name = duplicateName, // Same name as existing restaurant
            Code = GenerateUniqueRestaurantCode("ANOTHER"),
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            SeatingCapacity = 50,
            DisplayOrder = 1
        };

        // Act
        var result = await _service.CreateRestaurantAsync(_testHotelId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("CONFLICT");
        result.Error.Should().Contain($"Restaurant with name '{duplicateName}' already exists");
    }

    [Fact]
    public async Task CreateRestaurantAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        var uniqueName = GenerateUniqueRestaurantName("New");
        var uniqueCode = GenerateUniqueRestaurantCode("NEW");
        var request = new CreateRestaurantRequest
        {
            Name = uniqueName,
            Code = uniqueCode,
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            SeatingCapacity = 50,
            DisplayOrder = 1
        };

        // Act
        var result = await _service.CreateRestaurantAsync(_testHotelId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region UpdateRestaurantAsync Tests

    [Fact]
    public async Task UpdateRestaurantAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        var uniqueName = GenerateUniqueRestaurantName("Updated");
        var uniqueCode = GenerateUniqueRestaurantCode("UPDATED");
        var request = new UpdateRestaurantRequest
        {
            Name = uniqueName,
            Code = uniqueCode,
            Type = RestaurantType.Specialty,
            CuisineType = CuisineType.Italian,
            SeatingCapacity = 75,
            DisplayOrder = 2
        };

        // Act
        var result = await _service.UpdateRestaurantAsync(_testHotelId, restaurant.Id, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be(request.Name);
        result.Value!.Code.Should().Be(request.Code);
    }

    [Fact]
    public async Task UpdateRestaurantAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Arrange
        var uniqueName = GenerateUniqueRestaurantName("Updated");
        var uniqueCode = GenerateUniqueRestaurantCode("UPDATED");
        var request = new UpdateRestaurantRequest
        {
            Name = uniqueName,
            Code = uniqueCode,
            Type = RestaurantType.Specialty,
            CuisineType = CuisineType.Italian,
            SeatingCapacity = 75,
            DisplayOrder = 2
        };

        // Act
        var result = await _service.UpdateRestaurantAsync(_testHotelId, Guid.NewGuid(), request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found");
    }

    [Fact]
    public async Task UpdateRestaurantAsync_WithConflictingCode_ReturnsConflict()
    {
        // Arrange
        var duplicateCode = GenerateUniqueRestaurantCode("DUP");
        var restaurant1 = await SetupTestRestaurantAsync(code: duplicateCode);
        var restaurant2 = await SetupTestRestaurantAsync(name: GenerateUniqueRestaurantName("Second"), code: GenerateUniqueRestaurantCode("SECOND"));

        var request = new UpdateRestaurantRequest
        {
            Name = GenerateUniqueRestaurantName("Updated"),
            Code = duplicateCode, // Same code as first restaurant
            Type = RestaurantType.Specialty,
            CuisineType = CuisineType.Italian,
            SeatingCapacity = 75,
            DisplayOrder = 2
        };

        // Act
        var result = await _service.UpdateRestaurantAsync(_testHotelId, restaurant2.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("CONFLICT");
        result.Error.Should().Contain($"Another restaurant with code '{duplicateCode}' already exists");
    }

    [Fact]
    public async Task UpdateRestaurantAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        var uniqueName = GenerateUniqueRestaurantName("Updated");
        var uniqueCode = GenerateUniqueRestaurantCode("UPDATED");
        var request = new UpdateRestaurantRequest
        {
            Name = uniqueName,
            Code = uniqueCode,
            Type = RestaurantType.Specialty,
            CuisineType = CuisineType.Italian,
            SeatingCapacity = 75,
            DisplayOrder = 2
        };

        // Act
        var result = await _service.UpdateRestaurantAsync(_testHotelId, Guid.NewGuid(), request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region SetRestaurantActiveStatusAsync Tests

    [Fact]
    public async Task SetRestaurantActiveStatusAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();

        // Act
        var result = await _service.SetRestaurantActiveStatusAsync(_testHotelId, restaurant.Id, false);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Verify the restaurant was updated
        var updatedRestaurant = await _testContext.Restaurants.FindAsync(restaurant.Id);
        updatedRestaurant!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task SetRestaurantActiveStatusAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Act
        var result = await _service.SetRestaurantActiveStatusAsync(_testHotelId, Guid.NewGuid(), false);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found");
    }

    [Fact]
    public async Task SetRestaurantActiveStatusAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.SetRestaurantActiveStatusAsync(_testHotelId, Guid.NewGuid(), false);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    [Fact]
    public async Task SetRestaurantActiveStatusAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        var wrongHotelId = Guid.NewGuid();

        // Act
        var result = await _service.SetRestaurantActiveStatusAsync(wrongHotelId, restaurant.Id, false);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    #endregion

    #region DeleteRestaurantAsync Tests

    [Fact]
    public async Task DeleteRestaurantAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();

        // Act
        var result = await _service.DeleteRestaurantAsync(_testHotelId, restaurant.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Verify the restaurant was soft deleted
        var deletedRestaurant = await _testContext.Restaurants.FindAsync(restaurant.Id);
        deletedRestaurant!.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task DeleteRestaurantAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Act
        var result = await _service.DeleteRestaurantAsync(_testHotelId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found");
    }

    [Fact]
    public async Task DeleteRestaurantAsync_WithActiveOrders_ReturnsBadRequest()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        await SetupTestOrderAsync(restaurant.Id, OrderStatus.Pending);

        // Act
        var result = await _service.DeleteRestaurantAsync(_testHotelId, restaurant.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Cannot delete restaurant with active orders");
    }

    [Fact]
    public async Task DeleteRestaurantAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.DeleteRestaurantAsync(_testHotelId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region GetOpenRestaurantsAsync Tests

    [Fact]
    public async Task GetOpenRestaurantsAsync_WithOpenRestaurants_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = true;
        restaurant.OpeningTime = TimeOnly.FromDateTime(DateTime.Now.AddHours(-1));
        restaurant.ClosingTime = TimeOnly.FromDateTime(DateTime.Now.AddHours(1));
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetOpenRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetOpenRestaurantsAsync_WithClosedRestaurants_ReturnsEmptyList()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = true;
        restaurant.OpeningTime = TimeOnly.FromDateTime(DateTime.Now.AddHours(1));
        restaurant.ClosingTime = TimeOnly.FromDateTime(DateTime.Now.AddHours(2));
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetOpenRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOpenRestaurantsAsync_WithInactiveRestaurants_ReturnsEmptyList()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = false;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetOpenRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOpenRestaurantsAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetOpenRestaurantsAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region GetRestaurantsByCuisineAsync Tests

    [Fact]
    public async Task GetRestaurantsByCuisineAsync_WithMatchingCuisine_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.CuisineType = CuisineType.Italian;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetRestaurantsByCuisineAsync(_testHotelId, CuisineType.Italian);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().CuisineType.Should().Be(CuisineType.Italian);
    }

    [Fact]
    public async Task GetRestaurantsByCuisineAsync_WithNoMatchingCuisine_ReturnsEmptyList()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.CuisineType = CuisineType.Italian;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetRestaurantsByCuisineAsync(_testHotelId, CuisineType.Chinese);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRestaurantsByCuisineAsync_WithInactiveRestaurants_ReturnsEmptyList()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.CuisineType = CuisineType.Italian;
        restaurant.IsActive = false;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetRestaurantsByCuisineAsync(_testHotelId, CuisineType.Italian);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRestaurantsByCuisineAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetRestaurantsByCuisineAsync(_testHotelId, CuisineType.Italian);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region GetActiveRestaurantsForGuestAsync Tests

    [Fact]
    public async Task GetActiveRestaurantsForGuestAsync_WithActiveRestaurants_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = true;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetActiveRestaurantsForGuestAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().RestaurantId.Should().Be(restaurant.Id);
    }

    [Fact]
    public async Task GetActiveRestaurantsForGuestAsync_WithInactiveRestaurants_ReturnsEmptyList()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = false;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetActiveRestaurantsForGuestAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetActiveRestaurantsForGuestAsync_WithNoRestaurants_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetActiveRestaurantsForGuestAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetActiveRestaurantsForGuestAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetActiveRestaurantsForGuestAsync(_testHotelId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region GetRestaurantForGuestAsync Tests

    [Fact]
    public async Task GetRestaurantForGuestAsync_WithValidActiveRestaurant_ReturnsSuccess()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = true;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetRestaurantForGuestAsync(_testHotelId, restaurant.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.RestaurantId.Should().Be(restaurant.Id);
        result.Value!.Name.Should().Be(restaurant.Name);
    }

    [Fact]
    public async Task GetRestaurantForGuestAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Act
        var result = await _service.GetRestaurantForGuestAsync(_testHotelId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found or inactive");
    }

    [Fact]
    public async Task GetRestaurantForGuestAsync_WithInactiveRestaurant_ReturnsNotFound()
    {
        // Arrange
        var restaurant = await SetupTestRestaurantAsync();
        restaurant.IsActive = false;
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetRestaurantForGuestAsync(_testHotelId, restaurant.Id);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found or inactive");
    }

    [Fact]
    public async Task GetRestaurantForGuestAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetRestaurantForGuestAsync(_testHotelId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
    }

    #endregion

    #region Helper Methods

    private async Task SeedTestDatabaseAsync()
    {
        // No specific seeding needed for restaurant tests
        await _testContext.SaveChangesAsync();
    }

    /// <summary>
    /// Generates a unique restaurant code for testing.
    /// </summary>
    private string GenerateUniqueRestaurantCode(string? prefix = null)
    {
        return $"{prefix ?? "REST"}-{Guid.NewGuid():N}";
    }

    /// <summary>
    /// Generates a unique restaurant name for testing.
    /// </summary>
    private string GenerateUniqueRestaurantName(string? prefix = null)
    {
        return $"{prefix ?? "Test Restaurant"} {Guid.NewGuid():N}";
    }

    private async Task<Domain.Restaurant.Entities.Restaurant> SetupTestRestaurantAsync(string? name = null, string? code = null)
    {
        var restaurantName = name ?? GenerateUniqueRestaurantName();
        var restaurantCode = code ?? GenerateUniqueRestaurantCode();
        
        var restaurant = new Domain.Restaurant.Entities.Restaurant
        {
            Id = Guid.NewGuid(),
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            Name = restaurantName,
            Code = restaurantCode,
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            SeatingCapacity = 50,
            DisplayOrder = 1,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.Restaurants.Add(restaurant);
        await _testContext.SaveChangesAsync();
        return restaurant;
    }

    private async Task<Domain.Restaurant.Entities.RestaurantOrder> SetupTestOrderAsync(Guid restaurantId, OrderStatus status)
    {
        var order = new Domain.Restaurant.Entities.RestaurantOrder
        {
            Id = Guid.NewGuid(),
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            RestaurantId = restaurantId,
            MenuId = Guid.NewGuid(),
            OrderType = OrderType.RoomService,
            Status = status,
            Priority = 0,
            TotalAmount = 25.50m,
            CurrencyCode = "USD",
            PlacedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();
        return order;
    }

    #endregion
}
