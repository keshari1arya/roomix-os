using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

/// <summary>
/// Request DTO for updating Spa settings.
/// All fields are optional to support partial updates.
/// </summary>
public sealed record UpdateSpaSettingsRequest
{
    public int? DefaultMaxTherapists { get; init; }
    public int? BookingLeadTimeHours { get; init; }
    public int? CancellationWindowHours { get; init; }
}

/// <summary>
/// Validator for UpdateSpaSettingsRequest.
/// </summary>
public sealed class UpdateSpaSettingsRequestValidator : AbstractValidator<UpdateSpaSettingsRequest>
{
    public UpdateSpaSettingsRequestValidator()
    {
        RuleFor(x => x.DefaultMaxTherapists)
            .InclusiveBetween(Domain.Spa.Constants.SpaConstants.MinMaxTherapists, Domain.Spa.Constants.SpaConstants.MaxMaxTherapists)
            .When(x => x.DefaultMaxTherapists.HasValue)
            .WithMessage($"DefaultMaxTherapists must be between {Domain.Spa.Constants.SpaConstants.MinMaxTherapists} and {Domain.Spa.Constants.SpaConstants.MaxMaxTherapists}");

        RuleFor(x => x.BookingLeadTimeHours)
            .InclusiveBetween(Domain.Spa.Constants.SpaConstants.MinBookingLeadTimeHours, Domain.Spa.Constants.SpaConstants.MaxBookingLeadTimeHours)
            .When(x => x.BookingLeadTimeHours.HasValue)
            .WithMessage($"BookingLeadTimeHours must be between {Domain.Spa.Constants.SpaConstants.MinBookingLeadTimeHours} and {Domain.Spa.Constants.SpaConstants.MaxBookingLeadTimeHours}");

        RuleFor(x => x.CancellationWindowHours)
            .InclusiveBetween(Domain.Spa.Constants.SpaConstants.MinCancellationWindowHours, Domain.Spa.Constants.SpaConstants.MaxCancellationWindowHours)
            .When(x => x.CancellationWindowHours.HasValue)
            .WithMessage($"CancellationWindowHours must be between {Domain.Spa.Constants.SpaConstants.MinCancellationWindowHours} and {Domain.Spa.Constants.SpaConstants.MaxCancellationWindowHours}");
    }
}

