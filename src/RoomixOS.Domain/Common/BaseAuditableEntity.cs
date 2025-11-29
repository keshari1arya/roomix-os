namespace RoomixOS.Domain.Common;

public abstract class BaseAuditableEntity 
{     
    /// <summary>
    /// Unique identifier for the entity
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// When the entity was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Who created the entity
    /// </summary>
    public Guid CreatedBy { get; set; }
    
    /// <summary>
    /// When the entity was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Who last updated the entity
    /// </summary>
    public Guid UpdatedBy { get; set; }
    
    /// <summary>
    /// Soft delete timestamp (null = not deleted)
    /// </summary>
    public DateTime? DeletedAt { get; set; }
    
    /// <summary>
    /// Who deleted the entity
    /// </summary>
    public Guid? DeletedBy { get; set; }
    
    /// <summary>
    /// Whether the entity is soft deleted
    /// </summary>
    public bool IsDeleted => DeletedAt.HasValue;
}