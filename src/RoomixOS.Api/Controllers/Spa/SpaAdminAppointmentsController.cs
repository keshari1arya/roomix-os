using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Spa;

/// <summary>
/// Admin endpoints for managing spa instant bookings and availability
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/spa/admin/appointments")]
[Authorize(Policy = "SpaServices")]
[Produces("application/json")]
public sealed class SpaAdminAppointmentsController : ControllerBase
{
    private readonly ISpaAppointmentService _appointmentService;

    public SpaAdminAppointmentsController(ISpaAppointmentService appointmentService)
    {
        _appointmentService = appointmentService ?? throw new ArgumentNullException(nameof(appointmentService));
    }

    /// <summary>
    /// Get available time slots for instant staff booking
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="treatmentId">Treatment identifier</param>
    /// <param name="date">Booking date (yyyy-MM-dd)</param>
    /// <param name="therapistId">Optional therapist identifier</param>
    /// <param name="variantId">Optional treatment variant identifier</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Collection of available time slots</returns>
    [HttpGet("availability")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<TimeSlotResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TimeSlotResponse>>> GetInstantAvailabilityAsync(
        Guid hotelId,
        [FromQuery] Guid treatmentId,
        [FromQuery] string date,
        [FromQuery] Guid? therapistId,
        [FromQuery] Guid? variantId,
        CancellationToken ct)
    {
        if (!DateOnly.TryParse(date, out var parsedDate))
        {
            return BadRequest("Invalid date format. Expected yyyy-MM-dd.");
        }

        var result = await _appointmentService.GetInstantAvailabilityAsync(
            hotelId,
            treatmentId,
            parsedDate,
            therapistId,
            variantId,
            ct);

        return result.ToActionResult();
    }

    /// <summary>
    /// Create an instant booking from the spa admin dashboard
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="request">Booking request payload</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created appointment</returns>
    [HttpPost("instant")]
    [RequirePermission("Spa", "Create")]
    [ProducesResponseType(typeof(AppointmentResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<AppointmentResponse>> CreateInstantBookingAsync(
        Guid hotelId,
        [FromBody] InstantBookAppointmentRequest request,
        CancellationToken ct)
    {
        var result = await _appointmentService.CreateInstantAppointmentAsync(hotelId, request, ct);
        return result.ToActionResult();
    }
}

