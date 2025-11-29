namespace RoomixOS.Application.Abstractions;

/// <summary>
/// Interface for accessing current user and tenant context
/// </summary>
public interface ICurrentUserContext
{
    /// <summary>
    /// Current user ID from JWT token
    /// </summary>
    Guid UserId { get; }
    
    /// <summary>
    /// Current tenant ID from JWT token
    /// </summary>
    Guid TenantId { get; }
    
    /// <summary>
    /// Current user email
    /// </summary>
    string Email { get; }
    
    /// <summary>
    /// Current user first name
    /// </summary>
    string FirstName { get; }
    
    /// <summary>
    /// Current user last name
    /// </summary>
    string LastName { get; }
    
    /// <summary>
    /// Current user full name
    /// </summary>
    string FullName { get; }
    
    /// <summary>
    /// Current hotel ID (optional)
    /// </summary>
    Guid? HotelId { get; }
    
    /// <summary>
    /// Current user roles (from JWT)
    /// </summary>
    IEnumerable<string> Roles { get; }
    

    /// <summary>
    /// Gets effective permissions for the current user based on assigned roles.
    /// Uses cache/database and should be preferred over the synchronous Permissions property.
    /// </summary>
    Task<IEnumerable<string>> GetPermissionsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Check if user has specific role
    /// </summary>
    bool HasRole(string role);
    
    /// <summary>
    /// Check if user has any of the specified roles
    /// </summary>
    bool HasAnyRole(params string[] roles);
    
    /// <summary>
    /// Whether user is authenticated
    /// </summary>
    bool IsAuthenticated { get; }
}
