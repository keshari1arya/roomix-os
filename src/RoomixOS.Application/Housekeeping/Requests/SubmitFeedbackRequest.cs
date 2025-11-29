using FluentValidation;

namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for submitting feedback on a completed housekeeping request
/// </summary>
public class SubmitFeedbackRequest
{
    /// <summary>
    /// Rating from 1 to 5 stars
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Optional comments about the service
    /// </summary>
    public string? Comments { get; set; }
}

/// <summary>
/// Validator for SubmitFeedbackRequest
/// </summary>
public class SubmitFeedbackRequestValidator : AbstractValidator<SubmitFeedbackRequest>
{
    public SubmitFeedbackRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5");

        RuleFor(x => x.Comments)
            .MaximumLength(1000)
            .WithMessage("Comments cannot exceed 1000 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Comments));
    }
}
