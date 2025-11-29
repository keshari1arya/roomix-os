using FluentValidation;

namespace RoomixOS.Application.Transport.Requests;

/// <summary>
/// Request DTO for canceling a transport booking
/// </summary>
public sealed class CancelTransportRequestRequest
{
    public string? Reason { get; set; }
}

/// <summary>
/// Validator for CancelTransportRequestRequest
/// </summary>
public sealed class CancelTransportRequestRequestValidator : AbstractValidator<CancelTransportRequestRequest>
{
    public CancelTransportRequestRequestValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Cancellation reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));
    }
}
