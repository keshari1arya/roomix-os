using FluentValidation;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to update an existing service request
/// </summary>
public class UpdateServiceRequestRequest
{
    /// <summary>
    /// New status for the request
    /// </summary>
    public ServiceRequestStatus? Status { get; set; }
    
    /// <summary>
    /// New priority level
    /// </summary>
    public ServiceRequestPriority? Priority { get; set; }
    
    /// <summary>
    /// Staff member to assign the request to
    /// </summary>
    public Guid? AssignedToStaffId { get; set; }
    
    /// <summary>
    /// Staff notes or comments
    /// </summary>
    public string? StaffNotes { get; set; }
    
    /// <summary>
    /// Expected completion time
    /// </summary>
    public DateTime? ExpectedCompletionAt { get; set; }
    
    /// <summary>
    /// Estimated duration in minutes
    /// </summary>
    public int? EstimatedDurationMinutes { get; set; }
    
    /// <summary>
    /// Whether the request requires follow-up
    /// </summary>
    public bool? RequiresFollowUp { get; set; }
    
    /// <summary>
    /// Follow-up date if required
    /// </summary>
    public DateTime? FollowUpDate { get; set; }
    
    /// <summary>
    /// Whether the request is urgent
    /// </summary>
    public bool? IsUrgent { get; set; }
    
    /// <summary>
    /// Whether the request is confidential
    /// </summary>
    public bool? IsConfidential { get; set; }
    
    /// <summary>
    /// Comments about the update
    /// </summary>
    public string? Comments { get; set; }
}

/// <summary>
/// Validator for UpdateServiceRequestRequest
/// </summary>
public class UpdateServiceRequestRequestValidator : AbstractValidator<UpdateServiceRequestRequest>
{
    public UpdateServiceRequestRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage("Invalid status");

        RuleFor(x => x.Priority)
            .IsInEnum()
            .When(x => x.Priority.HasValue)
            .WithMessage("Invalid priority level");

        RuleFor(x => x.StaffNotes)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrEmpty(x.StaffNotes))
            .WithMessage("Staff notes cannot exceed 2000 characters");

        RuleFor(x => x.Comments)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Comments))
            .WithMessage("Comments cannot exceed 1000 characters");

        RuleFor(x => x.EstimatedDurationMinutes)
            .GreaterThan(0)
            .When(x => x.EstimatedDurationMinutes.HasValue)
            .WithMessage("Estimated duration must be greater than 0");

        RuleFor(x => x.FollowUpDate)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.RequiresFollowUp == true && x.FollowUpDate.HasValue)
            .WithMessage("Follow-up date must be in the future");

        RuleFor(x => x.ExpectedCompletionAt)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.ExpectedCompletionAt.HasValue)
            .WithMessage("Expected completion time must be in the future");
    }
}

