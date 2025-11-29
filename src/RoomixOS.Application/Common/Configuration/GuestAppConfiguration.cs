namespace RoomixOS.Application.Common.Configuration;

/// <summary>
/// Configuration for guest application settings
/// </summary>
public class GuestAppConfiguration
{
    public const string SectionName = "GuestApp";
    
    /// <summary>
    /// Base URL for the guest application
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
}
