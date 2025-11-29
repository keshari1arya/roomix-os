using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Application.GuestExperience.Services;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;
using RoomixOS.Tests.Helpers.Builders;

namespace RoomixOS.Application.Tests.GuestExperience;

/// <summary>
/// Unit tests for GuestOrderService
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class GuestOrderServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly GuestOrderService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<GuestOrderService>> _mockLogger;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly Guid _testGuestId = Guid.NewGuid();
    private readonly Guid _testHotelId = Guid.NewGuid();
    private readonly Guid _testRoomId = Guid.NewGuid();
    private readonly Guid _testOrderId = Guid.NewGuid();
    private readonly Guid _testCartId = Guid.NewGuid();

    public GuestOrderServiceTests(UnitTestDatabaseFixture databaseFixture)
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
        _mockLogger = new Mock<ILogger<GuestOrderService>>();

        // Setup current user context (UserId should be GuestId for guest users)
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testGuestId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Create service instance with real database context
        _service = new GuestOrderService(
            _testContext,
            _testContext,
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

    #region GetGuestOrdersAsync Tests

    [Fact]
    public async Task GetGuestOrdersAsync_WithValidSession_ReturnsSuccess()
    {
        // Arrange
        await SetupTestSessionAsync();
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetCurrentGuestOrdersAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        var order = result.Value!.First();
        order.OrderId.Should().Be(_testOrderId);
        order.Status.Should().Be(OrderStatus.Pending.ToString());
    }

    [Fact]
    public async Task GetGuestOrdersAsync_WithInvalidSession_ReturnsFailure()
    {
        // Act - Set invalid user ID in mock
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(Guid.Empty);
        var result = await _service.GetCurrentGuestOrdersAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid or expired session");
    }

    [Fact]
    public async Task GetGuestOrdersAsync_WithExpiredSession_ReturnsFailure()
    {
        // Arrange
        await SetupTestExpiredSessionAsync();

        // Act
        var result = await _service.GetCurrentGuestOrdersAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid or expired session");
    }

    [Fact]
    public async Task GetGuestOrdersAsync_WithTerminatedSession_ReturnsFailure()
    {
        // Arrange
        await SetupTestTerminatedSessionAsync();

        // Act
        var result = await _service.GetCurrentGuestOrdersAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid or expired session");
    }

    [Fact]
    public async Task GetGuestOrdersAsync_WithNoOrders_ReturnsEmptyList()
    {
        // Arrange
        await SetupTestSessionAsync();

        // Act
        var result = await _service.GetCurrentGuestOrdersAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    #endregion

    #region GetGuestOrderAsync Tests

    [Fact]
    public async Task GetGuestOrderAsync_WithValidSessionAndOrder_ReturnsSuccess()
    {
        // Arrange
        await SetupTestSessionAsync();
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.OrderId.Should().Be(_testOrderId);
        result.Value.Status.Should().Be(OrderStatus.Pending.ToString());
        result.Value.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetGuestOrderAsync_WithInvalidSession_ReturnsFailure()
    {
        // Act - Set invalid user ID in mock
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(Guid.Empty);
        var result = await _service.GetCurrentGuestOrderAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid or expired session");
    }

    [Fact]
    public async Task GetGuestOrderAsync_WithNonExistentOrder_ReturnsFailure()
    {
        // Arrange
        await SetupTestSessionAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderAsync(Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    [Fact]
    public async Task GetGuestOrderAsync_WithOrderNotBelongingToGuest_ReturnsFailure()
    {
        // Arrange
        await SetupTestSessionAsync();
        await SetupTestOrderForDifferentGuestAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    #endregion

    #region GetOrdersByGuestIdAsync Tests

    [Fact]
    public async Task GetOrdersByGuestIdAsync_WithValidGuestId_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetOrdersByGuestIdAsync(_testGuestId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        var order = result.Value!.First();
        order.OrderId.Should().Be(_testOrderId);
    }

    [Fact]
    public async Task GetOrdersByGuestIdAsync_WithNoOrders_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetOrdersByGuestIdAsync(_testGuestId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrdersByGuestIdAsync_WithNonOrderedCarts_ExcludesNonOrderedCarts()
    {
        // Arrange
        await SetupTestNonOrderedCartAsync();

        // Act
        var result = await _service.GetOrdersByGuestIdAsync(_testGuestId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    #endregion

    #region GetOrderStatusAsync Tests

    [Fact]
    public async Task GetOrderStatusAsync_WithValidSessionAndOrder_ReturnsSuccess()
    {
        // Arrange
        await SetupTestSessionAsync();
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderStatusAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().Contain("received your order");
    }

    [Fact]
    public async Task GetOrderStatusAsync_WithInvalidSession_ReturnsFailure()
    {
        // Act - Set invalid user ID in mock
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(Guid.Empty);
        var result = await _service.GetCurrentGuestOrderStatusAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid or expired session");
    }

    [Fact]
    public async Task GetOrderStatusAsync_WithNonExistentOrder_ReturnsFailure()
    {
        // Arrange
        await SetupTestSessionAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderStatusAsync(Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    #endregion

    #region GetGuestOrderByGuestAsync Tests

    [Fact]
    public async Task GetGuestOrderByGuestAsync_WithValidGuestAndOrder_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetGuestOrderByGuestAsync(_testGuestId, _testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.OrderId.Should().Be(_testOrderId);
    }

    [Fact]
    public async Task GetGuestOrderByGuestAsync_WithNonExistentOrder_ReturnsFailure()
    {
        // Act
        var result = await _service.GetGuestOrderByGuestAsync(_testGuestId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    #endregion

    #region GetOrderStatusByGuestAsync Tests

    [Fact]
    public async Task GetOrderStatusByGuestAsync_WithValidGuestAndOrder_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetOrderStatusByGuestAsync(_testGuestId, _testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().Contain("received your order");
    }

    [Fact]
    public async Task GetOrderStatusByGuestAsync_WithNonExistentOrder_ReturnsFailure()
    {
        // Act
        var result = await _service.GetOrderStatusByGuestAsync(_testGuestId, Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    #endregion

    #region GetCurrentGuestOrdersAsync Tests

    [Fact]
    public async Task GetCurrentGuestOrdersAsync_WithValidUser_ReturnsSuccess()
    {
        // Arrange
        // Setup current user context to return the guest ID
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testGuestId);
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetCurrentGuestOrdersAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
    }

    #endregion

    #region GetCurrentGuestOrderAsync Tests

    [Fact]
    public async Task GetCurrentGuestOrderAsync_WithValidUserAndOrder_ReturnsSuccess()
    {
        // Arrange
        // Setup current user context to return the guest ID
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testGuestId);
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.OrderId.Should().Be(_testOrderId);
    }

    #endregion

    #region GetCurrentGuestOrderStatusAsync Tests

    [Fact]
    public async Task GetCurrentGuestOrderStatusAsync_WithValidUserAndOrder_ReturnsSuccess()
    {
        // Arrange
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testGuestId);
        await SetupTestOrderAsync();

        // Act
        var result = await _service.GetCurrentGuestOrderStatusAsync(_testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().Contain("received your order");
    }

    #endregion

    #region Helper Methods

    private async Task SeedTestDatabaseAsync()
    {
        // No specific seeding needed for GuestOrderService tests
        await _testContext.SaveChangesAsync();
    }

    private async Task<GuestLoginSession> SetupTestSessionAsync()
    {
        // First create a guest
        var guest = new GuestBuilder()
            .WithId(_testGuestId)
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithStatus(GuestStatus.CheckedIn)
            .WithIsCheckedIn(true)
            .Build();

        var session = new GuestLoginSessionBuilder()
            .WithTenantId(_testTenantId)
            .WithGuestId(_testGuestId)
            .WithHotelId(_testHotelId)
            .WithStatus(SessionStatus.Active)
            .WithIsTerminated(false)
            .WithExpiresAt(DateTime.UtcNow.AddHours(1))
            .Build();

        // Set the guest navigation property
        session.Guest = guest;

        _testContext.Guests.Add(guest);
        _testContext.GuestLoginSessions.Add(session);
        await _testContext.SaveChangesAsync();

        return session;
    }

    private async Task<GuestLoginSession> SetupTestExpiredSessionAsync()
    {
        var session = new GuestLoginSessionBuilder()
            .WithTenantId(_testTenantId)
            .WithGuestId(_testGuestId)
            .WithHotelId(_testHotelId)
            .WithStatus(SessionStatus.Active)
            .WithIsTerminated(false)
            .WithExpiresAt(DateTime.UtcNow.AddHours(-1)) // Expired
            .Build();

        _testContext.GuestLoginSessions.Add(session);
        await _testContext.SaveChangesAsync();

        return session;
    }

    private async Task<GuestLoginSession> SetupTestTerminatedSessionAsync()
    {
        var session = new GuestLoginSessionBuilder()
            .WithTenantId(_testTenantId)
            .WithGuestId(_testGuestId)
            .WithHotelId(_testHotelId)
            .WithStatus(SessionStatus.Active)
            .WithIsTerminated(true) // Terminated
            .WithExpiresAt(DateTime.UtcNow.AddHours(1))
            .Build();

        _testContext.GuestLoginSessions.Add(session);
        await _testContext.SaveChangesAsync();

        return session;
    }

    private async Task<RestaurantOrder> SetupTestOrderAsync()
    {
        // Create guest cart
        var cart = new GuestCartBuilder()
            .WithId(_testCartId)
            .WithTenantId(_testTenantId)
            .WithGuestId(_testGuestId)
            .WithHotelId(_testHotelId)
            .WithIsOrdered(true)
            .WithRestaurantOrderId(_testOrderId)
            .WithOrderedAt(DateTime.UtcNow)
            .WithOrderNumber($"ORD-{_testOrderId:N}")
            .Build();

        // Create restaurant order
        var order = new RestaurantOrderBuilder()
            .WithId(_testOrderId)
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithStatus(OrderStatus.Pending)
            .WithTotalAmount(25.50m)
            .WithCurrencyCode("USD")
            .WithPlacedAt(DateTime.UtcNow)
            .Build();

        // Add order item
        var orderItem = new RestaurantOrderItemBuilder()
            .WithRestaurantOrderId(_testOrderId)
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithMenuItemId(Guid.NewGuid())
            .WithNameSnapshot("Test Item")
            .WithQuantity(2)
            .WithUnitPrice(12.75m)
            .WithLineTotal(25.50m)
            .Build();

        order.Items.Add(orderItem);

        _testContext.GuestCarts.Add(cart);
        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();

        return order;
    }

    private async Task<RestaurantOrder> SetupTestOrderForDifferentGuestAsync()
    {
        var differentGuestId = Guid.NewGuid();

        // Create guest cart for different guest
        var cart = new GuestCartBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(_testTenantId)
            .WithGuestId(differentGuestId)
            .WithHotelId(_testHotelId)
            .WithIsOrdered(true)
            .WithRestaurantOrderId(_testOrderId)
            .WithOrderedAt(DateTime.UtcNow)
            .WithOrderNumber($"ORD-{_testOrderId:N}")
            .Build();

        // Create restaurant order
        var order = new RestaurantOrderBuilder()
            .WithId(_testOrderId)
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithStatus(OrderStatus.Pending)
            .WithTotalAmount(25.50m)
            .WithCurrencyCode("USD")
            .WithPlacedAt(DateTime.UtcNow)
            .Build();

        _testContext.GuestCarts.Add(cart);
        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();

        return order;
    }

    private async Task<GuestCart> SetupTestNonOrderedCartAsync()
    {
        var cart = new GuestCartBuilder()
            .WithId(_testCartId)
            .WithTenantId(_testTenantId)
            .WithGuestId(_testGuestId)
            .WithHotelId(_testHotelId)
            .WithIsOrdered(false) // Not ordered
            .WithRestaurantOrderId(null)
            .Build();

        _testContext.GuestCarts.Add(cart);
        await _testContext.SaveChangesAsync();

        return cart;
    }

    #endregion
}
