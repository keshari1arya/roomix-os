using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Guest-facing Spa APIs for browsing treatments, viewing availability, and managing own appointments.
/// </summary>
[ApiController]
[Route("api/guest/spa")]
[Authorize(Policy = "GuestServices")]
[Produces("application/json")]
public sealed class GuestSpaController : ControllerBase
{
    private readonly ISpaGuestService _guestService;
    private readonly ISpaAppointmentService _appointmentService;

    public GuestSpaController(ISpaGuestService guestService, ISpaAppointmentService appointmentService)
    {
        _guestService = guestService ?? throw new ArgumentNullException(nameof(guestService));
        _appointmentService = appointmentService ?? throw new ArgumentNullException(nameof(appointmentService));
    }

    /// <summary>
    /// Get active spa treatments available to guests for the specified hotel.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of active spa treatments</returns>
    /// <response code="200">Treatments retrieved successfully</response>
    /// <response code="400">Missing or invalid parameters</response>
    [HttpGet("treatments")]
    [RequirePermission("SpaAppointments", "ViewOwn")]
    [ProducesResponseType(typeof(IReadOnlyList<TreatmentResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IReadOnlyList<TreatmentResponse>>> GetTreatments([FromQuery] Guid hotelId, CancellationToken ct)
    {
        var result = await _guestService.GetTreatmentsAsync(hotelId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get available time slots for a given date (therapist-agnostic), respecting capacity.
    /// Slots are generated based on treatment duration if treatmentId is provided, otherwise defaults to 1-hour slots.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="date">Date to check availability (YYYY-MM-DD)</param>
    /// <param name="treatmentId">Optional treatment identifier to generate slots based on treatment duration</param>
    /// <param name="variantId">Optional variant identifier if treatment has multiple duration options</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of available time slots</returns>
    /// <response code="200">Availability returned successfully</response>
    /// <response code="400">Missing or invalid parameters</response>
    [HttpGet("availability")]
    [RequirePermission("SpaAppointments", "ViewOwn")]
    [ProducesResponseType(typeof(IReadOnlyList<TimeSlotResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IReadOnlyList<TimeSlotResponse>>> GetAvailability(
        [FromQuery] Guid hotelId,
        [FromQuery] DateOnly date,
        CancellationToken ct,
        [FromQuery] Guid? treatmentId = null,
        [FromQuery] Guid? variantId = null)
    {
        var result = await _guestService.GetAvailabilityByDateAsync(hotelId, date, treatmentId, variantId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// List the current guest's own spa appointments.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of guest-owned appointments</returns>
    /// <response code="200">Appointments returned successfully</response>
    /// <response code="400">Missing or invalid parameters</response>
    [HttpGet("appointments")]
    [RequirePermission("SpaAppointments", "ViewOwn")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> GetMyAppointments([FromQuery] Guid hotelId, CancellationToken ct)
    {
        var result = await _guestService.GetAppointmentsForCurrentGuestAsync(hotelId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Book a spa appointment for the current guest. Therapist selection is optional.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="request">Booking request</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created appointment</returns>
    /// <response code="201">Appointment created</response>
    /// <response code="400">Missing or invalid parameters</response>
    [HttpPost("appointments")]
    [RequirePermission("SpaAppointments", "Create")]
    [ProducesResponseType(typeof(AppointmentResponse), (int)HttpStatusCode.Created)]
    public async Task<ActionResult<AppointmentResponse>> BookAppointment([FromQuery] Guid hotelId, [FromBody] BookAppointmentRequest request, CancellationToken ct)
    {
        var result = await _guestService.BookAppointmentAsync(hotelId, request, ct);
        if (result.IsSuccess)
        {
            var location = $"{Request?.Path}/{result.Value!.Id}";
            return Created(location, result.Value);
        }
        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing appointment owned by the current guest.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="id">Appointment identifier</param>
    /// <param name="request">Update request</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated appointment</returns>
    /// <response code="200">Appointment updated</response>
    /// <response code="400">Missing or invalid parameters</response>
    /// <response code="404">Appointment not found</response>
    [HttpPut("appointments/{id:guid}")]
    [RequirePermission("SpaAppointments", "UpdateOwn")]
    [ProducesResponseType(typeof(AppointmentResponse), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<AppointmentResponse>> UpdateAppointment([FromQuery] Guid hotelId, [FromRoute] Guid id, [FromBody] UpdateAppointmentRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.UpdateAppointmentAsync(hotelId, id, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Cancel an appointment owned by the current guest.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="id">Appointment identifier</param>
    /// <param name="body">Optional cancellation reason</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Status</returns>
    /// <response code="200">Appointment cancelled</response>
    /// <response code="400">Missing or invalid parameters</response>
    /// <response code="404">Appointment not found</response>
    [HttpPost("appointments/{id:guid}/cancel")]
    [RequirePermission("SpaAppointments", "CancelOwn")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    public async Task<ActionResult> CancelAppointment([FromQuery] Guid hotelId, [FromRoute] Guid id, [FromBody] CancelAppointmentRequest? body, CancellationToken ct)
    {
        var result = await _guestService.CancelAppointmentAsync(hotelId, new CancelAppointmentRequest { AppointmentId = id, Reason = body?.Reason }, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Rate a completed appointment owned by the current guest.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="id">Appointment identifier</param>
    /// <param name="request">Rating and review</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="200">Rating saved</response>
    /// <response code="400">Cannot rate (not completed or already rated)</response>
    /// <response code="404">Hotel or appointment not found</response>
    [HttpPost("appointments/{id:guid}/rate")]
    [RequirePermission("SpaAppointments", "UpdateOwn")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> RateAppointment([FromQuery] Guid hotelId, [FromRoute] Guid id, [FromBody] RateAppointmentRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.RateAppointmentAsync(hotelId, new RateAppointmentRequest { AppointmentId = id, Rating = request.Rating, Review = request.Review }, ct);
        return result.ToActionResult();
    }
}


