using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Response containing service request information
/// </summary>
public class ServiceRequestResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid? GuestId { get; set; }
    public Guid? GuestSessionId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public ServiceRequestType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ServiceRequestStatus Status { get; set; }
    public ServiceRequestPriority Priority { get; set; }
    public Guid? AssignedToStaffId { get; set; }
    public string? AssignedToStaffName { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? ExpectedCompletionAt { get; set; }
    public int? EstimatedDurationMinutes { get; set; }
    public int? ActualDurationMinutes { get; set; }
    public int? SatisfactionRating { get; set; }
    public string? GuestFeedback { get; set; }
    public string? StaffNotes { get; set; }
    public bool RequiresFollowUp { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public string? CancellationReason { get; set; }
    public bool IsUrgent { get; set; }
    public bool IsConfidential { get; set; }
    public bool IsActive { get; set; }
    public bool IsOverdue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Guest information
    public string? GuestName { get; set; }
    public string? GuestPhoneNumber { get; set; }
    public string? GuestEmail { get; set; }
    
    // Recent updates
    public List<ServiceRequestUpdateResponse> RecentUpdates { get; set; } = new();
}

/// <summary>
/// Response containing service request update information
/// </summary>
public class ServiceRequestUpdateResponse
{
    public Guid Id { get; set; }
    public Guid ServiceRequestId { get; set; }
    public ServiceRequestStatus? PreviousStatus { get; set; }
    public ServiceRequestStatus NewStatus { get; set; }
    public Guid? UpdatedByStaffId { get; set; }
    public string? UpdatedByStaffName { get; set; }
    public string? Comments { get; set; }
    public bool IsGuestUpdate { get; set; }
    public bool IsSystemUpdate { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Response containing service request statistics
/// </summary>
public class ServiceRequestStatsResponse
{
    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int InProgressRequests { get; set; }
    public int CompletedRequests { get; set; }
    public int CancelledRequests { get; set; }
    public int OverdueRequests { get; set; }
    public int UrgentRequests { get; set; }
    public double AverageCompletionTimeMinutes { get; set; }
    public double AverageSatisfactionRating { get; set; }
    public Dictionary<ServiceRequestType, int> RequestsByType { get; set; } = new();
    public Dictionary<ServiceRequestPriority, int> RequestsByPriority { get; set; } = new();
    public Dictionary<ServiceRequestStatus, int> RequestsByStatus { get; set; } = new();
}

