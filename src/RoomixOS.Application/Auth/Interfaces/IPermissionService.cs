namespace RoomixOS.Application.Auth.Interfaces;

/// <summary>
/// Interface for checking user permissions
/// </summary>
public interface IPermissionService
{

    /// <summary>
    /// Check if current user has a specific permission (async for better performance)
    /// </summary>
    /// <param name="resource">Resource name (e.g., "Hotel", "Role")</param>
    /// <param name="action">Action name (e.g., "Read", "Create", "Update", "Delete")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if user has permission</returns>
    Task<bool> HasPermissionAsync(string resource, string action, CancellationToken cancellationToken = default);


    /// <summary>
    /// Check if current user has any of the specified permissions (async for better performance)
    /// </summary>
    /// <param name="permissions">Array of permission strings in "Resource.Action" format</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if user has at least one permission</returns>
    Task<bool> HasAnyPermissionAsync(string[] permissions, CancellationToken cancellationToken = default);


    /// <summary>
    /// Check if current user has all specified permissions (async for better performance)
    /// </summary>
    /// <param name="permissions">Array of permission strings in "Resource.Action" format</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if user has all permissions</returns>
    Task<bool> HasAllPermissionsAsync(string[] permissions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensure current user has a specific permission, throw if not (async)
    /// </summary>
    /// <param name="resource">Resource name</param>
    /// <param name="action">Action name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <exception cref="UnauthorizedAccessException">Thrown if user lacks permission</exception>
    Task EnsurePermissionAsync(string resource, string action, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensure current user has any of the specified permissions, throw if not (async)
    /// </summary>
    /// <param name="permissions">Array of permission strings</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <exception cref="UnauthorizedAccessException">Thrown if user lacks all permissions</exception>
    Task EnsureAnyPermissionAsync(string[] permissions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensure current user has all specified permissions, throw if not (async)
    /// </summary>
    /// <param name="permissions">Array of permission strings</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <exception cref="UnauthorizedAccessException">Thrown if user lacks any permission</exception>
    Task EnsureAllPermissionsAsync(string[] permissions, CancellationToken cancellationToken = default);




    /// <summary>
    /// Check if current user has a specific role
    /// </summary>
    /// <param name="role">Role name</param>
    /// <returns>True if user has role</returns>
    bool HasRole(string role);

    /// <summary>
    /// Ensure current user has a specific role, throw if not
    /// </summary>
    /// <param name="role">Role name</param>
    /// <exception cref="UnauthorizedAccessException">Thrown if user lacks role</exception>
    void EnsureRole(string role);

    /// <summary>
    /// Check if current user can access a specific tenant
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <returns>True if user can access tenant</returns>
    bool CanAccessTenant(Guid tenantId);

    /// <summary>
    /// Check if current user can access a specific hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <returns>True if user can access hotel</returns>
    bool CanAccessHotel(Guid hotelId);

    /// <summary>
    /// Ensure current user can access a specific tenant, throw if not
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <exception cref="UnauthorizedAccessException">Thrown if user cannot access tenant</exception>
    void EnsureTenantAccess(Guid tenantId);

    /// <summary>
    /// Ensure current user can access a specific hotel, throw if not
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <exception cref="UnauthorizedAccessException">Thrown if user cannot access hotel</exception>
    void EnsureHotelAccess(Guid hotelId);
}
