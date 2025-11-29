using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Controller for guest experience and QR code access management
/// </summary>
[ApiController]
[Route("api/guest-experience")]
[Tags("Guest Experience")]
public class GuestExperienceController : ControllerBase
{
    private readonly IGuestExperienceService _guestExperienceService;

    public GuestExperienceController(
        IGuestExperienceService guestExperienceService)
    {
        _guestExperienceService = guestExperienceService;
    }

    // Public endpoints for guests (no authorization required)

    /// <summary>
    /// Validate PIN and create guest session
    /// </summary>
    /// <param name="request">PIN validation request containing QR code data and PIN</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>PIN validation result with session information</returns>
    [HttpPost("validate-pin")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PinValidationResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(429)] // Rate limited
    public async Task<ActionResult<PinValidationResponse>> ValidatePIN(
        [FromBody] PinValidationRequest request,
        CancellationToken cancellationToken = default)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await _guestExperienceService.ValidatePINAsync(
            request.QRCodeData,
            request.PinCode,
            ipAddress,
            cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Validate the current guest session (JWT-based)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Guest session information if valid</returns>
    [HttpGet("session")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(GuestLoginSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GuestLoginSessionResponse>> ValidateSession(
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.ValidateSessionAsync(cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Extend the current guest session (JWT-based)
    /// </summary>
    /// <param name="additionalMinutes">Additional minutes to extend (default 30)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated session information</returns>
    [HttpPost("session/extend")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(GuestLoginSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GuestLoginSessionResponse>> ExtendSession(
        [FromQuery] int additionalMinutes = 30,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.ExtendSessionAsync(additionalMinutes, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Change PIN for current session (JWT-based)
    /// </summary>
    /// <param name="request">Change PIN request with new PIN</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated PIN information</returns>
    [HttpPut("session/change-pin")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(GuestPINResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GuestPINResponse>> ChangePIN(
        [FromBody] ChangePinRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.ChangePINAsync(request.NewPin, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Reset PIN by guest (for mandatory PIN reset flow) (JWT-based)
    /// </summary>
    /// <param name="request">PIN reset request with new PIN</param>
    /// <param name="userAgent">User-Agent string of the guest's device</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated PIN information</returns>
    [HttpPost("session/reset-pin")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(GuestPINResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GuestPINResponse>> ResetPinByGuest(
        [FromBody] ResetPinByGuestRequest request,
        [FromHeader(Name = "User-Agent")] string userAgent,
        CancellationToken cancellationToken = default)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _guestExperienceService.ResetPinByGuestAsync(request.NewPin, ipAddress, userAgent, cancellationToken);
        return result.ToActionResult();
    }

    // Service Request Management (Guest-facing endpoints)

    /// <summary>
    /// Create a new service request (food, spa, housekeeping, etc.)
    /// </summary>
    /// <param name="request">Service request details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created service request information</returns>
    [HttpPost("service-requests")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(ServiceRequestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ServiceRequestResponse>> CreateServiceRequest(
        [FromBody] CreateServiceRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.CreateServiceRequestAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetServiceRequest), new { serviceRequestId = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific service request by ID
    /// </summary>
    /// <param name="serviceRequestId">Service request ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Service request information</returns>
    [HttpGet("service-requests/{serviceRequestId}")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(ServiceRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ServiceRequestResponse>> GetServiceRequest(
        [FromRoute] Guid serviceRequestId,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.GetServiceRequestAsync(serviceRequestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get all service requests for the current guest (JWT-based)
    /// </summary>
    /// <param name="status">Optional status filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of service requests</returns>
    [HttpGet("service-requests")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(typeof(List<ServiceRequestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<ServiceRequestResponse>>> GetServiceRequests(
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        // Get guest ID from JWT (ICurrentUserContext.UserId contains GuestId for guests)
        // The service will use ICurrentUserContext to get the guest ID
        var statusEnum = !string.IsNullOrEmpty(status) && Enum.TryParse<ServiceRequestStatus>(status, true, out var parsedStatus)
            ? parsedStatus
            : (ServiceRequestStatus?)null;

        // Pass null for guestId - service will use ICurrentUserContext.UserId
        var result = await _guestExperienceService.GetServiceRequestsAsync(null, statusEnum, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Submit feedback for a completed service request
    /// </summary>
    /// <param name="serviceRequestId">Service request ID</param>
    /// <param name="request">Feedback details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("service-requests/{serviceRequestId}/feedback")]
    [Authorize(Policy = "GuestServices")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> SubmitServiceRequestFeedback(
        Guid serviceRequestId,
        [FromBody] SubmitServiceRequestFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.SubmitServiceRequestFeedbackAsync(serviceRequestId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get the hotel and room information for the current guest session
    /// </summary>
    /// <param name="request">QR code data request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Hotel and room information</returns>
    [HttpPost("hotel-and-room")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(HotelAndRoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HotelAndRoomResponse>> GetHotelAndRoom(
        [FromBody] QRCodeDataRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.GetHotelAndRoomAsync(request.QRCodeData, cancellationToken);
        return result.ToActionResult();
    }
}
