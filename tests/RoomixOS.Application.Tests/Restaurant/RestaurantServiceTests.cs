using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Tests.Restaurant;

/// <summary>
/// Unit tests for RestaurantService (Facade Service)
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class RestaurantServiceTests
{
    private readonly RestaurantService _service;
    private readonly Mock<IMenuService> _mockMenuService;
    private readonly Mock<IOrderService> _mockOrderService;
    private readonly Mock<IKitchenService> _mockKitchenService;

    // Test constants
    private readonly Guid _testHotelId = Guid.NewGuid();
    private readonly Guid _testRestaurantId = Guid.NewGuid();
    private readonly Guid _testMenuId = Guid.NewGuid();
    private readonly Guid _testOrderId = Guid.NewGuid();

    public RestaurantServiceTests()
    {
        // Setup mocks
        _mockMenuService = new Mock<IMenuService>();
        _mockOrderService = new Mock<IOrderService>();
        _mockKitchenService = new Mock<IKitchenService>();

        // Create service instance
        _service = new RestaurantService(
            _mockMenuService.Object,
            _mockOrderService.Object,
            _mockKitchenService.Object);
    }

    #region Menu Service Delegation Tests

    [Fact]
    public async Task GetMenusAsync_DelegatesToMenuService()
    {
        // Arrange
        var expectedMenus = new List<MenuResponse>
        {
            new() { Id = _testMenuId, Name = "Test Menu" }
        };
        _mockMenuService.Setup(x => x.GetMenusAsync(_testHotelId, _testRestaurantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<MenuResponse>>.Success(expectedMenus));

        // Act
        var result = await _service.GetMenusAsync(_testHotelId, _testRestaurantId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().Id.Should().Be(_testMenuId);
        _mockMenuService.Verify(x => x.GetMenusAsync(_testHotelId, _testRestaurantId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetMenuAsync_DelegatesToMenuService()
    {
        // Arrange
        var expectedMenu = new MenuResponse { Id = _testMenuId, Name = "Test Menu" };
        _mockMenuService.Setup(x => x.GetMenuAsync(_testHotelId, _testRestaurantId, _testMenuId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<MenuResponse>.Success(expectedMenu));

        // Act
        var result = await _service.GetMenuAsync(_testHotelId, _testRestaurantId, _testMenuId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testMenuId);
        _mockMenuService.Verify(x => x.GetMenuAsync(_testHotelId, _testRestaurantId, _testMenuId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateMenuAsync_DelegatesToMenuService()
    {
        // Arrange
        var request = new CreateMenuRequest { Name = "Test Menu" };
        var expectedMenu = new MenuResponse { Id = _testMenuId, Name = "Test Menu" };
        _mockMenuService.Setup(x => x.CreateMenuAsync(_testHotelId, _testRestaurantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<MenuResponse>.Success(expectedMenu));

        // Act
        var result = await _service.CreateMenuAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testMenuId);
        _mockMenuService.Verify(x => x.CreateMenuAsync(_testHotelId, _testRestaurantId, request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateMenuAsync_DelegatesToMenuService()
    {
        // Arrange
        var request = new UpdateMenuRequest { Name = "Updated Menu" };
        var expectedMenu = new MenuResponse { Id = _testMenuId, Name = "Updated Menu" };
        _mockMenuService.Setup(x => x.UpdateMenuAsync(_testHotelId, _testRestaurantId, _testMenuId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<MenuResponse>.Success(expectedMenu));

        // Act
        var result = await _service.UpdateMenuAsync(_testHotelId, _testRestaurantId, _testMenuId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testMenuId);
        _mockMenuService.Verify(x => x.UpdateMenuAsync(_testHotelId, _testRestaurantId, _testMenuId, request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SetMenuActiveStatusAsync_DelegatesToMenuService()
    {
        // Arrange
        _mockMenuService.Setup(x => x.SetMenuActiveStatusAsync(_testHotelId, _testRestaurantId, _testMenuId, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        // Act
        var result = await _service.SetMenuActiveStatusAsync(_testHotelId, _testRestaurantId, _testMenuId, true);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _mockMenuService.Verify(x => x.SetMenuActiveStatusAsync(_testHotelId, _testRestaurantId, _testMenuId, true, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region Order Service Delegation Tests

    [Fact]
    public async Task CreateOrderAsync_DelegatesToOrderService()
    {
        // Arrange
        var request = new CreateOrderRequest { MenuId = _testMenuId };
        var expectedOrder = new RestaurantOrderResponse { Id = _testOrderId, Status = OrderStatus.Pending };
        _mockOrderService.Setup(x => x.CreateOrderAsync(_testHotelId, _testRestaurantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<RestaurantOrderResponse>.Success(expectedOrder));

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testOrderId);
        _mockOrderService.Verify(x => x.CreateOrderAsync(_testHotelId, _testRestaurantId, request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetOrderAsync_DelegatesToOrderService()
    {
        // Arrange
        var expectedOrder = new RestaurantOrderResponse { Id = _testOrderId, Status = OrderStatus.Pending };
        _mockOrderService.Setup(x => x.GetOrderAsync(_testHotelId, _testRestaurantId, _testOrderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<RestaurantOrderResponse>.Success(expectedOrder));

        // Act
        var result = await _service.GetOrderAsync(_testHotelId, _testRestaurantId, _testOrderId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testOrderId);
        _mockOrderService.Verify(x => x.GetOrderAsync(_testHotelId, _testRestaurantId, _testOrderId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrderFromGuestCartAsync_DelegatesToOrderService()
    {
        // Arrange
        var request = new CreateOrderFromCartRequest { GuestCartId = Guid.NewGuid(), GuestId = Guid.NewGuid() };
        var expectedOrder = new RestaurantOrderResponse { Id = _testOrderId, Status = OrderStatus.Pending };
        _mockOrderService.Setup(x => x.CreateOrderFromGuestCartAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<RestaurantOrderResponse>.Success(expectedOrder));

        // Act
        var result = await _service.CreateOrderFromGuestCartAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testOrderId);
        _mockOrderService.Verify(x => x.CreateOrderFromGuestCartAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region Kitchen Service Delegation Tests

    [Fact]
    public async Task GetActiveOrdersAsync_DelegatesToKitchenService()
    {
        // Arrange
        var expectedOrders = new List<KitchenOrderResponse>
        {
            new() { Id = _testOrderId, Status = OrderStatus.Pending }
        };
        _mockKitchenService.Setup(x => x.GetActiveOrdersAsync(_testHotelId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<KitchenOrderResponse>>.Success(expectedOrders));

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().Id.Should().Be(_testOrderId);
        _mockKitchenService.Verify(x => x.GetActiveOrdersAsync(_testHotelId, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WithStatus_DelegatesToKitchenService()
    {
        // Arrange
        var expectedOrders = new List<KitchenOrderResponse>
        {
            new() { Id = _testOrderId, Status = OrderStatus.Accepted }
        };
        _mockKitchenService.Setup(x => x.GetActiveOrdersAsync(_testHotelId, OrderStatus.Accepted, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<KitchenOrderResponse>>.Success(expectedOrders));

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, OrderStatus.Accepted);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().Id.Should().Be(_testOrderId);
        _mockKitchenService.Verify(x => x.GetActiveOrdersAsync(_testHotelId, OrderStatus.Accepted, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_DelegatesToKitchenService()
    {
        // Arrange
        var request = new UpdateOrderStatusRequest { Status = OrderStatus.Accepted, Reason = "Order accepted" };
        var expectedOrder = new KitchenOrderResponse { Id = _testOrderId, Status = OrderStatus.Accepted };
        _mockKitchenService.Setup(x => x.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<KitchenOrderResponse>.Success(expectedOrder));

        // Act
        var result = await _service.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(_testOrderId);
        _mockKitchenService.Verify(x => x.UpdateOrderStatusAsync(_testHotelId, _testOrderId, request, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task GetMenusAsync_WhenMenuServiceFails_ReturnsFailure()
    {
        // Arrange
        _mockMenuService.Setup(x => x.GetMenusAsync(_testHotelId, _testRestaurantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<MenuResponse>>.Failure("Menu service error"));

        // Act
        var result = await _service.GetMenusAsync(_testHotelId, _testRestaurantId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Menu service error");
    }

    [Fact]
    public async Task CreateOrderAsync_WhenOrderServiceFails_ReturnsFailure()
    {
        // Arrange
        var request = new CreateOrderRequest { MenuId = _testMenuId };
        _mockOrderService.Setup(x => x.CreateOrderAsync(_testHotelId, _testRestaurantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<RestaurantOrderResponse>.Failure("Order service error"));

        // Act
        var result = await _service.CreateOrderAsync(_testHotelId, _testRestaurantId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Order service error");
    }

    [Fact]
    public async Task GetActiveOrdersAsync_WhenKitchenServiceFails_ReturnsFailure()
    {
        // Arrange
        _mockKitchenService.Setup(x => x.GetActiveOrdersAsync(_testHotelId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<KitchenOrderResponse>>.Failure("Kitchen service error"));

        // Act
        var result = await _service.GetActiveOrdersAsync(_testHotelId, null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Kitchen service error");
    }

    #endregion
}
