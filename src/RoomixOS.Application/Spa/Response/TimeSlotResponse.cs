namespace RoomixOS.Application.Spa.Response;

public sealed record TimeSlotResponse
{
    public DateTime StartUtc { get; init; }
    public DateTime EndUtc { get; init; }

    /// <summary>
    /// Number of available slots remaining for this time slot
    /// </summary>
    public int AvailableSlots { get; init; }

    /// <summary>
    /// Total capacity for this time slot
    /// </summary>
    public int TotalCapacity { get; init; }
}