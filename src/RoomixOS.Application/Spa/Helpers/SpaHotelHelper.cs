using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Application.Spa.Helpers;

/// <summary>
/// Helper class for hotel-related operations
/// </summary>
public static class SpaHotelHelper
{
    /// <summary>
    /// Gets the currency code for a hotel
    /// </summary>
    /// <param name="hotelId">The hotel ID</param>
    /// <param name="hotelsRead">The hotels read context</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result with currency string, or NotFound if hotel doesn't exist</returns>
    public static async Task<Result<string>> GetHotelCurrencyAsync(
        Guid hotelId,
        IHotelsReadDbContext hotelsRead,
        CancellationToken ct = default)
    {
        var hotel = await hotelsRead.Hotels.FirstOrDefaultAsync(h => h.Id == hotelId, ct);
        if (hotel == null)
            return Result<string>.NotFound("Hotel not found");

        return Result<string>.Success(hotel.Currency);
    }
}

