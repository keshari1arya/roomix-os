namespace RoomixOS.Application.Auth.UserPreferences.Response;

/// <summary>
/// Response DTO for user preferences
/// Contains user preference data without exposing domain entity details
/// </summary>
public record UserPreferencesResponse
{
    /// <summary>
    /// User preferences unique identifier
    /// </summary>
    public Guid Id { get; init; }
    
    /// <summary>
    /// User ID that owns these preferences
    /// </summary>
    public Guid UserId { get; init; }
    
    /// <summary>
    /// User's default hotel ID
    /// </summary>
    public Guid? DefaultHotelId { get; init; }
    
    /// <summary>
    /// Default hotel name (populated via service call, not DB relation)
    /// </summary>
    public string? DefaultHotelName { get; init; }
    
    /// <summary>
    /// User's preferred language (ISO 2-letter code)
    /// </summary>
    public string Language { get; init; } = "en";
    
    /// <summary>
    /// User's preferred theme
    /// </summary>
    public string Theme { get; init; } = "light";
    
    /// <summary>
    /// When preferences were created
    /// </summary>
    public DateTime CreatedAt { get; init; }
    
    /// <summary>
    /// When preferences were last updated
    /// </summary>
    public DateTime UpdatedAt { get; init; }
    
    /// <summary>
    /// Tenant ID for multi-tenancy support
    /// </summary>
    public Guid TenantId { get; init; }
}