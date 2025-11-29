using FluentValidation;

namespace RoomixOS.Application.Maintenance.Requests;

/// <summary>
/// Request DTO for submitting feedback on a completed maintenance request
/// </summary>
public class SubmitMaintenanceFeedbackRequest
{
    /// <summary>
    /// Satisfaction rating (1-5)
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Feedback comments
    /// </summary>
    public string? Comments { get; set; }
}

/// <summary>
/// Validator for SubmitMaintenanceFeedbackRequest
/// </summary>
public sealed class SubmitMaintenanceFeedbackRequestValidator : AbstractValidator<SubmitMaintenanceFeedbackRequest>
{
    public SubmitMaintenanceFeedbackRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5");

        RuleFor(x => x.Comments)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Comments))
            .WithMessage("Comments cannot exceed 1000 characters");
    }
}

