using FluentValidation;

namespace RoomixOS.Application.Maintenance.Requests;

/// <summary>
/// Request DTO for completing a maintenance request
/// </summary>
public class CompleteMaintenanceRequestRequest
{
    /// <summary>
    /// Completion notes describing what was done
    /// </summary>
    public string CompletionNotes { get; set; } = string.Empty;

    /// <summary>
    /// Resolution details (how the issue was resolved)
    /// </summary>
    public string ResolutionDetails { get; set; } = string.Empty;

    /// <summary>
    /// Actual duration in minutes
    /// </summary>
    public int? ActualDurationMinutes { get; set; }
}

/// <summary>
/// Validator for CompleteMaintenanceRequestRequest
/// </summary>
public class CompleteMaintenanceRequestRequestValidator : AbstractValidator<CompleteMaintenanceRequestRequest>
{
    public CompleteMaintenanceRequestRequestValidator()
    {
        RuleFor(x => x.CompletionNotes)
            .NotEmpty()
            .WithMessage("Completion notes are required")
            .MaximumLength(1000)
            .WithMessage("Completion notes cannot exceed 1000 characters");

        RuleFor(x => x.ResolutionDetails)
            .NotEmpty()
            .WithMessage("Resolution details are required")
            .MaximumLength(1000)
            .WithMessage("Resolution details cannot exceed 1000 characters");

        RuleFor(x => x.ActualDurationMinutes)
            .GreaterThan(0)
            .When(x => x.ActualDurationMinutes.HasValue)
            .WithMessage("Actual duration must be greater than 0");
    }
}

