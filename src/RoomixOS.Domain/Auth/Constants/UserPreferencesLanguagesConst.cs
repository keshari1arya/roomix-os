namespace RoomixOS.Domain.Auth.Constants;

/// <summary>
/// Supported language codes (ISO 2-letter format)
/// Currently supporting 5 languages
/// </summary>
public static class UserPreferencesLanguagesConst
{
    public const string English = "en";
    public const string Spanish = "es";
    public const string French = "fr";
    public const string German = "de";
    public const string Portuguese = "pt";

    /// <summary>
    /// All supported language codes
    /// </summary>
    public static readonly string[] All = [English, Spanish, French, German, Portuguese];

    /// <summary>
    /// Default language
    /// </summary>
    public const string Default = English;
}