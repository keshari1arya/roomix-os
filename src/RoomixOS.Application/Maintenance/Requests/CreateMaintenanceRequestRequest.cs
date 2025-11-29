using FluentValidation;
using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Application.Maintenance.Requests;

/// <summary>
/// Request to create a maintenance request
/// RoomId is required for guest requests, optional for staff/manager requests
/// </summary>
public sealed class CreateMaintenanceRequestRequest
{
    /// <summary>
    /// Title/subject of the maintenance request
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the maintenance issue
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Type of maintenance request
    /// </summary>
    public MaintenanceRequestType RequestType { get; set; }

    /// <summary>
    /// Room ID if maintenance is for a specific room (optional for staff/manager, required for guests)
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Location description for non-room locations (required when RoomId is null)
    /// Examples: "Lobby", "Elevator 2", "Pool Area", "Hallway 3rd Floor"
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    /// Priority level of the request
    /// </summary>
    public MaintenancePriority Priority { get; set; } = MaintenancePriority.Normal;

    /// <summary>
    /// Urgency level indicating when maintenance should be completed
    /// </summary>
    public MaintenanceUrgency Urgency { get; set; } = MaintenanceUrgency.NextDay;

    /// <summary>
    /// Photo/video evidence Asset IDs
    /// </summary>
    public List<Guid>? PhotoAssetIds { get; set; }

    /// <summary>
    /// Additional notes
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Scheduled time for maintenance (for preventive or scheduled maintenance)
    /// </summary>
    public DateTime? ScheduledForUtc { get; set; }

    /// <summary>
    /// Estimated duration in minutes
    /// </summary>
    public int? EstimatedDurationMinutes { get; set; }
}

/// <summary>
/// Validator for CreateMaintenanceRequestRequest
/// Note: RoomId validation is handled in service layer based on user role
/// </summary>
public sealed class CreateMaintenanceRequestRequestValidator : AbstractValidator<CreateMaintenanceRequestRequest>
{
    public CreateMaintenanceRequestRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(2000)
            .WithMessage("Description cannot exceed 2000 characters");

        RuleFor(x => x.RequestType)
            .IsInEnum()
            .WithMessage("Request type must be valid");

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Priority must be valid");

        RuleFor(x => x.Urgency)
            .IsInEnum()
            .WithMessage("Urgency must be valid");

        RuleFor(x => x.LocationDescription)
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.LocationDescription))
            .WithMessage("Location description cannot exceed 200 characters");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 1000 characters");

        RuleFor(x => x.PhotoAssetIds)
            .Must(ids => ids == null || ids.Count <= 10)
            .WithMessage("Maximum 10 photos allowed");

        RuleFor(x => x.EstimatedDurationMinutes)
            .GreaterThan(0)
            .When(x => x.EstimatedDurationMinutes.HasValue)
            .WithMessage("Estimated duration must be greater than 0");

        // Validation: If RoomId is null, LocationDescription must be provided
        RuleFor(x => x.LocationDescription)
            .NotEmpty()
            .When(x => !x.RoomId.HasValue)
            .WithMessage("Location description is required when Room ID is not provided");

        // Validation: If RoomId is provided, LocationDescription should be null
        RuleFor(x => x.LocationDescription)
            .Null()
            .When(x => x.RoomId.HasValue)
            .WithMessage("Location description should not be provided when Room ID is provided");
    }
}

