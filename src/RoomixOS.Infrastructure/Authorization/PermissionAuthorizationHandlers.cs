using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using System.Security.Claims;

namespace RoomixOS.Infrastructure.Authorization;

/// <summary>
/// Authorization handler for single permission requirements
/// </summary>
public sealed class PermissionAuthorizationHandler : IAuthorizationHandler
{
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<PermissionAuthorizationHandler> _logger;

    public PermissionAuthorizationHandler(
        ICurrentUserContext currentUserContext,
        ILogger<PermissionAuthorizationHandler> logger)
    {
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    public async Task HandleAsync(AuthorizationHandlerContext context)
    {
        var pendingRequirements = context.PendingRequirements.ToList();

        foreach (var requirement in pendingRequirements)
        {
            if (requirement is PermissionRequirement permissionRequirement)
            {
                await HandlePermissionRequirementAsync(context, permissionRequirement);
            }
            else if (requirement is MultiplePermissionRequirement multipleRequirement)
            {
                await HandleMultiplePermissionRequirementAsync(context, multipleRequirement);
            }
            else if (requirement is AnyPermissionRequirement anyRequirement)
            {
                await HandleAnyPermissionRequirementAsync(context, anyRequirement);
            }
        }
    }

    private async Task HandlePermissionRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Permission check failed: User not authenticated");
            return;
        }

        var requiredPermission = $"{requirement.Resource}.{requirement.Action}";
        var requiredPermissionAlt = $"{requirement.Resource}:{requirement.Action}";
        var userPermissions = await _currentUserContext.GetPermissionsAsync();

        _logger.LogDebug("Checking permission: {RequiredPermission} or {RequiredPermissionAlt}", requiredPermission, requiredPermissionAlt);
        _logger.LogDebug("User permissions: {UserPermissions}", string.Join(", ", userPermissions));

        if (userPermissions.Contains(requiredPermission) || userPermissions.Contains(requiredPermissionAlt))
        {
            _logger.LogDebug("Permission granted: User {UserId} has permission {Permission}",
                _currentUserContext.UserId, requiredPermission);
            context.Succeed(requirement);
        }
        else
        {
            _logger.LogInformation("Permission denied: User {UserId} lacks permission {Permission}",
                _currentUserContext.UserId, requiredPermission);
        }
    }

    private async Task HandleMultiplePermissionRequirementAsync(AuthorizationHandlerContext context, MultiplePermissionRequirement requirement)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Permission check failed: User not authenticated");
            return;
        }

        var userPermissions = (await _currentUserContext.GetPermissionsAsync()).ToHashSet();
        var allPermissionsGranted = requirement.Permissions.All(p => userPermissions.Contains(p));

        if (allPermissionsGranted)
        {
            _logger.LogDebug("All permissions granted: User {UserId} has all required permissions: {Permissions}",
                _currentUserContext.UserId, string.Join(", ", requirement.Permissions));
            context.Succeed(requirement);
        }
        else
        {
            var missingPermissions = requirement.Permissions.Except(userPermissions);
            _logger.LogInformation("Permission denied: User {UserId} lacks permissions: {MissingPermissions}",
                _currentUserContext.UserId, string.Join(", ", missingPermissions));
        }
    }

    private async Task HandleAnyPermissionRequirementAsync(AuthorizationHandlerContext context, AnyPermissionRequirement requirement)
    {
        if (!_currentUserContext.IsAuthenticated)
        {
            _logger.LogWarning("Permission check failed: User not authenticated");
            return;
        }

        var userPermissions = (await _currentUserContext.GetPermissionsAsync()).ToHashSet();
        var hasAnyPermission = requirement.Permissions.Any(p => userPermissions.Contains(p));

        if (hasAnyPermission)
        {
            var grantedPermissions = requirement.Permissions.Intersect(userPermissions);
            _logger.LogDebug("Permission granted: User {UserId} has at least one required permission: {GrantedPermissions}",
                _currentUserContext.UserId, string.Join(", ", grantedPermissions));
            context.Succeed(requirement);
        }
        else
        {
            _logger.LogInformation("Permission denied: User {UserId} lacks any of the required permissions: {RequiredPermissions}",
                _currentUserContext.UserId, string.Join(", ", requirement.Permissions));
        }
    }
}

/// <summary>
/// Authorization requirement for a single permission
/// </summary>
public sealed record PermissionRequirement(string Resource, string Action) : IAuthorizationRequirement;

/// <summary>
/// Authorization requirement for multiple permissions (all required)
/// </summary>
public sealed record MultiplePermissionRequirement(IEnumerable<string> Permissions) : IAuthorizationRequirement;

/// <summary>
/// Authorization requirement for any of multiple permissions
/// </summary>
public sealed record AnyPermissionRequirement(IEnumerable<string> Permissions) : IAuthorizationRequirement;
