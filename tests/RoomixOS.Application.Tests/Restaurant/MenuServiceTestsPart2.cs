using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Tests.Restaurant.Helpers;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.TestHelpers.Fixtures;
using Xunit;

namespace RoomixOS.Application.Tests.Restaurant;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class MenuServiceTestsPart2 : IClassFixture<UnitTestDatabaseFixture>, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RestaurantTestContext _testContext;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ISubscriptionService> _mockSubscriptionService;
    private readonly Mock<IAssetService> _mockAssetService;
    private readonly Mock<ILogger<MenuService>> _mockLogger;
    private readonly MenuService _menuService;

    public MenuServiceTestsPart2(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        
        var options = new DbContextOptionsBuilder<RestaurantTestContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;

        _testContext = new RestaurantTestContext(options);
        _mockCurrentUserContext = new Mock<ICurrentUserContext>();
        _mockSubscriptionService = new Mock<ISubscriptionService>();
        _mockAssetService = new Mock<IAssetService>();
        _mockLogger = new Mock<ILogger<MenuService>>();

        // Setup default mocks
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(Guid.NewGuid());
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(Guid.NewGuid());
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        _menuService = new MenuService(
            _testContext,
            _testContext,
            _mockCurrentUserContext.Object,
            _mockSubscriptionService.Object,
            _mockAssetService.Object,
            _mockLogger.Object);
    }

    public void Dispose()
    {
        _testContext.Dispose();
    }

    private async Task<(Guid hotelId, Guid restaurantId)> SetupTestDataAsync()
    {
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var tenantId = _mockCurrentUserContext.Object.TenantId;

        var restaurant = new RoomixOS.Domain.Restaurant.Entities.Restaurant
        {
            Id = restaurantId,
            TenantId = tenantId,
            HotelId = hotelId,
            Name = "Test Restaurant",
            Code = "TEST",
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            IsActive = true,
            SeatingCapacity = 100,
            Location = "Ground Floor",
            ContactPhone = "+1234567890",
            ContactEmail = "test@restaurant.com",
            DisplayOrder = 1,
            AllowsRoomService = true,
            AcceptsReservations = true
        };

        _testContext.Restaurants.Add(restaurant);
        await _testContext.SaveChangesAsync();

        return (hotelId, restaurantId);
    }

    #region UpdateItemAsync Tests

    [Fact]
    public async Task UpdateItemAsync_WithValidRequest_ReturnsUpdatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = categoryId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Old Item Name",
            Description = "Old description",
            BasePrice = 2.50m,
            RoomServicePrice = 3.50m,
            IsAvailable = false,
            IsFeatured = false,
            IsSpicy = false,
            SpicyLevel = 0,
            PreparationTimeMinutes = 3,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "New Item Name",
            Description = "New description",
            Ingredients = "New ingredients",
            BasePrice = 4.50m,
            RoomServicePrice = 5.50m,
            IsAvailable = true,
            IsFeatured = true,
            IsSpicy = true,
            SpicyLevel = 3,
            PreparationTimeMinutes = 7,
            DisplayOrder = 5,
            DietaryRestrictions = "Vegetarian",
            Allergens = "Dairy"
        };

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("New Item Name", result.Value.Name);
        Assert.Equal("New description", result.Value.Description);
        Assert.Equal("New ingredients", result.Value.Ingredients);
        Assert.Equal(4.50m, result.Value.BasePrice);
        Assert.Equal(5.50m, result.Value.RoomServicePrice);
        Assert.True(result.Value.IsAvailable);
        Assert.True(result.Value.IsFeatured);
        Assert.True(result.Value.IsSpicy);
        Assert.Equal(3, result.Value.SpicyLevel);
        Assert.Equal(7, result.Value.PreparationTimeMinutes);
        Assert.Equal(5, result.Value.DisplayOrder);
        Assert.Equal("Vegetarian", result.Value.DietaryRestrictions);
        Assert.Equal("Dairy", result.Value.Allergens);
    }

    [Fact]
    public async Task UpdateItemAsync_WithNonExistentItem_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = Guid.NewGuid(),
            Name = "Updated Item",
            BasePrice = 3.50m,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    [Fact]
    public async Task UpdateItemAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = Guid.NewGuid(),
            Name = "Updated Item",
            BasePrice = 3.50m,
            DisplayOrder = 1
        };
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task UpdateItemAsync_WithMinimalRequest_ReturnsUpdatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = categoryId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Original Item",
            Description = "Original description",
            BasePrice = 2.50m,
            RoomServicePrice = 3.50m,
            IsAvailable = true,
            IsFeatured = true,
            IsSpicy = true,
            SpicyLevel = 2,
            PreparationTimeMinutes = 5,
            DisplayOrder = 1,
            DietaryRestrictions = "Original",
            Allergens = "Original"
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Minimal Update",
            BasePrice = 0m,
            DisplayOrder = 0
        };

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Minimal Update", result.Value.Name);
        Assert.Equal(0m, result.Value.BasePrice);
        Assert.Equal(0, result.Value.DisplayOrder);
        Assert.True(result.Value.IsAvailable); // Default value
        Assert.False(result.Value.IsFeatured); // Default value
        Assert.False(result.Value.IsSpicy); // Default value
        Assert.Equal(0, result.Value.SpicyLevel); // Default value
        Assert.Equal(0, result.Value.PreparationTimeMinutes); // Default value
        Assert.Equal(0m, result.Value.RoomServicePrice); // Default value
        Assert.Null(result.Value.Description); // Should be cleared
        Assert.Null(result.Value.Ingredients); // Should be cleared
        Assert.Null(result.Value.DietaryRestrictions); // Should be cleared
        Assert.Null(result.Value.Allergens); // Should be cleared
    }

    [Fact]
    public async Task UpdateItemAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = Guid.NewGuid(),
            Name = "Updated Item",
            BasePrice = 3.50m,
            DisplayOrder = 1
        };
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request, cts.Token));
    }

    [Fact]
    public async Task UpdateItemAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = categoryId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Coffee",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Updated Item",
            BasePrice = 4.50m,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId2, restaurantId, menuId, itemId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task UpdateItemAsync_WithDeletedItem_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = categoryId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Deleted Item",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Updated Item",
            BasePrice = 4.50m,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    [Fact]
    public async Task UpdateItemAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Other Tenant Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = categoryId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Other Tenant Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Other Tenant Item",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Updated Item",
            BasePrice = 4.50m,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.UpdateItemAsync(hotelId, restaurantId, menuId, itemId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    #endregion

    #region SetItemAvailabilityAsync Tests

    [Fact]
    public async Task SetItemAvailabilityAsync_WithValidItem_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            MenuCategoryId = category.Id,
            Name = "Coffee",
            BasePrice = 3.50m,
            IsAvailable = false,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true);

        // Assert
        Assert.True(result.IsSuccess);
        var updatedItem = await _testContext.MenuItems.FindAsync(itemId);
        Assert.NotNull(updatedItem);
        Assert.True(updatedItem.IsAvailable);
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithNonExistentItem_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true, cts.Token));
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithSameAvailability_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            MenuCategoryId = category.Id,
            Name = "Coffee",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true);

        // Assert
        Assert.True(result.IsSuccess);
        var updatedItem = await _testContext.MenuItems.FindAsync(itemId);
        Assert.NotNull(updatedItem);
        Assert.True(updatedItem.IsAvailable);
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            MenuCategoryId = category.Id,
            Name = "Coffee",
            BasePrice = 3.50m,
            IsAvailable = false,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId2, restaurantId, menuId, itemId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithDeletedItem_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            MenuCategoryId = category.Id,
            Name = "Deleted Item",
            BasePrice = 3.50m,
            IsAvailable = false,
            DisplayOrder = 1,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    [Fact]
    public async Task SetItemAvailabilityAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Other Tenant Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            Name = "Other Tenant Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            MenuCategoryId = category.Id,
            Name = "Other Tenant Item",
            BasePrice = 3.50m,
            IsAvailable = false,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetItemAvailabilityAsync(hotelId, restaurantId, menuId, itemId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    #endregion

    #region RemoveItemAsync Tests

    [Fact]
    public async Task RemoveItemAsync_WithValidItem_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = category.Id,
            Name = "Coffee",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId);

        // Assert
        Assert.True(result.IsSuccess);
        var updatedItem = await _testContext.MenuItems.FindAsync(itemId);
        Assert.NotNull(updatedItem);
        Assert.NotNull(updatedItem.DeletedAt);
        Assert.Equal(_mockCurrentUserContext.Object.UserId, updatedItem.DeletedBy);
    }

    [Fact]
    public async Task RemoveItemAsync_WithNonExistentItem_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();

        // Act
        var result = await _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    [Fact]
    public async Task RemoveItemAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task RemoveItemAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId, cts.Token));
    }

    [Fact]
    public async Task RemoveItemAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = category.Id,
            Name = "Coffee",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveItemAsync(hotelId2, restaurantId, menuId, itemId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task RemoveItemAsync_WithDeletedItem_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Beverages",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = category.Id,
            Name = "Deleted Item",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    [Fact]
    public async Task RemoveItemAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Other Tenant Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var category = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Other Tenant Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        var item = new MenuItem
        {
            Id = itemId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = category.Id,
            Name = "Other Tenant Item",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.Add(item);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveItemAsync(hotelId, restaurantId, menuId, itemId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Item not found", result.Error);
    }

    #endregion
}
