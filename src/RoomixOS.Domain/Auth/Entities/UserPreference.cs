using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Common;
using RoomixOS.Domain.Auth.Constants;

namespace RoomixOS.Domain.Auth.Entities;

/// <summary>
/// User preferences entity for storing user-specific settings
/// Maintains database context isolation - no cross-module foreign keys
/// </summary>
public class UserPreference : BaseTenantEntity
{
    /// <summary>
    /// Foreign key to User entity (same module context)
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Default hotel ID for user operations
    /// Stored as simple value - no FK relation due to cross-module isolation
    /// Validation handled via service layer
    /// </summary>
    public Guid? DefaultHotelId { get; set; }

    /// <summary>
    /// User's preferred language (ISO 2-letter code)
    /// Uses string storage for flexibility
    /// </summary>
    public string Language { get; set; } = UserPreferencesLanguagesConst.Default;

    /// <summary>
    /// User's preferred theme mode
    /// Uses string storage for flexibility  
    /// </summary>
    public string Theme { get; set; } = UserPreferencesThemesConst.Default;

    /// <summary>
    /// Navigation property to User (within same module context)
    /// </summary>
    public virtual User User { get; set; } = null!;
}