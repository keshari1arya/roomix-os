using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Hotels.Interfaces;

/// <summary>
/// Service interface for room availability management operations
/// </summary>
public interface IRoomAvailabilityService
{
    /// <summary>
    /// Checks if a room is available for check-in
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if room is available</returns>
    Task<Result<bool>> IsRoomAvailableAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a room is available for specific dates
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="checkInDate">Check-in date</param>
    /// <param name="checkOutDate">Check-out date</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if room is available for the dates</returns>
    Task<Result<bool>> IsRoomAvailableForDatesAsync(Guid hotelId, Guid roomId, DateTime checkInDate, DateTime checkOutDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current guest allocated to a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current guest information or null if no guest</returns>
    Task<Result<GuestResponse?>> GetCurrentRoomGuestAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);
}

