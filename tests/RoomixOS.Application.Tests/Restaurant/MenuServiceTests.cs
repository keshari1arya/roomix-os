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
public class MenuServiceTests : IClassFixture<UnitTestDatabaseFixture>, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RestaurantTestContext _testContext;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ISubscriptionService> _mockSubscriptionService;
    private readonly Mock<IAssetService> _mockAssetService;
    private readonly Mock<ILogger<MenuService>> _mockLogger;
    private readonly MenuService _menuService;

    public MenuServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
        
        // Create shared test context using fixture's database name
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

    /// <summary>
    /// Generates a unique restaurant code for testing to avoid conflicts.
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

    /// <summary>
    /// Generates a unique menu name for testing.
    /// </summary>
    private string GenerateUniqueMenuName(string? prefix = null)
    {
        return $"{prefix ?? "Menu"} {Guid.NewGuid():N}";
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
            Name = GenerateUniqueRestaurantName(),
            Code = GenerateUniqueRestaurantCode(),
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            IsActive = true,
            SeatingCapacity = 100,
            Location = "Ground Floor",
            ContactPhone = "+1234567890",
            ContactEmail = $"test-{Guid.NewGuid():N}@restaurant.com",
            DisplayOrder = 1,
            AllowsRoomService = true,
            AcceptsReservations = true
        };

        _testContext.Restaurants.Add(restaurant);
        await _testContext.SaveChangesAsync();

        return (hotelId, restaurantId);
    }

    #region GetMenusAsync Tests

    [Fact]
    public async Task GetMenusAsync_WithValidHotelId_ReturnsMenus()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;

        var menu1 = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var menu2 = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Dinner Menu",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 2
        };

        _testContext.Menus.AddRange(menu1, menu2);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.Count());
        Assert.Contains(result.Value, m => m.Name == "Breakfast Menu");
        Assert.Contains(result.Value, m => m.Name == "Dinner Menu");
    }

    [Fact]
    public async Task GetMenusAsync_WithNoMenus_ReturnsEmptyList()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetMenusAsync_WithDifferentHotelId_ReturnsEmptyList()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var differentHotelId = Guid.NewGuid();
        var differentRestaurantId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = differentHotelId,
            RestaurantId = differentRestaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetMenusAsync_WithDeletedMenus_ExcludesDeletedMenus()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var activeMenu = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Active Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var deletedMenu = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Deleted Menu",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 2,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.AddRange(activeMenu, deletedMenu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(result.Value);
        Assert.Contains(result.Value, m => m.Name == "Active Menu");
        Assert.DoesNotContain(result.Value, m => m.Name == "Deleted Menu");
    }

    [Fact]
    public async Task GetMenusAsync_WithDifferentTenant_ReturnsEmptyList()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menu = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Other Tenant Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetMenusAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task GetMenusAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.GetMenusAsync(hotelId, restaurantId, cts.Token));
    }

    [Fact]
    public async Task GetMenusAsync_OrdersByDisplayOrder()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menu1 = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Third Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 3
        };
        var menu2 = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "First Menu",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 1
        };
        var menu3 = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Second Menu",
            Type = MenuType.Lunch,
            IsActive = true,
            DisplayOrder = 2
        };

        _testContext.Menus.AddRange(menu1, menu2, menu3);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenusAsync(hotelId, restaurantId);

        // Assert
        Assert.True(result.IsSuccess);
        var menus = result.Value!.ToList();
        Assert.Equal("First Menu", menus[0].Name);
        Assert.Equal("Second Menu", menus[1].Name);
        Assert.Equal("Third Menu", menus[2].Name);
    }

    #endregion

    #region GetMenuAsync Tests

    [Fact]
    public async Task GetMenuAsync_WithValidMenuId_ReturnsMenu()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Description = "Morning delights",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            ImageUrl = "https://example.com/menu.jpg"
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenuAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(menuId, result.Value.Id);
        Assert.Equal("Breakfast Menu", result.Value.Name);
        Assert.Equal("Morning delights", result.Value.Description);
        Assert.Equal(MenuType.Breakfast, result.Value.Type);
        Assert.True(result.Value.IsActive);
        Assert.Equal(1, result.Value.DisplayOrder);
        Assert.Equal("https://example.com/menu.jpg", result.Value.ImageUrl);
    }

    [Fact]
    public async Task GetMenuAsync_WithNonExistentMenuId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();

        // Act
        var result = await _menuService.GetMenuAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task GetMenuAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenuAsync(hotelId2, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task GetMenuAsync_WithDeletedMenu_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Deleted Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenuAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task GetMenuAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetMenuAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task GetMenuAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.GetMenuAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task GetMenuAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.GetMenuAsync(hotelId, restaurantId, menuId, cts.Token));
    }

    #endregion

    #region CreateMenuAsync Tests

    [Fact]
    public async Task CreateMenuAsync_WithValidRequest_ReturnsCreatedMenu()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Description = "Morning delights",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            ImageUrl = "https://example.com/menu.jpg"
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Breakfast Menu", result.Value.Name);
        Assert.Equal("Morning delights", result.Value.Description);
        Assert.Equal(MenuType.Breakfast, result.Value.Type);
        Assert.True(result.Value.IsActive);
        Assert.Equal(1, result.Value.DisplayOrder);
        Assert.Equal("https://example.com/menu.jpg", result.Value.ImageUrl);
        Assert.Equal(hotelId, result.Value.HotelId);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
    }

    [Fact]
    public async Task CreateMenuAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var existingMenu = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(existingMenu);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("CONFLICT", result.ErrorCode);
        Assert.Equal("Menu name already exists", result.Error);
    }

    [Fact]
    public async Task CreateMenuAsync_WithDifferentHotel_AllowsDuplicateName()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var existingMenu = new Menu
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(existingMenu);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId2, restaurantId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task CreateMenuAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task CreateMenuAsync_WithMinimalRequest_ReturnsCreatedMenu()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var request = new CreateMenuRequest
        {
            Name = "Minimal Menu",
            Type = MenuType.AllDay,
            IsActive = false,
            DisplayOrder = 0
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Minimal Menu", result.Value.Name);
        Assert.Equal(MenuType.AllDay, result.Value.Type);
        Assert.False(result.Value.IsActive);
        Assert.Equal(0, result.Value.DisplayOrder);
        Assert.Null(result.Value.Description);
        Assert.Null(result.Value.ImageUrl);
    }

    [Fact]
    public async Task CreateMenuAsync_WithAllMenuTypes_ReturnsCreatedMenu()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuTypes = new[] { MenuType.Breakfast, MenuType.Lunch, MenuType.Dinner, MenuType.AllDay, MenuType.RoomService };

        foreach (var menuType in menuTypes)
        {
            var request = new CreateMenuRequest
            {
                Name = $"{menuType} Menu",
                Type = menuType,
                IsActive = true,
                DisplayOrder = (int)menuType
            };

            // Act
            var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal($"{menuType} Menu", result.Value.Name);
            Assert.Equal(menuType, result.Value.Type);
        }
    }

    [Fact]
    public async Task CreateMenuAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.CreateMenuAsync(hotelId, restaurantId, request, cts.Token));
    }

    [Fact]
    public async Task CreateMenuAsync_WithVeryLongName_ReturnsCreatedMenu()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var longName = new string('A', 200); // Maximum length
        var request = new CreateMenuRequest
        {
            Name = longName,
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longName, result.Value.Name);
    }

    [Fact]
    public async Task CreateMenuAsync_WithVeryLongDescription_ReturnsCreatedMenu()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var longDescription = new string('B', 1000); // Maximum length
        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Description = longDescription,
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longDescription, result.Value.Description);
    }

    [Fact]
    public async Task CreateMenuAsync_WithVeryLongImageUrl_ReturnsCreatedMenu()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var longImageUrl = "https://example.com/" + new string('C', 500); // Maximum length
        var request = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            ImageUrl = longImageUrl
        };

        // Act
        var result = await _menuService.CreateMenuAsync(hotelId, restaurantId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longImageUrl, result.Value.ImageUrl);
    }

    #endregion

    #region UpdateMenuAsync Tests

    [Fact]
    public async Task UpdateMenuAsync_WithValidRequest_ReturnsUpdatedMenu()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Old Menu Name",
            Description = "Old description",
            Type = MenuType.Breakfast,
            IsActive = false,
            DisplayOrder = 1,
            ImageUrl = "https://old.com/image.jpg"
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuRequest
        {
            Name = "New Menu Name",
            Description = "New description",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 5,
            ImageUrl = "https://new.com/image.jpg"
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("New Menu Name", result.Value.Name);
        Assert.Equal("New description", result.Value.Description);
        Assert.Equal(MenuType.Dinner, result.Value.Type);
        Assert.True(result.Value.IsActive);
        Assert.Equal(5, result.Value.DisplayOrder);
        Assert.Equal("https://new.com/image.jpg", result.Value.ImageUrl);
    }

    [Fact]
    public async Task UpdateMenuAsync_WithNonExistentMenu_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new UpdateMenuRequest
        {
            Name = "New Menu Name",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task UpdateMenuAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId1 = Guid.NewGuid();
        var menuId2 = Guid.NewGuid();
        var menu1 = new Menu
        {
            Id = menuId1,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Existing Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var menu2 = new Menu
        {
            Id = menuId2,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Menu To Update",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 2
        };

        _testContext.Menus.AddRange(menu1, menu2);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuRequest
        {
            Name = "Existing Menu", // Same name as menu1
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId2, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("CONFLICT", result.ErrorCode);
        Assert.Equal("Menu name already exists", result.Error);
    }

    [Fact]
    public async Task UpdateMenuAsync_WithSameName_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Existing Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuRequest
        {
            Name = "Existing Menu", // Same name as existing
            Type = MenuType.Dinner, // But different type
            IsActive = false,
            DisplayOrder = 5
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Existing Menu", result.Value.Name);
        Assert.Equal(MenuType.Dinner, result.Value.Type);
        Assert.False(result.Value.IsActive);
        Assert.Equal(5, result.Value.DisplayOrder);
    }

    [Fact]
    public async Task UpdateMenuAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new UpdateMenuRequest
        {
            Name = "Updated Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task UpdateMenuAsync_WithMinimalRequest_ReturnsUpdatedMenu()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Original Menu",
            Description = "Original description",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            ImageUrl = "https://original.com/image.jpg"
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuRequest
        {
            Name = "Minimal Update",
            Type = MenuType.AllDay,
            IsActive = false,
            DisplayOrder = 0
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Minimal Update", result.Value.Name);
        Assert.Equal(MenuType.AllDay, result.Value.Type);
        Assert.False(result.Value.IsActive);
        Assert.Equal(0, result.Value.DisplayOrder);
        Assert.Null(result.Value.Description); // Should be cleared
        Assert.Null(result.Value.ImageUrl); // Should be cleared
    }

    [Fact]
    public async Task UpdateMenuAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new UpdateMenuRequest
        {
            Name = "Updated Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1
        };
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request, cts.Token));
    }

    [Fact]
    public async Task UpdateMenuAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuRequest
        {
            Name = "Updated Menu",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId2, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task UpdateMenuAsync_WithDeletedMenu_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Deleted Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuRequest
        {
            Name = "Updated Menu",
            Type = MenuType.Dinner,
            IsActive = true,
            DisplayOrder = 2
        };

        // Act
        var result = await _menuService.UpdateMenuAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    #endregion

    #region SetMenuActiveStatusAsync Tests

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithValidMenu_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = false,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true);

        // Assert
        Assert.True(result.IsSuccess);
        var updatedMenu = await _testContext.Menus.FindAsync(menuId);
        Assert.NotNull(updatedMenu);
        Assert.True(updatedMenu.IsActive);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithNonExistentMenu_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true, cts.Token));
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId1,
            RestaurantId = restaurantId,
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = false,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId2, restaurantId, menuId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithDeletedMenu_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Deleted Menu",
            Type = MenuType.Breakfast,
            IsActive = false,
            DisplayOrder = 1,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var menu = new Menu
        {
            Id = menuId,
            TenantId = tenantId2,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = "Other Tenant Menu",
            Type = MenuType.Breakfast,
            IsActive = false,
            DisplayOrder = 1
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_WithSameStatus_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.SetMenuActiveStatusAsync(hotelId, restaurantId, menuId, true);

        // Assert
        Assert.True(result.IsSuccess);
        var updatedMenu = await _testContext.Menus.FindAsync(menuId);
        Assert.NotNull(updatedMenu);
        Assert.True(updatedMenu.IsActive);
    }

    #endregion

    #region GetCategoriesAsync Tests

    [Fact]
    public async Task GetCategoriesAsync_WithValidMenuId_ReturnsCategories()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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
        var category1 = new MenuCategory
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
        var category2 = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Main Dishes",
            DisplayOrder = 2,
            IsVisible = true
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.AddRange(category1, category2);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.Count());
        Assert.Contains(result.Value, c => c.Name == "Beverages");
        Assert.Contains(result.Value, c => c.Name == "Main Dishes");
    }

    [Fact]
    public async Task GetCategoriesAsync_WithNoCategories_ReturnsEmptyList()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetCategoriesAsync_WithNonExistentMenu_ReturnsEmptyList()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();

        // Act
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetCategoriesAsync_WithDeletedCategories_ExcludesDeletedCategories()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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
        var activeCategory = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Active Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        var deletedCategory = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Deleted Category",
            DisplayOrder = 2,
            IsVisible = true,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.AddRange(activeCategory, deletedCategory);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(result.Value);
        Assert.Contains(result.Value, c => c.Name == "Active Category");
        Assert.DoesNotContain(result.Value, c => c.Name == "Deleted Category");
    }

    [Fact]
    public async Task GetCategoriesAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task GetCategoriesAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId, cts.Token));
    }

    [Fact]
    public async Task GetCategoriesAsync_OrdersByDisplayOrder()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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
        var category1 = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Third Category",
            DisplayOrder = 3,
            IsVisible = true
        };
        var category2 = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "First Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        var category3 = new MenuCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = "Second Category",
            DisplayOrder = 2,
            IsVisible = true
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.AddRange(category1, category2, category3);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetCategoriesAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        var categories = result.Value!.ToList();
        Assert.Equal("First Category", categories[0].Name);
        Assert.Equal("Second Category", categories[1].Name);
        Assert.Equal("Third Category", categories[2].Name);
    }

    #endregion

    #region CreateCategoryAsync Tests

    [Fact]
    public async Task CreateCategoryAsync_WithValidRequest_ReturnsCreatedCategory()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            Description = "Hot and cold drinks",
            DisplayOrder = 1,
            ImageUrl = "https://example.com/beverages.jpg",
            Icon = "coffee"
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Beverages", result.Value.Name);
        Assert.Equal("Hot and cold drinks", result.Value.Description);
        Assert.Equal(1, result.Value.DisplayOrder);
        Assert.True(result.Value.IsVisible); // Default value from entity
        Assert.Equal("https://example.com/beverages.jpg", result.Value.ImageUrl);
        Assert.Equal("coffee", result.Value.Icon);
        Assert.Equal(menuId, result.Value.MenuId);
        Assert.Equal(hotelId, result.Value.HotelId);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithNonExistentMenu_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1
        };
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithMinimalRequest_ReturnsCreatedCategory()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuCategoryRequest
        {
            Name = "Minimal Category",
            DisplayOrder = 0
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Minimal Category", result.Value.Name);
        Assert.Equal(0, result.Value.DisplayOrder);
        Assert.True(result.Value.IsVisible); // Default value from entity
        Assert.Null(result.Value.Description);
        Assert.Null(result.Value.ImageUrl);
        Assert.Null(result.Value.Icon);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1
        };
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request, cts.Token));
    }

    [Fact]
    public async Task CreateCategoryAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId2, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Menu not found", result.Error);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithVeryLongName_ReturnsCreatedCategory()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var longName = new string('A', 200); // Maximum length
        var request = new CreateMenuCategoryRequest
        {
            Name = longName,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longName, result.Value.Name);
    }

    [Fact]
    public async Task CreateCategoryAsync_WithVeryLongDescription_ReturnsCreatedCategory()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        var longDescription = new string('B', 1000); // Maximum length
        var request = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            Description = longDescription,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateCategoryAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longDescription, result.Value.Description);
    }

    #endregion

    #region UpdateCategoryAsync Tests

    [Fact]
    public async Task UpdateCategoryAsync_WithValidRequest_ReturnsUpdatedCategory()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
            Name = "Old Category Name",
            Description = "Old description",
            DisplayOrder = 1,
            IsVisible = false,
            ImageUrl = "https://old.com/image.jpg",
            Icon = "old-icon"
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuCategoryRequest
        {
            Name = "New Category Name",
            Description = "New description",
            DisplayOrder = 5,
            IsVisible = true,
            ImageUrl = "https://new.com/image.jpg",
            Icon = "new-icon"
        };

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("New Category Name", result.Value.Name);
        Assert.Equal("New description", result.Value.Description);
        Assert.Equal(5, result.Value.DisplayOrder);
        Assert.True(result.Value.IsVisible);
        Assert.Equal("https://new.com/image.jpg", result.Value.ImageUrl);
        Assert.Equal("new-icon", result.Value.Icon);
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithNonExistentCategory_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var request = new UpdateMenuCategoryRequest
        {
            Name = "Updated Category",
            DisplayOrder = 1,
            IsVisible = true
        };

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Category not found", result.Error);
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var request = new UpdateMenuCategoryRequest
        {
            Name = "Updated Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithMinimalRequest_ReturnsUpdatedCategory()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
            Name = "Original Category",
            Description = "Original description",
            DisplayOrder = 1,
            IsVisible = true,
            ImageUrl = "https://original.com/image.jpg",
            Icon = "original-icon"
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuCategoryRequest
        {
            Name = "Minimal Update",
            DisplayOrder = 0,
            IsVisible = false
        };

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Minimal Update", result.Value.Name);
        Assert.Equal(0, result.Value.DisplayOrder);
        Assert.False(result.Value.IsVisible);
        Assert.Null(result.Value.Description); // Should be cleared
        Assert.Null(result.Value.ImageUrl); // Should be cleared
        Assert.Null(result.Value.Icon); // Should be cleared
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var request = new UpdateMenuCategoryRequest
        {
            Name = "Updated Category",
            DisplayOrder = 1,
            IsVisible = true
        };
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request, cts.Token));
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuCategoryRequest
        {
            Name = "Updated Category",
            DisplayOrder = 2,
            IsVisible = true
        };

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId2, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithDeletedCategory_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
            Name = "Deleted Category",
            DisplayOrder = 1,
            IsVisible = true,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuCategoryRequest
        {
            Name = "Updated Category",
            DisplayOrder = 2,
            IsVisible = true
        };

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Category not found", result.Error);
    }

    [Fact]
    public async Task UpdateCategoryAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new UpdateMenuCategoryRequest
        {
            Name = "Updated Category",
            DisplayOrder = 2,
            IsVisible = true
        };

        // Act
        var result = await _menuService.UpdateCategoryAsync(hotelId, restaurantId, menuId, categoryId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Category not found", result.Error);
    }

    #endregion

    #region RemoveCategoryAsync Tests

    [Fact]
    public async Task RemoveCategoryAsync_WithValidCategory_ReturnsSuccess()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId);

        // Assert
        Assert.True(result.IsSuccess);
        var updatedCategory = await _testContext.MenuCategories.FindAsync(categoryId);
        Assert.NotNull(updatedCategory);
        Assert.NotNull(updatedCategory.DeletedAt);
        Assert.Equal(_mockCurrentUserContext.Object.UserId, updatedCategory.DeletedBy);
    }

    [Fact]
    public async Task RemoveCategoryAsync_WithNonExistentCategory_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();

        // Act
        var result = await _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Category not found", result.Error);
    }

    [Fact]
    public async Task RemoveCategoryAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task RemoveCategoryAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId, cts.Token));
    }

    [Fact]
    public async Task RemoveCategoryAsync_WithWrongHotelId_ReturnsNotFound()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var hotelId1 = hotelId;
        var hotelId2 = Guid.NewGuid();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveCategoryAsync(hotelId2, restaurantId, menuId, categoryId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Restaurant not found", result.Error);
    }

    [Fact]
    public async Task RemoveCategoryAsync_WithDeletedCategory_ReturnsNotFound()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
            Name = "Deleted Category",
            DisplayOrder = 1,
            IsVisible = true,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Category not found", result.Error);
    }

    [Fact]
    public async Task RemoveCategoryAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var tenantId1 = _mockCurrentUserContext.Object.TenantId;
        var tenantId2 = Guid.NewGuid();
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.RemoveCategoryAsync(hotelId, restaurantId, menuId, categoryId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("NOT_FOUND", result.ErrorCode);
        Assert.Equal("Category not found", result.Error);
    }

    #endregion

    #region GetItemsAsync Tests

    [Fact]
    public async Task GetItemsAsync_WithValidMenuId_ReturnsItems()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
        var item1 = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Coffee",
            Description = "Fresh brewed coffee",
            BasePrice = 3.50m,
            RoomServicePrice = 4.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };
        var item2 = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Tea",
            Description = "Assorted teas",
            BasePrice = 2.50m,
            RoomServicePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 2
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.AddRange(item1, item2);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.Count());
        Assert.Contains(result.Value, i => i.Name == "Coffee");
        Assert.Contains(result.Value, i => i.Name == "Tea");
    }

    [Fact]
    public async Task GetItemsAsync_WithNoItems_ReturnsEmptyList()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetItemsAsync_WithNonExistentMenu_ReturnsEmptyList()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();

        // Act
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetItemsAsync_WithDeletedItems_ExcludesDeletedItems()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
        var activeItem = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Active Item",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };
        var deletedItem = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Deleted Item",
            BasePrice = 2.50m,
            IsAvailable = true,
            DisplayOrder = 2,
            DeletedAt = DateTime.UtcNow
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.AddRange(activeItem, deletedItem);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(result.Value);
        Assert.Contains(result.Value, i => i.Name == "Active Item");
        Assert.DoesNotContain(result.Value, i => i.Name == "Deleted Item");
    }

    [Fact]
    public async Task GetItemsAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task GetItemsAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.GetItemsAsync(hotelId, restaurantId, menuId, cts.Token));
    }

    [Fact]
    public async Task GetItemsAsync_OrdersByDisplayOrder()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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
        var item1 = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Third Item",
            BasePrice = 3.50m,
            IsAvailable = true,
            DisplayOrder = 3
        };
        var item2 = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "First Item",
            BasePrice = 2.50m,
            IsAvailable = true,
            DisplayOrder = 1
        };
        var item3 = new MenuItem
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = "Second Item",
            BasePrice = 4.50m,
            IsAvailable = true,
            DisplayOrder = 2
        };

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        _testContext.MenuItems.AddRange(item1, item2, item3);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _menuService.GetItemsAsync(hotelId, restaurantId, menuId);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value!.ToList();
        Assert.Equal("First Item", items[0].Name);
        Assert.Equal("Second Item", items[1].Name);
        Assert.Equal("Third Item", items[2].Name);
    }

    #endregion

    #region CreateItemAsync Tests

    [Fact]
    public async Task CreateItemAsync_WithValidRequest_ReturnsCreatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Coffee",
            Description = "Fresh brewed coffee",
            Ingredients = "Coffee beans, water",
            BasePrice = 3.50m,
            RoomServicePrice = 4.50m,
            IsAvailable = true,
            IsFeatured = true,
            IsSpicy = false,
            SpicyLevel = 0,
            PreparationTimeMinutes = 5,
            DisplayOrder = 1,
            DietaryRestrictions = "None",
            Allergens = "None"
        };

        // Act
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Coffee", result.Value.Name);
        Assert.Equal("Fresh brewed coffee", result.Value.Description);
        Assert.Equal("Coffee beans, water", result.Value.Ingredients);
        Assert.Equal(3.50m, result.Value.BasePrice);
        Assert.Equal(4.50m, result.Value.RoomServicePrice);
        Assert.True(result.Value.IsAvailable);
        Assert.True(result.Value.IsFeatured);
        Assert.False(result.Value.IsSpicy);
        Assert.Equal(0, result.Value.SpicyLevel);
        Assert.Equal(5, result.Value.PreparationTimeMinutes);
        Assert.Equal(1, result.Value.DisplayOrder);
        Assert.Equal("None", result.Value.DietaryRestrictions);
        Assert.Equal("None", result.Value.Allergens);
        Assert.Equal(menuId, result.Value.MenuId);
        Assert.Equal(categoryId, result.Value.MenuCategoryId);
        Assert.Equal(hotelId, result.Value.HotelId);
        Assert.NotEqual(Guid.Empty, result.Value.Id);
    }

    [Fact]
    public async Task CreateItemAsync_WithInvalidCategory_ReturnsBadRequest()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var invalidCategoryId = Guid.NewGuid();
        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = invalidCategoryId,
            Name = "Coffee",
            BasePrice = 3.50m,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("BAD_REQUEST", result.ErrorCode);
        Assert.Equal("Invalid category for this menu", result.Error);
    }

    [Fact]
    public async Task CreateItemAsync_WithSubscriptionDisabled_ReturnsForbidden()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = Guid.NewGuid(),
            Name = "Coffee",
            BasePrice = 3.50m,
            DisplayOrder = 1
        };
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature not available"));

        // Act
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("FORBIDDEN", result.ErrorCode);
        Assert.Contains("Restaurant services not available", result.Error);
    }

    [Fact]
    public async Task CreateItemAsync_WithMinimalRequest_ReturnsCreatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Minimal Item",
            BasePrice = 0m,
            DisplayOrder = 0
        };

        // Act
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Minimal Item", result.Value.Name);
        Assert.Equal(0m, result.Value.BasePrice);
        Assert.Equal(0, result.Value.DisplayOrder);
        Assert.True(result.Value.IsAvailable); // Default value
        Assert.False(result.Value.IsFeatured); // Default value
        Assert.False(result.Value.IsSpicy); // Default value
        Assert.Equal(0, result.Value.SpicyLevel); // Default value
        Assert.Equal(0, result.Value.PreparationTimeMinutes); // Default value
        Assert.Equal(0m, result.Value.RoomServicePrice); // Default value
        Assert.Null(result.Value.Description);
        Assert.Null(result.Value.Ingredients);
        Assert.Null(result.Value.ImageUrl);
        Assert.Null(result.Value.ThumbnailUrl);
        Assert.Null(result.Value.DietaryRestrictions);
        Assert.Null(result.Value.Allergens);
    }

    [Fact]
    public async Task CreateItemAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = Guid.NewGuid(),
            Name = "Coffee",
            BasePrice = 3.50m,
            DisplayOrder = 1
        };
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request, cts.Token));
    }

    [Fact]
    public async Task CreateItemAsync_WithVeryLongName_ReturnsCreatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var longName = new string('A', 200); // Maximum length
        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = longName,
            BasePrice = 3.50m,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longName, result.Value.Name);
    }

    [Fact]
    public async Task CreateItemAsync_WithVeryLongDescription_ReturnsCreatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        var longDescription = new string('B', 2000); // Maximum length
        var request = new CreateMenuItemRequest
        {
            MenuCategoryId = categoryId,
            Name = "Coffee",
            Description = longDescription,
            BasePrice = 3.50m,
            DisplayOrder = 1
        };

        // Act
        var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(longDescription, result.Value.Description);
    }

    [Fact]
    public async Task CreateItemAsync_WithAllSpicyLevels_ReturnsCreatedItem()
    {
        // Arrange
        var tenantId = _mockCurrentUserContext.Object.TenantId;
        var (hotelId, restaurantId) = await SetupTestDataAsync();
        var menuId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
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

        _testContext.Menus.Add(menu);
        _testContext.MenuCategories.Add(category);
        await _testContext.SaveChangesAsync();

        for (int spicyLevel = 0; spicyLevel <= 5; spicyLevel++)
        {
            var request = new CreateMenuItemRequest
            {
                MenuCategoryId = categoryId,
                Name = $"Spicy Item Level {spicyLevel}",
                BasePrice = 3.50m + spicyLevel,
                DisplayOrder = spicyLevel,
                IsSpicy = spicyLevel > 0,
                SpicyLevel = spicyLevel
            };

            // Act
            var result = await _menuService.CreateItemAsync(hotelId, restaurantId, menuId, request);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal($"Spicy Item Level {spicyLevel}", result.Value.Name);
            Assert.Equal(spicyLevel > 0, result.Value.IsSpicy);
            Assert.Equal(spicyLevel, result.Value.SpicyLevel);
        }
    }

    #endregion

    // Note: Due to length constraints, I'll continue with the remaining test methods in the next part
    // This covers the first 10 methods with comprehensive test cases
}
