using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Extensions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;

namespace RoomixOS.Application.GuestExperience.Services;

/// <summary>
/// Service for logging and querying PIN reset operations
/// </summary>
public class PinResetLogService : IPinResetLogService
{
    private readonly IGuestExperienceReadDbContext _readDbContext;
    private readonly IGuestExperienceWriteDbContext _writeDbContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<PinResetLogService> _logger;

    public PinResetLogService(
        IGuestExperienceReadDbContext readDbContext,
        IGuestExperienceWriteDbContext writeDbContext,
        ICurrentUserContext currentUserContext,
        ILogger<PinResetLogService> logger)
    {
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    public async Task<Result> LogPinResetAsync(PinResetLogEntry entry, CancellationToken ct = default)
    {
        try
        {
            var tenantId = _currentUserContext.TenantId;
            if (tenantId == Guid.Empty)
            {
                return Result.Failure("Tenant context not available");
            }

            var log = entry.ToEntity(tenantId);
            _writeDbContext.PinResetLogs.Add(log);
            await _writeDbContext.SaveChangesAsync(ct);

            _logger.LogInformation(
                "PIN reset logged. GuestId: {GuestId}, ResetType: {ResetType}, ResetBy: {ResetBy}, Success: {Success}",
                entry.GuestId, entry.ResetType, entry.ResetBy, entry.Success);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log PIN reset for guest {GuestId}", entry.GuestId);
            return Result.Failure("Failed to log PIN reset operation");
        }
    }

    public async Task<Result<PagedPinResetLogResponse>> GetPinResetLogsAsync(
        Guid hotelId,
        GetPinResetLogsRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var tenantId = _currentUserContext.TenantId;
            if (tenantId == Guid.Empty)
            {
                return Result<PagedPinResetLogResponse>.Failure("Tenant context not available");
            }

            var query = _readDbContext.PinResetLogs
                .Where(log => log.TenantId == tenantId && log.HotelId == hotelId);

            // Apply filters
            if (request.GuestId.HasValue)
            {
                query = query.Where(log => log.GuestId == request.GuestId.Value);
            }

            if (request.ResetType.HasValue)
            {
                query = query.Where(log => log.ResetType == request.ResetType.Value);
            }

            if (request.ResetByUserId.HasValue)
            {
                query = query.Where(log => log.ResetByUserId == request.ResetByUserId.Value);
            }

            if (request.DateFrom.HasValue)
            {
                query = query.Where(log => log.ResetAt >= request.DateFrom.Value);
            }

            if (request.DateTo.HasValue)
            {
                query = query.Where(log => log.ResetAt <= request.DateTo.Value);
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync(ct);

            // Apply pagination and ordering
            var logs = await query
                .OrderByDescending(log => log.ResetAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var logResponses = logs.Select(log => log.ToResponse()).ToList();

            return Result<PagedPinResetLogResponse>.Success(new PagedPinResetLogResponse
            {
                Items = logResponses,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get PIN reset logs for hotel {HotelId}", hotelId);
            return Result<PagedPinResetLogResponse>.Failure("Failed to retrieve PIN reset logs");
        }
    }
}

