using FluentValidation;

namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for canceling a housekeeping request
/// </summary>
public class CancelRequestRequest
{
    /// <summary>
    /// Optional reason for cancellation
    /// </summary>
    public string? Reason { get; set; }
}

/// <summary>
/// Validator for CancelRequestRequest
/// </summary>
public class CancelRequestRequestValidator : AbstractValidator<CancelRequestRequest>
{
    public CancelRequestRequestValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Cancellation reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));
    }
}
