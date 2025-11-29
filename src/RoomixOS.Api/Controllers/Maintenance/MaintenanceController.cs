using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Maintenance.Interfaces;
using RoomixOS.Application.Maintenance.Requests;
using RoomixOS.Application.Maintenance.Responses;
using RoomixOS.Domain.Maintenance.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Maintenance;

/// <summary>
/// Controller for maintenance guest-facing operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/maintenance")]
[Authorize(Policy = "MaintenanceServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class MaintenanceController : ControllerBase
{
    private readonly IMaintenanceService _maintenanceService;
    private readonly ILogger<MaintenanceController> _logger;

    public MaintenanceController(
        IMaintenanceService maintenanceService,
        ILogger<MaintenanceController> logger)
    {
        _maintenanceService = maintenanceService ?? throw new ArgumentNullException(nameof(maintenanceService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Create a maintenance request (guest operation)
    /// RoomId is required for guest requests
    /// </summary>
    [HttpPost("requests")]
    [RequirePermission("Maintenance", "Create")]
    [ProducesResponseType(typeof(MaintenanceRequestDetailsResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<MaintenanceRequestDetailsResponse>> CreateRequest(
        [FromRoute] Guid hotelId,
        [FromBody] CreateMaintenanceRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating maintenance request for room {RoomId} in hotel {HotelId}, type {RequestType}",
            request.RoomId, hotelId, request.RequestType);

        var result = await _maintenanceService.CreateRequestAsync(hotelId, request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetRequest), new { hotelId, requestId = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific maintenance request with full details
    /// </summary>
    [HttpGet("requests/{requestId:guid}")]
    [RequirePermission("Maintenance", "View")]
    [ProducesResponseType(typeof(MaintenanceRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<MaintenanceRequestDetailsResponse>> GetRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting maintenance request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _maintenanceService.GetRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all maintenance requests for the current guest/room
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Maintenance", "View")]
    [ProducesResponseType(typeof(IEnumerable<MaintenanceRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<MaintenanceRequestResponse>>> GetMyRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] MaintenanceStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting maintenance requests for hotel {HotelId}", hotelId);

        var result = await _maintenanceService.GetMyRequestsAsync(hotelId, status, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Cancel a pending maintenance request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/cancel")]
    [RequirePermission("Maintenance", "Cancel")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> CancelRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CancelMaintenanceRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Canceling request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _maintenanceService.CancelRequestForGuestAsync(hotelId, requestId, request.Reason, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Submit feedback for a completed maintenance request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/feedback")]
    [RequirePermission("Maintenance", "Feedback")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> SubmitFeedback(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] SubmitMaintenanceFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Submitting feedback for request {RequestId} in hotel {HotelId}", requestId, hotelId);

        var result = await _maintenanceService.SubmitFeedbackForGuestAsync(hotelId, requestId, request.Rating, request.Comments, cancellationToken);

        return result.ToActionResult();
    }
}

