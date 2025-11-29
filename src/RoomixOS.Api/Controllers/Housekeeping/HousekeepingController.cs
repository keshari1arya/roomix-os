using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Requests;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Domain.Housekeeping.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Housekeeping;

/// <summary>
/// Controller for housekeeping guest-facing operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/housekeeping")]
[Authorize(Policy = "HousekeepingServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class HousekeepingController : ControllerBase
{
    private readonly IHousekeepingService _housekeepingService;
    private readonly ILogger<HousekeepingController> _logger;

    public HousekeepingController(
        IHousekeepingService housekeepingService,
        ILogger<HousekeepingController> logger)
    {
        _housekeepingService = housekeepingService ?? throw new ArgumentNullException(nameof(housekeepingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // ==================== Unified Request Operations ====================

    /// <summary>
    /// Create a housekeeping request (unified for both cleaning and amenity)
    /// </summary>
    [HttpPost("requests")]
    [RequirePermission("Housekeeping", "Create")]
    [ProducesResponseType(typeof(HousekeepingRequestDetailsResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<HousekeepingRequestDetailsResponse>> CreateRequest(
        [FromRoute] Guid hotelId,
        [FromBody] CreateHousekeepingRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating housekeeping request for room {RoomId} in hotel {HotelId}, type {RequestType}",
            request.RoomId, hotelId, request.RequestType);

        var result = await _housekeepingService.CreateRequestAsync(hotelId, request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetRequest), new { hotelId, requestId = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific housekeeping request with full details
    /// </summary>
    [HttpGet("requests/{requestId:guid}")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(HousekeepingRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<HousekeepingRequestDetailsResponse>> GetRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting housekeeping request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _housekeepingService.GetRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all housekeeping requests for the current guest/room
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(IEnumerable<HousekeepingRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<HousekeepingRequestResponse>>> GetMyRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] RequestStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting housekeeping requests for hotel {HotelId}", hotelId);

        var result = await _housekeepingService.GetMyRequestsAsync(hotelId, status, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Cancel a pending housekeeping request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/cancel")]
    [RequirePermission("Housekeeping", "Cancel")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> CancelRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CancelRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Canceling request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _housekeepingService.CancelRequestForGuestAsync(hotelId, requestId, request.Reason, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Submit feedback for a completed housekeeping request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/feedback")]
    [RequirePermission("Housekeeping", "Feedback")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> SubmitFeedback(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] SubmitFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Submitting feedback for request {RequestId} in hotel {HotelId}", requestId, hotelId);

        var result = await _housekeepingService.SubmitFeedbackForGuestAsync(hotelId, requestId, request.Rating, request.Comments, cancellationToken);

        return result.ToActionResult();
    }
}

