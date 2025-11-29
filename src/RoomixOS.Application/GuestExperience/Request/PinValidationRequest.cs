using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to validate a PIN code
/// </summary>
public class PinValidationRequest
{
    /// <summary>
    /// QR code data containing tenant, hotel, and room information
    /// </summary>
    public string QRCodeData { get; set; } = string.Empty;

    /// <summary>
    /// PIN code to validate
    /// </summary>
    public string PinCode { get; set; } = string.Empty;
}

/// <summary>
/// Request to validate a QR code data
/// </summary>
public class QRCodeDataRequest
{
    /// <summary>
    /// QR code data to validate
    /// </summary>
    public string QRCodeData { get; set; } = string.Empty;
}

/// <summary>
/// Validator for PinValidationRequest
/// </summary>
public class PinValidationRequestValidator : AbstractValidator<PinValidationRequest>
{
    public PinValidationRequestValidator()
    {
        RuleFor(x => x.QRCodeData)
            .NotEmpty()
            .WithMessage("QR code data is required");

        RuleFor(x => x.PinCode)
            .NotEmpty()
            .WithMessage("PIN code is required")
            .Length(4, 8)
            .WithMessage("PIN code must be between 4 and 8 characters");
    }
}


