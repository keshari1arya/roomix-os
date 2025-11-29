using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.Interfaces;

/// <summary>
/// Service interface for role management operations (CRUD only - no validation logic)
/// </summary>
public interface IRoleManagementService
{
    /// <summary>
    /// Get list of roles with optional filtering
    /// </summary>
    /// <param name="request">Filter parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles</returns>
    Task<Result<RolesListResponse>> GetRolesAsync(GetRolesRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get detailed information about a specific role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Role details with permissions</returns>
    Task<Result<RoleDetailResponse>> GetRoleByIdAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new role
    /// </summary>
    /// <param name="request">Role creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created role details</returns>
    Task<Result<RoleDetailResponse>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing role
    /// </summary>
    /// <param name="roleId">Role ID to update</param>
    /// <param name="request">Updated role information</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated role details</returns>
    Task<Result<RoleDetailResponse>> UpdateRoleAsync(Guid roleId, UpdateRoleRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft delete a role
    /// </summary>
    /// <param name="roleId">Role ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success flag</returns>
    Task<Result> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assign permissions to a role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="request">Permission assignment details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated role details</returns>
    Task<Result<RoleDetailResponse>> AssignPermissionsToRoleAsync(Guid roleId, AssignPermissionsToRoleRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove permissions from a role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="permissionIds">Permission IDs to remove</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated role details</returns>
    Task<Result<RoleDetailResponse>> RemovePermissionsFromRoleAsync(Guid roleId, List<Guid> permissionIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get users with a specific role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Role and users information</returns>
    Task<Result<RoleUsersResponse>> GetRoleUsersAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assign a role to multiple users
    /// </summary>
    /// <param name="request">Bulk assignment details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of users assigned</returns>
    Task<Result<int>> BulkAssignRoleToUsersAsync(BulkRoleAssignmentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove a role from multiple users
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="userIds">User IDs to remove role from</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of users updated</returns>
    Task<Result<int>> BulkRemoveRoleFromUsersAsync(Guid roleId, List<Guid> userIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if role name already exists
    /// </summary>
    /// <param name="name">Role name to check</param>
    /// <param name="excludeRoleId">Role ID to exclude from check (for updates)</param>
    /// <param name="hotelId">Hotel ID to check within (null for system-wide roles)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists</returns>
    Task<Result<bool>> RoleNameExistsAsync(string name, Guid? excludeRoleId = null, Guid? hotelId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all permissions available for assignment
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all permissions</returns>
    Task<Result<List<PermissionSummaryResponse>>> GetAvailablePermissionsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get permissions grouped by resource
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Permissions grouped by resource</returns>
    Task<Result<Dictionary<string, List<PermissionSummaryResponse>>>> GetPermissionsGroupedByResourceAsync(CancellationToken cancellationToken = default);

    // ================================
    // ROLE QUERYING (CRUD OPERATIONS)
    // ================================

    /// <summary>
    /// Get roles by department
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <param name="includeInactive">Include inactive roles</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles in department</returns>
    Task<Result<List<RoleSummaryResponse>>> GetRolesByDepartmentAsync(Guid departmentId, bool includeInactive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get hotel-level roles (roles without department)
    /// </summary>
    /// <param name="hotelId">Optional hotel ID filter</param>
    /// <param name="includeInactive">Include inactive roles</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of hotel-level roles</returns>
    Task<Result<List<RoleSummaryResponse>>> GetHotelLevelRolesAsync(Guid? hotelId = null, bool includeInactive = false, CancellationToken cancellationToken = default);

}
