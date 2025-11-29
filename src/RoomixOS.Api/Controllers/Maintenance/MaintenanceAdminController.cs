using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Maintenance.Interfaces;
using RoomixOS.Application.Maintenance.Requests;
using RoomixOS.Application.Maintenance.Responses;
using RoomixOS.Domain.Maintenance.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Maintenance;

/// <summary>
/// Controller for maintenance staff management operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/maintenance/admin")]
[Authorize(Policy = "MaintenanceServices")]
[Produces("application/json")]
public sealed class MaintenanceAdminController : ControllerBase
{
    private readonly IMaintenanceService _maintenanceService;
    private readonly ILogger<MaintenanceAdminController> _logger;

    public MaintenanceAdminController(
        IMaintenanceService maintenanceService,
        ILogger<MaintenanceAdminController> logger)
    {
        _maintenanceService = maintenanceService ?? throw new ArgumentNullException(nameof(maintenanceService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get assignable staff list for a request based on current user's role.
    /// Staff => only current user; Manager => current user + all maintenance staff.
    /// </summary>
    [HttpGet("requests/{requestId:guid}/assignable-staff")]
    [RequirePermission("Maintenance", "View")]
    [ProducesResponseType(typeof(IEnumerable<AssignableMaintenanceStaffResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<AssignableMaintenanceStaffResponse>>> GetAssignableStaff(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        var result = await _maintenanceService.GetAssignableStaffAsync(hotelId, requestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get all maintenance requests with optional filters
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Maintenance", "View")]
    [ProducesResponseType(typeof(IEnumerable<MaintenanceRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<MaintenanceRequestResponse>>> GetAllRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] MaintenanceStatus? status = null,
        [FromQuery] Guid? assignedToUserId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all maintenance requests for hotel {HotelId}", hotelId);

        var result = await _maintenanceService.GetAllRequestsAsync(hotelId, status, assignedToUserId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all pending requests awaiting assignment
    /// </summary>
    [HttpGet("requests/pending")]
    [RequirePermission("Maintenance", "View")]
    [ProducesResponseType(typeof(IEnumerable<MaintenanceRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<MaintenanceRequestResponse>>> GetPendingRequests(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting pending requests for hotel {HotelId}", hotelId);

        var result = await _maintenanceService.GetPendingRequestsAsync(hotelId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Create a maintenance request (manager/staff inspection - RoomId is optional)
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
        _logger.LogInformation("Creating maintenance request for hotel {HotelId}, type {RequestType}",
            hotelId, request.RequestType);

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
    /// Assign a staff member to a maintenance request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/assign")]
    [RequirePermission("Maintenance", "Assign")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> AssignStaff(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] AssignMaintenanceStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to request {RequestId}", request.StaffUserId, requestId);

        var result = await _maintenanceService.AssignStaffAsync(hotelId, requestId, request.StaffUserId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Accept and self-assign a maintenance request (staff action)
    /// </summary>
    [HttpPost("requests/{requestId:guid}/accept")]
    [RequirePermission("Maintenance", "Accept")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> AcceptRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Staff accepting request {RequestId}", requestId);

        var result = await _maintenanceService.AcceptRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update the status of a maintenance request
    /// </summary>
    [HttpPut("requests/{requestId:guid}/status")]
    [RequirePermission("Maintenance", "Update")]
    [ProducesResponseType(typeof(MaintenanceRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<MaintenanceRequestDetailsResponse>> UpdateRequestStatus(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] UpdateMaintenanceStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating maintenance request {RequestId} status to {NewStatus}", requestId, request.NewStatus);

        var result = await _maintenanceService.UpdateRequestStatusAsync(hotelId, requestId, request.NewStatus, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Complete a maintenance request with optional completion details
    /// </summary>
    [HttpPost("requests/{requestId:guid}/complete")]
    [RequirePermission("Maintenance", "Complete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> CompleteRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CompleteMaintenanceRequestRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Completing request {RequestId}", requestId);

        var result = await _maintenanceService.CompleteRequestAsync(
            hotelId,
            requestId,
            request?.CompletionNotes,
            request?.ResolutionDetails,
            request?.ActualDurationMinutes,
            cancellationToken);

        return result.ToActionResult();
    }
}

