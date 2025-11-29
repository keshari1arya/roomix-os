using FluentValidation;
using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Requests;

/// <summary>
/// Request DTO for creating a transport booking
/// </summary>
public sealed class CreateTransportRequestRequest
{
    public TransportType TransportType { get; set; }
    public string PickupLocation { get; set; } = string.Empty;
    public DateTime PickupDateTime { get; set; }
    public string? DropoffLocation { get; set; }
    public int PassengerCount { get; set; }
    public string? SpecialRequests { get; set; }
}

/// <summary>
/// Validator for CreateTransportRequestRequest
/// </summary>
public sealed class CreateTransportRequestRequestValidator : AbstractValidator<CreateTransportRequestRequest>
{
    public CreateTransportRequestRequestValidator()
    {
        RuleFor(x => x.TransportType)
            .IsInEnum()
            .WithMessage("Transport type must be a valid value");

        RuleFor(x => x.PickupLocation)
            .NotEmpty()
            .WithMessage("Pickup location is required")
            .MaximumLength(200)
            .WithMessage("Pickup location cannot exceed 200 characters");

        RuleFor(x => x.PickupDateTime)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Pickup date and time must be in the future");

        RuleFor(x => x.DropoffLocation)
            .MaximumLength(200)
            .WithMessage("Dropoff location cannot exceed 200 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.DropoffLocation));

        RuleFor(x => x.PassengerCount)
            .GreaterThan(0)
            .WithMessage("Passenger count must be at least 1")
            .LessThanOrEqualTo(20)
            .WithMessage("Passenger count cannot exceed 20");

        RuleFor(x => x.SpecialRequests)
            .MaximumLength(500)
            .WithMessage("Special requests cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.SpecialRequests));
    }
}
