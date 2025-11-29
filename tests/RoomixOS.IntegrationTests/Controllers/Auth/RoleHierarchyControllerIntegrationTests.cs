using System.Net;
using FluentAssertions;
using RoomixOS.Application.Auth.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;

namespace RoomixOS.IntegrationTests.Controllers.Auth;

/// <summary>
/// Integration tests for RoleHierarchyController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class RoleHierarchyControllerIntegrationTests : BaseControllerIntegrationTest
{
    public RoleHierarchyControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }
    #region GetManageableRoles Tests

    [Fact]
    public async Task GetManageableRoles_WithValidUser_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/role-hierarchy/manageable");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<List<RoleResponse>>(response);
        result.Should().NotBeEmpty();
        result.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetManageableRoles_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Act
        var response = await Client.GetAsync("/api/role-hierarchy/manageable");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetManageableRoles_WithInvalidUser_ReturnsForbidden()
    {
        // Arrange
        var email = $"guest{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/role-hierarchy/manageable");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region GetRolesByDepartment Tests

    [Fact]
    public async Task GetRolesByDepartment_WithValidDepartment_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var departmentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/department/{departmentId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<List<RoleSummaryResponse>>(response);
        result.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetRolesByDepartment_WithIncludeInactive_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var departmentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/department/{departmentId}?includeInactive=true");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<List<RoleSummaryResponse>>(response);
        result.Should().NotBeEmpty();
    }

    #endregion

    #region GetHotelLevelRoles Tests

    [Fact]
    public async Task GetHotelLevelRoles_WithValidRequest_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/role-hierarchy/hotel-level");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<List<RoleSummaryResponse>>(response);
        result.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetHotelLevelRoles_WithHotelId_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/hotel-level?hotelId={hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<List<RoleSummaryResponse>>(response);
        result.Should().NotBeEmpty();
    }

    #endregion

    #region CanManageRole Tests

    [Fact]
    public async Task CanManageRole_WithValidRoles_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var managerRoleId = await GetRoleIdAsync("System Administrator");
        var targetRoleId = await GetRoleIdAsync("Guest");

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/can-manage/{managerRoleId}/{targetRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<bool>(response);
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CanManageRole_WithNonExistentRoles_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var managerRoleId = Guid.NewGuid();
        var targetRoleId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/can-manage/{managerRoleId}/{targetRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region GetRoleHierarchyLevel Tests

    [Fact]
    public async Task GetRoleHierarchyLevel_WithValidRole_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var targetRoleId = await GetRoleIdAsync("System Administrator");

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/hierarchy-level/{targetRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<int>(response);
        result.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetRoleHierarchyLevel_WithNonExistentRole_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentRoleId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/hierarchy-level/{nonExistentRoleId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    #endregion

    #region GetUserHierarchyLevel Tests

    [Fact]
    public async Task GetUserHierarchyLevel_WithValidUser_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/role-hierarchy/user-hierarchy-level");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<int>(response);
        result.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetUserHierarchyLevel_WithSpecificUser_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        var userId = await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync($"/api/role-hierarchy/user-hierarchy-level?userId={userId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<int>(response);
        result.Should().BeGreaterThan(0);
    }

    #endregion

    #region ValidateRoleAssignment Tests

    [Fact]
    public async Task ValidateRoleAssignment_WithValidAssignment_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        var managerId = await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var targetUserId = await CreateTestUserAsync();
        var targetRoleId = await GetRoleIdAsync("Guest");

        // Act
        var response = await Client.PostAsync($"/api/role-hierarchy/validate-assignment?managerId={managerId}&targetUserId={targetUserId}&roleId={targetRoleId}", null);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<bool>(response);
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateRoleAssignment_WithInvalidAssignment_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.PostAsync("/api/role-hierarchy/validate-assignment?managerId=&targetUserId=&roleId=", null);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion
}