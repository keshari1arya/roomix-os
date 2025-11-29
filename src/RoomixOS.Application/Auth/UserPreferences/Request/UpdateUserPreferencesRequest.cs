using FluentValidation;
using RoomixOS.Domain.Auth.Constants;

namespace RoomixOS.Application.Auth.UserPreferences.Request;

/// <summary>
/// Request DTO for updating user preferences
/// </summary>
public record UpdateUserPreferencesRequest
{
    /// <summary>
    /// User's default hotel ID (optional)
    /// </summary>
    public Guid? DefaultHotelId { get; init; }

    /// <summary>
    /// User's preferred language (ISO 2-letter code)
    /// Must be one of: en, es, fr, de, pt
    /// </summary>
    public string Language { get; init; } = UserPreferencesLanguagesConst.Default;

    /// <summary>
    /// User's preferred theme
    /// Must be one of: light, dark, system
    /// </summary>
    public string Theme { get; init; } = UserPreferencesThemesConst.Default;
}

/// <summary>
/// FluentValidation validator for UpdateUserPreferencesRequest
/// Following RoomixOS standard: validation in same file as DTO
/// </summary>
public class UpdateUserPreferencesRequestValidator : AbstractValidator<UpdateUserPreferencesRequest>
{
    public UpdateUserPreferencesRequestValidator()
    {
        RuleFor(x => x.Language)
            .NotEmpty()
            .WithMessage("Language is required")
            .Must(BeValidLanguage)
            .WithMessage($"Language must be one of: {string.Join(", ", UserPreferencesLanguagesConst.All)}");

        RuleFor(x => x.Theme)
            .NotEmpty()
            .WithMessage("Theme is required")
            .Must(BeValidTheme)
            .WithMessage($"Theme must be one of: {string.Join(", ", UserPreferencesThemesConst.All)}");

        RuleFor(x => x.DefaultHotelId)
            .Must(BeValidGuid)
            .When(x => x.DefaultHotelId.HasValue)
            .WithMessage("DefaultHotelId must be a valid GUID when provided");
    }

    /// <summary>
    /// Validates language against supported languages using constants
    /// </summary>
    private static bool BeValidLanguage(string language)
        => UserPreferencesLanguagesConst.All.Contains(language);

    /// <summary>
    /// Validates theme against supported themes using constants
    /// </summary>
    private static bool BeValidTheme(string theme)
        => UserPreferencesThemesConst.All.Contains(theme);

    /// <summary>
    /// Validates GUID is not empty when provided
    /// </summary>
    private static bool BeValidGuid(Guid? guid)
        => !guid.HasValue || guid.Value != Guid.Empty;
}
