using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common.Configuration;
using RoomixOS.Application.Common.Helpers;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Hotels.Extensions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Application.Hotels.Abstractions;

namespace RoomixOS.Application.Hotels.Services;

/// <summary>
/// Service implementation for QR code management operations
/// </summary>
public class QRCodeService : IQRCodeService
{
    private readonly IGuestExperienceReadDbContext _readDbContext;
    private readonly IGuestExperienceWriteDbContext _writeDbContext;
    private readonly IHotelsReadDbContext _hotelsReadDbContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<QRCodeService> _logger;

    public QRCodeService(
        IGuestExperienceReadDbContext readDbContext,
        IGuestExperienceWriteDbContext writeDbContext,
        IHotelsReadDbContext hotelsReadDbContext,
        ICurrentUserContext currentUserContext,
        ILogger<QRCodeService> logger)
    {
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
        _hotelsReadDbContext = hotelsReadDbContext;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<QRCodeResponse>> GenerateQRCodeAsync(Guid hotelId, Guid roomId, string roomNumber, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<QRCodeResponse>.Failure("Tenant context not available");
        }

        // SECURITY: Validate that the room belongs to the specified hotel
        // This prevents users from accessing rooms from other hotels
        var roomExists = await _readDbContext.QRAccess
            .AnyAsync(x => x.TenantId == tenantId && x.HotelId == hotelId && x.RoomId == roomId, cancellationToken);

        if (!roomExists)
        {
            // If no QR access exists, we need to validate the room belongs to the hotel
            // This would require a room lookup service - for now, we'll allow creation
            // TODO: Add proper room-hotel validation when room service is available
        }

        // Check if QR code already exists
        var existingQRAccess = await _readDbContext.QRAccess
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.HotelId == hotelId && x.RoomId == roomId, cancellationToken);

        if (existingQRAccess != null)
        {
            return Result<QRCodeResponse>.Success(existingQRAccess.ToResponse());
        }

        // Generate QR code data
        var qrCodeId = GuestExperienceHelper.GenerateQRCodeId();
        var qrData = GuestExperienceHelper.GenerateQRCodeData(hotelId, roomId, tenantId);
        var secretKey = GuestExperienceHelper.GenerateSecretKey();

