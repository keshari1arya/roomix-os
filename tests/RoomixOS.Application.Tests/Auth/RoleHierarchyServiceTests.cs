using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Extensions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Auth.Services;
using RoomixOS.Application.Common;
using RoomixOS.Application.Abstractions;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Enums;
using RoomixOS.Application.Tests.Auth.Helpers;
using RoomixOS.TestHelpers.Fixtures;
using Xunit;

namespace RoomixOS.Application.Tests.Auth;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class RoleHierarchyServiceTests : IClassFixture<UnitTestDatabaseFixture>, IDisposable
{
    private readonly UnitTestDatabaseFixture _databaseFixture;
    private readonly AuthTestContext _testContext;
    private readonly Mock<ICurrentUserContext> _mockCurrentUserContext;
    private readonly RoleHierarchyService _roleHierarchyService;

    /// <summary>
    /// Generates a unique email address for testing.
    /// </summary>
    private string GenerateUniqueEmail(string? prefix = null)
    {
        return $"{prefix ?? "user"}-{Guid.NewGuid():N}@example.com";
    }

    public RoleHierarchyServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;

        var options = new DbContextOptionsBuilder<AuthTestContext>()
            .UseInMemoryDatabase(databaseFixture.DatabaseName)
            .Options;

        _testContext = new AuthTestContext(options);
        _mockCurrentUserContext = new Mock<ICurrentUserContext>();

        _roleHierarchyService = new RoleHierarchyService(
            _testContext);

