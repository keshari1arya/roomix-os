using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;

namespace RoomixOS.Application.Auth.Services;

/// <summary>
/// Service for checking user permissions
/// </summary>
public class PermissionService : IPermissionService
{
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<PermissionService> _logger;

    public PermissionService(
        ICurrentUserContext currentUserContext,
        ILogger<PermissionService> logger)
    {
        _currentUserContext = currentUserContext;
        _logger = logger;
    }


    /// <summary>
    /// Async version of HasPermission for better performance
    /// </summary>
    public async Task<bool> HasPermissionAsync(string resource, string action, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Permission check failed: User not authenticated");
            return false;
        }

        var permission = $"{resource}.{action}";
        var userPermissions = await _currentUserContext.GetPermissionsAsync(cancellationToken);
        var hasPermission = userPermissions.Contains(permission);

        _logger.LogDebug("Permission check for {UserId}: {Permission} = {Result}", 
            _currentUserContext.UserId, permission, hasPermission);

        return hasPermission;
    }


    /// <summary>
    /// Async version of HasAnyPermission for better performance
    /// </summary>
    public async Task<bool> HasAnyPermissionAsync(string[] permissions, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Permission check failed: User not authenticated");
            return false;
        }

        var userPermissions = (await _currentUserContext.GetPermissionsAsync(cancellationToken)).ToHashSet();
        var hasAny = permissions.Any(userPermissions.Contains);

        _logger.LogDebug("Any permission check for {UserId}: {Permissions} = {Result}", 
            _currentUserContext.UserId, string.Join(", ", permissions), hasAny);

        return hasAny;
    }


    /// <summary>
    /// Async version of HasAllPermissions for better performance
    /// </summary>
    public async Task<bool> HasAllPermissionsAsync(string[] permissions, CancellationToken cancellationToken = default)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Permission check failed: User not authenticated");
            return false;
        }

        var userPermissions = (await _currentUserContext.GetPermissionsAsync(cancellationToken)).ToHashSet();
        var hasAll = permissions.All(userPermissions.Contains);

        _logger.LogDebug("All permissions check for {UserId}: {Permissions} = {Result}", 
            _currentUserContext.UserId, string.Join(", ", permissions), hasAll);

        return hasAll;
    }

    /// <inheritdoc />
    public async Task EnsurePermissionAsync(string resource, string action, CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(resource, action, cancellationToken))
        {
            var permission = $"{resource}.{action}";
            _logger.LogWarning("Permission denied: User {UserId} lacks permission {Permission}", 
                _currentUserContext.UserId, permission);
            throw new UnauthorizedAccessException($"Access denied. Required permission: {permission}");
        }
    }

    /// <inheritdoc />
    public async Task EnsureAnyPermissionAsync(string[] permissions, CancellationToken cancellationToken = default)
    {
        if (!await HasAnyPermissionAsync(permissions, cancellationToken))
        {
            _logger.LogWarning("Permission denied: User {UserId} lacks any of permissions {Permissions}", 
                _currentUserContext.UserId, string.Join(", ", permissions));
            throw new UnauthorizedAccessException($"Access denied. Required any of permissions: {string.Join(", ", permissions)}");
        }
    }

    /// <inheritdoc />
    public async Task EnsureAllPermissionsAsync(string[] permissions, CancellationToken cancellationToken = default)
    {
        if (!await HasAllPermissionsAsync(permissions, cancellationToken))
        {
            _logger.LogWarning("Permission denied: User {UserId} lacks some of the required permissions {Permissions}", 
                _currentUserContext.UserId, string.Join(", ", permissions));
            throw new UnauthorizedAccessException($"Access denied. Missing one or more permissions: {string.Join(", ", permissions)}");
        }
    }

    /// <inheritdoc />
    public bool HasRole(string role)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Role check failed: User not authenticated");
            return false;
        }

        var hasRole = _currentUserContext.HasRole(role);
        _logger.LogDebug("Role check for {UserId}: {Role} = {Result}", 
            _currentUserContext.UserId, role, hasRole);

        return hasRole;
    }

    /// <inheritdoc />
    public void EnsureRole(string role)
    {
        if (!HasRole(role))
        {
            _logger.LogWarning("Role check failed: User {UserId} lacks role {Role}", 
                _currentUserContext.UserId, role);
            throw new UnauthorizedAccessException($"Access denied. Required role: {role}");
        }
    }

    /// <inheritdoc />
    public bool CanAccessTenant(Guid tenantId)
    {
        return _currentUserContext.TenantId == tenantId;
    }

    /// <inheritdoc />
    public bool CanAccessHotel(Guid hotelId)
    {
        // User can access hotel if:
        // 1. They have hotel-specific access to this hotel
        // 2. They have tenant-wide access (no specific hotel restriction)
        return _currentUserContext.HotelId == null || _currentUserContext.HotelId == hotelId;
    }

    /// <inheritdoc />
    public void EnsureTenantAccess(Guid tenantId)
    {
        if (!CanAccessTenant(tenantId))
        {
            _logger.LogWarning("Tenant access denied: User {UserId} cannot access tenant {TenantId}", 
                _currentUserContext.UserId, tenantId);
            throw new UnauthorizedAccessException($"Access denied to tenant: {tenantId}");
        }
    }

    /// <inheritdoc />
    public void EnsureHotelAccess(Guid hotelId)
    {
        if (!CanAccessHotel(hotelId))
        {
            _logger.LogWarning("Hotel access denied: User {UserId} cannot access hotel {HotelId}", 
                _currentUserContext.UserId, hotelId);
            throw new UnauthorizedAccessException($"Access denied to hotel: {hotelId}");
        }
    }
}
