using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Requests;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Domain.Housekeeping.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Housekeeping;

/// <summary>
/// Controller for housekeeping staff management operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/housekeeping/admin")]
[Authorize(Policy = "HousekeepingServices")]
[Produces("application/json")]
public sealed class HousekeepingAdminController : ControllerBase
{
    private readonly IHousekeepingService _housekeepingService;
    private readonly ILogger<HousekeepingAdminController> _logger;

    public HousekeepingAdminController(
        IHousekeepingService housekeepingService,
        ILogger<HousekeepingAdminController> logger)
    {
        _housekeepingService = housekeepingService ?? throw new ArgumentNullException(nameof(housekeepingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get assignable staff list for a request based on current user's role.
    /// Staff => only current user; Manager => current user + all housekeeping staff.
    /// </summary>
    [HttpGet("requests/{requestId:guid}/assignable-staff")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(IEnumerable<AssignableStaffResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<AssignableStaffResponse>>> GetAssignableStaff(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        var result = await _housekeepingService.GetAssignableStaffAsync(hotelId, requestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get all housekeeping requests (both cleaning and amenity) with optional filters
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(IEnumerable<HousekeepingRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<HousekeepingRequestResponse>>> GetAllRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] RequestStatus? status = null,
        [FromQuery] Guid? assignedToUserId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all housekeeping requests for hotel {HotelId}", hotelId);

        var result = await _housekeepingService.GetAllRequestsAsync(hotelId, status, assignedToUserId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all pending requests awaiting assignment
    /// </summary>
    [HttpGet("requests/pending")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(IEnumerable<HousekeepingRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<HousekeepingRequestResponse>>> GetPendingRequests(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting pending requests for hotel {HotelId}", hotelId);

        var result = await _housekeepingService.GetPendingRequestsAsync(hotelId, cancellationToken);

        return result.ToActionResult();
    }


    /// <summary>
    /// Assign a staff member to a request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/assign")]
    [RequirePermission("Housekeeping", "Assign")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> AssignStaff(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] AssignStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to request {RequestId}", request.StaffUserId, requestId);

        var result = await _housekeepingService.AssignStaffAsync(hotelId, requestId, request.StaffUserId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Create a housekeeping request (admin can create for any room)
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
    /// Update the status of a housekeeping request
    /// </summary>
    [HttpPut("requests/{requestId:guid}/status")]
    [RequirePermission("Housekeeping", "Update")]
    [ProducesResponseType(typeof(HousekeepingRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<HousekeepingRequestDetailsResponse>> UpdateRequestStatus(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] UpdateStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating housekeeping request {RequestId} status to {NewStatus}", requestId, request.NewStatus);

        var result = await _housekeepingService.UpdateRequestStatusAsync(hotelId, requestId, request.NewStatus, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Complete a request with optional delivered items
    /// </summary>
    [HttpPost("requests/{requestId:guid}/complete")]
    [RequirePermission("Housekeeping", "Complete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> CompleteRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CompleteRequestRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Completing request {RequestId}", requestId);

        var deliveredItems = request?.DeliveredItems?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        var result = await _housekeepingService.CompleteRequestAsync(hotelId, requestId, request?.CompletionNotes, deliveredItems, cancellationToken);

        return result.ToActionResult();
    }

}

