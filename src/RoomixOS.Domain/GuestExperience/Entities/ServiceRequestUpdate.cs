using RoomixOS.Domain.Common;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Represents an update or status change to a service request
/// </summary>
public class ServiceRequestUpdate : BaseTenantEntity
{
    public Guid ServiceRequestId { get; set; }
    
    /// <summary>
    /// Previous status before this update
    /// </summary>
    public ServiceRequestStatus? PreviousStatus { get; set; }
    
    /// <summary>
    /// New status after this update
    /// </summary>
    public ServiceRequestStatus NewStatus { get; set; }
    
    /// <summary>
    /// Staff member who made this update
    /// </summary>
    public Guid? UpdatedByStaffId { get; set; }
    
    /// <summary>
    /// Comments or notes about this update
    /// </summary>
    public string? Comments { get; set; }
    
    /// <summary>
    /// Whether this update was made by the guest
    /// </summary>
    public bool IsGuestUpdate { get; set; }
    
    /// <summary>
    /// Whether this update was made by the system
    /// </summary>
    public bool IsSystemUpdate { get; set; }
    
    /// <summary>
    /// Additional metadata about the update
    /// </summary>
    public string? Metadata { get; set; }
    
    // Navigation properties
    public virtual ServiceRequest ServiceRequest { get; set; } = null!;
    
    // Business methods
    /// <summary>
    /// Creates a system update for status changes
    /// </summary>
    public static ServiceRequestUpdate CreateSystemUpdate(
        Guid serviceRequestId, 
        ServiceRequestStatus? previousStatus, 
        ServiceRequestStatus newStatus, 
        string? comments = null)
    {
        return new ServiceRequestUpdate
        {
            Id = Guid.NewGuid(),
            ServiceRequestId = serviceRequestId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Comments = comments,
            IsSystemUpdate = true,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    /// <summary>
    /// Creates a staff update
    /// </summary>
    public static ServiceRequestUpdate CreateStaffUpdate(
        Guid serviceRequestId, 
        ServiceRequestStatus? previousStatus, 
        ServiceRequestStatus newStatus, 
        Guid staffId, 
        string? comments = null)
    {
        return new ServiceRequestUpdate
        {
            Id = Guid.NewGuid(),
            ServiceRequestId = serviceRequestId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            UpdatedByStaffId = staffId,
            Comments = comments,
            IsSystemUpdate = false,
            IsGuestUpdate = false,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    /// <summary>
    /// Creates a guest update
    /// </summary>
    public static ServiceRequestUpdate CreateGuestUpdate(
        Guid serviceRequestId, 
        ServiceRequestStatus? previousStatus, 
        ServiceRequestStatus newStatus, 
        string? comments = null)
    {
        return new ServiceRequestUpdate
        {
            Id = Guid.NewGuid(),
            ServiceRequestId = serviceRequestId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Comments = comments,
            IsGuestUpdate = true,
            IsSystemUpdate = false,
            CreatedAt = DateTime.UtcNow
        };
    }
}

