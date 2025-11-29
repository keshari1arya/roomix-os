using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Common.Extensions;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Hotels.Extensions;
using RoomixOS.Application.Hotels.Helpers;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Services;

/// <summary>
/// Service implementation for Room domain operations
/// </summary>
public class RoomService : IRoomService
{
    private readonly IHotelsReadDbContext _hotelsReadContext;
    private readonly IHotelsWriteDbContext _hotelsWriteContext;
    private readonly IGuestExperienceReadDbContext _guestExperienceReadContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<RoomService> _logger;

    public RoomService(
        IHotelsReadDbContext hotelsReadContext,
        IHotelsWriteDbContext hotelsWriteContext,
        IGuestExperienceReadDbContext guestExperienceReadContext,
        ICurrentUserContext currentUserContext,
        ILogger<RoomService> logger)
    {
        _hotelsReadContext = hotelsReadContext;
        _hotelsWriteContext = hotelsWriteContext;
        _guestExperienceReadContext = guestExperienceReadContext;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    /// <summary>
    /// Enriches a RoomResponse with QR code status if it exists
    /// </summary>
    private async Task<RoomResponse> EnrichWithQRCodeStatusAsync(RoomResponse roomResponse, Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return roomResponse;
        }

        var qrAccess = await _guestExperienceReadContext.QRAccess
            .FirstOrDefaultAsync(qr => qr.TenantId == tenantId &&
                                      qr.HotelId == hotelId &&
                                      qr.RoomId == roomResponse.Id, cancellationToken);

        if (qrAccess != null)
        {
            roomResponse.QRCodeStatus = qrAccess.Status;
            roomResponse.QRCodeGeneratedAt = qrAccess.GeneratedAt;
        }

        return roomResponse;
    }

    /// <summary>
    /// Enriches a list of RoomResponse with QR code statuses
    /// </summary>
    private async Task<List<RoomResponse>> EnrichWithQRCodeStatusAsync(List<RoomResponse> roomResponses, Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty || !roomResponses.Any())
        {
            return roomResponses;
        }

        var roomIds = roomResponses.Select(r => r.Id).ToList();
        var qrCodes = await _guestExperienceReadContext.QRAccess
            .Where(qr => qr.TenantId == tenantId &&
                        qr.HotelId == hotelId &&
                        roomIds.Contains(qr.RoomId))
            .ToListAsync(cancellationToken);

        var qrCodesByRoomId = qrCodes.ToDictionary(qr => qr.RoomId);

        foreach (var roomResponse in roomResponses)
        {
            if (qrCodesByRoomId.TryGetValue(roomResponse.Id, out var qrAccess))
            {
                roomResponse.QRCodeStatus = qrAccess.Status;
                roomResponse.QRCodeGeneratedAt = qrAccess.GeneratedAt;
            }
        }

