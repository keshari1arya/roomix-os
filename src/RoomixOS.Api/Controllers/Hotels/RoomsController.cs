using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.Infrastructure.Authorization;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Api.Controllers.Hotels;

/// <summary>
/// Controller for Room management operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/rooms")]
[Authorize]
[ValidateHotelOwnership]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(IRoomService roomService, ILogger<RoomsController> logger)
    {
        _roomService = roomService;
        _logger = logger;
    }

    /// <summary>
    /// Get all rooms for a hotel with optional filtering
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of rooms</returns>
    [HttpGet]
    [RequirePermission("Rooms", "View")]
    [ProducesResponseType(typeof(IEnumerable<RoomResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RoomResponse>>> GetRooms(
        [FromRoute] Guid hotelId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting rooms for hotel {HotelId}", hotelId);

        var result = await _roomService.GetRoomsByHotelAsync(hotelId, page, pageSize);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific room by ID
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Room details</returns>
    [HttpGet("{roomId:guid}")]
    [RequirePermission("Rooms", "View")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> GetRoom([FromRoute] Guid hotelId, [FromRoute] Guid roomId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting room {RoomId} for hotel {HotelId}", roomId, hotelId);

        var result = await _roomService.GetRoomAsync(hotelId, roomId);

        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Room creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created room</returns>
    [HttpPost]
    [RequirePermission("Rooms", "Create")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> CreateRoom([FromRoute] Guid hotelId, [FromBody] CreateRoomRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating room {RoomNumber} for hotel {HotelId}", request.RoomNumber, hotelId);

        // Set the hotel ID from the route parameter
        request.HotelId = hotelId;

        var result = await _roomService.CreateRoomAsync(request);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetRoom), new { hotelId, roomId = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="request">Room update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated room</returns>
    [HttpPut("{roomId:guid}")]
    [RequirePermission("Rooms", "Update")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> UpdateRoom([FromRoute] Guid hotelId, [FromRoute] Guid roomId, [FromBody] UpdateRoomRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating room {RoomId} for hotel {HotelId}", roomId, hotelId);

        var result = await _roomService.UpdateRoomAsync(hotelId, roomId, request);

        return result.ToActionResult();
    }

    /// <summary>
    /// Activate a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated room</returns>
    [HttpPost("{roomId:guid}/activate")]
    [RequirePermission("Rooms", "Update")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> ActivateRoom([FromRoute] Guid hotelId, [FromRoute] Guid roomId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Activating room {RoomId} for hotel {HotelId}", roomId, hotelId);

        var result = await _roomService.ActivateRoomAsync(hotelId, roomId);

        return result.ToActionResult();
    }

    /// <summary>
    /// Deactivate a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="reason">Deactivation reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated room</returns>
    [HttpPost("{roomId:guid}/deactivate")]
    [RequirePermission("Rooms", "Update")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> DeactivateRoom([FromRoute] Guid hotelId, [FromRoute] Guid roomId, [FromBody] string reason, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deactivating room {RoomId} for hotel {HotelId} with reason: {Reason}", roomId, hotelId, reason);

        var result = await _roomService.DeactivateRoomAsync(hotelId, roomId, reason);

        return result.ToActionResult();
    }

    /// <summary>
    /// Delete a room (soft delete)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{roomId:guid}")]
    [RequirePermission("Rooms", "Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteRoom([FromRoute] Guid hotelId, [FromRoute] Guid roomId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting room {RoomId} for hotel {HotelId}", roomId, hotelId);

        var result = await _roomService.DeleteRoomAsync(hotelId, roomId);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get rooms by type
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomType">Room type</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of rooms by type</returns>
    [HttpGet("by-type/{roomType:int}")]
    [RequirePermission("Rooms", "View")]
    [ProducesResponseType(typeof(IEnumerable<RoomResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RoomResponse>>> GetRoomsByType([FromRoute] Guid hotelId, [FromRoute] int roomType, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting rooms of type {RoomType} for hotel {HotelId}", roomType, hotelId);

        var result = await _roomService.GetRoomsByTypeAsync(hotelId, roomType);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get available rooms
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of available rooms</returns>
    [HttpGet("available")]
    [RequirePermission("Rooms", "View")]
    [ProducesResponseType(typeof(IEnumerable<RoomResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RoomResponse>>> GetAvailableRooms([FromRoute] Guid hotelId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting available rooms for hotel {HotelId}", hotelId);

        var result = await _roomService.GetAvailableRoomsAsync(hotelId);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get room by room number
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomNumber">Room number</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Room details</returns>
    [HttpGet("by-number/{roomNumber}")]
    [RequirePermission("Rooms", "View")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> GetRoomByNumber([FromRoute] Guid hotelId, [FromRoute] string roomNumber, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting room {RoomNumber} for hotel {HotelId}", roomNumber, hotelId);

        var result = await _roomService.GetRoomByNumberAsync(hotelId, roomNumber);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update room status
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="status">New room status</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated room</returns>
    [HttpPatch("{roomId:guid}/status")]
    [RequirePermission("Rooms", "Update")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> UpdateRoomStatus([FromRoute] Guid hotelId, [FromRoute] Guid roomId, [FromBody] RoomStatus status, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating room {RoomId} status to {Status} for hotel {HotelId}", roomId, status, hotelId);

        var result = await _roomService.UpdateRoomStatusAsync(hotelId, roomId, status);

        return result.ToActionResult();
    }

    /// <summary>
    /// Set room maintenance status
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="request">Maintenance request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated room</returns>
    [HttpPatch("{roomId:guid}/maintenance")]
    [RequirePermission("Rooms", "Update")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> SetRoomMaintenance([FromRoute] Guid hotelId, [FromRoute] Guid roomId, [FromBody] SetMaintenanceRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Setting maintenance for room {RoomId} in hotel {HotelId}", roomId, hotelId);

        var result = await _roomService.SetRoomMaintenanceAsync(hotelId, roomId, request);

        return result.ToActionResult();
    }

    /// <summary>
    /// Record room cleaning
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="request">Cleaning request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated room</returns>
    [HttpPost("{roomId:guid}/cleaning")]
    [RequirePermission("Rooms", "Update")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoomResponse>> RecordRoomCleaning([FromRoute] Guid hotelId, [FromRoute] Guid roomId, [FromBody] RecordCleaningRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Recording cleaning for room {RoomId} in hotel {HotelId}", roomId, hotelId);

        var result = await _roomService.RecordRoomCleaningAsync(hotelId, roomId, request);

        return result.ToActionResult();
    }

    /// <summary>
    /// Bulk create rooms with pattern-based room numbering
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Bulk room creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Bulk creation response with results</returns>
    [HttpPost("bulk")]
    [RequirePermission("Rooms", "Create")]
    [ProducesResponseType(typeof(BulkCreateRoomsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BulkCreateRoomsResponse>> BulkCreateRooms(
        [FromRoute] Guid hotelId,
        [FromBody] BulkCreateRoomsRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Bulk creating rooms for hotel {HotelId}", hotelId);

        var result = await _roomService.BulkCreateRoomsAsync(request, hotelId, cancellationToken);

        return result.ToActionResult();
    }
}
