using FluentValidation;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to add a photo to a laundry item
/// </summary>
public sealed class AddItemPhotoRequest
{
    /// <summary>
    /// Photo URL (from asset service)
    /// </summary>
    public string PhotoUrl { get; set; } = string.Empty;
}

/// <summary>
/// Validator for AddItemPhotoRequest
/// </summary>
public sealed class AddItemPhotoRequestValidator : AbstractValidator<AddItemPhotoRequest>
{
    public AddItemPhotoRequestValidator()
    {
        RuleFor(x => x.PhotoUrl)
            .NotEmpty()
            .WithMessage("Photo URL is required")
            .Must(BeValidUrl)
            .WithMessage("Photo URL must be a valid URL");
    }

    private static bool BeValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var result) &&
               (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}

