namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Enumeration for PIN reset operation types
/// </summary>
public enum PinResetType
{
    /// <summary>
    /// PIN reset initiated by staff member
    /// </summary>
    StaffInitiated = 1,
    
    /// <summary>
    /// PIN reset initiated by guest themselves
    /// </summary>
    GuestInitiated = 2,
    
    /// <summary>
    /// Initial temporary PIN generated during check-in
    /// </summary>
    TemporaryPinGenerated = 3
}

