using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Detailed response for a housekeeping request (unified for both cleaning and amenity)
/// </summary>
public sealed class HousekeepingRequestDetailsResponse
{
    /// <summary>
    /// Unique identifier of the request
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Hotel ID where the request was made
    /// </summary>
    public Guid HotelId { get; set; }

    /// <summary>
    /// Room ID where the request was made
    /// </summary>
    public Guid RoomId { get; set; }

    /// <summary>
    /// Human-friendly room number (e.g., "101")
    /// </summary>
    public string? RoomNumber { get; set; }

    /// <summary>
    /// Type of housekeeping request
    /// </summary>
    public RequestType RequestType { get; set; }

    /// <summary>
    /// Priority of the request
    /// </summary>
    public RequestPriority Priority { get; set; }

    /// <summary>
    /// Current status of the request
    /// </summary>
    public RequestStatus Status { get; set; }

    /// <summary>
    /// General notes for the request
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// User ID who made the request
    /// </summary>
    public Guid RequestedByUserId { get; set; }

    /// <summary>
    /// When the request was made
    /// </summary>
    public DateTime RequestedUtc { get; set; }

    /// <summary>
    /// User ID assigned to handle the request
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// User name assigned to handle the request
    /// </summary>
    public string? AssignedToUserName { get; set; }

    /// <summary>
    /// When the request was assigned
    /// </summary>
    public DateTime? AssignedAtUtc { get; set; }

    /// <summary>
    /// Scheduled time for the request
    /// </summary>
    public DateTime? ScheduledForUtc { get; set; }

    /// <summary>
    /// When the request was completed
    /// </summary>
    public DateTime? CompletedAtUtc { get; set; }

    /// <summary>
    /// Completion notes
    /// </summary>
    public string? CompletionNotes { get; set; }

    /// <summary>
    /// Guest rating (1-5)
    /// </summary>
    public int? GuestRating { get; set; }

    /// <summary>
    /// Guest feedback comments
    /// </summary>
    public string? GuestComments { get; set; }

    // ==================== Performance Metrics ====================

    /// <summary>
    /// Time from Requested to Assigned (in minutes)
    /// </summary>
    public int? TimeToAssignMinutes { get; set; }

    /// <summary>
    /// Time from Assigned to InProgress (in minutes)
    /// </summary>
    public int? TimeToStartMinutes { get; set; }

    /// <summary>
    /// Time from InProgress to Completed (in minutes)
    /// </summary>
    public int? TimeToCompleteMinutes { get; set; }

    /// <summary>
    /// Total time from Requested to Completed (in minutes)
    /// </summary>
    public int? TotalCycleTimeMinutes { get; set; }

    // ==================== Bottleneck Flags ====================

    /// <summary>
    /// Indicates if request is stuck in Pending status
    /// </summary>
    public bool IsStuckInPending { get; set; }

    /// <summary>
    /// Indicates if request is stuck in Assigned status
    /// </summary>
    public bool IsStuckInAssigned { get; set; }

    /// <summary>
    /// Indicates if request is stuck in InProgress status
    /// </summary>
    public bool IsStuckInProgress { get; set; }

    /// <summary>
    /// Cleaning-specific details (populated when RequestType is Cleaning)
    /// </summary>
    public CleaningDetails? Cleaning { get; set; }

    /// <summary>
    /// Amenity-specific details (populated when RequestType is Amenity)
    /// </summary>
    public AmenityDetails? Amenity { get; set; }
}

/// <summary>
/// Cleaning-specific details
/// </summary>
public sealed class CleaningDetails
{
    /// <summary>
    /// Type of cleaning requested
    /// </summary>
    public CleaningType CleaningType { get; set; }

    /// <summary>
    /// Special cleaning requests or instructions
    /// </summary>
    public string? SpecialRequests { get; set; }
}

/// <summary>
/// Amenity-specific details
/// </summary>
public sealed class AmenityDetails
{
    /// <summary>
    /// List of requested amenity items
    /// </summary>
    public List<string> RequestedItems { get; set; } = new();

    /// <summary>
    /// List of items that were actually delivered
    /// </summary>
    public List<string> DeliveredItems { get; set; } = new();

    /// <summary>
    /// Additional notes for amenity request
    /// </summary>
    public string? Notes { get; set; }
}
