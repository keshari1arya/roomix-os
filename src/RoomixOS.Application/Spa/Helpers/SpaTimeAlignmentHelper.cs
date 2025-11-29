using RoomixOS.Domain.Spa.Constants;

namespace RoomixOS.Application.Spa.Helpers;

/// <summary>
/// Helper class for aligning spa appointment times to 15-minute boundaries
/// </summary>
public static class SpaTimeAlignmentHelper
{
    /// <summary>
    /// Rounds a DateTime up to the next 15-minute boundary (00, 15, 30, 45).
    /// For example: 3:10 -> 3:15, 3:30 -> 3:30, 3:45 -> 3:45, 3:50 -> 4:00
    /// </summary>
    /// <param name="dateTime">The DateTime to round up</param>
    /// <returns>DateTime rounded up to the next 15-minute boundary</returns>
    public static DateTime RoundUpToNextSlotBoundary(DateTime dateTime)
    {
        var minutes = dateTime.Minute;
        var seconds = dateTime.Second;
        var milliseconds = dateTime.Millisecond;
        var ticks = dateTime.Ticks % TimeSpan.TicksPerMinute;

        // Calculate how many minutes to add to reach the next 15-minute boundary
        var remainder = minutes % SpaConstants.SlotAlignmentMinutes;
        var minutesToAdd = remainder == 0 && seconds == 0 && milliseconds == 0 && ticks == 0
            ? 0  // Already on a boundary
            : SpaConstants.SlotAlignmentMinutes - remainder;

        // If we're already past the boundary in the current hour, move to next hour's first boundary
        if (minutesToAdd == 0 && (seconds > 0 || milliseconds > 0 || ticks > 0))
        {
            minutesToAdd = SpaConstants.SlotAlignmentMinutes;
        }

        var rounded = dateTime.AddMinutes(minutesToAdd);
        // Zero out seconds, milliseconds, and ticks
        return new DateTime(rounded.Year, rounded.Month, rounded.Day, rounded.Hour, rounded.Minute, 0, 0, dateTime.Kind);
    }

    /// <summary>
    /// Rounds a DateTime down to the previous 15-minute boundary (00, 15, 30, 45).
    /// For example: 3:10 -> 3:00, 3:30 -> 3:30, 3:45 -> 3:45, 3:50 -> 3:45
    /// </summary>
    /// <param name="dateTime">The DateTime to round down</param>
    /// <returns>DateTime rounded down to the previous 15-minute boundary</returns>
    public static DateTime RoundDownToSlotBoundary(DateTime dateTime)
    {
        var minutes = dateTime.Minute;
        var remainder = minutes % SpaConstants.SlotAlignmentMinutes;

        var rounded = dateTime.AddMinutes(-remainder);
        // Zero out seconds, milliseconds, and ticks
        return new DateTime(rounded.Year, rounded.Month, rounded.Day, rounded.Hour, rounded.Minute, 0, 0, dateTime.Kind);
    }

    /// <summary>
    /// Checks if a DateTime is aligned to a 15-minute boundary (00, 15, 30, 45).
    /// </summary>
    /// <param name="dateTime">The DateTime to check</param>
    /// <returns>True if the DateTime is on a 15-minute boundary, false otherwise</returns>
    public static bool IsAlignedToSlotBoundary(DateTime dateTime)
    {
        return dateTime.Minute % SpaConstants.SlotAlignmentMinutes == 0 &&
               dateTime.Second == 0 &&
               dateTime.Millisecond == 0;
    }

    /// <summary>
    /// Gets the next slot boundary time after the given DateTime.
    /// If the DateTime is already on a boundary, returns the next boundary.
    /// </summary>
    /// <param name="dateTime">The DateTime to start from</param>
    /// <returns>The next 15-minute boundary DateTime</returns>
    public static DateTime GetNextSlotBoundary(DateTime dateTime)
    {
        if (IsAlignedToSlotBoundary(dateTime))
        {
            // Already on boundary, return next one
            return dateTime.AddMinutes(SpaConstants.SlotAlignmentMinutes);
        }

        return RoundUpToNextSlotBoundary(dateTime);
    }

    /// <summary>
    /// Validates that a treatment duration is divisible by the slot alignment interval.
    /// </summary>
    /// <param name="durationMinutes">The treatment duration in minutes</param>
    /// <returns>True if duration is divisible by slot alignment, false otherwise</returns>
    public static bool IsDurationAligned(int durationMinutes)
    {
        return durationMinutes % SpaConstants.SlotAlignmentMinutes == 0;
    }
}

