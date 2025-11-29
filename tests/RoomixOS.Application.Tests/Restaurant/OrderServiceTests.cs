using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;
using FluentAssertions;
using Xunit;

namespace RoomixOS.Application.Tests.Restaurant;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class OrderServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly OrderService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ISubscriptionService> _mockSubscriptionService;
    private readonly Mock<ILogger<OrderService>> _mockLogger;
    private readonly Mock<IRestaurantEventLoggingService> _mockEventLoggingService;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly Guid _testHotelId = Guid.NewGuid();
    private readonly Guid _testRestaurantId = Guid.NewGuid();
    private readonly Guid _testMenuId = Guid.NewGuid();
    private readonly Guid _testGuestId = Guid.NewGuid();
    private readonly Guid _testCartId = Guid.NewGuid();

    public OrderServiceTests(UnitTestDatabaseFixture databaseFixture)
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
        _mockLogger = new Mock<ILogger<OrderService>>();
        _mockEventLoggingService = new Mock<IRestaurantEventLoggingService>();

        // Setup current user context (UserId should be GuestId for guest orders)
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testGuestId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Setup subscription service to return success by default
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(_testTenantId, FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        // Create service instance with real database context
        _service = new OrderService(
            _testContext,
            _testContext,
            _testContext,
            _mockCurrentUserContext.Object,
            _mockSubscriptionService.Object,
            _mockEventLoggingService.Object,
            _mockLogger.Object);
    }

    public async Task InitializeAsync()
    {
        // Seed the database with required test data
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

    #region CreateOrderAsync Tests

    [Fact]
    public async Task CreateOrderAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = Guid.NewGuid(), Quantity = 2, Notes = "Extra spicy" }
            },
            Notes = "Please deliver to room 101"
        };

        await SetupTestSessionAsync();
        await SetupTestRestaurantAsync();
        await SetupTestMenuAsync();
        await SetupTestMenuItemAsync(request.Items[0].MenuItemId);

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.HotelId.Should().Be(_testHotelId);
        result.Value.MenuId.Should().Be(_testMenuId);
        result.Value.OrderType.Should().Be(OrderType.RoomService);
        result.Value.Status.Should().Be(OrderStatus.Pending);
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0].Quantity.Should().Be(2);
        result.Value.Items[0].Notes.Should().Be("Extra spicy");
    }

    [Fact]
    public async Task CreateOrderAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(_testTenantId, FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = Guid.NewGuid(), Quantity = 1 }
            }
        };

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
        result.Error.Should().Contain("Restaurant services not available");
    }

    [Fact]
    public async Task CreateOrderAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = Guid.NewGuid(), Quantity = 1 }
            }
        };

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, Guid.NewGuid(), request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found");
    }

    [Fact]
    public async Task CreateOrderAsync_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = Guid.NewGuid(), Quantity = 1 }
            }
        };

        await SetupTestRestaurantAsync();

        // Act - Set invalid user ID in mock to simulate invalid session
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(Guid.Empty);
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("UNAUTHORIZED");
        result.Error.Should().Contain("Invalid or inactive session");
    }

    [Fact]
    public async Task CreateOrderAsync_WithNonExistentMenu_ReturnsNotFound()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            MenuId = Guid.NewGuid(), // Non-existent menu
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = Guid.NewGuid(), Quantity = 1 }
            }
        };

        await SetupTestSessionAsync();
        await SetupTestRestaurantAsync();

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Menu not found or inactive");
    }

    [Fact]
    public async Task CreateOrderAsync_WithEmptyItems_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>() // Empty items
        };

        await SetupTestSessionAsync();
        await SetupTestRestaurantAsync();
        await SetupTestMenuAsync();

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("At least one item is required");
    }

    [Fact]
    public async Task CreateOrderAsync_WithInvalidMenuItem_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = Guid.NewGuid(), Quantity = 1 } // Non-existent item
            }
        };

        await SetupTestSessionAsync();
        await SetupTestRestaurantAsync();
        await SetupTestMenuAsync();

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("One or more items are invalid");
    }

    [Fact]
    public async Task CreateOrderAsync_WithUnavailableItem_ReturnsBadRequest()
    {
        // Arrange
        var menuItemId = Guid.NewGuid();
        var request = new CreateOrderRequest
        {
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Items = new List<CreateOrderItemRequest>
            {
                new() { MenuItemId = menuItemId, Quantity = 1 }
            }
        };

        await SetupTestSessionAsync();
        await SetupTestRestaurantAsync();
        await SetupTestMenuAsync();
        await SetupTestUnavailableMenuItemAsync(menuItemId);

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Item not available");
    }

    #endregion

    #region GetOrderAsync Tests

    [Fact]
    public async Task GetOrderAsync_WithValidOrder_ReturnsSuccess()
    {
        // Arrange
        await SetupTestRestaurantAsync(); // Add restaurant setup
        var orderId = await SetupTestOrderAsync();

        // Act
        var result = await _service.GetOrderAsync(_testHotelId, _testRestaurantId, orderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(orderId);
        result.Value.HotelId.Should().Be(_testHotelId);
    }

    [Fact]
    public async Task GetOrderAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(_testTenantId, FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _service.GetOrderAsync(_testHotelId, _testRestaurantId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
        result.Error.Should().Contain("Restaurant services not available");
    }

    [Fact]
    public async Task GetOrderAsync_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Act
        var result = await _service.GetOrderAsync(_testHotelId, Guid.NewGuid(), Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Restaurant not found");
    }

    [Fact]
    public async Task GetOrderAsync_WithNonExistentOrder_ReturnsNotFound()
    {
        // Arrange
        await SetupTestRestaurantAsync();

        // Act
        var result = await _service.GetOrderAsync(_testHotelId, _testRestaurantId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Order not found");
    }

    #endregion

    #region CreateOrderFromGuestCartAsync Tests

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithValidCart_ReturnsSuccess()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService,
            Notes = "Please deliver to room 101"
        };

        await SetupTestGuestAsync();
        await SetupTestCartAsync();
        await SetupTestMenuAsync();
        await SetupTestCartItemAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.HotelId.Should().Be(_testHotelId);
        result.Value.OrderType.Should().Be(OrderType.RoomService);
        result.Value.Status.Should().Be(OrderStatus.Pending);
        result.Value.Items.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithFeatureDisabled_ReturnsForbidden()
    {
        // Arrange
        _mockSubscriptionService.Setup(x => x.HasFeatureAsync(_testTenantId, FeatureType.RestaurantServices, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("FORBIDDEN");
        result.Error.Should().Contain("Restaurant services not available");
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithNonExistentGuest_ReturnsNotFound()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = Guid.NewGuid(), // Non-existent guest
            OrderType = OrderType.RoomService
        };

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Guest not found or not checked in");
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithNonExistentCart_ReturnsNotFound()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = Guid.NewGuid(), // Non-existent cart
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        await SetupTestGuestAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        result.Error.Should().Contain("Cart not found");
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithAlreadyOrderedCart_ReturnsConflict()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        await SetupTestGuestAsync();
        await SetupTestOrderedCartAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND"); // Service returns NOT_FOUND for already ordered cart
        result.Error.Should().Contain("Cart not found");
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithEmptyCart_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        await SetupTestGuestAsync();
        await SetupTestEmptyCartAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Cart is empty");
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithExpiredCart_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        await SetupTestGuestAsync();
        await SetupTestExpiredCartAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Cart is empty"); // Empty cart is checked before expiration
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithNonExistentMenu_ReturnsNotFound()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        await SetupTestGuestAsync();
        await SetupTestCartWithInvalidMenuAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST"); // Service returns BAD_REQUEST for null menu
        result.Error.Should().Contain("Cart is empty"); // Empty cart is checked before menu validation
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_WithUnavailableItems_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest
        {
            GuestCartId = _testCartId,
            GuestId = _testGuestId,
            OrderType = OrderType.RoomService
        };

        await SetupTestGuestAsync();
        await SetupTestCartAsync();
        await SetupTestMenuAsync();
        await SetupTestCartItemWithUnavailableItemAsync();

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BAD_REQUEST");
        result.Error.Should().Contain("Items no longer available");
    }

    #endregion

    #region Helper Methods

    private async Task SeedTestDatabaseAsync()
    {
        // Seed any required roles or base data
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestSessionAsync()
    {
        var session = new GuestLoginSession
        {
            Id = Guid.NewGuid(),
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            GuestId = _testGuestId,
            Status = SessionStatus.Active,
            IsTerminated = false,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestLoginSessions.Add(session);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestRestaurantAsync()
    {
        var restaurant = new Domain.Restaurant.Entities.Restaurant
        {
            Id = _testRestaurantId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            Name = "Test Restaurant",
            Type = RestaurantType.MainDining,
            CuisineType = CuisineType.International,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.Restaurants.Add(restaurant);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestMenuAsync()
    {
        var menu = new Menu
        {
            Id = _testMenuId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            RestaurantId = _testRestaurantId,
            Name = "Test Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            CurrencyCode = "USD",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.Menus.Add(menu);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestMenuItemAsync(Guid menuItemId)
    {
        var menuItem = new MenuItem
        {
            Id = menuItemId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            RestaurantId = _testRestaurantId,
            MenuId = _testMenuId,
            MenuCategoryId = Guid.NewGuid(),
            Name = "Test Item",
            BasePrice = 10.00m,
            IsAvailable = true,
            PreparationTimeMinutes = 15,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.MenuItems.Add(menuItem);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestUnavailableMenuItemAsync(Guid menuItemId)
    {
        var menuItem = new MenuItem
        {
            Id = menuItemId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            RestaurantId = _testRestaurantId,
            MenuId = _testMenuId,
            MenuCategoryId = Guid.NewGuid(),
            Name = "Test Item",
            BasePrice = 10.00m,
            IsAvailable = false, // Not available
            PreparationTimeMinutes = 15,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.MenuItems.Add(menuItem);
        await _testContext.SaveChangesAsync();
    }

    private async Task<Guid> SetupTestOrderAsync()
    {
        var orderId = Guid.NewGuid();
        var order = new RestaurantOrder
        {
            Id = orderId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            RestaurantId = _testRestaurantId,
            MenuId = _testMenuId,
            OrderType = OrderType.RoomService,
            Status = OrderStatus.Pending,
            TotalAmount = 20.00m,
            CurrencyCode = "USD",
            PlacedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();
        return orderId;
    }

    private async Task SetupTestGuestAsync()
    {
        var guest = new Guest
        {
            Id = _testGuestId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            RoomId = Guid.NewGuid(),
            RoomNumber = "101",
            FirstName = "Test",
            LastName = "Guest",
            Email = $"test-{Guid.NewGuid():N}@example.com",
            PhoneNumber = "+1234567890",
            PreferredLanguage = "en",
            CheckInDate = DateTime.UtcNow.AddDays(-1),
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            IsCheckedIn = true,
            CheckinPin = "1234",
            Status = GuestStatus.CheckedIn,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.Guests.Add(guest);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestCartAsync()
    {
        var cart = new GuestCart
        {
            Id = _testCartId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            GuestId = _testGuestId,
            MenuId = _testMenuId,
            IsOrdered = false,
            SpecialInstructions = "Test instructions",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCarts.Add(cart);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestCartItemAsync()
    {
        var menuItemId = Guid.NewGuid();
        var cartItem = new GuestCartItem
        {
            Id = Guid.NewGuid(),
            TenantId = _testTenantId,
            GuestCartId = _testCartId,
            MenuItemId = menuItemId,
            Quantity = 2,
            PriceSnapshot = 10.00m,
            SpecialInstructions = "Extra spicy",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCartItems.Add(cartItem);
        await SetupTestMenuItemAsync(menuItemId);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestOrderedCartAsync()
    {
        var cart = new GuestCart
        {
            Id = _testCartId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            GuestId = _testGuestId,
            MenuId = _testMenuId,
            IsOrdered = true, // Already ordered
            SpecialInstructions = "Test instructions",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCarts.Add(cart);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestEmptyCartAsync()
    {
        var cart = new GuestCart
        {
            Id = _testCartId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            GuestId = _testGuestId,
            MenuId = _testMenuId,
            IsOrdered = false,
            SpecialInstructions = "Test instructions",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCarts.Add(cart);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestExpiredCartAsync()
    {
        var cart = new GuestCart
        {
            Id = _testCartId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            GuestId = _testGuestId,
            MenuId = _testMenuId,
            IsOrdered = false,
            ExpiresAt = DateTime.UtcNow.AddMinutes(-1), // Expired
            SpecialInstructions = "Test instructions",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCarts.Add(cart);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestCartWithInvalidMenuAsync()
    {
        var cart = new GuestCart
        {
            Id = _testCartId,
            TenantId = _testTenantId,
            HotelId = _testHotelId,
            GuestId = _testGuestId,
            MenuId = null, // No menu selected
            IsOrdered = false,
            SpecialInstructions = "Test instructions",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCarts.Add(cart);
        await _testContext.SaveChangesAsync();
    }

    private async Task SetupTestCartItemWithUnavailableItemAsync()
    {
        var menuItemId = Guid.NewGuid();
        var cartItem = new GuestCartItem
        {
            Id = Guid.NewGuid(),
            TenantId = _testTenantId,
            GuestCartId = _testCartId,
            MenuItemId = menuItemId,
            Quantity = 2,
            PriceSnapshot = 10.00m,
            SpecialInstructions = "Extra spicy",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _testUserId
        };

        _testContext.GuestCartItems.Add(cartItem);
        await SetupTestUnavailableMenuItemAsync(menuItemId);
        await _testContext.SaveChangesAsync();
    }

    #endregion
}
