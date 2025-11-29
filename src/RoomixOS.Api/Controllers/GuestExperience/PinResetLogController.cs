using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Controller for querying PIN reset logs
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/pin-reset-logs")]
[Authorize]
[ValidateHotelOwnership]
[Tags("Guest Experience")]
public class PinResetLogController : ControllerBase
{
    private readonly IPinResetLogService _pinResetLogService;

    public PinResetLogController(
        IPinResetLogService pinResetLogService)
    {
        _pinResetLogService = pinResetLogService;
    }

    /// <summary>
    /// Get PIN reset logs for a hotel with optional filters
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Query request with filters and pagination</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of PIN reset logs</returns>
    [HttpGet]
    [RequirePermission("GuestExperience", "View")]
    [ProducesResponseType(typeof(PagedPinResetLogResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedPinResetLogResponse>> GetPinResetLogs(
        Guid hotelId,
        [FromQuery] GetPinResetLogsRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _pinResetLogService.GetPinResetLogsAsync(hotelId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get PIN reset logs for a specific guest
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="guestId">Guest ID</param>
    /// <param name="request">Query request with filters and pagination</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of PIN reset logs for the guest</returns>
    [HttpGet("guests/{guestId:guid}")]
    [RequirePermission("GuestExperience", "View")]
    [ProducesResponseType(typeof(PagedPinResetLogResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedPinResetLogResponse>> GetGuestPinResetLogs(
        Guid hotelId,
        Guid guestId,
        [FromQuery] GetPinResetLogsRequest request,
        CancellationToken cancellationToken = default)
    {
        // Override GuestId filter with the route parameter
        request.GuestId = guestId;
        var result = await _pinResetLogService.GetPinResetLogsAsync(hotelId, request, cancellationToken);
        return result.ToActionResult();
    }
}

