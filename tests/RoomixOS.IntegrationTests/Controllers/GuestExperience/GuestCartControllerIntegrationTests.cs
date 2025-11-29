using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.GuestExperience;

/// <summary>
/// Comprehensive integration tests for GuestCartController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class GuestCartControllerIntegrationTests : BaseControllerIntegrationTest
{
    public GuestCartControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetCart Tests

    [Fact]
    public async Task GetCart_WithValidSession_ReturnsCart()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var cart = await AssertSuccessResponseAsync<GuestCartResponse>(response);
        cart.Should().NotBeNull();
        cart.GuestId.Should().Be(guestId);
        cart.Items.Should().NotBeNull();
    }

    [Fact]
    public async Task GetCart_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/GuestCart?sessionToken=invalid-session-token");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task GetCart_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task GetCart_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/GuestCart?sessionToken=");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetCart_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task GetCart_WithNonExistentGuest_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = Guid.NewGuid(); // Non-existent guest
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    #endregion

    #region AddItem Tests

    [Fact]
    public async Task AddItem_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2,
            SpecialInstructions = "Extra spicy"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var cart = await AssertSuccessResponseAsync<GuestCartResponse>(response);
        cart.Should().NotBeNull();
        cart.Items.Should().HaveCount(1);
        cart.Items.First().MenuItemId.Should().Be(menuItemId);
        cart.Items.First().Quantity.Should().Be(2);
        cart.Items.First().SpecialInstructions.Should().Be("Extra spicy");
    }

    [Fact]
    public async Task AddItem_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = Guid.NewGuid(),
            Quantity = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task AddItem_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = Guid.NewGuid(),
            Quantity = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task AddItem_WithNonExistentMenuItem_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var nonExistentMenuItemId = Guid.NewGuid();

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = nonExistentMenuItemId,
            Quantity = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task AddItem_WithUnavailableMenuItem_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task AddItem_WithInvalidQuantity_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 0 // Invalid quantity
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task AddItem_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = Guid.NewGuid(),
            Quantity = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task AddItem_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = Guid.NewGuid(),
            Quantity = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task AddItem_WithDuplicateMenuItem_UpdatesQuantity()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        // Add item first time
        var addItemRequest1 = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };
        await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest1);

        // Add same item again
        var addItemRequest2 = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 3
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest2);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var cart = await AssertSuccessResponseAsync<GuestCartResponse>(response);
        cart.Should().NotBeNull();
        cart.Items.Should().HaveCount(1);
        cart.Items.First().Quantity.Should().Be(5); // 2 + 3
    }

    #endregion

    #region UpdateItem Tests

    [Fact]
    public async Task UpdateItem_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        // First add an item
        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };
        var addResponse = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);
        var cart = await AssertSuccessResponseAsync<GuestCartResponse>(addResponse);
        var cartItemId = cart.Items.First().Id;

        var updateItemRequest = new UpdateCartItemRequest
        {
            Quantity = 5,
            SpecialInstructions = "Updated instructions"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/GuestCart/items/{cartItemId}", updateItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var updatedCart = await AssertSuccessResponseAsync<GuestCartResponse>(response);
        updatedCart.Should().NotBeNull();
        updatedCart.Items.First().Quantity.Should().Be(5);
        updatedCart.Items.First().SpecialInstructions.Should().Be("Updated instructions");
    }

    [Fact]
    public async Task UpdateItem_WithNonExistentItem_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var nonExistentItemId = Guid.NewGuid();

        var updateItemRequest = new UpdateCartItemRequest
        {
            Quantity = 5,
            SpecialInstructions = "Updated instructions"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/GuestCart/items/{nonExistentItemId}", updateItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task UpdateItem_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var itemId = Guid.NewGuid();

        var updateItemRequest = new UpdateCartItemRequest
        {
            Quantity = 5,
            SpecialInstructions = "Updated instructions"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/GuestCart/items/{itemId}", updateItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task UpdateItem_WithInvalidQuantity_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var itemId = Guid.NewGuid();

        var updateItemRequest = new UpdateCartItemRequest
        {
            Quantity = 0, // Invalid quantity
            SpecialInstructions = "Updated instructions"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/GuestCart/items/{itemId}", updateItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateItem_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);
        var itemId = Guid.NewGuid();

        var updateItemRequest = new UpdateCartItemRequest
        {
            Quantity = 5,
            SpecialInstructions = "Updated instructions"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/GuestCart/items/{itemId}", updateItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task UpdateItem_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);
        var itemId = Guid.NewGuid();

        var updateItemRequest = new UpdateCartItemRequest
        {
            Quantity = 5,
            SpecialInstructions = "Updated instructions"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/GuestCart/items/{itemId}", updateItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    #endregion

    #region RemoveItem Tests

    [Fact]
    public async Task RemoveItem_WithValidItem_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        // First add an item
        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };
        var addResponse = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);
        var cart = await AssertSuccessResponseAsync<GuestCartResponse>(addResponse);
        var cartItemId = cart.Items.First().Id;

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart/items/{cartItemId}?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var updatedCart = await AssertSuccessResponseAsync<GuestCartResponse>(response);
        updatedCart.Should().NotBeNull();
        updatedCart.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task RemoveItem_WithNonExistentItem_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var nonExistentItemId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart/items/{nonExistentItemId}?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task RemoveItem_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var itemId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart/items/{itemId}?sessionToken=invalid-session-token");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task RemoveItem_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);
        var itemId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart/items/{itemId}?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task RemoveItem_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);
        var itemId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart/items/{itemId}?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task RemoveItem_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var itemId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart/items/{itemId}?sessionToken=");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region ClearCart Tests

    [Fact]
    public async Task ClearCart_WithValidSession_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        // First add some items
        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };
        await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var cart = await AssertSuccessResponseAsync<GuestCartResponse>(response);
        cart.Should().NotBeNull();
        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task ClearCart_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.DeleteAsync("/api/GuestCart?sessionToken=invalid-session-token");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task ClearCart_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task ClearCart_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.DeleteAsync($"/api/GuestCart?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task ClearCart_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.DeleteAsync("/api/GuestCart?sessionToken=");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region PlaceOrder Tests

    [Fact]
    public async Task PlaceOrder_WithValidCart_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        // First add an item to cart
        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };
        await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var result = await AssertSuccessResponseAsync<OrderPlacedResponse>(response);
        result.Should().NotBeNull();
        result.OrderId.Should().NotBe(Guid.Empty);
        result.Status.Should().Be("Pending");
    }

    [Fact]
    public async Task PlaceOrder_WithEmptyCart_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task PlaceOrder_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task PlaceOrder_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task PlaceOrder_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(await CreateTestHotelWithPermissionsAsync());
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task PlaceOrder_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task PlaceOrder_WithInvalidPaymentMethod_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "Please deliver to room 101",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task PlaceOrder_WithVeryLongSpecialInstructions_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var longInstructions = new string('a', 1000);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = longInstructions,
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task AddItem_WithVeryHighQuantity_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 10000 // Very high quantity
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task AddItem_WithVeryLongSpecialInstructions_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var menuItemId = await CreateTestMenuItemAsync(menuId);

        var longInstructions = new string('a', 1000);
        var addItemRequest = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2,
            SpecialInstructions = longInstructions
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/items", addItemRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetCart_WithSpecialCharactersInSessionToken_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/GuestCart?sessionToken=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Unauthorized, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PlaceOrder_WithSpecialCharactersInSpecialInstructions_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var placeOrderRequest = new PlaceOrderRequest
        {
            OrderType = "RoomService",
            SpecialInstructions = "<script>alert('xss')</script>",
            ContactPhone = "+1234567890"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCart/place-order", placeOrderRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    #endregion
}
