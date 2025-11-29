using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Api.Controllers.Auth;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;
using RoomixOS.TestHelpers.Builders;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace RoomixOS.Api.Tests.Controllers.Auth;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class RoleManagementControllerTests
{
    private readonly Mock<IRoleManagementService> _roleManagementServiceMock;
    private readonly Mock<IRoleHierarchyService> _roleHierarchyServiceMock;
    private readonly Mock<ICurrentUserContext> _currentUserContextMock;
    private readonly Mock<ILogger<RoleManagementController>> _loggerMock;
    private readonly RoleManagementController _controller;

    public RoleManagementControllerTests()
    {
        _roleManagementServiceMock = new Mock<IRoleManagementService>();
        _roleHierarchyServiceMock = new Mock<IRoleHierarchyService>();
        _currentUserContextMock = new Mock<ICurrentUserContext>();
        _loggerMock = new Mock<ILogger<RoleManagementController>>();
        _controller = new RoleManagementController(
            _roleManagementServiceMock.Object,
            _loggerMock.Object);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Arrange & Act
        var controller = new RoleManagementController(
            _roleManagementServiceMock.Object,
            _loggerMock.Object);

        // Assert
        Assert.NotNull(controller);
    }

    #endregion

    #region GetRoles Tests

    [Fact]
    public async Task GetRoles_WithDefaultParameters_ReturnsOkResult()
    {
        // Arrange
        var expectedResponse = new RolesListResponse
        {
            Roles = new List<RoleSummaryResponse>
            {
                new RoleSummaryResponseBuilder().WithId(Guid.NewGuid()).WithName("Admin").Build(),
                new RoleSummaryResponseBuilder().WithId(Guid.NewGuid()).WithName("Manager").Build()
            },
            TotalCount = 2
        };
        var successResult = Result<RolesListResponse>.Success(expectedResponse);

        _roleManagementServiceMock
            .Setup(x => x.GetRolesAsync(It.IsAny<GetRolesRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetRoles();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedResponse, okResult.Value);
    }

    [Fact]
    public async Task GetRoles_WithAllParameters_CallsServiceWithCorrectRequest()
    {
        // Arrange
        var search = "admin";
        var hotelId = Guid.NewGuid();
        var isActive = true;
        var includeSystemRoles = false;
        var sortBy = "CreatedAt";
        var sortDirection = "desc";

        var expectedRequest = new GetRolesRequest
        {
            Search = search,
            HotelId = hotelId,
            IsActive = isActive,
            IncludeSystemRoles = includeSystemRoles,
            SortBy = sortBy,
            SortDirection = sortDirection
        };
        var rolesListResponse = new RolesListResponse
        {
            Roles = new List<RoleSummaryResponse>(),
            TotalCount = 0
        };
        var successResult = Result<RolesListResponse>.Success(rolesListResponse);

        _roleManagementServiceMock
            .Setup(x => x.GetRolesAsync(It.Is<GetRolesRequest>(r =>
                r.Search == search &&
                r.HotelId == hotelId &&
                r.IsActive == isActive &&
                r.IncludeSystemRoles == includeSystemRoles &&
                r.SortBy == sortBy &&
                r.SortDirection == sortDirection),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        await _controller.GetRoles(search, hotelId, isActive, includeSystemRoles, sortBy, sortDirection);

        // Assert
        _roleManagementServiceMock.Verify(
            x => x.GetRolesAsync(It.Is<GetRolesRequest>(r =>
                r.Search == search &&
                r.HotelId == hotelId &&
                r.IsActive == isActive &&
                r.IncludeSystemRoles == includeSystemRoles &&
                r.SortBy == sortBy &&
                r.SortDirection == sortDirection),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetRoles_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var failureResult = Result<RolesListResponse>.BadRequest("Invalid search parameters");

        _roleManagementServiceMock
            .Setup(x => x.GetRolesAsync(It.IsAny<GetRolesRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetRoles();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region GetRole Tests

    [Fact]
    public async Task GetRole_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var expectedResponse = new RoleDetailResponse
        {
            Id = roleId,
            Name = "Admin",
            Description = "Administrator role",
            Permissions = []
        };
        var successResult = Result<RoleDetailResponse>.Success(expectedResponse);

        _roleManagementServiceMock
            .Setup(x => x.GetRoleByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetRole(roleId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedResponse, okResult.Value);
    }

    [Fact]
    public async Task GetRole_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var failureResult = Result<RoleDetailResponse>.NotFound($"Role with ID {roleId} not found");

        _roleManagementServiceMock
            .Setup(x => x.GetRoleByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetRole(roleId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region CreateRole Tests

    [Fact]
    public async Task CreateRole_WithValidRequest_ReturnsCreatedResult()
    {
        // Arrange
        var request = new CreateRoleRequest
        {
            Name = "New Role",
            Description = "Test role description"
        };
        var createdRole = new RoleDetailResponse
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description
        };
        var successResult = Result<RoleDetailResponse>.Success(createdRole);

        _roleManagementServiceMock
            .Setup(x => x.CreateRoleAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.CreateRole(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(createdRole, createdResult.Value);
        Assert.Equal(nameof(_controller.GetRole), createdResult.ActionName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id") || createdResult.RouteValues.ContainsKey("roleId"));
        var idValue = createdResult.RouteValues.ContainsKey("id") ? createdResult.RouteValues["id"] : createdResult.RouteValues["roleId"];
        Assert.Equal(createdRole.Id, idValue);
    }

    [Fact]
    public async Task CreateRole_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var request = new CreateRoleRequest { Name = "Duplicate Role" };
        var failureResult = Result<RoleDetailResponse>.Conflict("Role with this name already exists");

        _roleManagementServiceMock
            .Setup(x => x.CreateRoleAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.CreateRole(request);

        // Assert
        var conflictResult = Assert.IsType<RoomixOS.Api.Extensions.ConflictObjectResult>(result.Result);
        Assert.NotNull(conflictResult.Value);
    }

    #endregion

    #region UpdateRole Tests

    [Fact]
    public async Task UpdateRole_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var request = new UpdateRoleRequest
        {
            Name = "Updated Role",
            Description = "Updated description"
        };
        var updatedRole = new RoleDetailResponse
        {
            Id = roleId,
            Name = request.Name,
            Description = request.Description
        };
        var successResult = Result<RoleDetailResponse>.Success(updatedRole);

        _roleManagementServiceMock
            .Setup(x => x.UpdateRoleAsync(roleId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.UpdateRole(roleId, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(updatedRole, okResult.Value);
    }

    [Fact]
    public async Task UpdateRole_WhenRoleNotFound_ReturnsNotFound()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var request = new UpdateRoleRequest { Name = "Updated Role" };
        var failureResult = Result<RoleDetailResponse>.NotFound($"Role with ID {roleId} not found");

        _roleManagementServiceMock
            .Setup(x => x.UpdateRoleAsync(roleId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateRole(roleId, request);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region DeleteRole Tests

    [Fact]
    public async Task DeleteRole_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var successResult = Result.Success();

        _roleManagementServiceMock
            .Setup(x => x.DeleteRoleAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.DeleteRole(roleId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteRole_WhenRoleNotFound_ReturnsNotFound()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var failureResult = Result.NotFound($"Role with ID {roleId} not found");

        _roleManagementServiceMock
            .Setup(x => x.DeleteRoleAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.DeleteRole(roleId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region AssignPermissionsToRole Tests

    [Fact]
    public async Task AssignPermissionsToRole_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var request = new AssignPermissionsToRoleRequest
        {
            PermissionIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
        };
        var updatedRole = new RoleDetailResponse { Id = roleId, Name = "Updated Role" };
        var successResult = Result<RoleDetailResponse>.Success(updatedRole);

        _roleManagementServiceMock
            .Setup(x => x.AssignPermissionsToRoleAsync(roleId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.AssignPermissionsToRole(roleId, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(updatedRole, okResult.Value);
    }

    [Fact]
    public async Task AssignPermissionsToRole_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var request = new AssignPermissionsToRoleRequest
        {
            PermissionIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
        };
        var failureResult = Result<RoleDetailResponse>.BadRequest("Invalid permission assignment");

        _roleManagementServiceMock
            .Setup(x => x.AssignPermissionsToRoleAsync(roleId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.AssignPermissionsToRole(roleId, request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region RemovePermissionsFromRole Tests

    [Fact]
    public async Task RemovePermissionsFromRole_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var updatedRole = new RoleDetailResponse { Id = roleId, Name = "Updated Role" };
        var successResult = Result<RoleDetailResponse>.Success(updatedRole);

        _roleManagementServiceMock
            .Setup(x => x.RemovePermissionsFromRoleAsync(roleId, permissionIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.RemovePermissionsFromRole(roleId, permissionIds);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(updatedRole, okResult.Value);
    }

    [Fact]
    public async Task RemovePermissionsFromRole_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionIds = new List<Guid>();
        var failureResult = Result<RoleDetailResponse>.NotFound("Some permissions not found");

        _roleManagementServiceMock
            .Setup(x => x.RemovePermissionsFromRoleAsync(roleId, permissionIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.RemovePermissionsFromRole(roleId, permissionIds);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region GetRoleUsers Tests

    [Fact]
    public async Task GetRoleUsers_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var expectedResponse = new RoleUsersResponse
        {
            Role = new RoleSummaryResponseBuilder().WithId(roleId).WithName("Admin").Build(),
            Users = new List<UserSummaryResponse>
            {
                new UserSummaryResponse { Id = Guid.NewGuid(), Email = "admin@test.com", FirstName = "Admin", LastName = "User" }
            }
        };
        var successResult = Result<RoleUsersResponse>.Success(expectedResponse);

        _roleManagementServiceMock
            .Setup(x => x.GetRoleUsersAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetRoleUsers(roleId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedResponse, okResult.Value);
    }

    [Fact]
    public async Task GetRoleUsers_WhenRoleNotFound_ReturnsNotFound()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var failureResult = Result<RoleUsersResponse>.NotFound($"Role with ID {roleId} not found");

        _roleManagementServiceMock
            .Setup(x => x.GetRoleUsersAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetRoleUsers(roleId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region BulkAssignRoleToUsers Tests

    [Fact]
    public async Task BulkAssignRoleToUsers_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var request = new BulkRoleAssignmentRequest
        {
            RoleId = Guid.NewGuid(),
            UserIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
        };
        var assignedCount = 2;
        var successResult = Result<int>.Success(assignedCount);

        _roleManagementServiceMock
            .Setup(x => x.BulkAssignRoleToUsersAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.BulkAssignRoleToUsers(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<BulkOperationResponse>(okResult.Value);
        Assert.Equal(assignedCount, response.ProcessedCount);
        Assert.Equal(request.UserIds.Count, response.RequestedCount);
        Assert.Contains("assigned to 2 users successfully", response.Message);
    }

    [Fact]
    public async Task BulkAssignRoleToUsers_WhenServiceFails_ReturnsBadRequest()
    {
        // Arrange
        var request = new BulkRoleAssignmentRequest()
        {
            RoleId = Guid.NewGuid(),
            UserIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
        };
        var failureResult = Result<int>.BadRequest("Invalid bulk assignment request");

        _roleManagementServiceMock
            .Setup(x => x.BulkAssignRoleToUsersAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.BulkAssignRoleToUsers(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region BulkRemoveRoleFromUsers Tests

    [Fact]
    public async Task BulkRemoveRoleFromUsers_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var userIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var removedCount = 2;
        var successResult = Result<int>.Success(removedCount);

        _roleManagementServiceMock
            .Setup(x => x.BulkRemoveRoleFromUsersAsync(roleId, userIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.BulkRemoveRoleFromUsers(roleId, userIds);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<BulkOperationResponse>(okResult.Value);
        Assert.Equal(removedCount, response.ProcessedCount);
        Assert.Equal(userIds.Count, response.RequestedCount);
        Assert.Contains("removed from 2 users successfully", response.Message);
    }

    [Fact]
    public async Task BulkRemoveRoleFromUsers_WhenServiceFails_ReturnsBadRequest()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var userIds = new List<Guid>();
        var failureResult = Result<int>.BadRequest("Invalid bulk removal request");

        _roleManagementServiceMock
            .Setup(x => x.BulkRemoveRoleFromUsersAsync(roleId, userIds, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.BulkRemoveRoleFromUsers(roleId, userIds);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region GetAvailablePermissions Tests

    [Fact]
    public async Task GetAvailablePermissions_ReturnsOkResult()
    {
        // Arrange
        var expectedPermissions = new List<PermissionSummaryResponse>
        {
            new PermissionSummaryResponse { Id = Guid.NewGuid(), Name = "Create", Resource = "Users", Action = "Create" },
            new PermissionSummaryResponse { Id = Guid.NewGuid(), Name = "Read", Resource = "Users", Action = "Read" }
        };
        var successResult = Result<List<PermissionSummaryResponse>>.Success(expectedPermissions);

        _roleManagementServiceMock
            .Setup(x => x.GetAvailablePermissionsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetAvailablePermissions();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedPermissions, okResult.Value);
    }

    [Fact]
    public async Task GetAvailablePermissions_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var failureResult = Result<List<PermissionSummaryResponse>>.Failure("Failed to retrieve permissions");

        _roleManagementServiceMock
            .Setup(x => x.GetAvailablePermissionsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetAvailablePermissions();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region GetPermissionsGroupedByResource Tests

    [Fact]
    public async Task GetPermissionsGroupedByResource_ReturnsOkResult()
    {
        // Arrange
        var expectedGroupedPermissions = new Dictionary<string, List<PermissionSummaryResponse>>
        {
            ["Users"] = new List<PermissionSummaryResponse>
            {
                new PermissionSummaryResponse { Id = Guid.NewGuid(), Name = "Create", Resource = "Users", Action = "Create" }
            },
            ["Roles"] = new List<PermissionSummaryResponse>
            {
                new PermissionSummaryResponse { Id = Guid.NewGuid(), Name = "Update", Resource = "Roles", Action = "Update" }
            }
        };
        var successResult = Result<Dictionary<string, List<PermissionSummaryResponse>>>.Success(expectedGroupedPermissions);

        _roleManagementServiceMock
            .Setup(x => x.GetPermissionsGroupedByResourceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetPermissionsGroupedByResource();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedGroupedPermissions, okResult.Value);
    }

    [Fact]
    public async Task GetPermissionsGroupedByResource_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var failureResult = Result<Dictionary<string, List<PermissionSummaryResponse>>>.Failure("Failed to group permissions");

        _roleManagementServiceMock
            .Setup(x => x.GetPermissionsGroupedByResourceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetPermissionsGroupedByResource();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region CheckRoleName Tests

    [Fact]
    public async Task CheckRoleName_WithValidName_ReturnsOkResult()
    {
        // Arrange
        var roleName = "TestRole";
        var exists = false;
        var successResult = Result<bool>.Success(exists);

        _roleManagementServiceMock
            .Setup(x => x.RoleNameExistsAsync(roleName, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.CheckRoleName(roleName);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<RoleNameCheckResponse>(okResult.Value);
        Assert.Equal(roleName, response.Name);
        Assert.Equal(exists, response.Exists);
        Assert.Contains("available", response.Message);
    }

    [Fact]
    public async Task CheckRoleName_WithExistingName_ReturnsExistsTrue()
    {
        // Arrange
        var roleName = "AdminRole";
        var exists = true;
        var excludeRoleId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();
        var successResult = Result<bool>.Success(exists);

        _roleManagementServiceMock
            .Setup(x => x.RoleNameExistsAsync(roleName, excludeRoleId, hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.CheckRoleName(roleName, excludeRoleId, hotelId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<RoleNameCheckResponse>(okResult.Value);
        Assert.Equal(roleName, response.Name);
        Assert.Equal(exists, response.Exists);
        Assert.Contains("already exists", response.Message);
    }

    [Fact]
    public async Task CheckRoleName_WhenServiceFails_ReturnsBadRequest()
    {
        // Arrange
        var roleName = "TestRole";
        var failureResult = Result<bool>.BadRequest("Invalid role name");

        _roleManagementServiceMock
            .Setup(x => x.RoleNameExistsAsync(roleName, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.CheckRoleName(roleName);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task CheckRoleName_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var roleName = "TestRole";
        var excludeRoleId = Guid.NewGuid();
        var hotelId = Guid.NewGuid();

        _roleManagementServiceMock
            .Setup(x => x.RoleNameExistsAsync(roleName, excludeRoleId, hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        await _controller.CheckRoleName(roleName, excludeRoleId, hotelId);

        // Assert
        _roleManagementServiceMock.Verify(
            x => x.RoleNameExistsAsync(roleName, excludeRoleId, hotelId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}
