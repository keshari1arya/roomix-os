using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Interfaces;

namespace RoomixOS.Infrastructure.Services;

/// <summary>
/// Implementation of role permission caching service using in-memory caching
/// Caches role permissions for 5 minutes to improve API performance
/// </summary>
public sealed class RolePermissionCacheService : IRolePermissionCacheService
{
    private readonly IMemoryCache _cache;
    private readonly IAuthReadDbContext _authContext;
    private readonly ILogger<RolePermissionCacheService> _logger;

    // Cache settings
    private const int CacheExpirationMinutes = 5;
    private const string CacheKeyPrefix = "role_permissions_";
    private const string AllRolesCacheKey = "all_role_permissions_keys";

    public RolePermissionCacheService(
        IMemoryCache cache,
        IAuthReadDbContext authContext,
        ILogger<RolePermissionCacheService> logger)
    {
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _authContext = authContext ?? throw new ArgumentNullException(nameof(authContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<string>> GetRolePermissionsAsync(IEnumerable<string> roleNames, CancellationToken cancellationToken = default)
    {
        var roleNamesList = roleNames.ToList();
        if (!roleNamesList.Any())
        {
            _logger.LogDebug("No roles provided, returning empty permissions");
            return Enumerable.Empty<string>();
        }

        _logger.LogDebug("Getting permissions for roles: {Roles}", string.Join(", ", roleNamesList));

        var allPermissions = new HashSet<string>();

        foreach (var roleName in roleNamesList)
        {
            var cacheKey = GetRoleCacheKey(roleName);

            if (!_cache.TryGetValue(cacheKey, out IEnumerable<string>? rolePermissions))
            {
                _logger.LogDebug("Cache miss for role: {RoleName}, loading from database", roleName);
                rolePermissions = await LoadRolePermissionsFromDatabaseAsync(roleName, cancellationToken);

                // Cache the permissions with expiration
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheExpirationMinutes),
                    SlidingExpiration = TimeSpan.FromMinutes(2), // Refresh if accessed within 2 minutes
                    Priority = CacheItemPriority.Normal
                };

                _cache.Set(cacheKey, rolePermissions, cacheOptions);
                
                // Track cached role names for bulk invalidation
                TrackCachedRole(roleName);

                _logger.LogDebug("Cached {PermissionCount} permissions for role: {RoleName}", 
                    rolePermissions.Count(), roleName);
            }
            else
            {
                _logger.LogDebug("Cache hit for role: {RoleName}, found {PermissionCount} permissions", 
                    roleName, rolePermissions!.Count());
            }

            foreach (var permission in rolePermissions!)
            {
                allPermissions.Add(permission);
            }
        }

        _logger.LogDebug("Returning {TotalPermissions} distinct permissions for {RoleCount} roles", 
            allPermissions.Count, roleNamesList.Count);

        return allPermissions;
    }

    /// <inheritdoc />
    public Task InvalidateRolePermissionsAsync(string roleName, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetRoleCacheKey(roleName);
        _cache.Remove(cacheKey);
        
        RemoveTrackedRole(roleName);
        
        _logger.LogInformation("Invalidated cached permissions for role: {RoleName}", roleName);
        
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task InvalidateAllRolePermissionsAsync(CancellationToken cancellationToken = default)
    {
        // Get all tracked role names and remove their cache entries
        if (_cache.TryGetValue(AllRolesCacheKey, out HashSet<string>? trackedRoles))
        {
            foreach (var roleName in trackedRoles!)
            {
                var cacheKey = GetRoleCacheKey(roleName);
                _cache.Remove(cacheKey);
            }
        }

        // Clear the tracking set
        _cache.Remove(AllRolesCacheKey);

        _logger.LogInformation("Invalidated all cached role permissions");
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Loads role permissions from the database
    /// </summary>
    private async Task<IEnumerable<string>> LoadRolePermissionsFromDatabaseAsync(string roleName, CancellationToken cancellationToken)
    {
        var permissions = await _authContext.Roles
            .AsNoTracking()
            .Where(r => r.Name == roleName && r.IsActive)
            .SelectMany(r => r.RolePermissions)
            .Where(rp => rp.Permission != null) // Ensure permission exists
            .Select(rp => $"{rp.Permission.Resource}:{rp.Permission.Action}")
            .Distinct()
            .ToListAsync(cancellationToken);

        _logger.LogDebug("Loaded {PermissionCount} permissions from database for role: {RoleName}", 
            permissions.Count, roleName);

        return permissions;
    }

    /// <summary>
    /// Generates cache key for a role
    /// </summary>
    private static string GetRoleCacheKey(string roleName)
    {
        return $"{CacheKeyPrefix}{roleName}";
    }

    /// <summary>
    /// Tracks cached role names for bulk invalidation
    /// </summary>
    private void TrackCachedRole(string roleName)
    {
        var trackedRoles = _cache.GetOrCreate(AllRolesCacheKey, _ => new HashSet<string>());
        trackedRoles!.Add(roleName);
    }

    /// <summary>
    /// Removes a role from tracking
    /// </summary>
    private void RemoveTrackedRole(string roleName)
    {
        if (_cache.TryGetValue(AllRolesCacheKey, out HashSet<string>? trackedRoles))
        {
            trackedRoles!.Remove(roleName);
        }
    }
}