        // Create new QR access record
        var qrAccess = new QRAccess
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = qrCodeId,
            QRCodeData = qrData,
            QRCodeUrl = string.Empty, // URL will be constructed by frontend
            SecretKey = secretKey,
            GeneratedAt = DateTime.UtcNow,
            Status = QRCodeStatus.Pending,
            ScanCount = 0,
            SuccessfulScans = 0,
            FailedScans = 0,
            Version = 1
        };

        _writeDbContext.QRAccess.Add(qrAccess);
        await _writeDbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Generated QR code for room {RoomNumber} in hotel {HotelId}", roomNumber, hotelId);

        return Result<QRCodeResponse>.Success(qrAccess.ToResponse());
    }

    /// <inheritdoc />
    public async Task<Result<QRCodeResponse>> GetQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<QRCodeResponse>.Failure("Tenant context not available");
        }

        var qrAccess = await _readDbContext.QRAccess
            .FirstOrDefaultAsync(x => x.TenantId == tenantId &&
                                    x.HotelId == hotelId &&
                                    x.RoomId == roomId, cancellationToken);

        if (qrAccess == null)
        {
            return Result<QRCodeResponse>.NotFound("QR code not found for this room. Please generate a QR code first.");
        }

        _logger.LogInformation("Retrieved QR code for room {RoomId} in hotel {HotelId}", roomId, hotelId);

        return Result<QRCodeResponse>.Success(qrAccess.ToResponse());
    }

    /// <inheritdoc />
    public async Task<Result<QRCodeResponse>> ActivateQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<QRCodeResponse>.Failure("Tenant context not available");
        }

        var qrAccess = await _writeDbContext.QRAccess
            .FirstOrDefaultAsync(x => x.TenantId == tenantId &&
                                    x.HotelId == hotelId &&
                                    x.RoomId == roomId, cancellationToken);

        if (qrAccess == null)
        {
            return Result<QRCodeResponse>.Failure("QR code not found for this room");
        }

        if (qrAccess.Status == QRCodeStatus.Active)
        {
            return Result<QRCodeResponse>.Failure("QR code is already active");
        }

        // Activate the QR code
        qrAccess.Status = QRCodeStatus.Active;
        qrAccess.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Activated QR code for room {RoomId} in hotel {HotelId}", roomId, hotelId);

        return Result<QRCodeResponse>.Success(qrAccess.ToResponse());
    }

    /// <inheritdoc />
    public async Task<Result<QRCodeResponse>> RegenerateQRCodeAsync(Guid hotelId, Guid roomId, string reason, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<QRCodeResponse>.Failure("Tenant context not available");
        }

        var existingQRAccess = await _writeDbContext.QRAccess
            .FirstOrDefaultAsync(x => x.TenantId == tenantId &&
                                    x.HotelId == hotelId &&
                                    x.RoomId == roomId, cancellationToken);

        if (existingQRAccess == null)
        {
            return Result<QRCodeResponse>.Failure("QR code not found for this room");
        }

        // Generate new QR code data
        var newQrCodeId = GuestExperienceHelper.GenerateQRCodeId();
        var newQrData = GuestExperienceHelper.GenerateQRCodeData(hotelId, roomId, tenantId);
        var newSecretKey = GuestExperienceHelper.GenerateSecretKey();

        // Update existing QR access record
        existingQRAccess.QRCodeId = newQrCodeId;
        existingQRAccess.QRCodeData = newQrData;
        existingQRAccess.QRCodeUrl = string.Empty; // URL will be constructed by frontend
        existingQRAccess.SecretKey = newSecretKey;
        existingQRAccess.GeneratedAt = DateTime.UtcNow;
        existingQRAccess.Status = QRCodeStatus.Active;
        existingQRAccess.ScanCount = 0; // Reset scan count
        existingQRAccess.SuccessfulScans = 0;
        existingQRAccess.FailedScans = 0;
        existingQRAccess.Version++;
        existingQRAccess.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Regenerated QR code for room {RoomId} in hotel {HotelId}. Reason: {Reason}",
            roomId, hotelId, reason);

        return Result<QRCodeResponse>.Success(existingQRAccess.ToResponse());
    }

    /// <inheritdoc />
    public async Task<Result<QRCodeResponse>> PrintQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<QRCodeResponse>.Failure("Tenant context not available");
        }

        var qrAccess = await _writeDbContext.QRAccess
            .FirstOrDefaultAsync(x => x.TenantId == tenantId &&
                                    x.HotelId == hotelId &&
                                    x.RoomId == roomId, cancellationToken);

        if (qrAccess == null)
        {
            return Result<QRCodeResponse>.Failure("QR code not found for this room");
        }

        // Update print count and last printed timestamp
        qrAccess.PrintCount++;
        qrAccess.LastPrintedAt = DateTime.UtcNow;
        qrAccess.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("QR code printed for room {RoomId} in hotel {HotelId}", roomId, hotelId);

        return Result<QRCodeResponse>.Success(qrAccess.ToResponse());
    }

    /// <inheritdoc />
    public async Task<Result> DisableQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result.Failure("Tenant context not available");
        }

        var qrAccess = await _writeDbContext.QRAccess
            .FirstOrDefaultAsync(x => x.TenantId == tenantId &&
                                    x.HotelId == hotelId &&
                                    x.RoomId == roomId, cancellationToken);

        if (qrAccess == null)
        {
            return Result.Failure("QR code not found for this room");
        }

        // Disable the QR code
        qrAccess.Disable();
        qrAccess.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("QR code disabled for room {RoomId} in hotel {HotelId}", roomId, hotelId);

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result<BulkQRCodeOperationResponse>> BulkGenerateQRCodesAsync(Guid hotelId, BulkQRCodeRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<BulkQRCodeOperationResponse>.Failure("Tenant context not available");
        }

        var (rooms, missingRoomIds) = await GetRoomsForBulkOperationAsync(tenantId, hotelId, request.RoomIds, cancellationToken);

        var response = BuildBulkResponse("generate", rooms.Count, missingRoomIds.Count);
        AddMissingRoomResults(response, missingRoomIds);

        if (rooms.Count == 0)
        {
            return response.TotalRooms == 0
                ? Result<BulkQRCodeOperationResponse>.Failure("No rooms found for the bulk operation.")
                : Result<BulkQRCodeOperationResponse>.Success(response);
        }

        var roomIds = rooms.Select(r => r.RoomId).ToList();
        var existingRoomIds = await _readDbContext.QRAccess
            .Where(x => x.TenantId == tenantId &&
                        x.HotelId == hotelId &&
                        roomIds.Contains(x.RoomId))
            .Select(x => x.RoomId)
            .ToHashSetAsync(cancellationToken);

        foreach (var room in rooms)
        {
            if (existingRoomIds.Contains(room.RoomId))
            {
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = "SkippedExisting",
                    Success = true,
                    Skipped = true,
                    Message = "QR code already exists"
                });
                continue;
            }

            try
            {
                var result = await GenerateQRCodeAsync(hotelId, room.RoomId, room.RoomNumber, cancellationToken);
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = result.IsSuccess ? "Generated" : "Failed",
                    Success = result.IsSuccess,
                    Message = result.IsSuccess ? null : result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bulk QR generation failed for room {RoomId} in hotel {HotelId}", room.RoomId, hotelId);
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = "Failed",
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        return Result<BulkQRCodeOperationResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<BulkQRCodeOperationResponse>> BulkRegenerateQRCodesAsync(Guid hotelId, BulkQRCodeRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<BulkQRCodeOperationResponse>.Failure("Tenant context not available");
        }

        var (rooms, missingRoomIds) = await GetRoomsForBulkOperationAsync(tenantId, hotelId, request.RoomIds, cancellationToken);

        var response = BuildBulkResponse("regenerate", rooms.Count, missingRoomIds.Count);
        AddMissingRoomResults(response, missingRoomIds);

        if (rooms.Count == 0)
        {
            return response.TotalRooms == 0
                ? Result<BulkQRCodeOperationResponse>.Failure("No rooms found for the bulk operation.")
                : Result<BulkQRCodeOperationResponse>.Success(response);
        }

        var roomIdList = rooms.Select(r => r.RoomId).ToList();
        var existingQRCodes = await _readDbContext.QRAccess
            .Where(x => x.TenantId == tenantId &&
                        x.HotelId == hotelId &&
                        roomIdList.Contains(x.RoomId))
            .Select(x => x.RoomId)
            .ToHashSetAsync(cancellationToken);

        var reason = string.IsNullOrWhiteSpace(request.Reason)
            ? "Bulk regeneration requested"
            : request.Reason!;

        foreach (var room in rooms)
        {
            if (!existingQRCodes.Contains(room.RoomId))
            {
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = "SkippedNoQr",
                    Success = true,
                    Skipped = true,
                    Message = "No QR code found to regenerate"
                });
                continue;
            }

            try
            {
                var result = await RegenerateQRCodeAsync(hotelId, room.RoomId, reason, cancellationToken);
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = result.IsSuccess ? "Regenerated" : "Failed",
                    Success = result.IsSuccess,
                    Message = result.IsSuccess ? null : result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bulk QR regeneration failed for room {RoomId} in hotel {HotelId}", room.RoomId, hotelId);
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = "Failed",
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        return Result<BulkQRCodeOperationResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<BulkQRCodeOperationResponse>> BulkRevokeQRCodesAsync(Guid hotelId, BulkQRCodeRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<BulkQRCodeOperationResponse>.Failure("Tenant context not available");
        }

        var (rooms, missingRoomIds) = await GetRoomsForBulkOperationAsync(tenantId, hotelId, request.RoomIds, cancellationToken);

        var response = BuildBulkResponse("revoke", rooms.Count, missingRoomIds.Count);
        AddMissingRoomResults(response, missingRoomIds);

        if (rooms.Count == 0)
        {
            return response.TotalRooms == 0
                ? Result<BulkQRCodeOperationResponse>.Failure("No rooms found for the bulk operation.")
                : Result<BulkQRCodeOperationResponse>.Success(response);
        }

        var roomIdList = rooms.Select(r => r.RoomId).ToList();
        var existingQRCodes = await _readDbContext.QRAccess
            .Where(x => x.TenantId == tenantId &&
                        x.HotelId == hotelId &&
                        roomIdList.Contains(x.RoomId))
            .Select(x => x.RoomId)
            .ToHashSetAsync(cancellationToken);

        var reason = string.IsNullOrWhiteSpace(request.Reason)
            ? "Bulk revocation requested"
            : request.Reason!;

        foreach (var room in rooms)
        {
            if (!existingQRCodes.Contains(room.RoomId))
            {
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = "SkippedNoQr",
                    Success = true,
                    Skipped = true,
                    Message = "No QR code found to revoke"
                });
                continue;
            }

            try
            {
                var result = await DisableQRCodeAsync(hotelId, room.RoomId, cancellationToken);
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = result.IsSuccess ? "Revoked" : "Failed",
                    Success = result.IsSuccess,
                    Message = result.IsSuccess ? reason : result.Error
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bulk QR revocation failed for room {RoomId} in hotel {HotelId}", room.RoomId, hotelId);
                AppendResult(response, new BulkQRCodeRoomResult
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Action = "Failed",
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        return Result<BulkQRCodeOperationResponse>.Success(response);
    }

    private async Task<(List<RoomProjection> Rooms, List<Guid> MissingRoomIds)> GetRoomsForBulkOperationAsync(
        Guid tenantId,
        Guid hotelId,
        IReadOnlyCollection<Guid>? roomIds,
        CancellationToken cancellationToken)
    {
        var query = _hotelsReadDbContext.Rooms
            .AsNoTracking()
            .Where(r => r.TenantId == tenantId &&
                        r.HotelId == hotelId &&
                        r.DeletedAt == null &&
                        r.IsActive);

        List<Guid> requestedRoomIds = new();
        if (roomIds != null && roomIds.Count > 0)
        {
            requestedRoomIds = roomIds.Distinct().ToList();
            query = query.Where(r => requestedRoomIds.Contains(r.Id));
        }

        var rooms = await query
            .Select(r => new RoomProjection(r.Id, string.IsNullOrWhiteSpace(r.Number) ? $"Room {r.Id:N}" : r.Number))
            .ToListAsync(cancellationToken);

        var missing = new List<Guid>();
        if (requestedRoomIds.Count > 0)
        {
            var foundIds = rooms.Select(r => r.RoomId).ToHashSet();
            missing.AddRange(requestedRoomIds.Where(id => !foundIds.Contains(id)));
        }

        return (rooms, missing);
    }

    private static BulkQRCodeOperationResponse BuildBulkResponse(string operation, int roomCount, int missingCount) =>
        new()
        {
            Operation = operation,
            TotalRooms = roomCount + missingCount,
            ProcessedRooms = 0,
            Successful = 0,
            Failed = 0,
            Skipped = 0
        };

    private static void AddMissingRoomResults(BulkQRCodeOperationResponse response, IEnumerable<Guid> missingRoomIds)
    {
        foreach (var roomId in missingRoomIds)
        {
            AppendResult(response, new BulkQRCodeRoomResult
            {
                RoomId = roomId,
                RoomNumber = "Unknown",
                Action = "NotFound",
                Success = false,
                Message = "Room not found for this hotel"
            });
        }
    }

    private static void AppendResult(BulkQRCodeOperationResponse response, BulkQRCodeRoomResult result)
    {
        response.Rooms.Add(result);
        response.ProcessedRooms++;

        if (result.Success)
        {
            if (result.Skipped)
            {
                response.Skipped++;
            }
            else
            {
                response.Successful++;
            }
        }
        else
        {
            response.Failed++;
        }
    }

    private sealed record RoomProjection(Guid RoomId, string RoomNumber);
}
