using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Domain.Spa.Constants;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Helpers;

/// <summary>
/// Helper class for SpaSettings operations and effective capacity calculations
/// </summary>
public static class SpaSettingsHelper
{
    /// <summary>
    /// Gets SpaSettings for a hotel, or null if not configured
    /// </summary>
    public static async Task<SpaSettings?> GetSpaSettingsAsync(
        Guid hotelId,
        ISpaReadDbContext read,
        CancellationToken ct = default)
    {
        return await read.SpaSettings.FirstOrDefaultAsync(s => s.HotelId == hotelId, ct);
    }

    /// <summary>
    /// Gets the effective capacity for a hotel on a specific date.
    /// Considers day override, closed status, and default settings.
    /// </summary>
    public static async Task<int> GetEffectiveCapacityAsync(
        Guid hotelId,
        DateOnly? date,
        ISpaReadDbContext read,
        CancellationToken ct = default)
    {
        // If date is provided, check for day-specific override
        if (date.HasValue)
        {
            var dayCapEntity = await read.SpaDayCapacities
                .FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == date.Value, ct);

            if (dayCapEntity != null)
            {
                // If closed, return 0
                if (dayCapEntity.IsClosed)
                    return 0;

                // If MaxTherapists is 0, treat it as "not set" (use default)
                if (dayCapEntity.MaxTherapists > 0)
                    return dayCapEntity.MaxTherapists;
            }
        }

        // Fall back to hotel default settings
        var settings = await GetSpaSettingsAsync(hotelId, read, ct);
        return settings?.DefaultMaxTherapists ?? SpaConstants.DefaultMaxTherapists;
    }

    /// <summary>
    /// Gets the booking lead time in hours for a hotel, with fallback to default constant
    /// </summary>
    public static async Task<int> GetBookingLeadTimeHoursAsync(
        Guid hotelId,
        ISpaReadDbContext read,
        CancellationToken ct = default)
    {
        var settings = await GetSpaSettingsAsync(hotelId, read, ct);
        return settings?.BookingLeadTimeHours ?? SpaConstants.BookingLeadTimeHours;
    }

    /// <summary>
    /// Gets the cancellation window in hours for a hotel, with fallback to default constant
    /// </summary>
    public static async Task<int> GetCancellationWindowHoursAsync(
        Guid hotelId,
        ISpaReadDbContext read,
        CancellationToken ct = default)
    {
        var settings = await GetSpaSettingsAsync(hotelId, read, ct);
        return settings?.CancellationWindowHours ?? SpaConstants.CancellationWindowHours;
    }
}

