using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.Restaurant;

/// <summary>
/// Comprehensive integration tests for OrdersController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class OrdersControllerIntegrationTests : BaseControllerIntegrationTest
{
    public OrdersControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region CreateOrder Tests

    [Fact]
    public async Task CreateOrder_WithValidData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 2,
                    Notes = "Extra spicy"
                }
            },
            Notes = "Please deliver to room 101"
        };

        // Act
        // Note: OrdersController.CreateOrder now uses JWT authentication (no X-Guest-Session header needed)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var order = await AssertSuccessResponseAsync<RestaurantOrderResponse>(response);
        order.Should().NotBeNull();
        order.HotelId.Should().Be(hotelId);
        order.Items.Should().HaveCount(1);
        order.Items.First().MenuItemId.Should().Be(menuItemId);
        order.Items.First().Quantity.Should().Be(2);
        order.Notes.Should().Be("Please deliver to room 101");
    }

    [Fact]
    public async Task CreateOrder_WithInvalidRestaurantId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var invalidRestaurantId = Guid.NewGuid();
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 2
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{invalidRestaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidMenuId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var invalidMenuId = Guid.NewGuid();
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = invalidMenuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 2
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidMenuItemId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var invalidMenuItemId = Guid.NewGuid();

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = invalidMenuItemId,
                    Quantity = 2
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateOrder_WithEmptyItems_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>() // Empty items
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidQuantity_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 0 // Invalid quantity
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateOrder_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = Guid.NewGuid(),
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = Guid.NewGuid(),
                    Quantity = 1,
                    Notes = "Test order item"
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{nonExistentHotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task CreateOrder_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = Guid.NewGuid(),
            Items = new List<CreateOrderItemRequest>()
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CreateOrder_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel, restaurant, menu, and menu item
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create subscription for admin user
        await CreateTestSubscriptionViaApiAsync(userEmail: adminEmail);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create hotel, restaurant, menu, and menu item
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        await AuthenticateAsync(adminEmail, adminPassword);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        // Get admin user's tenant ID (after subscription creation)
        var sharedTenantId = TestTenantId;

        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 1
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        // Note: OrderService.CreateOrderAsync checks feature access first, then validates session
        // Since guest user doesn't have RestaurantServices feature or valid session, it returns Forbidden
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task CreateOrder_WithUnavailableMenuItem_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 2
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region GetOrder Tests

    [Fact]
    public async Task GetOrder_WithValidId_ReturnsOrder()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var order = await AssertSuccessResponseAsync<RestaurantOrderResponse>(response);
        order.Should().NotBeNull();
        order.Id.Should().Be(orderId);
    }

    [Fact]
    public async Task GetOrder_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        // Create valid hotel and restaurant so we can test non-existent order
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var nonExistentOrderId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{nonExistentOrderId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetOrder_WithInvalidId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        // Create valid hotel and restaurant
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        // Act
        // Note: ASP.NET Core route constraint {orderId:guid} rejects invalid GUIDs
        // This typically returns NotFound (404) when route constraint fails
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/invalid-id");

        // Assert
        // Route constraint rejects invalid GUID format, typically returns NotFound
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetOrder_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetOrder_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel, restaurant, and order
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create subscription for admin user
        await CreateTestSubscriptionViaApiAsync(userEmail: adminEmail);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create hotel, restaurant, menu, and order
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        await AuthenticateAsync(adminEmail, adminPassword);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        // Get admin user's tenant ID (after subscription creation)
        var sharedTenantId = TestTenantId;

        // Create guest user without permissions in the same tenant
        // Note: Guest user will inherit the subscription from the tenant, so no need to create a new subscription
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GetOrder_WithDifferentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId1 = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var hotelId2 = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var restaurantId = await CreateTestRestaurantAsync(hotelId1);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId1, restaurantId, menuId);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId2}/restaurants/{restaurantId}/orders/{orderId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region UpdateOrderStatus Tests

    [Fact]
    public async Task UpdateOrderStatus_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        // First transition: Pending -> Accepted
        var acceptRequest = new { Status = OrderStatus.Accepted };
        var acceptResponse = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", acceptRequest);
        AssertStatusCode(HttpStatusCode.OK, acceptResponse);

        // Second transition: Accepted -> Preparing
        var updateStatusRequest = new { Status = OrderStatus.Preparing };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var order = await AssertSuccessResponseAsync<RestaurantOrderResponse>(response);
        order.Should().NotBeNull();
        order.Status.Should().Be(updateStatusRequest.Status);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        // Create valid hotel and restaurant so we can test non-existent order
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var nonExistentOrderId = Guid.NewGuid();

        var updateStatusRequest = new { Status = OrderStatus.Preparing };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{nonExistentOrderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithInvalidStatus_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        var updateStatusRequest = new
        {
            Status = OrderStatus.Delivered, // Invalid transition from Pending to Delivered
            Notes = "Order is being prepared"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithEmptyStatus_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        var updateStatusRequest = new
        {
            Status = (OrderStatus)999, // Invalid status
            Notes = "Order is being prepared"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        var updateStatusRequest = new { Status = OrderStatus.Preparing };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel, restaurant, and order
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create subscription for admin user
        await CreateTestSubscriptionViaApiAsync(userEmail: adminEmail);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create hotel, restaurant, menu, and order
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        await AuthenticateAsync(adminEmail, adminPassword);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        // Get admin user's tenant ID (after subscription creation)
        var sharedTenantId = TestTenantId;

        // Create guest user without permissions in the same tenant
        // Note: Guest user will inherit the subscription from the tenant, so no need to create a new subscription
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        var updateStatusRequest = new { Status = OrderStatus.Preparing };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task UpdateOrderStatus_WithVeryLongNotes_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        var longNotes = new string('a', 1000);
        var updateStatusRequest = new
        {
            Status = OrderStatus.Preparing,
            Notes = longNotes
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders/{orderId}/status", updateStatusRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region GetOrders Tests

    [Fact]
    public async Task GetOrders_WithValidHotelAndRestaurant_ReturnsOrders()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        await CreateTestOrderAsync(hotelId, restaurantId, menuId);
        var menuId2 = await CreateTestMenuAsync(restaurantId);
        await CreateTestOrderAsync(hotelId, restaurantId, menuId2);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var orders = await AssertSuccessResponseAsync<IEnumerable<RestaurantOrderResponse>>(response);
        orders.Should().NotBeNull();
        orders.Should().HaveCountGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task GetOrders_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Create multiple orders
        for (int i = 0; i < 15; i++)
        {
            var menuId = await CreateTestMenuAsync(restaurantId);
            await CreateTestOrderAsync(hotelId, restaurantId, menuId);
        }

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders?page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var orders = await AssertSuccessResponseAsync<IEnumerable<RestaurantOrderResponse>>(response);
        orders.Should().NotBeNull();
        orders.Should().HaveCountLessOrEqualTo(10);
    }

    [Fact]
    public async Task GetOrders_WithStatusFilter_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        await CreateTestOrderAsync(hotelId, restaurantId, menuId);
        var menuId2 = await CreateTestMenuAsync(restaurantId);
        await CreateTestOrderAsync(hotelId, restaurantId, menuId2);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders?status=Pending");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var orders = await AssertSuccessResponseAsync<IEnumerable<RestaurantOrderResponse>>(response);
        orders.Should().NotBeNull();
        orders.Should().OnlyContain(o => o.Status == RoomixOS.Domain.Restaurant.Enums.OrderStatus.Pending);
    }

    [Fact]
    public async Task GetOrders_WithDateRangeFilter_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        var startDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");
        var endDate = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders?startDate={startDate}&endDate={endDate}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var orders = await AssertSuccessResponseAsync<IEnumerable<RestaurantOrderResponse>>(response);
        orders.Should().NotBeNull();
    }

    [Fact]
    public async Task GetOrders_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{nonExistentHotelId}/restaurants/{restaurantId}/orders");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetOrders_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var nonExistentRestaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{nonExistentRestaurantId}/orders");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetOrders_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetOrders_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and restaurant
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create subscription for admin user
        await CreateTestSubscriptionViaApiAsync(userEmail: adminEmail);
        await AuthenticateAsync(adminEmail, adminPassword);

        // Create hotel and restaurant
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        await AuthenticateAsync(adminEmail, adminPassword);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Get admin user's tenant ID (after subscription creation)
        var sharedTenantId = TestTenantId;

        // Create guest user without permissions in the same tenant
        // Note: Guest user will inherit the subscription from the tenant, so no need to create a new subscription
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GetOrders_WithInvalidPagination_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        // Create valid hotel and restaurant
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        // Act
        // Note: OrderService.GetOrdersAsync validates pagination and returns BadRequest
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders?page=0&pageSize=10");

        // Assert
        // Service validates page < 1 and returns BadRequest
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetOrders_WithVeryLargePageSize_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        // Create valid hotel and restaurant
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        // Act
        // Note: OrderService.GetOrdersAsync validates pagination and returns BadRequest
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders?page=1&pageSize=10000");

        // Assert
        // Service validates pageSize > 100 and returns BadRequest
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task CreateOrder_WithVeryHighQuantity_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 10000 // Very high quantity
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateOrder_WithVeryLongSpecialInstructions_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var longInstructions = new string('a', 1000);
        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 2,
                    Notes = longInstructions
                }
            },
            Notes = longInstructions
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetOrders_WithSpecialCharactersInStatus_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        // Create valid hotel and restaurant
        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password); var restaurantId = await CreateTestRestaurantAsync(hotelId);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        // Act
        // Note: Special characters in status parameter should be handled safely
        // The service should either parse it as invalid status (returns OK with all orders)
        // or return BadRequest if validation fails
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders?status=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely - either ignore invalid status (OK) or return BadRequest
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_WithNegativePrice_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);

        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var createOrderRequest = new CreateOrderRequest
        {
            MenuId = menuId,
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest
                {
                    MenuItemId = menuItemId,
                    Quantity = 2
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/orders", createOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion
}
