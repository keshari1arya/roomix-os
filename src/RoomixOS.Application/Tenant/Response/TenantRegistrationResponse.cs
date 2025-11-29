using RoomixOS.Application.Auth.Response;

namespace RoomixOS.Application.Tenant.Response;

/// <summary>
/// Response for successful tenant registration
/// </summary>
public sealed record TenantRegistrationResponse
{
    /// <summary>
    /// Created tenant information
    /// </summary>
    public TenantResponse Tenant { get; init; } = null!;
    
    /// <summary>
    /// Created admin user information (null if no admin user created during registration)
    /// </summary>
    public UserResponse? AdminUser { get; init; }
    
    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// Next steps for the user
    /// </summary>
    public List<string> NextSteps { get; init; } = new();
    
    /// <summary>
    /// Temporary login token for immediate access
    /// </summary>
    public string? LoginToken { get; init; }
}
