using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Interfaces;

/// <summary>
/// Service interface for managing role hierarchy operations (async, database-driven)
/// Provides methods to determine role relationships, authority levels, and permissions
/// </summary>
public interface IRoleHierarchyService
{
    /// <summary>
    /// Gets the hierarchy level for a given role ID
    /// </summary>
    /// <param name="roleId">The role ID to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The hierarchy level, or null if role not found</returns>
    Task<int?> GetRoleHierarchyLevelAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the hierarchy level for a given role name
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The hierarchy level, or null if role not found</returns>
    Task<int?> GetRoleHierarchyLevelByNameAsync(string roleName, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Determines if one role has authority over another role
    /// </summary>
    /// <param name="superiorRoleId">The potentially superior role ID</param>
    /// <param name="subordinateRoleId">The potentially subordinate role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if superior role can manage subordinate role</returns>
    Task<bool> CanManageRoleAsync(Guid superiorRoleId, Guid subordinateRoleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines if one role has authority over another role (by name)
    /// </summary>
    /// <param name="superiorRoleName">The potentially superior role name</param>
    /// <param name="subordinateRoleName">The potentially subordinate role name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if superior role can manage subordinate role</returns>
    Task<bool> CanManageRoleByNameAsync(string superiorRoleName, string subordinateRoleName, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets all roles that a given role can manage
    /// </summary>
    /// <param name="roleId">The role ID to check management capabilities for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles that can be managed</returns>
    Task<IEnumerable<Role>> GetManageableRolesAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all roles within the same department as the given role
    /// </summary>
    /// <param name="roleId">The role ID to check department for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles in the same department</returns>
    Task<IEnumerable<Role>> GetDepartmentRolesAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines if a role belongs to a specific department
    /// </summary>
    /// <param name="roleId">The role ID to check</param>
    /// <param name="departmentId">The department ID to check against</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the role belongs to the specified department</returns>
    Task<bool> IsInDepartmentAsync(Guid roleId, Guid departmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the department for a given role
    /// </summary>
    /// <param name="roleId">The role ID to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The department, or null if not department-specific</returns>
    Task<Department?> GetDepartmentForRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines if a role is at the management level (can manage other roles)
    /// </summary>
    /// <param name="roleId">The role ID to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the role has management authority</returns>
    Task<bool> IsManagementRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all roles below a certain hierarchy level
    /// </summary>
    /// <param name="hierarchyLevel">The minimum hierarchy level</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles below the specified level</returns>
    Task<IEnumerable<Role>> GetRolesBelowLevelAsync(int hierarchyLevel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all roles at or above a certain hierarchy level
    /// </summary>
    /// <param name="hierarchyLevel">The minimum hierarchy level</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles at or above the specified level</returns>
    Task<IEnumerable<Role>> GetRolesAtOrAboveLevelAsync(int hierarchyLevel, CancellationToken cancellationToken = default);

    // User-centric role permission methods

    /// <summary>
    /// Validates if a user can manage/assign a specific role based on their highest role hierarchy
    /// </summary>
    /// <param name="managerId">ID of the user attempting to manage roles</param>
    /// <param name="targetRoleId">ID of the role to be assigned</param>
    /// <param name="targetUserId">Optional: ID of the user receiving the role (for context validation)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result containing true if the user can manage the role, false otherwise</returns>
    Task<Result<bool>> CanUserManageRoleAsync(Guid managerId, Guid targetRoleId, Guid? targetUserId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all roles that a user can create/manage based on their hierarchy level
    /// </summary>
    /// <param name="userId">ID of the user</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result containing list of manageable roles as DTOs</returns>
    Task<Result<List<RoleResponse>>> GetUserManageableRolesAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a user can manage users within a specific department based on their role hierarchy
    /// </summary>
    /// <param name="userId">ID of the user</param>
    /// <param name="departmentId">ID of the department</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result containing true if the user can manage the department, false otherwise</returns>
    Task<Result<bool>> CanUserManageDepartmentAsync(Guid userId, Guid departmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the hierarchy level of a user's highest role
    /// </summary>
    /// <param name="userId">ID of the user</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result containing the hierarchy level, or 0 if no valid roles</returns>
    Task<Result<int>> GetUserHierarchyLevelAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates a role assignment operation including tenant/hotel boundary checks
    /// </summary>
    /// <param name="managerId">ID of the user performing the assignment</param>
    /// <param name="targetUserId">ID of the user receiving the role</param>
    /// <param name="roleId">ID of the role to be assigned</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result containing true if the assignment is valid, false otherwise</returns>
    Task<Result<bool>> ValidateRoleAssignmentAsync(Guid managerId, Guid targetUserId, Guid roleId, CancellationToken cancellationToken = default);

}
