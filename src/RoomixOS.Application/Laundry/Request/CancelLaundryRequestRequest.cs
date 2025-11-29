using FluentValidation;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to cancel a laundry request
/// </summary>
public sealed class CancelLaundryRequestRequest
{
    /// <summary>
    /// Reason for cancellation
    /// </summary>
    public string? Reason { get; set; }
}

/// <summary>
/// Validator for CancelLaundryRequestRequest
/// </summary>
public sealed class CancelLaundryRequestRequestValidator : AbstractValidator<CancelLaundryRequestRequest>
{
    public CancelLaundryRequestRequestValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Reason))
            .WithMessage("Reason cannot exceed 500 characters");
    }
}

