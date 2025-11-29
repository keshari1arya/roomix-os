using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Controllers.Hotels;

/// <summary>
/// Controller for managing guest check-in/out in hotels
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId}/guests")]
[Authorize]
[Tags("Hotels Guest Management")]
public class GuestCheckInController : ControllerBase
{
    private readonly IGuestCheckInService _guestCheckInService;
    private readonly IRoomAvailabilityService _roomAvailabilityService;

    public GuestCheckInController(
        IGuestCheckInService guestCheckInService,
        IRoomAvailabilityService roomAvailabilityService)
    {
        _guestCheckInService = guestCheckInService;
        _roomAvailabilityService = roomAvailabilityService;
    }

    /// <summary>
    /// Check in a guest to a room
    /// </summary>
    /// <param name="request">Guest check-in request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest information</returns>
    [HttpPost("check-in")]
    [RequirePermission("Rooms", "CheckIn")]
    [ProducesResponseType(typeof(GuestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GuestResponse>> CheckInGuest(
        [FromBody] CheckInGuestRequest request,
        CancellationToken cancellationToken = default)
    {
        // Set the hotel ID from the route parameter

        var result = await _guestCheckInService.CheckInGuestAsync(request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Check out a guest
    /// </summary>
    /// <param name="guestId">Guest ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated guest information</returns>
    [HttpPost("{guestId}/check-out")]
    [RequirePermission("Rooms", "CheckOut")]
    [ProducesResponseType(typeof(GuestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuestResponse>> CheckOutGuest(
        Guid guestId,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestCheckInService.CheckOutGuestAsync(guestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Check if a room is available for guest check-in
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if room is available, false if already allocated</returns>
    [HttpGet("rooms/{roomId}/availability")]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<bool>> CheckRoomAvailability(
        Guid hotelId,
        Guid roomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _roomAvailabilityService.IsRoomAvailableAsync(hotelId, roomId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Check if a room is available for guest check-in for specific dates
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="checkInDate">Check-in date</param>
    /// <param name="checkOutDate">Check-out date</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if room is available for the specified dates, false if already allocated</returns>
    [HttpGet("rooms/{roomId}/availability/dates")]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<bool>> CheckRoomAvailabilityForDates(
        Guid hotelId,
        Guid roomId,
        [FromQuery] DateTime checkInDate,
        [FromQuery] DateTime checkOutDate,
        CancellationToken cancellationToken = default)
    {
        var result = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(hotelId, roomId, checkInDate, checkOutDate, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get the current guest allocated to a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current guest information or null if room is available</returns>
    [HttpGet("rooms/{roomId}/current-guest")]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(GuestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuestResponse?>> GetCurrentRoomGuest(
        Guid hotelId,
        Guid roomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _roomAvailabilityService.GetCurrentRoomGuestAsync(hotelId, roomId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Reset a guest's PIN
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">PIN reset request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>New PIN code (shown only once)</returns>
    [HttpPost("{guestId}/reset-pin")]
    [RequirePermission("Rooms", "CheckIn")]
    [ProducesResponseType(typeof(ResetPinResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResetPinResponse>> ResetGuestPin(
        Guid hotelId,
        Guid guestId,
        [FromBody] ResetGuestPinRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestCheckInService.ResetGuestPinAsync(guestId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Extend a guest's stay
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">Extend stay request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated guest information</returns>
    [HttpPost("{guestId}/extend-stay")]
    [RequirePermission("Rooms", "CheckIn")]
    [ProducesResponseType(typeof(GuestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuestResponse>> ExtendGuestStay(
        Guid hotelId,
        Guid guestId,
        [FromBody] ExtendStayRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestCheckInService.ExtendGuestStayAsync(guestId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Perform early checkout for a guest
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">Early checkout request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated guest information</returns>
    [HttpPost("{guestId}/early-checkout")]
    [RequirePermission("Rooms", "CheckOut")]
    [ProducesResponseType(typeof(GuestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuestResponse>> EarlyCheckoutGuest(
        Guid hotelId,
        Guid guestId,
        [FromBody] EarlyCheckoutRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestCheckInService.EarlyCheckoutGuestAsync(guestId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get a paginated list of guests for a hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="status">Optional status filter</param>
    /// <param name="roomId">Optional room ID filter</param>
    /// <param name="searchTerm">Optional search term for name, email, or phone</param>
    /// <param name="pageNumber">Page number (1-based)</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated guest list (PIN excluded for security)</returns>
    [HttpGet]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(PagedGuestListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedGuestListResponse>> GetGuests(
        Guid hotelId,
        [FromQuery] string? status = null,
        [FromQuery] Guid? roomId = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var request = new GetGuestsRequest
        {
            Status = !string.IsNullOrEmpty(status) && Enum.TryParse<Domain.GuestExperience.Enums.GuestStatus>(status, true, out var parsedStatus) 
                ? parsedStatus 
                : null,
            RoomId = roomId,
            SearchTerm = searchTerm,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _guestCheckInService.GetGuestsAsync(hotelId, request, cancellationToken);
        return result.ToActionResult();
    }
}
