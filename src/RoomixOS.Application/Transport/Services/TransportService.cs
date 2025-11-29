using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Transport.Abstractions;
using RoomixOS.Application.Transport.DTOs.Admin;
using RoomixOS.Application.Transport.Interfaces;
using RoomixOS.Application.Transport.Mappers;
using RoomixOS.Application.Transport.Requests;
using RoomixOS.Application.Transport.Responses;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Domain.Transport.Entities;
using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Services;

/// <summary>
/// Service for transport operations (airport transfers, local transport, car rental, tours)
/// </summary>
public sealed class TransportService : ITransportService
{
    private readonly ITransportReadDbContext _readContext;
    private readonly ITransportWriteDbContext _writeContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IHotelsReadDbContext _hotelsReadContext;
    private readonly IAuthReadDbContext _authReadContext;
    private readonly ILogger<TransportService> _logger;

    // Fixed pricing per transport type (in MVP, this could come from configuration/database later)
    private static readonly Dictionary<TransportType, decimal> TransportPricing = new()
    {
        { TransportType.AirportTransfer, 50.00m },
        { TransportType.LocalTransportation, 20.00m },
        { TransportType.CarRental, 80.00m },
        { TransportType.TourExcursion, 100.00m }
    };

    public TransportService(
        ITransportReadDbContext readContext,
        ITransportWriteDbContext writeContext,
        ICurrentUserContext currentUserContext,
        ISubscriptionService subscriptionService,
        IHotelsReadDbContext hotelsReadContext,
        IAuthReadDbContext authReadContext,
        ILogger<TransportService> logger)
    {
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _writeContext = writeContext ?? throw new ArgumentNullException(nameof(writeContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _subscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));
        _hotelsReadContext = hotelsReadContext ?? throw new ArgumentNullException(nameof(hotelsReadContext));
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<TransportRequestDetailsResponse>> CreateRequestAsync(
        Guid hotelId,
        CreateTransportRequestRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Creating transport request for hotel {HotelId}, type {TransportType}",
            hotelId, request.TransportType);

        var featureCheck = await EnsureTransportFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<TransportRequestDetailsResponse>.Forbidden(featureCheck.Error ?? "Access forbidden");
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        // Get pricing for this transport type
        var estimatedPrice = TransportPricing.GetValueOrDefault(request.TransportType, 0);

        // Map request to entity using mapper
        var transportRequest = request.ToEntity(hotelId, tenantId, userId, estimatedPrice);
        _writeContext.TransportRequests.Add(transportRequest);

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Created transport request {RequestId} for hotel {HotelId}", transportRequest.Id, hotelId);

        var response = transportRequest.ToDetailsDto();
        return Result<TransportRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<TransportRequestDetailsResponse>> GetRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting transport request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _readContext.TransportRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result<TransportRequestDetailsResponse>.NotFound($"Transport request {requestId} not found");
        }

        // If guest, validate ownership
        if (_currentUserContext.HasRole("Guest"))
        {
            if (request.RequestedBy != _currentUserContext.UserId)
            {
                return Result<TransportRequestDetailsResponse>.Forbidden("You don't have access to this request");
            }
        }

        // Load assigned staff details if available
        var assigned = request.AssignedToDriverId.HasValue
            ? await _authReadContext.Users
                .Where(u => u.Id == request.AssignedToDriverId.Value)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
            : null;

