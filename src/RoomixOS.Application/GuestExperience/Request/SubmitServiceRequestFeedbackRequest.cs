using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to submit feedback for a completed service request
/// </summary>
public class SubmitServiceRequestFeedbackRequest
{
    /// <summary>
    /// Guest's satisfaction rating (1-5)
    /// </summary>
    public int SatisfactionRating { get; set; }
    
    /// <summary>
    /// Guest's feedback or comments
    /// </summary>
    public string? GuestFeedback { get; set; }
}

/// <summary>
/// Validator for SubmitServiceRequestFeedbackRequest
/// </summary>
public class SubmitServiceRequestFeedbackRequestValidator : AbstractValidator<SubmitServiceRequestFeedbackRequest>
{
    public SubmitServiceRequestFeedbackRequestValidator()
    {
        RuleFor(x => x.SatisfactionRating)
            .InclusiveBetween(1, 5)
            .WithMessage("Satisfaction rating must be between 1 and 5");

        RuleFor(x => x.GuestFeedback)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrEmpty(x.GuestFeedback))
            .WithMessage("Guest feedback cannot exceed 2000 characters");
    }
}

