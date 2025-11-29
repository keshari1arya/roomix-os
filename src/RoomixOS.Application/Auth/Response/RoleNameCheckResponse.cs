namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response DTO for role name availability check
/// </summary>
public class RoleNameCheckResponse
{
    /// <summary>
    /// The role name that was checked
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the role name already exists
    /// </summary>
    public bool Exists { get; set; }
    
    /// <summary>
    /// Descriptive message about the availability
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the role name is available for use
    /// </summary>
    public bool IsAvailable => !Exists;
}
