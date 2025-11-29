using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Extensions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Enums;

namespace RoomixOS.Application.Auth.Services;

/// <summary>
/// Service for managing role hierarchy operations
/// Currently uses enum-based hierarchy, will be migrated to database-driven in future
/// </summary>
public class RoleHierarchyService : IRoleHierarchyService
{
    private readonly IAuthReadDbContext _authReadContext;
    public RoleHierarchyService(IAuthReadDbContext authReadContext)
    {
        _authReadContext = authReadContext;
    }

    /// <summary>
    /// Gets the hierarchy level for a given role ID
    /// </summary>
    public async Task<int?> GetRoleHierarchyLevelAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
            return null;

        return role.HierarchyLevel;
    }

    /// <summary>
    /// Gets the hierarchy level for a given role name
    /// </summary>
    public async Task<int?> GetRoleHierarchyLevelByNameAsync(string roleName, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);

        if (role == null)
            return null;

        return role.HierarchyLevel;
    }

    /// <summary>
    /// Determines if one role has authority over another role with full validation (hierarchy + department)
    /// </summary>
    public async Task<bool> CanManageRoleAsync(Guid superiorRoleId, Guid subordinateRoleId, CancellationToken cancellationToken = default)
    {
        var managerRole = await _authReadContext.Roles
            .Include(r => r.Department)
            .FirstOrDefaultAsync(r => r.Id == superiorRoleId, cancellationToken);

        var targetRole = await _authReadContext.Roles
            .Include(r => r.Department)
            .FirstOrDefaultAsync(r => r.Id == subordinateRoleId, cancellationToken);

        if (managerRole == null || targetRole == null)
            return false;

        return CanRoleManageRoleAsync(managerRole, targetRole, cancellationToken);
    }

    /// <summary>
    /// Determines if one role has authority over another role (by name) (lower hierarchy level = higher authority)
    /// </summary>
    public async Task<bool> CanManageRoleByNameAsync(string superiorRoleName, string subordinateRoleName, CancellationToken cancellationToken = default)
    {
        var superiorLevel = await GetRoleHierarchyLevelByNameAsync(superiorRoleName, cancellationToken);
        var subordinateLevel = await GetRoleHierarchyLevelByNameAsync(subordinateRoleName, cancellationToken);

        if (superiorLevel == null || subordinateLevel == null)
            return false;

        return superiorLevel < subordinateLevel;
    }

    /// <summary>
    /// Gets all roles that a given role can manage (with full validation including departments)
    /// </summary>
    public async Task<IEnumerable<Role>> GetManageableRolesAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var managerRole = await _authReadContext.Roles
            .Include(r => r.Department)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (managerRole == null)
            return Enumerable.Empty<Role>();

        var allRoles = await _authReadContext.Roles
            .Include(r => r.Department)
            .Where(r => r.IsActive)
            .ToListAsync(cancellationToken);

        var manageableRoles = new List<Role>();
        foreach (var targetRole in allRoles)
        {
            if (CanRoleManageRoleAsync(managerRole, targetRole, cancellationToken))
            {
                manageableRoles.Add(targetRole);
            }
        }

        return manageableRoles;
    }

    /// <summary>
    /// Gets all roles within the same department as the given role
    /// </summary>
    public async Task<IEnumerable<Role>> GetDepartmentRolesAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role?.DepartmentId == null)
            return Enumerable.Empty<Role>();

        return await _authReadContext.Roles
            .AsNoTracking()
            .Where(r => r.DepartmentId == role.DepartmentId)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Determines if a role belongs to a specific department
    /// </summary>
    public async Task<bool> IsInDepartmentAsync(Guid roleId, Guid departmentId, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        return role?.DepartmentId == departmentId;
    }

    /// <summary>
    /// Gets the department for a given role
    /// </summary>
    public async Task<Department?> GetDepartmentForRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .AsNoTracking()
            .Include(r => r.Department)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        return role?.Department;
    }

    /// <summary>
    /// Determines if a role is at the management level (can manage other roles)
    /// </summary>
    public async Task<bool> IsManagementRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var level = await GetRoleHierarchyLevelAsync(roleId, cancellationToken);
        if (level == null)
            return false;

        // Management roles are department managers (700) and above (lower numbers = higher authority)
        return level <= 700;
    }

    /// <summary>
    /// Gets all roles below a certain hierarchy level (higher numbers = lower authority)
    /// </summary>
    public async Task<IEnumerable<Role>> GetRolesBelowLevelAsync(int hierarchyLevel, CancellationToken cancellationToken = default)
    {
        var allRoles = await _authReadContext.Roles
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var rolesBelow = new List<Role>();
        foreach (var role in allRoles)
        {
            var level = await GetRoleHierarchyLevelByNameAsync(role.Name, cancellationToken);
            if (level != null && level > hierarchyLevel)
            {
                rolesBelow.Add(role);
            }
        }

        return rolesBelow;
    }

    /// <summary>
    /// Gets all roles at or above a certain hierarchy level (lower or equal numbers)
    /// </summary>
    public async Task<IEnumerable<Role>> GetRolesAtOrAboveLevelAsync(int hierarchyLevel, CancellationToken cancellationToken = default)
    {
        var allRoles = await _authReadContext.Roles
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var rolesAtOrAbove = new List<Role>();
        foreach (var role in allRoles)
        {
            var level = await GetRoleHierarchyLevelByNameAsync(role.Name, cancellationToken);
            if (level != null && level <= hierarchyLevel)
            {
                rolesAtOrAbove.Add(role);
            }
        }

        return rolesAtOrAbove;
    }

    // User-centric role permission methods implementation

    /// <inheritdoc />
    public async Task<Result<bool>> CanUserManageRoleAsync(Guid managerId, Guid targetRoleId, Guid? targetUserId = null, CancellationToken cancellationToken = default)
    {
        // Get manager's highest authority role
        var managerRole = await GetUserHighestAuthorityRoleAsync(managerId, cancellationToken);
        if (managerRole == null)
        {
            return Result<bool>.Success(false);
        }

        // Get target role
        var targetRole = await _authReadContext.Roles
            .Include(r => r.Department)
            .FirstOrDefaultAsync(r => r.Id == targetRoleId, cancellationToken);

        if (targetRole == null)
        {
            return Result<bool>.BadRequest("Target role not found");
        }

        // Apply comprehensive role management validation
        var canManage = CanRoleManageRoleAsync(managerRole, targetRole, cancellationToken);
        if (!canManage)
        {
            return Result<bool>.Success(false);
        }

        // Additional tenant/hotel boundary validation if targetUserId is provided
        if (targetUserId.HasValue)
        {
            var boundaryValid = await ValidateTenantHotelBoundariesAsync(managerId, targetUserId.Value, cancellationToken);
            canManage = canManage && boundaryValid;
        }

        return Result<bool>.Success(canManage);
    }

    /// <inheritdoc />
    public async Task<Result<List<RoleResponse>>> GetUserManageableRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Get user's highest authority role
        var userRole = await GetUserHighestAuthorityRoleAsync(userId, cancellationToken);
        if (userRole == null)
        {
            return Result<List<RoleResponse>>.Success(new List<RoleResponse>());
        }

        // Get all roles and filter by what this user can manage
        var allRoles = await _authReadContext.Roles
            .Include(r => r.Department)
            .Where(r => r.IsActive)
            .ToListAsync(cancellationToken);

        var manageableRoles = new List<Role>();
        foreach (var targetRole in allRoles)
        {
            if (CanRoleManageRoleAsync(userRole, targetRole, cancellationToken))
            {
                manageableRoles.Add(targetRole);
            }
        }

        var roleResponses = manageableRoles.ToDto().ToList();
        return Result<List<RoleResponse>>.Success(roleResponses);
    }

    /// <inheritdoc />
    public async Task<Result<bool>> CanUserManageDepartmentAsync(Guid userId, Guid departmentId, CancellationToken cancellationToken = default)
    {
        var userRoles = await GetUserRolesAsync(userId, cancellationToken);
        if (!userRoles.Any())
        {
            return Result<bool>.Success(false);
        }

        // System, Tenant, and Hotel level roles can manage any department
        foreach (var userRole in userRoles)
        {
            var roleLevel = await GetRoleHierarchyLevelAsync(userRole.RoleId, cancellationToken);
            if (roleLevel.HasValue && roleLevel.Value <= 800) // Hotel level and above (lower numbers = higher authority)
            {
                return Result<bool>.Success(true);
            }
        }

        // Check if user has a department manager role for this specific department
        foreach (var userRole in userRoles)
        {
            var role = await _authReadContext.Roles
                .FirstOrDefaultAsync(r => r.Id == userRole.RoleId, cancellationToken);

            if (role?.DepartmentId == departmentId && role.HierarchyLevel <= 700)
            {
                return Result<bool>.Success(true);
            }
        }

        return Result<bool>.Success(false);
    }

    /// <inheritdoc />
    public async Task<Result<int>> GetUserHierarchyLevelAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var userRoles = await GetUserRolesAsync(userId, cancellationToken);
        if (!userRoles.Any())
        {
            return Result<int>.Success(0);
        }

        // Get the highest authority role among all user's roles (lowest hierarchy level number)
        var highestAuthorityLevel = int.MaxValue;
        foreach (var userRole in userRoles)
        {
            var roleLevel = await GetRoleHierarchyLevelAsync(userRole.RoleId, cancellationToken);
            if (roleLevel.HasValue && roleLevel.Value < highestAuthorityLevel)
            {
                highestAuthorityLevel = roleLevel.Value;
            }
        }

        return Result<int>.Success(highestAuthorityLevel == int.MaxValue ? 0 : highestAuthorityLevel);
    }

    /// <inheritdoc />
    public async Task<Result<bool>> ValidateRoleAssignmentAsync(Guid managerId, Guid targetUserId, Guid roleId, CancellationToken cancellationToken = default)
    {
        // Check if manager can manage this role
        var canManageResult = await CanUserManageRoleAsync(managerId, roleId, targetUserId, cancellationToken);
        if (!canManageResult.IsSuccess)
        {
            return canManageResult;
        }

        if (!canManageResult.Value)
        {
            return Result<bool>.Success(false);
        }

        // Additional tenant/hotel boundary validation
        var boundaryValid = await ValidateTenantHotelBoundariesAsync(managerId, targetUserId, cancellationToken);

        return Result<bool>.Success(boundaryValid);
    }

    // Helper methods

    /// <summary>
    /// Gets all active roles assigned to a user
    /// </summary>
    private async Task<List<UserRole>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _authReadContext.UserRoles
            .Where(ur => ur.UserId == userId)
            .Include(ur => ur.Role)
            .Where(ur => ur.Role.IsActive)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Validates tenant and hotel boundaries between manager and target user
    /// </summary>
    private async Task<bool> ValidateTenantHotelBoundariesAsync(Guid managerId, Guid targetUserId, CancellationToken cancellationToken)
    {
        var users = await _authReadContext.Users
            .Where(u => u.Id == managerId || u.Id == targetUserId)
            .Select(u => new { u.Id, u.TenantId, u.HotelId })
            .ToListAsync(cancellationToken);

        var manager = users.FirstOrDefault(u => u.Id == managerId);
        var target = users.FirstOrDefault(u => u.Id == targetUserId);

        if (manager == null || target == null) return false;

        // Must be in same tenant
        if (manager.TenantId != target.TenantId) return false;

        // For hotel-specific operations, must be in same hotel
        if (manager.HotelId.HasValue && target.HotelId.HasValue)
        {
            return manager.HotelId == target.HotelId;
        }

        return true;
    }

    // ================================
    // CENTRALIZED ROLE MANAGEMENT VALIDATION
    // ================================

    /// <summary>
    /// Gets the user's highest authority role (lowest hierarchy level number)
    /// </summary>
    private async Task<Role?> GetUserHighestAuthorityRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _authReadContext.UserRoles
            .Include(ur => ur.Role)
            .ThenInclude(r => r.Department)
            .Where(ur => ur.UserId == userId && ur.Role.IsActive)
            .OrderBy(ur => ur.Role.HierarchyLevel) // Lowest number = highest authority
            .Select(ur => ur.Role)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Comprehensive role management validation - centralizes all role hierarchy and department logic
    /// </summary>
    /// <param name="managerRole">The manager's role</param>
    /// <param name="targetRole">The role to be managed/assigned</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if manager can manage the target role</returns>
    public bool CanRoleManageRoleAsync(Role managerRole, Role targetRole, CancellationToken cancellationToken = default)
    {
        // Rule 1: Cannot manage yourself
        if (managerRole.Id == targetRole.Id)
        {
            return false;
        }

        // Rule 2: Manager must have lower hierarchy level (higher authority)
        // Lower numbers = higher authority (e.g., System Admin = 1000, Staff = 6000)
        if (managerRole.HierarchyLevel >= targetRole.HierarchyLevel)
        {
            return false;
        }

        // Rule 3: Department isolation rules
        // If manager has a department (department-specific role), they can only manage within their department
        if (managerRole.DepartmentId.HasValue)
        {
            // Department managers can only manage roles within their department
            if (!targetRole.DepartmentId.HasValue || managerRole.DepartmentId != targetRole.DepartmentId)
            {
                return false;
            }
        }
        // If manager has no department (hotel-level role), they can manage across departments
        // This is automatically allowed by the hierarchy level check above

        return true;
    }

}
