using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Auth.Entities;

/// <summary>
/// Junction entity for User-Role many-to-many relationship
/// </summary>
public class UserRole : BaseTenantEntity
{
    /// <summary>
    /// User ID
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// Role ID
    /// </summary>
    public Guid RoleId { get; set; }
    
    /// <summary>
    /// Date when the role was assigned to the user
    /// </summary>
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// User who assigned this role
    /// </summary>
    public Guid? AssignedByUserId { get; set; }
    
    /// <summary>
    /// Navigation property to User
    /// </summary>
    public virtual User User { get; set; } = null!;
    
    /// <summary>
    /// Navigation property to Role
    /// </summary>
    public virtual Role Role { get; set; } = null!;
}
