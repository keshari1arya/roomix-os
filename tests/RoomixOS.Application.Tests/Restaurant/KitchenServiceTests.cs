using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;
using RoomixOS.Tests.Helpers.Builders;

namespace RoomixOS.Application.Tests.Restaurant;

/// <summary>
/// Unit tests for KitchenService
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class KitchenServiceTests : IClassFixture<UnitTestDatabaseFixture>, IAsyncLifetime, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly RoomixDbContext _testContext;
    private readonly KitchenService _service;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly Mock<ILogger<KitchenService>> _mockLogger;
    private readonly Mock<IRestaurantEventLoggingService> _mockEventLoggingService;

    // Test constants
    private readonly Guid _testTenantId = Guid.NewGuid();
    private readonly Guid _testUserId = Guid.NewGuid();
    private readonly Guid _testHotelId = Guid.NewGuid();
    private readonly Guid _testRestaurantId = Guid.NewGuid();
    private readonly Guid _testMenuId = Guid.NewGuid();
    private readonly Guid _testOrderId = Guid.NewGuid();

    public KitchenServiceTests(UnitTestDatabaseFixture databaseFixture)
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
        _mockLogger = new Mock<ILogger<KitchenService>>();
        _mockEventLoggingService = new Mock<IRestaurantEventLoggingService>();

        // Setup current user context
        _mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        _mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);
        _mockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);

        // Create service instance with real database context
        _service = new KitchenService(
            _testContext,
            _testContext,
            _mockCurrentUserContext.Object,
            _mockEventLoggingService.Object);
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

    #region GetActiveOrdersAsync Tests

    [Fact]
    public async Task GetActiveOrdersAsync_WithValidHotelId_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        var order = result.Value!.First();
        order.Id.Should().Be(_testOrderId);
        order.HotelId.Should().Be(_testHotelId);
        order.Status.Should().Be(OrderStatus.Pending);
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WithSpecificStatus_ReturnsFilteredOrders()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);
        await SetupTestOrderAsync(OrderStatus.Accepted, Guid.NewGuid());

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, OrderStatus.Accepted);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().Status.Should().Be(OrderStatus.Accepted);
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WithNoOrders_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WithDifferentTenant_ReturnsEmptyList()
    {
        // Arrange
        var differentTenantId = Guid.NewGuid();
        var order = new RestaurantOrderBuilder()
            .WithTenantId(differentTenantId)
            .WithHotelId(_testHotelId)
            .WithStatus(OrderStatus.Pending)
            .Build();
        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WithDeletedOrder_ExcludesDeletedOrder()
    {
        // Arrange
        var order = new RestaurantOrderBuilder()
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithStatus(OrderStatus.Pending)
            .WithDeletedAt(DateTime.UtcNow)
            .Build();
        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WithCompletedOrders_ExcludesCompletedOrders()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Delivered);
        await SetupTestOrderAsync(OrderStatus.Cancelled, Guid.NewGuid());

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().BeEmpty();
    }

    #endregion

    #region UpdateOrderStatusAsync Tests

    [Fact]
    public async Task UpdateOrderStatusAsync_WithValidTransition_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Accepted,
            Reason = "Order accepted by kitchen"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testOrderId);
        result.Value.Status.Should().Be(OrderStatus.Accepted);
        result.Value.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithInvalidTransition_ReturnsBadRequest()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Delivered, // Invalid: can't go from Pending to Delivered
            Reason = "Invalid transition"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid status transition");
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithNonExistentOrder_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Accepted,
            Reason = "Order accepted"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, Guid.NewGuid(), request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithDifferentTenant_ReturnsNotFound()
    {
        // Arrange
        var differentTenantId = Guid.NewGuid();
        var order = new RestaurantOrderBuilder()
            .WithTenantId(differentTenantId)
            .WithHotelId(_testHotelId)
            .WithStatus(OrderStatus.Pending)
            .Build();
        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();

        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Accepted,
            Reason = "Order accepted"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, order.Id, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order not found");
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithValidTransition_UpdatesTimestamps()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Accepted,
            Reason = "Order accepted"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Verify order was updated in database
        var updatedOrder = await _testContext.RestaurantOrders.FindAsync(_testOrderId);
        updatedOrder.Should().NotBeNull();
        updatedOrder!.Status.Should().Be(OrderStatus.Accepted);
        updatedOrder.AcceptedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithReadyStatus_SetsReadyAt()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Preparing);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Ready,
            Reason = "Order ready for delivery"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Verify order was updated in database
        var updatedOrder = await _testContext.RestaurantOrders.FindAsync(_testOrderId);
        updatedOrder.Should().NotBeNull();
        updatedOrder!.Status.Should().Be(OrderStatus.Ready);
        updatedOrder.ReadyAt.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithDeliveredStatus_SetsDeliveredAt()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Ready);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Delivered,
            Reason = "Order delivered"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Verify order was updated in database
        var updatedOrder = await _testContext.RestaurantOrders.FindAsync(_testOrderId);
        updatedOrder.Should().NotBeNull();
        updatedOrder!.Status.Should().Be(OrderStatus.Delivered);
        updatedOrder.DeliveredAt.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithValidTransition_CreatesStatusHistory()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Accepted,
            Reason = "Order accepted by kitchen"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        // Verify status history was created
        var statusHistory = await _testContext.OrderStatusHistories
            .FirstOrDefaultAsync(h => h.RestaurantOrderId == _testOrderId);
        statusHistory.Should().NotBeNull();
        statusHistory!.FromStatus.Should().Be(OrderStatus.Pending);
        statusHistory.ToStatus.Should().Be(OrderStatus.Accepted);
        statusHistory.ChangedByStaffId.Should().Be(_testUserId);
        statusHistory.Reason.Should().Be("Order accepted by kitchen");
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithRejectedTransition_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Pending);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Rejected,
            Reason = "Order rejected - item unavailable"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be(OrderStatus.Rejected);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithPreparingTransition_ReturnsSuccess()
    {
        // Arrange
        await SetupTestOrderAsync(OrderStatus.Accepted);
        var request = new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Preparing,
            Reason = "Order being prepared"
        };

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be(OrderStatus.Preparing);
    }

    #endregion

    #region Helper Methods

    private async Task SeedTestDatabaseAsync()
    {
        // No specific seeding needed for KitchenService tests
        await _testContext.SaveChangesAsync();
    }

    private async Task<RestaurantOrder> SetupTestOrderAsync(OrderStatus status, Guid? orderId = null)
    {
        var order = new RestaurantOrderBuilder()
            .WithId(orderId ?? _testOrderId)
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithRestaurantId(_testRestaurantId)
            .WithMenuId(_testMenuId)
            .WithStatus(status)
            .WithOrderType(OrderType.RoomService)
            .WithTotalAmount(25.50m)
            .WithCurrencyCode("USD")
            .WithPlacedAt(DateTime.UtcNow)
            .Build();

        // Add order item
        var orderItem = new RestaurantOrderItemBuilder()
            .WithRestaurantOrderId(order.Id)
            .WithTenantId(_testTenantId)
            .WithHotelId(_testHotelId)
            .WithMenuItemId(Guid.NewGuid())
            .WithNameSnapshot("Test Item")
            .WithQuantity(2)
            .WithUnitPrice(12.75m)
            .WithLineTotal(25.50m)
            .WithEstimatedPrepMinutes(15)
            .Build();

        order.Items.Add(orderItem);

        _testContext.RestaurantOrders.Add(order);
        await _testContext.SaveChangesAsync();

        return order;
    }

    #endregion
}
