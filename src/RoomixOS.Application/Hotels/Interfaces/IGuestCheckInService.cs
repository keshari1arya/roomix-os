using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Hotels.Interfaces;

/// <summary>
/// Service interface for guest check-in management operations
/// </summary>
public interface IGuestCheckInService
{
    /// <summary>
    /// Checks in a guest to a room
    /// </summary>
    /// <param name="request">Check-in request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest check-in response</returns>
    Task<Result<GuestResponse>> CheckInGuestAsync(CheckInGuestRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks out a guest from a room
    /// </summary>
    /// <param name="guestId">Guest ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest response</returns>
    Task<Result<GuestResponse>> CheckOutGuestAsync(Guid guestId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets a guest's PIN
    /// </summary>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">PIN reset request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Reset PIN response with new PIN code</returns>
    Task<Result<ResetPinResponse>> ResetGuestPinAsync(Guid guestId, ResetGuestPinRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Extends a guest's stay
    /// </summary>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">Extend stay request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated guest response</returns>
    Task<Result<GuestResponse>> ExtendGuestStayAsync(Guid guestId, ExtendStayRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs early checkout for a guest
    /// </summary>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">Early checkout request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated guest response</returns>
    Task<Result<GuestResponse>> EarlyCheckoutGuestAsync(Guid guestId, EarlyCheckoutRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of guests for a hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Get guests request with filters and pagination</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated guest list response</returns>
    Task<Result<PagedGuestListResponse>> GetGuestsAsync(Guid hotelId, GetGuestsRequest request, CancellationToken cancellationToken = default);
}

