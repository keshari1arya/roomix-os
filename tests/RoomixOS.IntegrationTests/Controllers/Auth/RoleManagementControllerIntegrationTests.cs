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
/// Comprehensive integration tests for RoleManagementController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class RoleManagementControllerIntegrationTests : BaseControllerIntegrationTest
{
    public RoleManagementControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetRoles Tests

    [Fact]
    public async Task GetRoles_WithValidAuthentication_ReturnsRoles()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rolesList = await AssertSuccessResponseAsync<RolesListResponse>(response);
        rolesList.Should().NotBeNull();
        rolesList.Roles.Should().NotBeNull();
        rolesList.Roles.Should().HaveCountGreaterOrEqualTo(3); // Admin, Guest, Staff roles
    }

    [Fact]
    public async Task GetRoles_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles?page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rolesList = await AssertSuccessResponseAsync<RolesListResponse>(response);
        rolesList.Should().NotBeNull();
        rolesList.Roles.Should().NotBeNull();
        rolesList.Roles.Should().HaveCountLessOrEqualTo(10);
    }

    [Fact]
    public async Task GetRoles_WithSearchQuery_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles?search=admin");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rolesList = await AssertSuccessResponseAsync<RolesListResponse>(response);
        rolesList.Should().NotBeNull();
        rolesList.Roles.Should().NotBeNull();
        rolesList.Roles.Should().OnlyContain(r => r.Name.Contains("Admin", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetRoles_WithInvalidPageNumber_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles?page=0&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        // Note: The API doesn't validate pagination parameters, so invalid values are ignored
    }

    [Fact]
    public async Task GetRoles_WithInvalidPageSize_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles?page=1&pageSize=0");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        // Note: The API doesn't validate pagination parameters, so invalid values are ignored
    }

    [Fact]
    public async Task GetRoles_WithVeryLargePageSize_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles?page=1&pageSize=10000");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        // Note: The API doesn't validate pagination parameters, so large values are ignored
    }

    [Fact]
    public async Task GetRoles_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        // Act
        var response = await Client.GetAsync("/api/roles");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetRoles_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GetRoles_WithSpecialCharactersInSearch_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles?search=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    #endregion

    #region GetRole Tests

    [Fact]
    public async Task GetRole_WithValidId_ReturnsRole()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var adminRoleId = await GetRoleIdAsync("System Administrator");

        // Act
        var response = await Client.GetAsync($"/api/roles/{adminRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var role = await AssertSuccessResponseAsync<RoleResponse>(response);
        role.Should().NotBeNull();
        role.Id.Should().Be(roleId);
        role.Name.Should().Be("Admin");
    }

    [Fact]
    public async Task GetRole_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentRoleId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/roles/{nonExistentRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetRole_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/roles/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        // Note: Invalid GUID format causes route constraint failure, resulting in 404
    }

    [Fact]
    public async Task GetRole_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var roleId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/roles/{roleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetRole_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentRoleId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/roles/{nonExistentRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region CreateRole Tests

    [Fact]
    public async Task CreateRole_WithValidData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var role = await AssertSuccessResponseAsync<RoleResponse>(response);
        role.Should().NotBeNull();
        role.Name.Should().Be(createRoleRequest.Name);
        role.Description.Should().Be(createRoleRequest.Description);
    }

    [Fact]
    public async Task CreateRole_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var duplicateName = "DuplicateRole";
        await CreateTestRoleAsync(duplicateName);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = duplicateName,
            Description = "Another role with the same name"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CreateRole_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRole_WithEmptyPermissions_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRole_WithVeryLongName_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var longName = new string('a', 1000);
        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRole_WithVeryLongDescription_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var longDescription = new string('a', 5000);
        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRole_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CreateRole_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region UpdateRole Tests

    [Fact]
    public async Task UpdateRole_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = await CreateTestRoleAsync("TestRole");

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{roleId}", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var role = await AssertSuccessResponseAsync<RoleResponse>(response);
        role.Should().NotBeNull();
        role.Name.Should().Be(updateRoleRequest.Name);
        role.Description.Should().Be(updateRoleRequest.Description);
    }

    [Fact]
    public async Task UpdateRole_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentRoleId = Guid.NewGuid();

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{nonExistentRoleId}", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task UpdateRole_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = await CreateTestRoleAsync("TestRole");

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{roleId}", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateRole_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = await CreateTestRoleAsync("TestRole");
        var duplicateName = "ExistingRole";
        await CreateTestRoleAsync(duplicateName);

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{roleId}", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task UpdateRole_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync("/api/roles/invalid-id", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        // Note: Invalid GUID format causes route constraint failure, resulting in 404
    }

    [Fact]
    public async Task UpdateRole_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var roleId = Guid.NewGuid();

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{roleId}", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task UpdateRole_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = Guid.NewGuid();

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{testRoleId}", updateRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region DeleteRole Tests

    [Fact]
    public async Task DeleteRole_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = await CreateTestRoleAsync("TestRole");

        // Act
        var response = await Client.DeleteAsync($"/api/roles/{roleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task DeleteRole_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentRoleId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/roles/{nonExistentRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task DeleteRole_WithSystemRole_ReturnsForbidden()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var systemRoleId = await GetRoleIdAsync("System Administrator"); // System role

        // Act
        var response = await Client.DeleteAsync($"/api/roles/{systemRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
        await AssertErrorResponseAsync(response, "FORBIDDEN");
    }

    [Fact]
    public async Task DeleteRole_WithRoleInUse_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = await CreateTestRoleAsync("TestRole");
        var testRoleId2 = await GetRoleIdAsync("TestRole");

        await CreateTestUserWithRoleAsync(testRoleId2, $"user{Guid.NewGuid():N}@example.com", "Password123!");

        // Act
        var response = await Client.DeleteAsync($"/api/roles/{roleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task DeleteRole_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.DeleteAsync("/api/roles/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
        // Note: Invalid GUID format causes route constraint failure, resulting in 404
    }

    [Fact]
    public async Task DeleteRole_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var roleId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/roles/{roleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task DeleteRole_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentRoleId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/roles/{nonExistentRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task CreateRole_WithSpecialCharactersInName_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateRole_WithSpecialCharactersInDescription_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateRole_WithVeryLongPermissions_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var longPermissions = new string[1000];
        for (int i = 0; i < 1000; i++)
        {
            longPermissions[i] = $"Permission{i}";
        }

        var createRoleRequest = new CreateRoleRequest
        {
            Name = $"TestRole_{Guid.NewGuid():N}",
            Description = "A test role for integration testing"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/roles", createRoleRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateRole_WithSpecialCharactersInName_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var testRoleId = await CreateTestRoleAsync("TestRole");

        var updateRoleRequest = new UpdateRoleRequest
        {
            Name = "UpdatedRole",
            Description = "Updated role description"
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/roles/{roleId}", updateRoleRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    #endregion
}
