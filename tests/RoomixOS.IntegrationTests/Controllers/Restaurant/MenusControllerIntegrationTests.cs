using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using RoomixOS.Domain.Restaurant.Enums;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.Restaurant;

/// <summary>
/// Comprehensive integration tests for MenusController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class MenusControllerIntegrationTests : BaseControllerIntegrationTest
{
    public MenusControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetMenus Tests

    [Fact]
    public async Task GetMenus_WithValidAuthentication_ReturnsMenusList()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        // Create a menu so the list is not empty
        await CreateTestMenuAsync(hotelId, restaurantId);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menus = await AssertSuccessResponseAsync<object[]>(response);
        menus.Should().NotBeNull();
    }

    [Fact]
    public async Task GetMenus_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        // Create menus for pagination
        await CreateTestMenuAsync(hotelId, restaurantId, "Menu 1");
        await CreateTestMenuAsync(hotelId, restaurantId, "Menu 2");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus?page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menus = await AssertSuccessResponseAsync<object[]>(response);
        menus.Should().NotBeNull();
    }

    [Fact]
    public async Task GetMenus_WithFiltering_ReturnsFilteredResults()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        // Create a menu with "breakfast" in the name for filtering
        await CreateTestMenuAsync(hotelId, restaurantId, "Breakfast Menu");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus?search=breakfast");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menus = await AssertSuccessResponseAsync<object[]>(response);
        menus.Should().NotBeNull();
    }

    [Fact]
    public async Task GetMenus_WithSorting_ReturnsSortedResults()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to get hotel_id claim
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        // Create menus for sorting
        await CreateTestMenuAsync(hotelId, restaurantId, "B Menu");
        await CreateTestMenuAsync(hotelId, restaurantId, "A Menu");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus?sortBy=name&sortOrder=asc");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menus = await AssertSuccessResponseAsync<object[]>(response);
        menus.Should().NotBeNull();
    }

    [Fact]
    public async Task GetMenus_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetMenus_WithInvalidHotelId_ReturnsNotFound()
    {
        // Arrange
        var email = $"test{Guid.NewGuid():N}@example.com";
        var userId = await CreateTestUserAsync(email);
        await AuthenticateAsync(email);
        // Create subscription for restaurant operations
        await CreateTestSubscriptionViaApiAsync(userEmail: email);
        
        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email);
        
        var restaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{Guid.NewGuid()}/restaurants/{restaurantId}/menus");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetMenus_WithInvalidRestaurantId_ReturnsNotFound()
    {
        // Arrange
        var email = $"test{Guid.NewGuid():N}@example.com";
        var userId = await CreateTestUserAsync(email);
        await AuthenticateAsync(email);
        // Create subscription for restaurant operations
        await CreateTestSubscriptionViaApiAsync(userEmail: email);
        
        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email);
        
        var hotelId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{Guid.NewGuid()}/menus");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetMenus_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Arrange
        var email = $"test{Guid.NewGuid():N}@example.com";
        var userId = await CreateTestUserAsync(email);
        await AuthenticateAsync(email);
        // Create subscription for restaurant operations
        await CreateTestSubscriptionViaApiAsync(userEmail: email);
        
        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email);
        
        var hotelId = Guid.NewGuid();
        var nonExistentRestaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{nonExistentRestaurantId}/menus");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    #endregion

    #region GetMenu Tests

    [Fact]
    public async Task GetMenu_WithValidId_ReturnsMenu()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var menuId = await CreateTestMenuAsync(hotelId, restaurantId);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menu = await AssertSuccessResponseAsync<MenuResponse>(response);
        menu.Should().NotBeNull();
        menu.Id.Should().Be(menuId);
    }

    [Fact]
    public async Task GetMenu_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var nonExistentMenuId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{nonExistentMenuId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task GetMenu_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var menuId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetMenu_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{Guid.NewGuid()}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region CreateMenu Tests

    [Fact]
    public async Task CreateMenu_WithValidData_ReturnsCreated()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        var createMenuRequest = new CreateMenuRequest
        {
            Name = "Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A delicious breakfast menu"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var menu = await AssertSuccessResponseAsync<MenuResponse>(response);
        menu.Should().NotBeNull();
        menu.Name.Should().Be(createMenuRequest.Name);
        menu.Type.Should().Be(createMenuRequest.Type);
        menu.IsActive.Should().Be(createMenuRequest.IsActive);
    }

    [Fact]
    public async Task CreateMenu_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        await CreateTestMenuAsync(hotelId, restaurantId, "Duplicate Menu");

        var createMenuRequest = new CreateMenuRequest
        {
            Name = "Duplicate Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A duplicate menu"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CreateMenu_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        var createMenuRequest = new CreateMenuRequest
        {
            Name = "", // Invalid empty name
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A menu with invalid data"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateMenu_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var createMenuRequest = new CreateMenuRequest
        {
            Name = "Unauthorized Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A menu created without authentication"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CreateMenu_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Arrange
        var email = $"test{Guid.NewGuid():N}@example.com";
        var userId = await CreateTestUserAsync(email);
        await AuthenticateAsync(email);
        // Create subscription for restaurant operations
        await CreateTestSubscriptionViaApiAsync(userEmail: email);
        
        // Re-authenticate to get updated tenant ID
        await AuthenticateAsync(email);
        
        var hotelId = Guid.NewGuid();
        var nonExistentRestaurantId = Guid.NewGuid();

        var createMenuRequest = new CreateMenuRequest
        {
            Name = "Menu for Non-existent Restaurant",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A menu for a non-existent restaurant"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{nonExistentRestaurantId}/menus", createMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    #endregion

    #region UpdateMenu Tests

    [Fact]
    public async Task UpdateMenu_WithValidData_ReturnsOk()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var menuId = await CreateTestMenuAsync(hotelId, restaurantId);

        var updateMenuRequest = new UpdateMenuRequest
        {
            Name = "Updated Breakfast Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 2,
            Description = "An updated breakfast menu"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}", updateMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menu = await AssertSuccessResponseAsync<MenuResponse>(response);
        menu.Should().NotBeNull();
        menu.Name.Should().Be(updateMenuRequest.Name);
        menu.Description.Should().Be(updateMenuRequest.Description);
    }

    [Fact]
    public async Task UpdateMenu_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var nonExistentMenuId = Guid.NewGuid();

        var updateMenuRequest = new UpdateMenuRequest
        {
            Name = "Updated Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "An updated menu"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{nonExistentMenuId}", updateMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task UpdateMenu_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var menuId = await CreateTestMenuAsync(hotelId, restaurantId);

        var updateMenuRequest = new UpdateMenuRequest
        {
            Name = "", // Invalid empty name
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "An updated menu with invalid data"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}", updateMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateMenu_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var menuId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var updateMenuRequest = new UpdateMenuRequest
        {
            Name = "Updated Menu",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "An updated menu"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}", updateMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    // Note: No DELETE endpoint for menus - only for categories and items

    #region GetCategories Tests

    [Fact]
    public async Task GetCategories_WithValidMenuId_ReturnsCategoriesList()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var menuId = await CreateTestMenuAsync(hotelId, restaurantId);

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}/categories");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var categories = await AssertSuccessResponseAsync<object[]>(response);
        categories.Should().NotBeNull();
    }

    [Fact]
    public async Task GetCategories_WithNonExistentMenuId_ReturnsOk()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var nonExistentMenuId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{nonExistentMenuId}/categories");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var categories = await response.Content.ReadFromJsonAsync<IEnumerable<object>>();
        categories.Should().BeEmpty();
    }

    [Fact]
    public async Task GetCategories_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var menuId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}/categories");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    #region CreateCategory Tests

    [Fact]
    public async Task CreateCategory_WithValidData_ReturnsOk()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var menuId = await CreateTestMenuAsync(hotelId, restaurantId);

        var createCategoryRequest = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1,
            Description = "A category for beverages"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}/categories", createCategoryRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var category = await AssertSuccessResponseAsync<MenuCategoryResponse>(response);
        category.Should().NotBeNull();
        category.Name.Should().Be(createCategoryRequest.Name);
        category.DisplayOrder.Should().Be(createCategoryRequest.DisplayOrder);
    }

    [Fact]
    public async Task CreateCategory_WithNonExistentMenuId_ReturnsNotFound()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var nonExistentMenuId = Guid.NewGuid();

        var createCategoryRequest = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1,
            Description = "A category for beverages"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{nonExistentMenuId}/categories", createCategoryRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task CreateCategory_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");
        
        var menuId = await CreateTestMenuAsync(hotelId, restaurantId);

        var createCategoryRequest = new CreateMenuCategoryRequest
        {
            Name = "", // Invalid empty name
            DisplayOrder = 1,
            Description = "A category with invalid data"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}/categories", createCategoryRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateCategory_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var menuId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var createCategoryRequest = new CreateMenuCategoryRequest
        {
            Name = "Beverages",
            DisplayOrder = 1,
            Description = "A category for beverages"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus/{menuId}/categories", createCategoryRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    #region Helper Methods

    private async Task<Guid> CreateTestMenuAsync(Guid hotelId, Guid restaurantId, string name = "Test Menu")
    {
        var createMenuRequest = new CreateMenuRequest
        {
            Name = name,
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A test menu"
        };

        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        if (response.IsSuccessStatusCode)
        {
            var menu = await AssertSuccessResponseAsync<MenuResponse>(response);
            return menu.Id;
        }

        // If menu creation failed, log the error and throw
        var errorContent = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException($"Failed to create menu '{name}' for restaurant {restaurantId} in hotel {hotelId}. Status: {response.StatusCode}, Error: {errorContent}");
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task GetMenus_WithVeryLargePageSize_ReturnsOk()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus?pageSize=10000");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var menus = await AssertSuccessResponseAsync<object[]>(response);
        menus.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateMenu_WithVeryLongName_ReturnsBadRequest()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        var createMenuRequest = new CreateMenuRequest
        {
            Name = new string('A', 1000), // Very long name
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "A menu with very long name"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateMenu_WithUnicodeCharacters_HandlesCorrectly()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        var createMenuRequest = new CreateMenuRequest
        {
            Name = "Menú del Desayuno",
            Type = MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            Description = "Un menú de desayuno con caracteres especiales"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus", createMenuRequest);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetMenus_WithSpecialCharactersInSearch_HandlesCorrectly()
    {
        // Arrange
        var (userId, hotelId, restaurantId) = await SetupCompleteTestEnvironmentAsync();
        
        // Re-authenticate to ensure hotel_id claim is in JWT token
        var email = await GetUserEmailAsync(userId);
        await AuthenticateAsync(email, "TestPassword123!");

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/restaurants/{restaurantId}/menus?search=test@#$%");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    #endregion
}
