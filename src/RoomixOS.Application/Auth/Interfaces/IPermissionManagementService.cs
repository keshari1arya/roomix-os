using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.Interfaces;

/// <summary>
/// Service interface for permission management operations (CRUD only - no validation logic)
/// </summary>
public interface IPermissionManagementService
{
    /// <summary>
    /// Get detailed information about a specific permission
    /// </summary>
    /// <param name="permissionId">Permission ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Permission details</returns>
    Task<Result<PermissionDetailResponse>> GetPermissionByIdAsync(Guid permissionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new permission
    /// </summary>
    /// <param name="request">Permission creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created permission details</returns>
    Task<Result<PermissionDetailResponse>> CreatePermissionAsync(CreatePermissionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing permission
    /// </summary>
    /// <param name="permissionId">Permission ID to update</param>
    /// <param name="request">Updated permission information</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated permission details</returns>
    Task<Result<PermissionDetailResponse>> UpdatePermissionAsync(Guid permissionId, UpdatePermissionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a permission
    /// </summary>
    /// <param name="permissionId">Permission ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success flag</returns>
    Task<Result> DeletePermissionAsync(Guid permissionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if permission name already exists
    /// </summary>
    /// <param name="name">Permission name to check</param>
    /// <param name="excludePermissionId">Permission ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists</returns>
    Task<Result<bool>> PermissionNameExistsAsync(string name, Guid? excludePermissionId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if permission with same resource and action already exists
    /// </summary>
    /// <param name="resource">Resource name</param>
    /// <param name="action">Action name</param>
    /// <param name="excludePermissionId">Permission ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if resource.action combination exists</returns>
    Task<Result<bool>> PermissionResourceActionExistsAsync(string resource, string action, Guid? excludePermissionId = null, CancellationToken cancellationToken = default);
}

