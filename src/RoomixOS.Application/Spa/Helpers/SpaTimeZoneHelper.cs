using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Application.Spa.Helpers;

/// <summary>
/// Helper class for hotel timezone operations
/// </summary>
public static class SpaTimeZoneHelper
{
    /// <summary>
    /// Gets the TimeZoneInfo for a hotel, or UTC if not configured
    /// </summary>
    public static async Task<TimeZoneInfo> GetHotelTimeZoneAsync(
        Guid hotelId,
        IHotelsReadDbContext hotelsRead,
        CancellationToken ct = default)
    {
        var hotel = await hotelsRead.Hotels.FirstOrDefaultAsync(h => h.Id == hotelId, ct);
        if (hotel == null)
            throw new InvalidOperationException($"Hotel {hotelId} not found");

        if (string.IsNullOrWhiteSpace(hotel.TimeZone))
            return TimeZoneInfo.Utc;

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(hotel.TimeZone);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
    }

    /// <summary>
    /// Converts a local date to UTC day boundaries (start and end of day in UTC)
    /// </summary>
    /// <param name="date">The local date</param>
    /// <param name="hotelTimeZone">The hotel's timezone</param>
    /// <returns>Tuple of (dayStart, dayEnd) in UTC</returns>
    public static (DateTime dayStart, DateTime dayEnd) ConvertDateToUtcDayBoundaries(
        DateOnly date,
        TimeZoneInfo hotelTimeZone)
    {
        var dayStartHotelLocal = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var dayEndHotelLocal = new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 999, DateTimeKind.Unspecified).AddTicks(9999);

        var dayStart = TimeZoneInfo.ConvertTimeToUtc(dayStartHotelLocal, hotelTimeZone);
        var dayEnd = TimeZoneInfo.ConvertTimeToUtc(dayEndHotelLocal, hotelTimeZone);

        return (dayStart, dayEnd);
    }
}

