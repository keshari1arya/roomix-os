using FluentValidation;

namespace RoomixOS.Application.Auth.UserPreferences.Request;

public record SetDefaultHotelIdRequest
{
    /// <summary>
    /// User's default hotel ID (optional)
    /// </summary>
    public Guid DefaultHotelId { get; init; }
}

public class SetDefaultHotelIdRequestValidator : AbstractValidator<SetDefaultHotelIdRequest>
{
    public SetDefaultHotelIdRequestValidator()
    {
        RuleFor(x => x.DefaultHotelId)
            .Must(BeValidGuid)
            .WithMessage("DefaultHotelId must be a valid GUID");
    }

    /// <summary>
    /// Validates GUID format
    /// </summary>
    private static bool BeValidGuid(Guid guid)
        => guid != Guid.Empty;
}