        return roomResponses;
    }

    public async Task<Result<RoomResponse>> CreateRoomAsync(CreateRoomRequest request)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Creating room {RoomNumber} for tenant {TenantId}, hotel {HotelId}", request.RoomNumber, tenantId, request.HotelId);


        // Check if room number already exists in the hotel
        var existingRoom = await _hotelsReadContext.Rooms
            .FirstOrDefaultAsync(r => r.Number == request.RoomNumber && r.HotelId == request.HotelId && r.TenantId == tenantId);
        if (existingRoom != null)
        {
            return Result<RoomResponse>.Conflict($"Room with number {request.RoomNumber} already exists in hotel {request.HotelId}");
        }

        // Convert request to entity
        var room = request.ToEntity();
        room.TenantId = tenantId;
        room.CreatedAt = DateTime.UtcNow;
        room.UpdatedAt = DateTime.UtcNow;

        _hotelsWriteContext.Rooms.Add(room);
        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} created successfully", room.Id);

        // Load the created room with Hotel navigation for response
        var createdRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == room.Id);

        var response = createdRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, request.HotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<RoomResponse>> UpdateRoomAsync(Guid hotelId, Guid roomId, UpdateRoomRequest request)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Updating room {RoomId} for tenant {TenantId}, hotel {HotelId}", roomId, tenantId, hotelId);


        // Use write context (tracked) for updates
        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            return Result<RoomResponse>.NotFound($"Room {roomId} not found for hotel {hotelId}");
        }

        // Check if room number change conflicts with existing room
        if (room.Number != request.RoomNumber)
        {
            var conflictingRoom = await _hotelsReadContext.Rooms
                .FirstOrDefaultAsync(r => r.Number == request.RoomNumber && r.HotelId == hotelId && r.TenantId == tenantId && r.Id != roomId);
            if (conflictingRoom != null)
            {
                return Result<RoomResponse>.Conflict($"Room with number {request.RoomNumber} already exists in hotel {hotelId}");
            }
        }

        // Update room properties using mapping extension
        room.UpdateFromRequest(request);
        room.UpdatedAt = DateTime.UtcNow;

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} updated successfully", roomId);

        // Load the updated room with Hotel navigation for response
        var updatedRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == roomId);

        var response = updatedRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<RoomResponse>> GetRoomAsync(Guid hotelId, Guid roomId)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Getting room {RoomId} for tenant {TenantId}, hotel {HotelId}", roomId, tenantId, hotelId);


        var room = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);

        if (room == null)
        {
            _logger.LogWarning("Room {RoomId} not found for tenant {TenantId}, hotel {HotelId}", roomId, tenantId, hotelId);
            return Result<RoomResponse>.NotFound($"Room {roomId} not found");
        }

        var response = room.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<List<RoomResponse>>> GetRoomsByHotelAsync(Guid hotelId, int page = 1, int pageSize = 10)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Getting rooms for tenant {TenantId}, hotel {HotelId}", tenantId, hotelId);


        var rooms = await _hotelsReadContext.Rooms
            .Where(r => r.TenantId == tenantId && r.HotelId == hotelId)
            .Include(r => r.Hotel)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        _logger.LogInformation("Found {Count} rooms", rooms.Count);
        var responses = rooms.ToResponse();
        responses = await EnrichWithQRCodeStatusAsync(responses, hotelId);
        return Result<List<RoomResponse>>.Success(responses);
    }

    public async Task<Result> DeleteRoomAsync(Guid hotelId, Guid roomId)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Deleting room {RoomId} for tenant {TenantId}, hotel {HotelId}", roomId, tenantId, hotelId);

        // Fetch via write context so state changes are tracked
        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            _logger.LogWarning("Room {RoomId} not found for tenant {TenantId}, hotel {HotelId}", roomId, tenantId, hotelId);
            return Result.NotFound($"Room {roomId} not found");
        }

        // Soft delete
        room.IsActive = false;
        room.UpdatedAt = DateTime.UtcNow;

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} deleted successfully", roomId);
        return Result.NoContent();
    }

    public async Task<Result<RoomResponse>> ActivateRoomAsync(Guid hotelId, Guid roomId)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Activating room {RoomId} for tenant {TenantId}, hotel {HotelId}", roomId, tenantId, hotelId);

        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            return Result<RoomResponse>.NotFound($"Room {roomId} not found for hotel {hotelId}");
        }

        room.IsActive = true;
        room.UpdatedAt = DateTime.UtcNow;

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} activated successfully", roomId);

        // Load the updated room with Hotel navigation for response
        var updatedRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == roomId);

        var response = updatedRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<RoomResponse>> DeactivateRoomAsync(Guid hotelId, Guid roomId, string reason)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Deactivating room {RoomId} for tenant {TenantId}, hotel {HotelId} with reason: {Reason}", roomId, tenantId, hotelId, reason);

        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            return Result<RoomResponse>.NotFound($"Room {roomId} not found for hotel {hotelId}");
        }

        room.IsActive = false;
        room.UpdatedAt = DateTime.UtcNow;

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} deactivated successfully", roomId);

        // Load the updated room with Hotel navigation for response
        var updatedRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == roomId);

        var response = updatedRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<List<RoomResponse>>> GetRoomsByTypeAsync(Guid hotelId, int roomType)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Getting rooms of type {RoomType} for tenant {TenantId}, hotel {HotelId}", roomType, tenantId, hotelId);


        var rooms = await _hotelsReadContext.Rooms
            .Where(r => r.TenantId == tenantId && r.HotelId == hotelId && (int)r.Type == roomType)
            .Include(r => r.Hotel)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .ToListAsync();

        var responses = rooms.ToResponse();
        responses = await EnrichWithQRCodeStatusAsync(responses, hotelId);
        return Result<List<RoomResponse>>.Success(responses);
    }

    public async Task<Result<List<RoomResponse>>> GetAvailableRoomsAsync(Guid hotelId)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Getting available rooms for tenant {TenantId}, hotel {HotelId}", tenantId, hotelId);


        var rooms = await _hotelsReadContext.Rooms
            .Where(r => r.TenantId == tenantId && r.HotelId == hotelId && r.Status == RoomStatus.Available && r.IsActive)
            .Include(r => r.Hotel)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .ToListAsync();

        var responses = rooms.ToResponse();
        responses = await EnrichWithQRCodeStatusAsync(responses, hotelId);
        return Result<List<RoomResponse>>.Success(responses);
    }

    public async Task<Result<RoomResponse>> GetRoomByNumberAsync(Guid hotelId, string roomNumber)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Getting room {RoomNumber} for tenant {TenantId}, hotel {HotelId}", roomNumber, tenantId, hotelId);


        var room = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstOrDefaultAsync(r => r.Number == roomNumber && r.HotelId == hotelId && r.TenantId == tenantId);

        if (room == null)
        {
            _logger.LogWarning("Room {RoomNumber} not found for tenant {TenantId}, hotel {HotelId}", roomNumber, tenantId, hotelId);
            return Result<RoomResponse>.NotFound($"Room {roomNumber} not found");
        }

        var response = room.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<RoomResponse>> UpdateRoomStatusAsync(Guid hotelId, Guid roomId, RoomStatus status)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Updating room {RoomId} status to {Status} for tenant {TenantId}, hotel {HotelId}", roomId, status, tenantId, hotelId);

        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            return Result<RoomResponse>.NotFound($"Room {roomId} not found for hotel {hotelId}");
        }

        room.Status = status;
        room.UpdatedAt = DateTime.UtcNow;

        // Clear guest info when room becomes available
        if (status == RoomStatus.Available)
        {
            room.GuestPIN = null;
            room.PINExpiresAt = null;
            room.CurrentCheckIn = null;
            room.CurrentCheckOut = null;
        }

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} status updated to {Status}", roomId, status);

        // Load the updated room with Hotel navigation for response
        var updatedRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == roomId);

        var response = updatedRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<RoomResponse>> SetRoomMaintenanceAsync(Guid hotelId, Guid roomId, SetMaintenanceRequest request)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Setting maintenance for room {RoomId} in hotel {HotelId} for tenant {TenantId}", roomId, hotelId, tenantId);

        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            return Result<RoomResponse>.NotFound($"Room {roomId} not found for hotel {hotelId}");
        }

        room.RequiresMaintenanceAttention = request.RequiresMaintenance;
        room.UpdatedAt = DateTime.UtcNow;

        if (request.RequiresMaintenance)
        {
            room.LastMaintenanceAt = DateTime.UtcNow;
        }

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} maintenance status updated to {RequiresMaintenance}", roomId, request.RequiresMaintenance);

        var updatedRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == roomId);

        var response = updatedRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<RoomResponse>> RecordRoomCleaningAsync(Guid hotelId, Guid roomId, RecordCleaningRequest request)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Recording cleaning for room {RoomId} in hotel {HotelId} for tenant {TenantId}", roomId, hotelId, tenantId);

        var room = await _hotelsWriteContext.Rooms
            .FirstOrDefaultAsync(r => r.Id == roomId && r.TenantId == tenantId && r.HotelId == hotelId);
        if (room == null)
        {
            return Result<RoomResponse>.NotFound($"Room {roomId} not found for hotel {hotelId}");
        }

        room.LastCleanedAt = request.CleanedAt ?? DateTime.UtcNow;
        room.UpdatedAt = DateTime.UtcNow;

        await _hotelsWriteContext.SaveChangesAsync();

        _logger.LogInformation("Room {RoomId} cleaning recorded at {CleanedAt}", roomId, room.LastCleanedAt);

        var updatedRoom = await _hotelsReadContext.Rooms
            .Include(r => r.Hotel)
            .FirstAsync(r => r.Id == roomId);

        var response = updatedRoom.ToResponse();
        response = await EnrichWithQRCodeStatusAsync(response, hotelId);
        return Result<RoomResponse>.Success(response);
    }

    public async Task<Result<BulkCreateRoomsResponse>> BulkCreateRoomsAsync(BulkCreateRoomsRequest request, Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<BulkCreateRoomsResponse>.BadRequest("Tenant context not available");
        }

        _logger.LogInformation("Bulk creating rooms for tenant {TenantId}, hotel {HotelId}", tenantId, hotelId);

        // Step 1: Generate room numbers from pattern
        var roomNumbers = RoomNumberPatternGenerator.GenerateRoomNumbers(request.RoomNumberPattern);
        var totalRequested = roomNumbers.Count;

        _logger.LogInformation("Generated {Count} room numbers from pattern", totalRequested);

        // Step 2: Check all room numbers for duplicates upfront (fail fast)
        var existingRooms = await _hotelsReadContext.Rooms
            .Where(r => r.HotelId == hotelId && 
                       r.TenantId == tenantId && 
                       roomNumbers.Contains(r.Number))
            .Select(r => r.Number)
            .ToListAsync(cancellationToken);

        if (existingRooms.Any())
        {
            var duplicateNumbers = string.Join(", ", existingRooms.Take(5));
            var message = existingRooms.Count > 5
                ? $"Room numbers already exist: {duplicateNumbers} and {existingRooms.Count - 5} more"
                : $"Room numbers already exist: {duplicateNumbers}";
            
            _logger.LogWarning("Bulk room creation failed: duplicate room numbers found");
            return Result<BulkCreateRoomsResponse>.Conflict(message);
        }

        // Step 3: Create all rooms in a single transaction (all-or-nothing)
        var response = new BulkCreateRoomsResponse
        {
            TotalRequested = totalRequested,
            Results = new List<BulkCreateRoomResult>()
        };

        // Cast to DbContext to access Database property for transaction
        if (_hotelsWriteContext is not DbContext dbContext)
        {
            return Result<BulkCreateRoomsResponse>.Failure("Database context is not available for transaction");
        }

        using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var rooms = new List<Room>();
            var now = DateTime.UtcNow;

            foreach (var roomNumber in roomNumbers)
            {
                var room = request.CommonProperties.ToEntity(hotelId, roomNumber);
                room.TenantId = tenantId;
                room.CreatedAt = now;
                room.UpdatedAt = now;

                rooms.Add(room);
            }

            await _hotelsWriteContext.Rooms.AddRangeAsync(rooms, cancellationToken);
            await _hotelsWriteContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Successfully created {Count} rooms in bulk operation", rooms.Count);

            // Build success response
            response.Successful = rooms.Count;
            response.Failed = 0;

            foreach (var room in rooms)
            {
                response.Results.Add(new BulkCreateRoomResult
                {
                    RoomNumber = room.Number,
                    Success = true,
                    RoomId = room.Id
                });
            }

            return Result<BulkCreateRoomsResponse>.Success(response);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Bulk room creation failed for hotel {HotelId}", hotelId);
            
            // Build failure response
            response.Successful = 0;
            response.Failed = totalRequested;

            foreach (var roomNumber in roomNumbers)
            {
                response.Results.Add(new BulkCreateRoomResult
                {
                    RoomNumber = roomNumber,
                    Success = false,
                    Error = ex.Message
                });
            }

            return Result<BulkCreateRoomsResponse>.Failure($"Bulk room creation failed: {ex.Message}");
        }
    }

}
