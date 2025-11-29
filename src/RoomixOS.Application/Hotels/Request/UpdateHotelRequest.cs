using FluentValidation;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request for updating an existing hotel
/// </summary>
public sealed class UpdateHotelRequest
{
    /// <summary>Hotel name</summary>
    public string? Name { get; init; }

    /// <summary>Hotel code</summary>
    public string? Code { get; init; }

    /// <summary>Hotel description</summary>
    public string? Description { get; init; }

    /// <summary>Hotel type</summary>
    public HotelType? Type { get; init; }

    /// <summary>Star rating (1-5)</summary>
    public int? StarRating { get; init; }

    // Address Information
    /// <summary>Address line 1</summary>
    public string? AddressLine1 { get; init; }

    /// <summary>Address line 2</summary>
    public string? AddressLine2 { get; init; }

    /// <summary>City</summary>
    public string? City { get; init; }

    /// <summary>State/Province</summary>
    public string? State { get; init; }

    /// <summary>Country</summary>
    public string? Country { get; init; }

    /// <summary>Postal/ZIP code</summary>
    public string? PostalCode { get; init; }

    /// <summary>Latitude</summary>
    public decimal? Latitude { get; init; }

    /// <summary>Longitude</summary>
    public decimal? Longitude { get; init; }

    // Contact Information
    /// <summary>Primary phone number</summary>
    public string? Phone { get; init; }

    /// <summary>Secondary phone number</summary>
    public string? Phone2 { get; init; }

    /// <summary>Email address</summary>
    public string? Email { get; init; }

    /// <summary>Website URL</summary>
    public string? Website { get; init; }

    // Operational Details
    /// <summary>Check-in time</summary>
    public TimeOnly? CheckInTime { get; init; }

    /// <summary>Check-out time</summary>
    public TimeOnly? CheckOutTime { get; init; }

    /// <summary>Currency used at this hotel</summary>
    public string? Currency { get; init; }

    /// <summary>Time zone</summary>
    public string? TimeZone { get; init; }

    /// <summary>Available services as a bitmask</summary>
    public ServiceDepartments? Services { get; init; }

    /// <summary>Hotel manager name</summary>
    public string? ManagerName { get; init; }

    /// <summary>Hotel manager email</summary>
    public string? ManagerEmail { get; init; }

    /// <summary>Hotel manager phone</summary>
    public string? ManagerPhone { get; init; }

    // Asset Information
    /// <summary>Hotel logo asset ID (temporary asset that will be promoted, or null to remove existing logo)</summary>
    public Guid? LogoAssetId { get; init; }

    /// <summary>Hotel background image asset ID (temporary asset that will be promoted, or null to remove existing background)</summary>
    public Guid? BackgroundAssetId { get; init; }
}

/// <summary>
/// Validator for UpdateHotelRequest
/// </summary>
public sealed class UpdateHotelRequestValidator : AbstractValidator<UpdateHotelRequest>
{
    public UpdateHotelRequestValidator()
    {
        RuleFor(x => x.Name)
            .Length(2, 200).WithMessage("Hotel name must be between 2 and 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Code)
            .Length(2, 10).WithMessage("Hotel code must be between 2 and 10 characters")
            .Matches("^[A-Z0-9]+$").WithMessage("Hotel code must contain only uppercase letters and numbers")
            .When(x => !string.IsNullOrEmpty(x.Code));

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid hotel type")
            .When(x => x.Type.HasValue);

        RuleFor(x => x.StarRating)
            .InclusiveBetween(1, 5).WithMessage("Star rating must be between 1 and 5")
            .When(x => x.StarRating.HasValue);

        // Address validation
        RuleFor(x => x.AddressLine1)
            .MaximumLength(200).WithMessage("Address line 1 cannot exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.AddressLine1));

        RuleFor(x => x.AddressLine2)
            .MaximumLength(200).WithMessage("Address line 2 cannot exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.AddressLine2));

        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.State)
            .MaximumLength(100).WithMessage("State/Province cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.State));

        RuleFor(x => x.Country)
            .Length(2, 100).WithMessage("Country must be between 2 and 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Country));

        RuleFor(x => x.PostalCode)
            .MaximumLength(20).WithMessage("Postal code cannot exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90")
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180")
            .When(x => x.Longitude.HasValue);

        // Contact validation
        RuleFor(x => x.Phone)
            .Matches(@"^\+?[1-9]\d{6,14}$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Phone2)
            .Matches(@"^\+?[1-9]\d{6,14}$").WithMessage("Invalid secondary phone number format")
            .When(x => !string.IsNullOrEmpty(x.Phone2));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(255).WithMessage("Email cannot exceed 255 characters")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Website)
            .Must(BeValidUrl).WithMessage("Invalid website URL")
            .When(x => !string.IsNullOrEmpty(x.Website));

        // Operational details validation
        RuleFor(x => x.Currency)
            .Length(3, 3).WithMessage("Currency must be a 3-letter ISO code (e.g., USD, EUR)")
            .Matches("^[A-Z]{3}$").WithMessage("Currency must be uppercase letters only")
            .When(x => !string.IsNullOrEmpty(x.Currency));

        RuleFor(x => x.TimeZone)
            .MaximumLength(50).WithMessage("Time zone cannot exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.TimeZone));

        // Manager contact validation
        RuleFor(x => x.ManagerEmail)
            .EmailAddress().WithMessage("Invalid manager email format")
            .When(x => !string.IsNullOrEmpty(x.ManagerEmail));

        RuleFor(x => x.ManagerPhone)
            .Matches(@"^\+?[1-9]\d{6,14}$").WithMessage("Invalid manager phone number format")
            .When(x => !string.IsNullOrEmpty(x.ManagerPhone));
    }

    private static bool BeValidUrl(string? url)
    {
        if (string.IsNullOrEmpty(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
               && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}
