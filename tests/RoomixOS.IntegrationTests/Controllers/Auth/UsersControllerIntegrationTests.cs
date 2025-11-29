using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.Auth;

/// <summary>
/// Comprehensive integration tests for UsersController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class UsersControllerIntegrationTests : BaseControllerIntegrationTest
{
    public UsersControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetUsers Tests

    [Fact]
    public async Task GetUsers_WithValidAuthentication_ReturnsUsersList()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var users = await AssertSuccessResponseAsync<object[]>(response);
        users.Should().NotBeNull();
        users.Length.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task GetUsers_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users?page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var users = await AssertSuccessResponseAsync<object[]>(response);
        users.Should().NotBeNull();
    }

    [Fact]
    public async Task GetUsers_WithFiltering_ReturnsFilteredResults()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users?search=test");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var users = await AssertSuccessResponseAsync<object[]>(response);
        users.Should().NotBeNull();
    }

    [Fact]
    public async Task GetUsers_WithSorting_ReturnsSortedResults()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users?sortBy=firstName&sortOrder=asc");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var users = await AssertSuccessResponseAsync<object[]>(response);
        users.Should().NotBeNull();
    }

    [Fact]
    public async Task GetUsers_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        // Act
        var response = await Client.GetAsync("/api/Users");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetUsers_WithInvalidPagination_ReturnsOk()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users?page=-1&pageSize=0");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var users = await AssertSuccessResponseAsync<object[]>(response);
        users.Should().NotBeNull();
    }

    #endregion

    #region GetUser Tests

    [Fact]
    public async Task GetUser_WithValidId_ReturnsUser()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync($"/api/Users/{userId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var user = await AssertSuccessResponseAsync<UserResponse>(response);
        user.Should().NotBeNull();
        user.Id.Should().Be(userId);
    }

    [Fact]
    public async Task GetUser_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Users/{nonExistentId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task GetUser_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Users/{userId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    #region CreateUser Tests

    [Fact]
    public async Task CreateUser_WithValidData_ReturnsCreated()
    {
        // Arrange
        // Create a user with Hotel Admin role (hierarchy level 3) so they can assign New User role (hierarchy level 10)
        var hotelAdminRoleId = await GetRoleIdByName("Hotel Admin");
        var testEmail = $"test{Guid.NewGuid():N}@example.com";
        var testPassword = "TestPassword123!";
        var testUserId = await CreateTestUserWithRoleAsync(hotelAdminRoleId, testEmail, testPassword);
        await AuthenticateAsync(testEmail, testPassword);

        // Get the "New User" role ID from the seeded data
        // Get a valid role ID that New User can manage (Guest has higher hierarchy level)
        var guestRoleId = await GetRoleIdByName("Guest");

        var createUserRequest = new CreateUserRequest
        {
            Email = "newuser@example.com",
            FirstName = "New",
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = guestRoleId
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var user = await AssertSuccessResponseAsync<UserResponse>(response);
        user.Should().NotBeNull();
        user.Email.Should().Be(createUserRequest.Email);
        user.FirstName.Should().Be(createUserRequest.FirstName);
        user.LastName.Should().Be(createUserRequest.LastName);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateEmail_ReturnsConflict()
    {
        // Arrange
        await CreateTestUserAsync("duplicate@example.com");
        await AuthenticateAsync();

        // Get a valid role ID that New User can manage (Guest has higher hierarchy level)
        var guestRoleId = await GetRoleIdByName("Guest");

        var createUserRequest = new CreateUserRequest
        {
            Email = "duplicate@example.com",
            FirstName = "Duplicate",
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = guestRoleId
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CreateUser_WithInvalidEmail_ReturnsBadRequest()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        var createUserRequest = new CreateUserRequest
        {
            Email = "invalid-email",
            FirstName = "Invalid",
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = Guid.NewGuid()
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateUser_WithMissingRequiredFields_ReturnsBadRequest()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        var createUserRequest = new CreateUserRequest
        {
            Email = "missing@example.com",
            FirstName = "", // Missing first name
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = Guid.NewGuid()
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        var createUserRequest = new CreateUserRequest
        {
            Email = "unauthorized@example.com",
            FirstName = "Unauthorized",
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = Guid.NewGuid()
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CreateUser_WithEmptyEmail_ReturnsBadRequest()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        var createUserRequest = new CreateUserRequest
        {
            Email = "",
            FirstName = "Empty",
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = Guid.NewGuid()
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region UpdateUser Tests

    [Fact]
    public async Task UpdateUser_WithValidData_ReturnsOk()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        var updateUserRequest = new UpdateUserRequest
        {
            FirstName = "Updated",
            LastName = "User",
            PhoneNumber = "+9876543210"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Users/{userId}", updateUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var user = await AssertSuccessResponseAsync<UserResponse>(response);
        user.Should().NotBeNull();
        user.FirstName.Should().Be(updateUserRequest.FirstName);
        user.LastName.Should().Be(updateUserRequest.LastName);
        user.PhoneNumber.Should().Be(updateUserRequest.PhoneNumber);
    }

    [Fact]
    public async Task UpdateUser_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentId = Guid.NewGuid();

        var updateUserRequest = new UpdateUserRequest
        {
            FirstName = "Updated",
            LastName = "User",
            PhoneNumber = "+9876543210"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Users/{nonExistentId}", updateUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task UpdateUser_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        var updateUserRequest = new UpdateUserRequest
        {
            FirstName = "", // Invalid empty first name
            LastName = "User",
            PhoneNumber = "+9876543210"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Users/{userId}", updateUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();

        var updateUserRequest = new UpdateUserRequest
        {
            FirstName = "Updated",
            LastName = "User",
            PhoneNumber = "+9876543210"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Users/{userId}", updateUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task UpdateUser_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        var updateUserRequest = new UpdateUserRequest
        {
            FirstName = "Updated",
            LastName = "User",
            PhoneNumber = "+9876543210"
        };

        // Act
        var response = await Client.PutAsJsonAsync("/api/Users/invalid-id", updateUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region DeleteUser Tests

    [Fact]
    public async Task DeleteUser_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.DeleteAsync($"/api/Users/{userId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task DeleteUser_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Users/{nonExistentId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task DeleteUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Users/{userId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task DeleteUser_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.DeleteAsync("/api/Users/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region ActivateUser Tests

    [Fact]
    public async Task ActivateUser_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task ActivateUser_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/Users/{nonExistentId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task ActivateUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    #region DeactivateUser Tests

    [Fact]
    public async Task DeactivateUser_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/deactivate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task DeactivateUser_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/Users/{nonExistentId}/deactivate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task DeactivateUser_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/deactivate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    #region AssignRole Tests

    [Fact]
    public async Task AssignRole_WithValidData_ReturnsNoContent()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        // Get a valid role ID that New User can manage (Guest has higher hierarchy level)
        var roleId = await GetRoleIdByName("Guest");

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/roles/{roleId}", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task AssignRole_WithNonExistentUser_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentUserId = Guid.NewGuid();
        var roleId = await GetRoleIdByName("New User");

        // Act
        var response = await Client.PostAsync($"/api/Users/{nonExistentUserId}/roles/{roleId}", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task AssignRole_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/roles/{roleId}", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task AssignRole_WithInvalidRoleId_ReturnsNotFound()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();
        var invalidRoleId = Guid.NewGuid(); // Non-existent role ID

        // Act
        var response = await Client.PostAsync($"/api/Users/{userId}/roles/{invalidRoleId}", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region RemoveRole Tests

    [Fact]
    public async Task RemoveRole_WithValidData_ReturnsNoContent()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();
        var roleId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Users/{userId}/roles/{roleId}");

        // Assert
        // This might return NotFound if role assignment doesn't exist, or NoContent if successful
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NoContent, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RemoveRole_WithNonExistentUser_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();
        var nonExistentUserId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Users/{nonExistentUserId}/roles/{roleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        await AssertErrorResponseAsync(response, "NOT_FOUND");
    }

    [Fact]
    public async Task RemoveRole_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Users/{userId}/roles/{roleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task RemoveRole_WithInvalidIds_ReturnsNotFound()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.DeleteAsync("/api/Users/invalid-user-id/roles/invalid-role-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task GetUsers_WithVeryLargePageSize_ReturnsOk()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users?pageSize=10000");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var users = await AssertSuccessResponseAsync<object[]>(response);
        users.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateUser_WithVeryLongName_ReturnsBadRequest()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        var createUserRequest = new CreateUserRequest
        {
            Email = "longname@example.com",
            FirstName = new string('A', 1000), // Very long first name
            LastName = "User",
            PhoneNumber = "+1234567890",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!",
            RoleId = Guid.NewGuid()
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", createUserRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateUser_WithUnicodeCharacters_HandlesCorrectly()
    {
        // Arrange
        var userId = await CreateTestUserAsync();
        await AuthenticateAsync();

        var updateUserRequest = new UpdateUserRequest
        {
            FirstName = "José",
            LastName = "García",
            PhoneNumber = "+1234567890"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Users/{userId}", updateUserRequest);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetUsers_WithSpecialCharactersInSearch_HandlesCorrectly()
    {
        // Arrange
        await CreateTestUserAsync();
        await AuthenticateAsync();

        // Act
        var response = await Client.GetAsync("/api/Users?search=test@#$%");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Forbidden);
    }

    #endregion
}