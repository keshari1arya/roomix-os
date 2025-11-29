using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request for early checkout
/// </summary>
public class EarlyCheckoutRequest
{
    /// <summary>
    /// Optional reason for early checkout
    /// </summary>
    public string? Reason { get; set; }
}

/// <summary>
/// Validator for EarlyCheckoutRequest
/// </summary>
public class EarlyCheckoutRequestValidator : AbstractValidator<EarlyCheckoutRequest>
{
    public EarlyCheckoutRequestValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Reason));
    }
}

