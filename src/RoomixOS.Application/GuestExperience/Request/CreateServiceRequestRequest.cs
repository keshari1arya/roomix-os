using FluentValidation;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to create a new service request
/// </summary>
public class CreateServiceRequestRequest
{
    /// <summary>
    /// Type of service requested
    /// </summary>
    public ServiceRequestType Type { get; set; }
    
    /// <summary>
    /// Title/subject of the service request
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Detailed description of the request
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Priority level of the request
    /// </summary>
    public ServiceRequestPriority Priority { get; set; } = ServiceRequestPriority.Normal;
    
    /// <summary>
    /// Whether the request is urgent
    /// </summary>
    public bool IsUrgent { get; set; }
    
    /// <summary>
    /// Whether the request is confidential
    /// </summary>
    public bool IsConfidential { get; set; }
    
    /// <summary>
    /// Expected completion time (optional)
    /// </summary>
    public DateTime? ExpectedCompletionAt { get; set; }
    
    /// <summary>
    /// Estimated duration in minutes (optional)
    /// </summary>
    public int? EstimatedDurationMinutes { get; set; }
    
    /// <summary>
    /// Whether the request requires follow-up
    /// </summary>
    public bool RequiresFollowUp { get; set; }
    
    /// <summary>
    /// Follow-up date if required
    /// </summary>
    public DateTime? FollowUpDate { get; set; }
}

/// <summary>
/// Validator for CreateServiceRequestRequest
/// </summary>
public class CreateServiceRequestRequestValidator : AbstractValidator<CreateServiceRequestRequest>
{
    public CreateServiceRequestRequestValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Invalid service request type");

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

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Invalid priority level");

        RuleFor(x => x.EstimatedDurationMinutes)
            .GreaterThan(0)
            .When(x => x.EstimatedDurationMinutes.HasValue)
            .WithMessage("Estimated duration must be greater than 0");

        RuleFor(x => x.FollowUpDate)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.RequiresFollowUp && x.FollowUpDate.HasValue)
            .WithMessage("Follow-up date must be in the future");

        RuleFor(x => x.ExpectedCompletionAt)
            .GreaterThan(DateTime.UtcNow)
            .When(x => x.ExpectedCompletionAt.HasValue)
            .WithMessage("Expected completion time must be in the future");
    }
}