        SetupTestData();
    }

    private void SetupTestData()
    {
        // Create test departments
        var systemDept = new Department
        {
            Id = Guid.NewGuid(),
            Name = "System",
            DisplayName = "System Administration",
            IsActive = true,
            IsOperationalDepartment = false
        };

        var hotelDept = new Department
        {
            Id = Guid.NewGuid(),
            Name = "Hotel",
            DisplayName = "Hotel Management",
            IsActive = true,
            IsOperationalDepartment = true
        };

        var restaurantDept = new Department
        {
            Id = Guid.NewGuid(),
            Name = "Restaurant",
            DisplayName = "Restaurant Services",
            IsActive = true,
            IsOperationalDepartment = true
        };

        _testContext.Departments.AddRange(systemDept, hotelDept, restaurantDept);

        // Create test roles with hierarchy levels
        // Lower numbers = higher authority (management roles <= 700)
        var systemAdminRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "SystemAdmin",
            Description = "System-level administrator",
            HierarchyLevel = 100, // Management role
            IsActive = true,
            DepartmentId = systemDept.Id,
            Department = systemDept
        };

        var tenantAdminRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "TenantAdmin",
            Description = "Tenant-level administrator",
            HierarchyLevel = 200, // Management role
            IsActive = true,
            DepartmentId = systemDept.Id,
            Department = systemDept
        };

        var hotelManagerRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "HotelManager",
            Description = "Hotel-level manager",
            HierarchyLevel = 500, // Management role
            IsActive = true,
            DepartmentId = hotelDept.Id,
            Department = hotelDept
        };

        var restaurantManagerRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "RestaurantManager",
            Description = "Restaurant department manager",
            HierarchyLevel = 600, // Management role
            IsActive = true,
            DepartmentId = restaurantDept.Id,
            Department = restaurantDept
        };

        var staffRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Staff",
            Description = "General staff member",
            HierarchyLevel = 1000, // Non-management role
            IsActive = true,
            DepartmentId = null,
            Department = null
        };

        _testContext.Roles.AddRange(systemAdminRole, tenantAdminRole, hotelManagerRole, restaurantManagerRole, staffRole);

        // Create test users
        var systemAdminEmail = GenerateUniqueEmail("system");
        var systemAdminUser = new User
        {
            Id = Guid.NewGuid(),
            Email = systemAdminEmail,
            FirstName = "System",
            LastName = "Admin",
            TenantId = Guid.NewGuid(),
            HotelId = null,
            IsActive = true
        };

        var hotelManagerEmail = GenerateUniqueEmail("hotel");
        var hotelManagerUser = new User
        {
            Id = Guid.NewGuid(),
            Email = hotelManagerEmail,
            FirstName = "Hotel",
            LastName = "Manager",
            TenantId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            IsActive = true
        };

        var restaurantManagerEmail = GenerateUniqueEmail("restaurant");
        var restaurantManagerUser = new User
        {
            Id = Guid.NewGuid(),
            Email = restaurantManagerEmail,
            FirstName = "Restaurant",
            LastName = "Manager",
            TenantId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            IsActive = true
        };

        _testContext.Users.AddRange(systemAdminUser, hotelManagerUser, restaurantManagerUser);

        // Create user roles
        var systemAdminUserRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = systemAdminUser.Id,
            RoleId = systemAdminRole.Id,
            User = systemAdminUser,
            Role = systemAdminRole
        };

        var hotelManagerUserRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = hotelManagerUser.Id,
            RoleId = hotelManagerRole.Id,
            User = hotelManagerUser,
            Role = hotelManagerRole
        };

        var restaurantManagerUserRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = restaurantManagerUser.Id,
            RoleId = restaurantManagerRole.Id,
            User = restaurantManagerUser,
            Role = restaurantManagerRole
        };

        _testContext.UserRoles.AddRange(systemAdminUserRole, hotelManagerUserRole, restaurantManagerUserRole);

        _testContext.SaveChanges();
    }

    public void Dispose()
    {
        _testContext.Dispose();
    }

    // GetRoleHierarchyLevelAsync Tests
    [Fact]
    public async Task GetRoleHierarchyLevelAsync_WithValidRoleId_ReturnsHierarchyLevel()
    {
        // Arrange
        var role = _testContext.Roles.First();
        var expectedLevel = role.HierarchyLevel;

        // Act
        var result = await _roleHierarchyService.GetRoleHierarchyLevelAsync(role.Id);

        // Assert
        Assert.Equal(expectedLevel, result);
    }

    [Fact]
    public async Task GetRoleHierarchyLevelAsync_WithInvalidRoleId_ReturnsNull()
    {
        // Arrange
        var invalidRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.GetRoleHierarchyLevelAsync(invalidRoleId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetRoleHierarchyLevelAsync_WithCancellationToken_RespectsCancellation()
    {
        // Arrange
        var role = _testContext.Roles.First();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            _roleHierarchyService.GetRoleHierarchyLevelAsync(role.Id, cts.Token));
    }

    // GetRoleHierarchyLevelByNameAsync Tests
    [Fact]
    public async Task GetRoleHierarchyLevelByNameAsync_WithValidRoleName_ReturnsHierarchyLevel()
    {
        // Arrange
        var role = _testContext.Roles.First();
        var expectedLevel = role.HierarchyLevel;

        // Act
        var result = await _roleHierarchyService.GetRoleHierarchyLevelByNameAsync(role.Name);

        // Assert
        Assert.Equal(expectedLevel, result);
    }

    [Fact]
    public async Task GetRoleHierarchyLevelByNameAsync_WithInvalidRoleName_ReturnsNull()
    {
        // Arrange
        var invalidRoleName = "NonExistentRole";

        // Act
        var result = await _roleHierarchyService.GetRoleHierarchyLevelByNameAsync(invalidRoleName);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetRoleHierarchyLevelByNameAsync_WithEmptyRoleName_ReturnsNull()
    {
        // Arrange
        var emptyRoleName = string.Empty;

        // Act
        var result = await _roleHierarchyService.GetRoleHierarchyLevelByNameAsync(emptyRoleName);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetRoleHierarchyLevelByNameAsync_WithNullRoleName_ReturnsNull()
    {
        // Arrange
        string? nullRoleName = null;

        // Act
        var result = await _roleHierarchyService.GetRoleHierarchyLevelByNameAsync(nullRoleName!);

        // Assert
        Assert.Null(result);
    }

    // CanManageRoleAsync Tests
    [Fact]
    public async Task CanManageRoleAsync_WithValidManagerAndTarget_ReturnsTrue()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");
        var tenantAdminRole = _testContext.Roles.First(r => r.Name == "TenantAdmin"); // Both in System department

        // Act
        var result = await _roleHierarchyService.CanManageRoleAsync(systemAdminRole.Id, tenantAdminRole.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CanManageRoleAsync_WithInvalidManagerRole_ReturnsFalse()
    {
        // Arrange
        var invalidManagerRoleId = Guid.NewGuid();
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");

        // Act
        var result = await _roleHierarchyService.CanManageRoleAsync(invalidManagerRoleId, staffRole.Id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CanManageRoleAsync_WithInvalidTargetRole_ReturnsFalse()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");
        var invalidTargetRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.CanManageRoleAsync(systemAdminRole.Id, invalidTargetRoleId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CanManageRoleAsync_WithSameRole_ReturnsFalse()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = await _roleHierarchyService.CanManageRoleAsync(systemAdminRole.Id, systemAdminRole.Id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CanManageRoleAsync_WithLowerAuthorityRole_ReturnsFalse()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = await _roleHierarchyService.CanManageRoleAsync(staffRole.Id, systemAdminRole.Id);

        // Assert
        Assert.False(result);
    }

    // CanManageRoleByNameAsync Tests
    [Fact]
    public async Task CanManageRoleByNameAsync_WithValidRoles_ReturnsTrue()
    {
        // Arrange
        var superiorRoleName = "SystemAdmin";
        var subordinateRoleName = "Staff";

        // Act
        var result = await _roleHierarchyService.CanManageRoleByNameAsync(superiorRoleName, subordinateRoleName);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CanManageRoleByNameAsync_WithInvalidSuperiorRole_ReturnsFalse()
    {
        // Arrange
        var invalidSuperiorRoleName = "NonExistentRole";
        var subordinateRoleName = "Staff";

        // Act
        var result = await _roleHierarchyService.CanManageRoleByNameAsync(invalidSuperiorRoleName, subordinateRoleName);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CanManageRoleByNameAsync_WithInvalidSubordinateRole_ReturnsFalse()
    {
        // Arrange
        var superiorRoleName = "SystemAdmin";
        var invalidSubordinateRoleName = "NonExistentRole";

        // Act
        var result = await _roleHierarchyService.CanManageRoleByNameAsync(superiorRoleName, invalidSubordinateRoleName);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CanManageRoleByNameAsync_WithSameRole_ReturnsFalse()
    {
        // Arrange
        var roleName = "SystemAdmin";

        // Act
        var result = await _roleHierarchyService.CanManageRoleByNameAsync(roleName, roleName);

        // Assert
        Assert.False(result);
    }

    // GetManageableRolesAsync Tests
    [Fact]
    public async Task GetManageableRolesAsync_WithValidRole_ReturnsManageableRoles()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = await _roleHierarchyService.GetManageableRolesAsync(systemAdminRole.Id);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, role => Assert.True(role.HierarchyLevel > systemAdminRole.HierarchyLevel));
    }

    [Fact]
    public async Task GetManageableRolesAsync_WithInvalidRole_ReturnsEmptyCollection()
    {
        // Arrange
        var invalidRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.GetManageableRolesAsync(invalidRoleId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetManageableRolesAsync_WithStaffRole_ReturnsEmptyCollection()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");

        // Act
        var result = await _roleHierarchyService.GetManageableRolesAsync(staffRole.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    // GetDepartmentRolesAsync Tests
    [Fact]
    public async Task GetDepartmentRolesAsync_WithValidRole_ReturnsDepartmentRoles()
    {
        // Arrange
        var restaurantManagerRole = _testContext.Roles.First(r => r.Name == "RestaurantManager");

        // Act
        var result = await _roleHierarchyService.GetDepartmentRolesAsync(restaurantManagerRole.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.All(result, role => Assert.Equal(restaurantManagerRole.DepartmentId, role.DepartmentId));
    }

    [Fact]
    public async Task GetDepartmentRolesAsync_WithRoleWithoutDepartment_ReturnsEmptyCollection()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");

        // Act
        var result = await _roleHierarchyService.GetDepartmentRolesAsync(staffRole.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetDepartmentRolesAsync_WithInvalidRole_ReturnsEmptyCollection()
    {
        // Arrange
        var invalidRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.GetDepartmentRolesAsync(invalidRoleId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    // IsInDepartmentAsync Tests
    [Fact]
    public async Task IsInDepartmentAsync_WithValidRoleAndDepartment_ReturnsTrue()
    {
        // Arrange
        var restaurantManagerRole = _testContext.Roles.First(r => r.Name == "RestaurantManager");
        var departmentId = restaurantManagerRole.DepartmentId!.Value;

        // Act
        var result = await _roleHierarchyService.IsInDepartmentAsync(restaurantManagerRole.Id, departmentId);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsInDepartmentAsync_WithValidRoleAndWrongDepartment_ReturnsFalse()
    {
        // Arrange
        var restaurantManagerRole = _testContext.Roles.First(r => r.Name == "RestaurantManager");
        var wrongDepartmentId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.IsInDepartmentAsync(restaurantManagerRole.Id, wrongDepartmentId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsInDepartmentAsync_WithInvalidRole_ReturnsFalse()
    {
        // Arrange
        var invalidRoleId = Guid.NewGuid();
        var departmentId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.IsInDepartmentAsync(invalidRoleId, departmentId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsInDepartmentAsync_WithRoleWithoutDepartment_ReturnsFalse()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");
        var departmentId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.IsInDepartmentAsync(staffRole.Id, departmentId);

        // Assert
        Assert.False(result);
    }

    // GetDepartmentForRoleAsync Tests
    [Fact]
    public async Task GetDepartmentForRoleAsync_WithValidRole_ReturnsDepartment()
    {
        // Arrange
        var restaurantManagerRole = _testContext.Roles.First(r => r.Name == "RestaurantManager");

        // Act
        var result = await _roleHierarchyService.GetDepartmentForRoleAsync(restaurantManagerRole.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(restaurantManagerRole.DepartmentId, result.Id);
    }

    [Fact]
    public async Task GetDepartmentForRoleAsync_WithRoleWithoutDepartment_ReturnsNull()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");

        // Act
        var result = await _roleHierarchyService.GetDepartmentForRoleAsync(staffRole.Id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetDepartmentForRoleAsync_WithInvalidRole_ReturnsNull()
    {
        // Arrange
        var invalidRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.GetDepartmentForRoleAsync(invalidRoleId);

        // Assert
        Assert.Null(result);
    }

    // IsManagementRoleAsync Tests
    [Fact]
    public async Task IsManagementRoleAsync_WithManagementRole_ReturnsTrue()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = await _roleHierarchyService.IsManagementRoleAsync(systemAdminRole.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsManagementRoleAsync_WithNonManagementRole_ReturnsFalse()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");

        // Act
        var result = await _roleHierarchyService.IsManagementRoleAsync(staffRole.Id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsManagementRoleAsync_WithInvalidRole_ReturnsFalse()
    {
        // Arrange
        var invalidRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.IsManagementRoleAsync(invalidRoleId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsManagementRoleAsync_WithBoundaryRole_ReturnsTrue()
    {
        // Arrange
        var hotelManagerRole = _testContext.Roles.First(r => r.Name == "HotelManager");

        // Act
        var result = await _roleHierarchyService.IsManagementRoleAsync(hotelManagerRole.Id);

        // Assert
        Assert.True(result);
    }

    // GetRolesBelowLevelAsync Tests
    [Fact]
    public async Task GetRolesBelowLevelAsync_WithValidLevel_ReturnsRolesBelowLevel()
    {
        // Arrange
        var hierarchyLevel = 500; // Should return roles with level > 500 (Staff = 1000)

        // Act
        var result = await _roleHierarchyService.GetRolesBelowLevelAsync(hierarchyLevel);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, role => Assert.True(role.HierarchyLevel > hierarchyLevel));
    }

    [Fact]
    public async Task GetRolesBelowLevelAsync_WithLowLevel_ReturnsAllRoles()
    {
        // Arrange
        var hierarchyLevel = 0;

        // Act
        var result = await _roleHierarchyService.GetRolesBelowLevelAsync(hierarchyLevel);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(_testContext.Roles.Count(), result.Count());
    }

    [Fact]
    public async Task GetRolesBelowLevelAsync_WithHighLevel_ReturnsEmptyCollection()
    {
        // Arrange
        var hierarchyLevel = 10000;

        // Act
        var result = await _roleHierarchyService.GetRolesBelowLevelAsync(hierarchyLevel);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    // GetRolesAtOrAboveLevelAsync Tests
    [Fact]
    public async Task GetRolesAtOrAboveLevelAsync_WithValidLevel_ReturnsRolesAtOrAboveLevel()
    {
        // Arrange
        var hierarchyLevel = 5000;

        // Act
        var result = await _roleHierarchyService.GetRolesAtOrAboveLevelAsync(hierarchyLevel);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, role => Assert.True(role.HierarchyLevel <= hierarchyLevel));
    }

    [Fact]
    public async Task GetRolesAtOrAboveLevelAsync_WithHighLevel_ReturnsAllRoles()
    {
        // Arrange
        var hierarchyLevel = 10000;

        // Act
        var result = await _roleHierarchyService.GetRolesAtOrAboveLevelAsync(hierarchyLevel);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(_testContext.Roles.Count(), result.Count());
    }

    [Fact]
    public async Task GetRolesAtOrAboveLevelAsync_WithLowLevel_ReturnsEmptyCollection()
    {
        // Arrange
        var hierarchyLevel = 0;

        // Act
        var result = await _roleHierarchyService.GetRolesAtOrAboveLevelAsync(hierarchyLevel);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    // CanUserManageRoleAsync Tests
    [Fact]
    public async Task CanUserManageRoleAsync_WithValidUserAndRole_ReturnsSuccessTrue()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var tenantAdminRole = _testContext.Roles.First(r => r.Name == "TenantAdmin"); // Both in System department

        // Act
        var result = await _roleHierarchyService.CanUserManageRoleAsync(systemAdminUser.Id, tenantAdminRole.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task CanUserManageRoleAsync_WithInvalidUser_ReturnsSuccessFalse()
    {
        // Arrange
        var invalidUserId = Guid.NewGuid();
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");

        // Act
        var result = await _roleHierarchyService.CanUserManageRoleAsync(invalidUserId, staffRole.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task CanUserManageRoleAsync_WithInvalidRole_ReturnsBadRequest()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var invalidRoleId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.CanUserManageRoleAsync(systemAdminUser.Id, invalidRoleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("BAD_REQUEST", result.ErrorCode);
    }

    [Fact]
    public async Task CanUserManageRoleAsync_WithInsufficientAuthority_ReturnsSuccessFalse()
    {
        // Arrange
        var restaurantManagerUser = _testContext.Users.First(u => u.Email.StartsWith("restaurant-"));
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = await _roleHierarchyService.CanUserManageRoleAsync(restaurantManagerUser.Id, systemAdminRole.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task CanUserManageRoleAsync_WithTargetUserId_ValidatesBoundaries()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");
        var targetUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.CanUserManageRoleAsync(systemAdminUser.Id, staffRole.Id, targetUserId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value); // Should be false due to boundary validation
    }

    // GetUserManageableRolesAsync Tests
    [Fact]
    public async Task GetUserManageableRolesAsync_WithValidUser_ReturnsManageableRoles()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));

        // Act
        var result = await _roleHierarchyService.GetUserManageableRolesAsync(systemAdminUser.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotEmpty(result.Value);
    }

    [Fact]
    public async Task GetUserManageableRolesAsync_WithInvalidUser_ReturnsEmptyList()
    {
        // Arrange
        var invalidUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.GetUserManageableRolesAsync(invalidUserId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetUserManageableRolesAsync_WithUserWithoutRoles_ReturnsEmptyList()
    {
        // Arrange
        var userWithoutRoles = new User
        {
            Id = Guid.NewGuid(),
            Email = GenerateUniqueEmail("noroles"),
            FirstName = "No",
            LastName = "Roles",
            TenantId = Guid.NewGuid(),
            IsActive = true
        };
        _testContext.Users.Add(userWithoutRoles);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roleHierarchyService.GetUserManageableRolesAsync(userWithoutRoles.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    // CanUserManageDepartmentAsync Tests
    [Fact]
    public async Task CanUserManageDepartmentAsync_WithSystemAdmin_ReturnsTrue()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var departmentId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.CanUserManageDepartmentAsync(systemAdminUser.Id, departmentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task CanUserManageDepartmentAsync_WithDepartmentManager_ReturnsTrue()
    {
        // Arrange
        var restaurantManagerUser = _testContext.Users.First(u => u.Email.StartsWith("restaurant-"));
        var restaurantDept = _testContext.Departments.First(d => d.Name == "Restaurant");

        // Act
        var result = await _roleHierarchyService.CanUserManageDepartmentAsync(restaurantManagerUser.Id, restaurantDept.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task CanUserManageDepartmentAsync_WithWrongDepartment_ReturnsTrue()
    {
        // Arrange
        var restaurantManagerUser = _testContext.Users.First(u => u.Email.StartsWith("restaurant-"));
        var hotelDept = _testContext.Departments.First(d => d.Name == "Hotel");

        // Act
        var result = await _roleHierarchyService.CanUserManageDepartmentAsync(restaurantManagerUser.Id, hotelDept.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value); // RestaurantManager (level 600) can manage any department (level <= 800)
    }

    [Fact]
    public async Task CanUserManageDepartmentAsync_WithInvalidUser_ReturnsFalse()
    {
        // Arrange
        var invalidUserId = Guid.NewGuid();
        var departmentId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.CanUserManageDepartmentAsync(invalidUserId, departmentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    // GetUserHierarchyLevelAsync Tests
    [Fact]
    public async Task GetUserHierarchyLevelAsync_WithValidUser_ReturnsHierarchyLevel()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var expectedLevel = 100;

        // Act
        var result = await _roleHierarchyService.GetUserHierarchyLevelAsync(systemAdminUser.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedLevel, result.Value);
    }

    [Fact]
    public async Task GetUserHierarchyLevelAsync_WithInvalidUser_ReturnsZero()
    {
        // Arrange
        var invalidUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.GetUserHierarchyLevelAsync(invalidUserId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public async Task GetUserHierarchyLevelAsync_WithUserWithoutRoles_ReturnsZero()
    {
        // Arrange
        var userWithoutRoles = new User
        {
            Id = Guid.NewGuid(),
            Email = GenerateUniqueEmail("noroles"),
            FirstName = "No",
            LastName = "Roles",
            TenantId = Guid.NewGuid(),
            IsActive = true
        };
        _testContext.Users.Add(userWithoutRoles);
        await _testContext.SaveChangesAsync();

        // Act
        var result = await _roleHierarchyService.GetUserHierarchyLevelAsync(userWithoutRoles.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    // ValidateRoleAssignmentAsync Tests
    [Fact]
    public async Task ValidateRoleAssignmentAsync_WithValidAssignment_ReturnsSuccessTrue()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");
        var targetUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.ValidateRoleAssignmentAsync(systemAdminUser.Id, targetUserId, staffRole.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value); // Should be false due to boundary validation
    }

    [Fact]
    public async Task ValidateRoleAssignmentAsync_WithInvalidManager_ReturnsSuccessFalse()
    {
        // Arrange
        var invalidManagerId = Guid.NewGuid();
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");
        var targetUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.ValidateRoleAssignmentAsync(invalidManagerId, targetUserId, staffRole.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task ValidateRoleAssignmentAsync_WithInvalidRole_ReturnsBadRequest()
    {
        // Arrange
        var systemAdminUser = _testContext.Users.First(u => u.Email.StartsWith("system-"));
        var invalidRoleId = Guid.NewGuid();
        var targetUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.ValidateRoleAssignmentAsync(systemAdminUser.Id, targetUserId, invalidRoleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("BAD_REQUEST", result.ErrorCode);
    }

    [Fact]
    public async Task ValidateRoleAssignmentAsync_WithInsufficientAuthority_ReturnsSuccessFalse()
    {
        // Arrange
        var restaurantManagerUser = _testContext.Users.First(u => u.Email.StartsWith("restaurant-"));
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");
        var targetUserId = Guid.NewGuid();

        // Act
        var result = await _roleHierarchyService.ValidateRoleAssignmentAsync(restaurantManagerUser.Id, targetUserId, systemAdminRole.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    // CanRoleManageRoleAsync Tests (public method)
    [Fact]
    public void CanRoleManageRoleAsync_WithValidRoles_ReturnsTrue()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");
        var tenantAdminRole = _testContext.Roles.First(r => r.Name == "TenantAdmin"); // Both in System department

        // Act
        var result = _roleHierarchyService.CanRoleManageRoleAsync(systemAdminRole, tenantAdminRole);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void CanRoleManageRoleAsync_WithSameRole_ReturnsFalse()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = _roleHierarchyService.CanRoleManageRoleAsync(systemAdminRole, systemAdminRole);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanRoleManageRoleAsync_WithLowerAuthorityRole_ReturnsFalse()
    {
        // Arrange
        var staffRole = _testContext.Roles.First(r => r.Name == "Staff");
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");

        // Act
        var result = _roleHierarchyService.CanRoleManageRoleAsync(staffRole, systemAdminRole);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanRoleManageRoleAsync_WithDepartmentIsolation_ReturnsFalse()
    {
        // Arrange
        var restaurantManagerRole = _testContext.Roles.First(r => r.Name == "RestaurantManager");
        var hotelManagerRole = _testContext.Roles.First(r => r.Name == "HotelManager");

        // Act
        var result = _roleHierarchyService.CanRoleManageRoleAsync(restaurantManagerRole, hotelManagerRole);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanRoleManageRoleAsync_WithSameDepartment_ReturnsTrue()
    {
        // Arrange
        var systemAdminRole = _testContext.Roles.First(r => r.Name == "SystemAdmin");
        var tenantAdminRole = _testContext.Roles.First(r => r.Name == "TenantAdmin");

        // Act
        var result = _roleHierarchyService.CanRoleManageRoleAsync(systemAdminRole, tenantAdminRole);

        // Assert
        Assert.True(result);
    }
}
