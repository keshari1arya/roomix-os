using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Laundry.Interfaces;
using RoomixOS.Application.Laundry.Request;
using RoomixOS.Application.Laundry.Response;
using RoomixOS.Domain.Laundry.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Laundry;

/// <summary>
/// Controller for laundry staff operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/laundry/staff")]
[Authorize(Policy = "LaundryServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class LaundryStaffController : ControllerBase
{
    private readonly ILaundryService _laundryService;
    private readonly ILogger<LaundryStaffController> _logger;

    public LaundryStaffController(
        ILaundryService laundryService,
        ILogger<LaundryStaffController> logger)
    {
        _laundryService = laundryService ?? throw new ArgumentNullException(nameof(laundryService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get the processing queue for staff dashboard
    /// </summary>
    [HttpGet("queue")]
    [RequirePermission("Laundry", "View")]
    [ProducesResponseType(typeof(IEnumerable<ProcessingQueueResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<ProcessingQueueResponse>>> GetProcessingQueue(
        [FromRoute] Guid hotelId,
        [FromQuery] LaundryRequestStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting processing queue for hotel {HotelId}", hotelId);

        var result = await _laundryService.GetProcessingQueueAsync(hotelId, status, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Assign a staff member to a laundry request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/assign")]
    [RequirePermission("Laundry", "Assign")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> AssignStaff(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] AssignLaundryStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to request {RequestId}", request.StaffUserId, requestId);

        var result = await _laundryService.AssignStaffAsync(hotelId, requestId, request.StaffUserId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update the status of a laundry request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/status")]
    [RequirePermission("Laundry", "UpdateStatus")]
    [ProducesResponseType(typeof(LaundryRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<LaundryRequestDetailsResponse>> UpdateRequestStatus(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] UpdateLaundryRequestStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating status of request {RequestId} to {Status}", requestId, request.Status);

        var result = await _laundryService.UpdateRequestStatusAsync(hotelId, requestId, request, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Log a processing stage for a laundry request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/processing-log")]
    [RequirePermission("Laundry", "Update")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> LogProcessingStage(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] LogLaundryProcessingStageRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Logging processing stage {Stage} for request {RequestId}", request.Stage, requestId);

        var result = await _laundryService.LogProcessingStageAsync(hotelId, requestId, request.Stage, request.Notes, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get assignable staff for a laundry request
    /// </summary>
    [HttpGet("requests/{requestId:guid}/assignable-staff")]
    [RequirePermission("Laundry", "View")]
    [ProducesResponseType(typeof(IEnumerable<AssignableLaundryStaffResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IEnumerable<AssignableLaundryStaffResponse>>> GetAssignableStaff(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting assignable staff for request {RequestId} in hotel {HotelId}", requestId, hotelId);

        var result = await _laundryService.GetAssignableStaffAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }
}

