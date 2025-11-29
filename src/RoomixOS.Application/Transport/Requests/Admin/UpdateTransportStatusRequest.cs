using FluentValidation;
using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Requests.Admin;

/// <summary>
/// Request to update transport request status
/// </summary>
public sealed record UpdateTransportStatusRequest
{
    /// <summary>
    /// New status
    /// </summary>
    public required TransportStatus Status { get; init; }

    /// <summary>
    /// Optional driver notes
    /// </summary>
    public string? DriverNotes { get; init; }

    /// <summary>
    /// Vehicle type (optional)
    /// </summary>
    public string? VehicleType { get; init; }

    /// <summary>
    /// Vehicle number (optional)
    /// </summary>
    public string? VehicleNumber { get; init; }
}

/// <summary>
/// Validator for UpdateTransportStatusRequest
/// </summary>
public sealed class UpdateTransportStatusRequestValidator : AbstractValidator<UpdateTransportStatusRequest>
{
    public UpdateTransportStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Status must be a valid transport status");

        RuleFor(x => x.DriverNotes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.DriverNotes))
            .WithMessage("Driver notes cannot exceed 1000 characters");

        RuleFor(x => x.VehicleType)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.VehicleType))
            .WithMessage("Vehicle type cannot exceed 50 characters");

        RuleFor(x => x.VehicleNumber)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.VehicleNumber))
            .WithMessage("Vehicle number cannot exceed 20 characters");
    }
}
