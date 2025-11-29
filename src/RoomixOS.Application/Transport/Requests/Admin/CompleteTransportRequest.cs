using FluentValidation;

namespace RoomixOS.Application.Transport.Requests.Admin;

/// <summary>
/// Request to complete a transport request
/// </summary>
public sealed record CompleteTransportRequest
{
    /// <summary>
    /// Actual duration in minutes
    /// </summary>
    public int? ActualDurationMinutes { get; init; }

    /// <summary>
    /// Actual price charged (manager only)
    /// </summary>
    public decimal? ActualPrice { get; init; }

    /// <summary>
    /// Driver notes about the trip
    /// </summary>
    public string? DriverNotes { get; init; }
}

/// <summary>
/// Validator for CompleteTransportRequest
/// </summary>
public sealed class CompleteTransportRequestValidator : AbstractValidator<CompleteTransportRequest>
{
    public CompleteTransportRequestValidator()
    {
        RuleFor(x => x.ActualDurationMinutes)
            .GreaterThan(0)
            .When(x => x.ActualDurationMinutes.HasValue)
            .WithMessage("Actual duration must be greater than 0");

        RuleFor(x => x.ActualPrice)
            .GreaterThan(0)
            .When(x => x.ActualPrice.HasValue)
            .WithMessage("Actual price must be greater than 0");

        RuleFor(x => x.DriverNotes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.DriverNotes))
            .WithMessage("Driver notes cannot exceed 1000 characters");
    }
}
