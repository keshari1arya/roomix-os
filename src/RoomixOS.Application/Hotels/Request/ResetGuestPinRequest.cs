using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request to reset a guest's PIN
/// </summary>
public class ResetGuestPinRequest
{
    /// <summary>
    /// Optional reason for PIN reset (for audit logging)
    /// </summary>
    public string? Reason { get; set; }
}

/// <summary>
/// Validator for ResetGuestPinRequest
/// </summary>
public class ResetGuestPinRequestValidator : AbstractValidator<ResetGuestPinRequest>
{
    public ResetGuestPinRequestValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Reason));
    }
}

