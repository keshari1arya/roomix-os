namespace RoomixOS.Application.Auth.Interfaces;

/// <summary>
/// Service for caching role permissions to improve JWT performance and enable dynamic permission updates
/// </summary>
public interface IRolePermissionCacheService
{
    /// <summary>
    /// Gets all permissions for the specified roles with caching
    /// </summary>
    /// <param name="roleNames">Collection of role names to get permissions for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Distinct collection of permissions in "Resource:Action" format</returns>
    Task<IEnumerable<string>> GetRolePermissionsAsync(IEnumerable<string> roleNames, CancellationToken cancellationToken = default);

    /// <summary>
    /// Invalidates cached permissions for a specific role
    /// Call this when role permissions are modified
    /// </summary>
    /// <param name="roleName">Name of the role to invalidate</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task InvalidateRolePermissionsAsync(string roleName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Invalidates all cached role permissions
    /// Call this during major permission restructuring
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    Task InvalidateAllRolePermissionsAsync(CancellationToken cancellationToken = default);
}