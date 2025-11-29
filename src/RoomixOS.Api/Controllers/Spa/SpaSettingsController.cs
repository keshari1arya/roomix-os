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
/// Admin endpoints to manage Spa module settings for a hotel.
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId}/spa/admin/settings")]
[Authorize(Policy = "SpaServices")]
[Produces("application/json")]
public sealed class SpaSettingsController : ControllerBase
{
    private readonly ISpaCapacityService _capacityService;

    public SpaSettingsController(ISpaCapacityService capacityService)
    {
        _capacityService = capacityService ?? throw new ArgumentNullException(nameof(capacityService));
    }

    /// <summary>
    /// Get all Spa settings for a hotel. Returns defaults if not configured.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>All Spa settings</returns>
    /// <response code="200">Settings retrieved</response>
    [HttpGet]
    [RequirePermission("Spa", "Manage")]
    [ProducesResponseType(typeof(SpaSettingsDto), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<SpaSettingsDto>> GetSpaSettings(Guid hotelId, CancellationToken ct)
    {
        var result = await _capacityService.GetSpaSettingsAsync(hotelId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update Spa settings for a hotel. Only provided fields are updated (partial update).
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="request">Update request with optional fields</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated settings</returns>
    /// <response code="200">Settings updated</response>
    /// <response code="400">Validation failure</response>
    [HttpPut]
    [RequirePermission("Spa", "Manage")]
    [ProducesResponseType(typeof(SpaSettingsDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<SpaSettingsDto>> UpdateSpaSettings(Guid hotelId, [FromBody] UpdateSpaSettingsRequest request, CancellationToken ct)
    {
        var result = await _capacityService.UpdateSpaSettingsAsync(hotelId, request, ct);
        return result.ToActionResult();
    }
}



