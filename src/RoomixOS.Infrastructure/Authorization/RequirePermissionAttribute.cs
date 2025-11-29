using Microsoft.AspNetCore.Authorization;

namespace RoomixOS.Infrastructure.Authorization;

/// <summary>
/// Authorization attribute that requires specific permission
/// </summary>
public sealed class RequirePermissionAttribute : AuthorizeAttribute
{
    /// <summary>
    /// Constructor for single permission requirement
    /// </summary>
    /// <param name="resource">Resource name (e.g., "Hotel", "User", "Role")</param>
    /// <param name="action">Action name (e.g., "Read", "Create", "Update", "Delete")</param>
    public RequirePermissionAttribute(string resource, string action)
    {
        Resource = resource;
        Action = action;
        Policy = $"Permission.{resource}.{action}";
    }

    /// <summary>
    /// Constructor for multiple permission requirements (requires ALL)
    /// </summary>
    /// <param name="permissions">Array of "Resource.Action" permission strings</param>
    public RequirePermissionAttribute(params string[] permissions)
    {
        Policy = $"RequireAllPermissions:{string.Join(",", permissions)}";
    }

    public string Resource { get; } = string.Empty;
    public string Action { get; } = string.Empty;
}

/// <summary>
/// Authorization attribute that requires ANY of the specified permissions
/// </summary>
public sealed class RequireAnyPermissionAttribute : AuthorizeAttribute
{
    /// <summary>
    /// Constructor for any permission requirement
    /// </summary>
    /// <param name="permissions">Array of "Resource.Action" permission strings</param>
    public RequireAnyPermissionAttribute(params string[] permissions)
    {
        Policy = $"RequireAnyPermission:{string.Join(",", permissions)}";
    }
}

/// <summary>
/// Authorization attribute that requires specific role
/// </summary>
public sealed class RequireRoleAttribute : AuthorizeAttribute
{
    public RequireRoleAttribute(string role)
    {
        Roles = role;
    }

    public RequireRoleAttribute(params string[] roles)
    {
        Roles = string.Join(",", roles);
    }
}
