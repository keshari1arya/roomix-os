using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request DTO for QR code operations
/// </summary>
public class QRCodeRequest
{
    /// <summary>
    /// Hotel ID (set by controller from route)
    /// </summary>
    public Guid? HotelId { get; set; }

    /// <summary>
    /// Room ID (set by controller from route)
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Reason for QR code regeneration
    /// </summary>
    public string? Reason { get; set; }
}

/// <summary>
/// Validator for QRCodeRequest
/// </summary>
public class QRCodeRequestValidator : AbstractValidator<QRCodeRequest>
{
    public QRCodeRequestValidator()
    {
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Reason cannot exceed 500 characters");
    }
}

