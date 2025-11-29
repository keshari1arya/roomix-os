using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Infrastructure.Authorization;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Admin controller for managing guest experience
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId}/guest-experience")]
[Authorize]
[Tags("Guest Experience Admin")]
public class GuestExperienceAdminController : ControllerBase
{
    private readonly IGuestExperienceService _guestExperienceService;

    public GuestExperienceAdminController(
        IGuestExperienceService guestExperienceService)
    {
        _guestExperienceService = guestExperienceService;
    }



    // Service Request Management (Admin endpoints)

    /// <summary>
    /// Get all service requests for the hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="guestId">Optional guest ID filter</param>
    /// <param name="status">Optional status filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of service requests</returns>
    [HttpGet("service-requests")]
    [RequirePermission("GuestExperience", "View")]
    [ProducesResponseType(typeof(List<ServiceRequestResponse>), 200)]
    public async Task<ActionResult<List<ServiceRequestResponse>>> GetServiceRequests(
        Guid hotelId,
        [FromQuery] Guid? guestId = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var statusEnum = !string.IsNullOrEmpty(status) && Enum.TryParse<ServiceRequestStatus>(status, true, out var parsedStatus) 
            ? parsedStatus 
            : (ServiceRequestStatus?)null;

        var result = await _guestExperienceService.GetServiceRequestsAsync(guestId, statusEnum, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific service request by ID
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="serviceRequestId">Service request ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Service request information</returns>
    [HttpGet("service-requests/{serviceRequestId}")]
    [RequirePermission("GuestExperience", "View")]
    [ProducesResponseType(typeof(ServiceRequestResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ServiceRequestResponse>> GetServiceRequest(
        Guid hotelId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.GetServiceRequestAsync(serviceRequestId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update a service request (assign staff, change status, add notes, etc.)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="serviceRequestId">Service request ID</param>
    /// <param name="request">Update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated service request information</returns>
    [HttpPut("service-requests/{serviceRequestId}")]
    [RequirePermission("GuestExperience", "Manage")]
    [ProducesResponseType(typeof(ServiceRequestResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ServiceRequestResponse>> UpdateServiceRequest(
        Guid hotelId,
        Guid serviceRequestId,
        [FromBody] UpdateServiceRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.UpdateServiceRequestAsync(serviceRequestId, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get service request statistics for the hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Service request statistics</returns>
    [HttpGet("service-requests/stats")]
    [RequirePermission("GuestExperience", "View")]
    [ProducesResponseType(typeof(ServiceRequestStatsResponse), 200)]
    public async Task<ActionResult<ServiceRequestStatsResponse>> GetServiceRequestStats(
        Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        var result = await _guestExperienceService.GetServiceRequestStatsAsync(hotelId, cancellationToken);
        return result.ToActionResult();
    }

}
