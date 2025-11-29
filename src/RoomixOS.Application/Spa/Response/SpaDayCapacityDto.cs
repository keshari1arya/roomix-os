namespace RoomixOS.Application.Spa.Response;

/// <summary>
/// Represents day-specific spa capacity configuration.
/// </summary>
public sealed record SpaDayCapacityDto
{
    /// <summary>
    /// The date this capacity applies to (YYYY-MM-DD).
    /// </summary>
    public DateOnly Date { get; init; }

    /// <summary>
    /// Maximum number of therapists available for this day (null if using default).
    /// </summary>
    public int? MaxTherapists { get; init; }

    /// <summary>
    /// Whether the spa is closed on this day.
    /// </summary>
    public bool IsClosed { get; init; }

    /// <summary>
    /// Effective capacity (0 if closed, otherwise MaxTherapists or default).
    /// </summary>
    public int EffectiveCap { get; init; }

    /// <summary>
    /// Whether this is an override (true) or default (false).
    /// </summary>
    public bool IsOverride { get; init; }
}

