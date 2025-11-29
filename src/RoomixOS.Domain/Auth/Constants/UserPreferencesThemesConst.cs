namespace RoomixOS.Domain.Auth.Constants;

/// <summary>
/// Supported theme modes
/// </summary>
public static class UserPreferencesThemesConst
{
    public const string Light = "light";
    public const string Dark = "dark";
    public const string System = "system";

    /// <summary>
    /// All supported themes
    /// </summary>
    public static readonly string[] All = [Light, Dark, System];

    /// <summary>
    /// Default theme
    /// </summary>
    public const string Default = Light;
}