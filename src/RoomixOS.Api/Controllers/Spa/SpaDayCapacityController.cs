using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Spa;

/// <summary>
/// Admin endpoints to manage per-day Spa capacity for a hotel.
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId}/spa/admin/day-capacity")]
[Authorize(Policy = "SpaServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class SpaDayCapacityController : ControllerBase
{
    private readonly ISpaCapacityService _capacityService;

    public SpaDayCapacityController(ISpaCapacityService capacityService)
    {
        _capacityService = capacityService ?? throw new ArgumentNullException(nameof(capacityService));
    }

    /// <summary>
    /// Get effective day capacity for a date (0 means closed).
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="date">Date</param>
    /// <param name="ct">Cancellation token</param>
    /// <response code="200">Capacity returned</response>
    [HttpGet]
    [RequirePermission("Spa", "Manage")]
    [ProducesResponseType(typeof(SpaDayCapacityDto), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<SpaDayCapacityDto>> Get(Guid hotelId, [FromQuery] DateOnly date, CancellationToken ct)
    {
        var result = await _capacityService.GetDayCapacityAsync(hotelId, date, ct);
        return result.ToActionResult();
    }

    public sealed record UpsertDayCapacityRequest(DateOnly Date, int? MaxTherapists, bool? IsClosed);

    /// <summary>
    /// Upsert day capacity for a date. Set IsClosed=true to close the spa for that date.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="request">Upsert request</param>
    /// <param name="ct">Cancellation token</param>
    /// <response code="200">Capacity upserted</response>
    [HttpPut]
    [RequirePermission("Spa", "Manage")]
    [ProducesResponseType(typeof(SpaDayCapacityDto), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<SpaDayCapacityDto>> Upsert(Guid hotelId, [FromBody] UpsertDayCapacityRequest request, CancellationToken ct)
    {
        var result = await _capacityService.UpsertDayCapacityAsync(hotelId, request.Date, request.MaxTherapists, request.IsClosed, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Delete day capacity override for a date (falls back to default).
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="date">Date</param>
    /// <param name="ct">Cancellation token</param>
    /// <response code="200">Capacity deleted</response>
    [HttpDelete]
    [RequirePermission("Spa", "Manage")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    public async Task<ActionResult> Delete(Guid hotelId, [FromQuery] DateOnly date, CancellationToken ct)
    {
        var result = await _capacityService.DeleteDayCapacityAsync(hotelId, date, ct);
        return result.ToActionResult();
    }
}


