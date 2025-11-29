using FluentValidation;

namespace RoomixOS.Application.Transport.Requests;

/// <summary>
/// Request DTO for submitting feedback on a completed transport request
/// </summary>
public sealed class SubmitTransportFeedbackRequest
{
    public int Rating { get; set; }
    public string? Comments { get; set; }
}

/// <summary>
/// Validator for SubmitTransportFeedbackRequest
/// </summary>
public sealed class SubmitTransportFeedbackRequestValidator : AbstractValidator<SubmitTransportFeedbackRequest>
{
    public SubmitTransportFeedbackRequestValidator()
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