        var response = request.ToDetailsDto(assigned?.FirstName, assigned?.LastName);
        return Result<TransportRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<IEnumerable<TransportRequestResponse>>> GetMyRequestsAsync(
        Guid hotelId,
        TransportStatus? status = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting transport requests for current user in hotel {HotelId}", hotelId);

        var userId = _currentUserContext.UserId;

        var query = _readContext.TransportRequests
            .Where(r => r.HotelId == hotelId && r.RequestedBy == userId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var myRows = await (from r in query
                            join u in _authReadContext.Users on r.AssignedToDriverId equals u.Id into assigned
                            from au in assigned.DefaultIfEmpty()
                            orderby r.RequestedUtc descending
                            select new
                            {
                                Request = r,
                                AssignedToName = au != null ? au.FullName : null
                            }).ToListAsync(ct);

        var myResponses = myRows
            .Select(x => x.Request.ToDto(x.AssignedToName))
            .ToList();

        return Result<IEnumerable<TransportRequestResponse>>.Success(myResponses);
    }

    public async Task<Result<IEnumerable<TransportRequestResponse>>> GetAllRequestsAsync(
        Guid hotelId,
        TransportStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting all transport requests for hotel {HotelId}", hotelId);

        var query = _readContext.TransportRequests
            .Where(r => r.HotelId == hotelId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(r => r.AssignedToDriverId == assignedToUserId.Value);
        }

        var allRows = await (from r in query
                             join u in _authReadContext.Users on r.AssignedToDriverId equals u.Id into assigned
                             from au in assigned.DefaultIfEmpty()
                             orderby r.RequestedUtc descending
                             select new
                             {
                                 Request = r,
                                 AssignedToName = au != null ? au.FullName : null
                             }).ToListAsync(ct);

        var allResponses = allRows
            .Select(x => x.Request.ToDto(x.AssignedToName))
            .ToList();

        return Result<IEnumerable<TransportRequestResponse>>.Success(allResponses);
    }

    public async Task<Result<TransportRequestDetailsResponse>> UpdateStatusAsync(
        Guid hotelId,
        Guid requestId,
        TransportStatus newStatus,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Updating transport request {RequestId} status to {NewStatus}", requestId, newStatus);

        var request = await _writeContext.TransportRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result<TransportRequestDetailsResponse>.NotFound($"Transport request {requestId} not found");
        }

        request.Status = newStatus;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        if (newStatus == TransportStatus.Assigned)
        {
            request.AssignedAtUtc = DateTime.UtcNow;
        }
        else if (newStatus == TransportStatus.Completed)
        {
            request.CompletedAtUtc = DateTime.UtcNow;
        }

        await _writeContext.SaveChangesAsync(ct);

        // Load assigned staff details for response
        var assigned = request.AssignedToDriverId.HasValue
            ? await _authReadContext.Users
                .Where(u => u.Id == request.AssignedToDriverId.Value)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
            : null;

        var response = request.ToDetailsDto(assigned?.FirstName, assigned?.LastName);
        return Result<TransportRequestDetailsResponse>.Success(response);
    }

    public async Task<Result> CancelRequestForGuestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Canceling transport request {RequestId} for guest", requestId);

        var userId = _currentUserContext.UserId;

