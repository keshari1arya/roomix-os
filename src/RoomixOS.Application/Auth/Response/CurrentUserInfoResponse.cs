namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response DTO for current user information
/// </summary>
public class CurrentUserInfoResponse
{
    /// <summary>
    /// User ID
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// User email address
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// User first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    
    /// <summary>
    /// User last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    
    /// <summary>
    /// User full name
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Tenant ID
    /// </summary>
    public Guid TenantId { get; set; }
    
    /// <summary>
    /// Hotel ID (optional)
    /// </summary>
    public Guid? HotelId { get; set; }
    
    /// <summary>
    /// User roles
    /// </summary>
    public IEnumerable<string> Roles { get; set; } = new List<string>();
    
    /// <summary>
    /// Whether the user is authenticated
    /// </summary>
    public bool IsAuthenticated { get; set; }
}
