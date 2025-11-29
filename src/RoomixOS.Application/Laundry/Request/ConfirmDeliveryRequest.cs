using FluentValidation;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to confirm delivery with guest signature
/// </summary>
public sealed class ConfirmDeliveryRequest
{
    /// <summary>
    /// Guest signature (base64 image or text)
    /// </summary>
    public string Signature { get; set; } = string.Empty;

    /// <summary>
    /// Delivery notes
    /// </summary>
    public string? DeliveryNotes { get; set; }
}

/// <summary>
/// Validator for ConfirmDeliveryRequest
/// </summary>
public sealed class ConfirmDeliveryRequestValidator : AbstractValidator<ConfirmDeliveryRequest>
{
    public ConfirmDeliveryRequestValidator()
    {
        RuleFor(x => x.Signature)
            .NotEmpty()
            .WithMessage("Signature is required")
            .MaximumLength(10000)
            .WithMessage("Signature data cannot exceed 10000 characters");

        RuleFor(x => x.DeliveryNotes)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.DeliveryNotes))
            .WithMessage("Delivery notes cannot exceed 500 characters");
    }
}