        var request = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Transport request not found");
        }

        // Check ownership
        if (request.RequestedBy != userId)
        {
            return Result.Forbidden("You don't have access to cancel this request");
        }

        if (request.Status != TransportStatus.Pending)
        {
            return Result.BadRequest("Only pending requests can be canceled");
        }

        request.Status = TransportStatus.Cancelled;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = userId;

        if (!string.IsNullOrWhiteSpace(reason))
        {
            request.Notes = string.IsNullOrWhiteSpace(request.Notes)
                ? $"Cancellation reason: {reason}"
                : $"{request.Notes}\nCancellation reason: {reason}";
        }

        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> SubmitFeedbackForGuestAsync(
        Guid hotelId,
        Guid requestId,
        int rating,
        string? comments = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Submitting feedback for transport request {RequestId}", requestId);

        var userId = _currentUserContext.UserId;

        var request = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Transport request not found");
        }

        // Check ownership
        if (request.RequestedBy != userId)
        {
            return Result.Forbidden("You don't have access to this request");
        }

        if (request.Status != TransportStatus.Completed)
        {
            return Result.BadRequest("Feedback can only be submitted for completed requests");
        }

        var feedbackText = $"Guest Rating: {rating}/5";
        if (!string.IsNullOrWhiteSpace(comments))
        {
            feedbackText += $"\nGuest Comments: {comments}";
        }

        request.Notes = string.IsNullOrWhiteSpace(request.Notes)
            ? feedbackText
            : $"{request.Notes}\n{feedbackText}";

        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = userId;

        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to transport request {RequestId}", staffUserId, requestId);

        var request = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Transport request not found");
        }

        request.AssignedToDriverId = staffUserId;
        request.Status = TransportStatus.Assigned;
        request.AssignedAtUtc = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? completionNotes = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Completing transport request {RequestId}", requestId);

        var request = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Transport request not found");
        }

        request.Status = TransportStatus.Completed;
        request.CompletedAtUtc = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        if (!string.IsNullOrWhiteSpace(completionNotes))
        {
            request.Notes = string.IsNullOrWhiteSpace(request.Notes)
                ? completionNotes
                : $"{request.Notes}\n{completionNotes}";
        }

        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    // ========== ADMIN METHODS ==========

    public async Task<Result<IEnumerable<TransportRequestResponse>>> GetPendingRequestsAsync(
        Guid hotelId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting pending transport requests for hotel {HotelId}", hotelId);

        var featureCheck = await EnsureTransportFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<IEnumerable<TransportRequestResponse>>.Failure(featureCheck.Error!);
        }

        var requests = await _readContext.TransportRequests
            .Where(r => r.HotelId == hotelId && r.Status == TransportStatus.Pending)
            .OrderBy(r => r.PickupDateTime)
            .ToListAsync(ct);

        var response = requests.Select(r => r.ToDto()).ToList();

        return Result<IEnumerable<TransportRequestResponse>>.Success(response);
    }

    public async Task<Result<IEnumerable<AssignableDriverResponse>>> GetAssignableDriversAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting assignable drivers for request {RequestId}", requestId);

        var currentUserId = _currentUserContext.UserId;
        var result = new List<AssignableDriverResponse>();

        // ALWAYS include "Assign to me" option for current user
        var currentUser = await _authReadContext.Users
            .Where(u => u.Id == currentUserId)
            .Select(u => new { u.Id, u.FirstName, u.LastName })
            .FirstOrDefaultAsync(ct);

        if (currentUser != null)
        {
            result.Add(new AssignableDriverResponse
            {
                UserId = currentUser.Id,
                FullName = $"{currentUser.FirstName} {currentUser.LastName}",
                IsSelf = true
            });
        }

        // Get all drivers (users with Driver role)
        var drivers = await _authReadContext.Users
            .Where(u => u.UserRoles.Any(ur => ur.Role.Name == Domain.Auth.Constants.RoleNames.Driver))
            .Where(u => u.Id != currentUserId) // Exclude current user (already added)
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName
            })
            .ToListAsync(ct);

        // Get active assignments count for each driver
        var driverIds = drivers.Select(d => d.Id).ToList();
        var activeAssignmentCounts = await _readContext.TransportRequests
            .Where(r => r.AssignedToDriverId.HasValue && driverIds.Contains(r.AssignedToDriverId.Value))
            .Where(r => r.Status == TransportStatus.Assigned || r.Status == TransportStatus.InProgress)
            .GroupBy(r => r.AssignedToDriverId!.Value)
            .Select(g => new { DriverId = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var assignmentCountDict = activeAssignmentCounts.ToDictionary(a => a.DriverId, a => a.Count);

        result.AddRange(drivers.Select(d => new AssignableDriverResponse
        {
            UserId = d.Id,
            FullName = $"{d.FirstName} {d.LastName}",
            IsSelf = false,
            ActiveAssignmentsCount = assignmentCountDict.GetValueOrDefault(d.Id, 0)
        }));

        return Result<IEnumerable<AssignableDriverResponse>>.Success(result);
    }

    public async Task<Result> AssignDriverAsync(
        Guid hotelId,
        Guid requestId,
        Guid driverUserId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Assigning driver {DriverId} to request {RequestId}", driverUserId, requestId);

        var request = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Transport request not found");
        }

        // Set assignment
        request.AssignedToDriverId = driverUserId;
        request.Status = TransportStatus.Assigned;
        request.AssignedAtUtc = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Successfully assigned driver {DriverId} to request {RequestId}", driverUserId, requestId);

        return Result.Success();
    }

    public async Task<Result> AcceptRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Driver accepting request {RequestId}", requestId);

        var currentUserId = _currentUserContext.UserId;
        var request = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Transport request not found");
        }

        // Driver accepts and goes directly to InProgress
        request.AssignedToDriverId = currentUserId;
        request.Status = TransportStatus.InProgress;
        request.AssignedAtUtc = DateTime.UtcNow;
        request.StartedAtUtc = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = currentUserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Driver {DriverId} accepted and started request {RequestId}", currentUserId, requestId);

        return Result.Success();
    }

    public async Task<Result<TransportRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        Requests.Admin.UpdateTransportStatusRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Updating status for request {RequestId} to {Status}", requestId, request.Status);

        var transportRequest = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (transportRequest == null)
        {
            return Result<TransportRequestDetailsResponse>.NotFound("Transport request not found");
        }

        // Update status
        transportRequest.Status = request.Status;
        transportRequest.UpdatedAt = DateTime.UtcNow;
        transportRequest.UpdatedBy = _currentUserContext.UserId;

        // Update timestamps based on status
        if (request.Status == TransportStatus.InProgress && !transportRequest.StartedAtUtc.HasValue)
        {
            transportRequest.StartedAtUtc = DateTime.UtcNow;
        }
        else if (request.Status == TransportStatus.Completed && !transportRequest.CompletedAtUtc.HasValue)
        {
            transportRequest.CompletedAtUtc = DateTime.UtcNow;
        }

        // Update driver notes
        if (!string.IsNullOrWhiteSpace(request.DriverNotes))
        {
            transportRequest.DriverNotes = string.IsNullOrWhiteSpace(transportRequest.DriverNotes)
                ? request.DriverNotes
                : $"{transportRequest.DriverNotes}\n{request.DriverNotes}";
        }

        // Update vehicle information
        if (!string.IsNullOrWhiteSpace(request.VehicleType))
        {
            transportRequest.VehicleType = request.VehicleType;
        }

        if (!string.IsNullOrWhiteSpace(request.VehicleNumber))
        {
            transportRequest.VehicleNumber = request.VehicleNumber;
        }

        await _writeContext.SaveChangesAsync(ct);

        // Get updated request with driver details
        var updatedRequest = await _readContext.TransportRequests
            .Where(r => r.Id == requestId)
            .Select(r => new
            {
                Request = r,
                DriverFirstName = r.AssignedToDriverId.HasValue
                    ? _authReadContext.Users.Where(u => u.Id == r.AssignedToDriverId).Select(u => u.FirstName).FirstOrDefault()
                    : null,
                DriverLastName = r.AssignedToDriverId.HasValue
                    ? _authReadContext.Users.Where(u => u.Id == r.AssignedToDriverId).Select(u => u.LastName).FirstOrDefault()
                    : null
            })
            .FirstOrDefaultAsync(ct);

        var response = updatedRequest!.Request.ToDetailsDto(
            updatedRequest.DriverFirstName,
            updatedRequest.DriverLastName);

        return Result<TransportRequestDetailsResponse>.Success(response);
    }

    public async Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        Requests.Admin.CompleteTransportRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Completing transport request {RequestId}", requestId);

        var transportRequest = await _writeContext.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (transportRequest == null)
        {
            return Result.NotFound("Transport request not found");
        }

        // Update to completed status
        transportRequest.Status = TransportStatus.Completed;
        transportRequest.CompletedAtUtc = DateTime.UtcNow;
        transportRequest.UpdatedAt = DateTime.UtcNow;
        transportRequest.UpdatedBy = _currentUserContext.UserId;

        // Update actual duration
        if (request.ActualDurationMinutes.HasValue)
        {
            transportRequest.ActualDurationMinutes = request.ActualDurationMinutes.Value;
        }

        // Update actual price (manager only, but we'll let the controller handle authorization)
        if (request.ActualPrice.HasValue)
        {
            transportRequest.ActualPrice = request.ActualPrice.Value;
        }

        // Update driver notes
        if (!string.IsNullOrWhiteSpace(request.DriverNotes))
        {
            transportRequest.DriverNotes = string.IsNullOrWhiteSpace(transportRequest.DriverNotes)
                ? request.DriverNotes
                : $"{transportRequest.DriverNotes}\n{request.DriverNotes}";
        }

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Successfully completed transport request {RequestId}", requestId);

        return Result.Success();
    }

    /// <summary>
    /// Ensures the Transport feature is enabled for the current tenant
    /// </summary>
    private async Task<Result<bool>> EnsureTransportFeatureAsync(CancellationToken ct)
    {
        var hasFeature = await _subscriptionService.HasFeatureAsync(
            _currentUserContext.TenantId,
            FeatureType.TransportServices,
            ct);

        if (!hasFeature.IsSuccess || !hasFeature.Value)
        {
            return Result<bool>.Forbidden("Transport services not available in your subscription plan");
        }

        return Result<bool>.Success(true);
    }
}
