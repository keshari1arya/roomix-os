using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Housekeeping.Abstractions;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Housekeeping.Mappers;
using RoomixOS.Application.Housekeeping.Requests;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Domain.Housekeeping.Entities;
using RoomixOS.Domain.Housekeeping.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Housekeeping.Services;

/// <summary>
/// Service for housekeeping operations (cleaning and amenity requests)
/// </summary>
public sealed class HousekeepingService : IHousekeepingService
{
    private readonly IHousekeepingReadDbContext _readContext;
    private readonly IHousekeepingWriteDbContext _writeContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IHotelsReadDbContext _hotelsReadContext;
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IRoleHierarchyService _roleHierarchyService;
    private readonly IStatusTransitionService _statusTransitionService;
    private readonly ILogger<HousekeepingService> _logger;

    public HousekeepingService(
        IHousekeepingReadDbContext readContext,
        IHousekeepingWriteDbContext writeContext,
        ICurrentUserContext currentUserContext,
        ISubscriptionService subscriptionService,
        IHotelsReadDbContext hotelsReadContext,
        IAuthReadDbContext authReadContext,
        IRoleHierarchyService roleHierarchyService,
        IStatusTransitionService statusTransitionService,
        ILogger<HousekeepingService> logger)
    {
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _writeContext = writeContext ?? throw new ArgumentNullException(nameof(writeContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _subscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));
        _hotelsReadContext = hotelsReadContext ?? throw new ArgumentNullException(nameof(hotelsReadContext));
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _roleHierarchyService = roleHierarchyService ?? throw new ArgumentNullException(nameof(roleHierarchyService));
        _statusTransitionService = statusTransitionService ?? throw new ArgumentNullException(nameof(statusTransitionService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // ==================== Unified Request Operations ====================

    public async Task<Result<HousekeepingRequestDetailsResponse>> CreateRequestAsync(
        Guid hotelId,
        CreateHousekeepingRequestRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Creating unified housekeeping request for hotel {HotelId}, room {RoomId}, type {RequestType}",
            hotelId, request.RoomId, request.RequestType);

        var featureCheck = await EnsureHousekeepingFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<HousekeepingRequestDetailsResponse>.Forbidden(featureCheck.Error ?? "Access forbidden");
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        // Map request to entity using mapper
        var housekeepingRequest = request.ToEntity(hotelId, tenantId, userId);
        _writeContext.HousekeepingRequests.Add(housekeepingRequest);

        // Create type-specific entities
        if (request.RequestType == RequestType.Cleaning && request.Cleaning != null)
        {
            var cleaningTaskEntity = request.Cleaning.ToEntity(
                housekeepingRequest.Id,
                request.RoomId,
                tenantId,
                userId);
            _writeContext.CleaningTasks.Add(cleaningTaskEntity);
        }
        else if (request.RequestType == RequestType.Amenity && request.Amenity != null)
        {
            var amenityRequestEntity = request.Amenity.ToEntity(
                housekeepingRequest.Id,
                request.RoomId,
                tenantId,
                userId);
            _writeContext.AmenityRequests.Add(amenityRequestEntity);
        }
        await _writeContext.SaveChangesAsync(ct);

        // Log initial status (Pending) - no previous status
        var logResult = await _statusTransitionService.LogStatusTransitionAsync(
            housekeepingRequest.Id,
            null, // No previous status for initial creation
            RequestStatus.Pending,
            userId,
            "Request created",
            ct);

        if (!logResult.IsSuccess)
        {
            _logger.LogWarning("Failed to log initial status transition: {Error}", logResult.Error);
        }

        // Load related entities for response
        CleaningTask? cleaningTask = null;
        AmenityRequest? amenityRequest = null;

        if (request.RequestType == RequestType.Cleaning)
        {
            cleaningTask = await _writeContext.CleaningTasks
                .FirstOrDefaultAsync(ct => ct.HousekeepingRequestId == housekeepingRequest.Id, ct);
        }
        else if (request.RequestType == RequestType.Amenity)
        {
            amenityRequest = await _writeContext.AmenityRequests
                .FirstOrDefaultAsync(ar => ar.HousekeepingRequestId == housekeepingRequest.Id, ct);
        }

        var response = housekeepingRequest.ToDetailsDto(cleaningTask, amenityRequest);
        return Result<HousekeepingRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<HousekeepingRequestDetailsResponse>> GetRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting housekeeping request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _readContext.HousekeepingRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result<HousekeepingRequestDetailsResponse>.NotFound($"Housekeeping request {requestId} not found");
        }

        // If guest, validate ownership
        if (_currentUserContext.HasRole("Guest"))
        {
            if (request.RequestedBy != _currentUserContext.UserId)
            {
                return Result<HousekeepingRequestDetailsResponse>.Forbidden("You don't have access to this request");
            }
        }

        // Load related entities
        CleaningTask? cleaningTask = null;
        AmenityRequest? amenityRequest = null;

        if (request.RequestType == RequestType.Cleaning)
        {
            cleaningTask = await _readContext.CleaningTasks
                .FirstOrDefaultAsync(ct => ct.HousekeepingRequestId == requestId, ct);
        }
        else if (request.RequestType == RequestType.Amenity)
        {
            amenityRequest = await _readContext.AmenityRequests
                .FirstOrDefaultAsync(ar => ar.HousekeepingRequestId == requestId, ct);
        }

        var roomForDetails = await _hotelsReadContext.Rooms
            .FirstOrDefaultAsync(x => x.Id == request.RoomId && x.HotelId == hotelId, ct);
        var assigned = request.AssignedToUserId.HasValue
            ? await _authReadContext.Users
                .Where(u => u.Id == request.AssignedToUserId.Value)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
            : null;
        var response = request.ToDetailsDto(
            roomForDetails?.Number,
            assigned?.FirstName,
            assigned?.LastName,
            cleaningTask,
            amenityRequest);
        return Result<HousekeepingRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<HousekeepingRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        RequestStatus newStatus,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Updating housekeeping request {RequestId} status to {NewStatus}", requestId, newStatus);

        var request = await _writeContext.HousekeepingRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result<HousekeepingRequestDetailsResponse>.NotFound($"Housekeeping request {requestId} not found");
        }

        var previousStatus = request.Status;

        // Log status transition before updating
        var logResult = await _statusTransitionService.LogStatusTransitionAsync(
            requestId,
            previousStatus,
            newStatus,
            _currentUserContext.UserId,
            null,
            ct);

        if (!logResult.IsSuccess)
        {
            _logger.LogWarning("Failed to log status transition: {Error}", logResult.Error);
            // Continue with status update even if logging fails
        }

        request.Status = newStatus;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        if (newStatus == RequestStatus.Completed)
        {
            request.CompletedAtUtc = DateTime.UtcNow;
        }

        await _writeContext.SaveChangesAsync(ct);

        // Load related entities for response
        CleaningTask? cleaningTask = null;
        AmenityRequest? amenityRequest = null;

        if (request.RequestType == RequestType.Cleaning)
        {
            cleaningTask = await _readContext.CleaningTasks
                .FirstOrDefaultAsync(ct => ct.HousekeepingRequestId == requestId, ct);
        }
        else if (request.RequestType == RequestType.Amenity)
        {
            amenityRequest = await _readContext.AmenityRequests
                .FirstOrDefaultAsync(ar => ar.HousekeepingRequestId == requestId, ct);
        }

        var roomForDetails = await _hotelsReadContext.Rooms
            .FirstOrDefaultAsync(x => x.Id == request.RoomId && x.HotelId == hotelId, ct);
        var assigned = request.AssignedToUserId.HasValue
            ? await _authReadContext.Users
                .Where(u => u.Id == request.AssignedToUserId.Value)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
            : null;
        var response = request.ToDetailsDto(
            roomForDetails?.Number,
            assigned?.FirstName,
            assigned?.LastName,
            cleaningTask,
            amenityRequest);
        return Result<HousekeepingRequestDetailsResponse>.Success(response);
    }

    // ==================== Legacy Type-Specific Operations (to be deprecated) ====================

    private async Task<Result<bool>> EnsureHousekeepingFeatureAsync(CancellationToken ct)
    {
        var hasFeature = await _subscriptionService.HasFeatureAsync(_currentUserContext.TenantId, FeatureType.HousekeepingServices, ct);
        if (!hasFeature.IsSuccess || !hasFeature.Value)
        {
            return Result<bool>.Forbidden("Housekeeping services not available in your subscription plan");
        }
        return Result<bool>.Success(true);
    }

    public async Task<Result<CleaningRequestResponse>> CreateCleaningRequestAsync(
        Guid hotelId,
        CreateCleaningRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Creating cleaning request for room {RoomId} in hotel {HotelId}", request.RoomId, hotelId);

        var featureCheck = await EnsureHousekeepingFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<CleaningRequestResponse>.Failure(featureCheck.Error!, featureCheck.ErrorCode);
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        // Create base housekeeping request
        var housekeepingRequest = new HousekeepingRequest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = request.RoomId,
            RequestedBy = userId,
            RequestType = RequestType.Cleaning,
            Priority = request.Priority,
            UrgencyLevel = UrgencyLevel.NextDay, // Default for cleaning
            Status = RequestStatus.Pending,
            RequestedUtc = DateTime.UtcNow,
            ScheduledForUtc = request.ScheduledForUtc,
            Notes = request.Notes,
            IsRecurring = request.IsRecurring,
            RecurrencePattern = request.RecurrencePattern,
            EstimatedDurationMinutes = CalculateCleaningDuration(request.CleaningType),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _writeContext.HousekeepingRequests.Add(housekeepingRequest);

        // Create cleaning task details
        var cleaningTask = new CleaningTask
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HousekeepingRequestId = housekeepingRequest.Id,
            RoomId = request.RoomId,
            CleaningType = request.CleaningType,
            SpecialRequests = request.SpecialRequests,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _writeContext.CleaningTasks.Add(cleaningTask);
        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Created cleaning request {RequestId} for room {RoomId}", housekeepingRequest.Id, request.RoomId);

        var response = housekeepingRequest.ToCleaningDto(cleaningTask);
        return Result<CleaningRequestResponse>.Success(response);
    }

    public async Task<Result<CleaningRequestResponse>> GetCleaningRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting cleaning request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _readContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId && r.RequestType == RequestType.Cleaning, ct);

        if (request == null)
        {
            return Result<CleaningRequestResponse>.NotFound("Cleaning request not found");
        }

        var cleaningTask = await _readContext.CleaningTasks
            .FirstOrDefaultAsync(t => t.HousekeepingRequestId == requestId, ct);

        var response = request.ToCleaningDto(cleaningTask);
        return Result<CleaningRequestResponse>.Success(response);
    }

    public async Task<Result<IEnumerable<CleaningRequestResponse>>> GetCleaningRequestsAsync(
        Guid hotelId,
        RequestStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting cleaning requests for hotel {HotelId}", hotelId);

        var query = _readContext.HousekeepingRequests
            .Where(r => r.HotelId == hotelId && r.RequestType == RequestType.Cleaning);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(r => r.AssignedToUserId == assignedToUserId.Value);
        }

        var requests = await query
            .OrderByDescending(r => r.RequestedUtc)
            .ToListAsync(ct);

        var cleaningTaskIds = requests.Select(r => r.Id).ToList();
        var cleaningTasks = await _readContext.CleaningTasks
            .Where(t => cleaningTaskIds.Contains(t.HousekeepingRequestId))
            .ToListAsync(ct);

        var tasksDict = cleaningTasks.ToDictionary(t => t.HousekeepingRequestId);

        var responses = requests.Select(r => r.ToCleaningDto(tasksDict.GetValueOrDefault(r.Id))).ToList();
        return Result<IEnumerable<CleaningRequestResponse>>.Success(responses);
    }

    public async Task<Result<CleaningRequestResponse>> UpdateCleaningRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        RequestStatus newStatus,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Updating cleaning request {RequestId} status to {NewStatus}", requestId, newStatus);

        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId && r.RequestType == RequestType.Cleaning, ct);

        if (request == null)
        {
            return Result<CleaningRequestResponse>.NotFound("Cleaning request not found");
        }

        request.Status = newStatus;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        if (newStatus == RequestStatus.Completed)
        {
            request.CompletedAtUtc = DateTime.UtcNow;
        }

        await _writeContext.SaveChangesAsync(ct);

        var cleaningTask = await _readContext.CleaningTasks
            .FirstOrDefaultAsync(t => t.HousekeepingRequestId == requestId, ct);

        var response = request.ToCleaningDto(cleaningTask);
        return Result<CleaningRequestResponse>.Success(response);
    }

    public async Task<Result<AmenityRequestResponse>> CreateAmenityRequestAsync(
        Guid hotelId,
        CreateAmenityRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Creating amenity request for room {RoomId} in hotel {HotelId}", request.RoomId, hotelId);

        var featureCheck = await EnsureHousekeepingFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<AmenityRequestResponse>.Failure(featureCheck.Error!, featureCheck.ErrorCode);
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        // Create base housekeeping request
        var housekeepingRequest = new HousekeepingRequest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = request.RoomId,
            RequestedBy = userId,
            RequestType = RequestType.Amenity,
            Priority = RequestPriority.Normal,
            UrgencyLevel = UrgencyLevel.Within4Hours,
            Status = RequestStatus.Pending,
            RequestedUtc = DateTime.UtcNow,
            Notes = request.Notes,
            EstimatedDurationMinutes = 15, // Standard for amenity delivery
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _writeContext.HousekeepingRequests.Add(housekeepingRequest);

        // Create amenity request details
        var amenityRequest = new AmenityRequest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HousekeepingRequestId = housekeepingRequest.Id,
            RoomId = request.RoomId,
            RequestedItems = request.RequestedItems,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _writeContext.AmenityRequests.Add(amenityRequest);
        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Created amenity request {RequestId} for room {RoomId}", housekeepingRequest.Id, request.RoomId);

        var response = housekeepingRequest.ToAmenityDto(amenityRequest);
        return Result<AmenityRequestResponse>.Success(response);
    }

    public async Task<Result<AmenityRequestResponse>> GetAmenityRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting amenity request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _readContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId && r.RequestType == RequestType.Amenity, ct);

        if (request == null)
        {
            return Result<AmenityRequestResponse>.NotFound("Amenity request not found");
        }

        var amenityRequest = await _readContext.AmenityRequests
            .FirstOrDefaultAsync(a => a.HousekeepingRequestId == requestId, ct);

        var response = request.ToAmenityDto(amenityRequest);
        return Result<AmenityRequestResponse>.Success(response);
    }

    public async Task<Result<IEnumerable<AmenityRequestResponse>>> GetAmenityRequestsAsync(
        Guid hotelId,
        RequestStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting amenity requests for hotel {HotelId}", hotelId);

        var query = _readContext.HousekeepingRequests
            .Where(r => r.HotelId == hotelId && r.RequestType == RequestType.Amenity);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(r => r.AssignedToUserId == assignedToUserId.Value);
        }

        var requests = await query
            .OrderByDescending(r => r.RequestedUtc)
            .ToListAsync(ct);

        var amenityRequestIds = requests.Select(r => r.Id).ToList();
        var amenityRequests = await _readContext.AmenityRequests
            .Where(a => amenityRequestIds.Contains(a.HousekeepingRequestId))
            .ToListAsync(ct);

        var requestsDict = amenityRequests.ToDictionary(a => a.HousekeepingRequestId);

        var responses = requests.Select(r => r.ToAmenityDto(requestsDict.GetValueOrDefault(r.Id))).ToList();
        return Result<IEnumerable<AmenityRequestResponse>>.Success(responses);
    }

    public async Task<Result<AmenityRequestResponse>> MarkAmenityDeliveredAsync(
        Guid hotelId,
        Guid requestId,
        string deliveredItems,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Marking amenity request {RequestId} as delivered", requestId);

        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId && r.RequestType == RequestType.Amenity, ct);

        if (request == null)
        {
            return Result<AmenityRequestResponse>.NotFound("Amenity request not found");
        }

        var amenityRequest = await _writeContext.AmenityRequests
            .FirstOrDefaultAsync(a => a.HousekeepingRequestId == requestId, ct);

        if (amenityRequest == null)
        {
            return Result<AmenityRequestResponse>.NotFound("Amenity request details not found");
        }

        amenityRequest.DeliveredItems = deliveredItems;
        amenityRequest.UpdatedAt = DateTime.UtcNow;
        amenityRequest.UpdatedBy = _currentUserContext.UserId;

        request.Status = RequestStatus.Completed;
        request.CompletedAtUtc = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        await _writeContext.SaveChangesAsync(ct);

        var response = request.ToAmenityDto(amenityRequest);
        return Result<AmenityRequestResponse>.Success(response);
    }

    public async Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to request {RequestId}", staffUserId, requestId);

        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Housekeeping request not found");
        }

        var previousStatus = request.Status;
        var userId = _currentUserContext.UserId;

        request.AssignedToUserId = staffUserId;
        request.AssignedByUserId = userId;
        request.Status = RequestStatus.Assigned;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = userId;

        // Log status transition (Pending -> Assigned)
        var logResult = await _statusTransitionService.LogStatusTransitionAsync(
            requestId,
            previousStatus,
            RequestStatus.Assigned,
            userId,
            $"Assigned to staff member",
            ct);

        if (!logResult.IsSuccess)
        {
            _logger.LogWarning("Failed to log status transition: {Error}", logResult.Error);
        }

        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? completionNotes = null,
        List<string>? deliveredItems = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Completing request {RequestId}", requestId);

        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Housekeeping request not found");
        }

        var previousStatus = request.Status;
        var userId = _currentUserContext.UserId;

        request.Status = RequestStatus.Completed;
        request.CompletedAtUtc = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = userId;

        if (!string.IsNullOrWhiteSpace(completionNotes))
        {
            request.Notes = string.IsNullOrWhiteSpace(request.Notes)
                ? completionNotes
                : $"{request.Notes}\n{completionNotes}";
        }

        // Handle delivered items for amenity requests
        if (deliveredItems != null && deliveredItems.Any() && request.RequestType == RequestType.Amenity)
        {
            var amenityRequest = await _writeContext.AmenityRequests
                .FirstOrDefaultAsync(a => a.HousekeepingRequestId == requestId, ct);

            if (amenityRequest != null)
            {
                amenityRequest.DeliveredItems = string.Join(",", deliveredItems);
                amenityRequest.UpdatedAt = DateTime.UtcNow;
                amenityRequest.UpdatedBy = userId;
            }
        }

        // Log status transition to Completed
        var logResult = await _statusTransitionService.LogStatusTransitionAsync(
            requestId,
            previousStatus,
            RequestStatus.Completed,
            userId,
            completionNotes,
            ct);

        if (!logResult.IsSuccess)
        {
            _logger.LogWarning("Failed to log status transition: {Error}", logResult.Error);
        }

        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<HousekeepingRequestResponse>>> GetPendingRequestsAsync(
        Guid hotelId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting pending requests for hotel {HotelId}", hotelId);
        var pendingRows = await (from r in _readContext.HousekeepingRequests
                                 join room in _hotelsReadContext.Rooms on new { r.RoomId, r.HotelId } equals new { RoomId = room.Id, room.HotelId }
                                 join u in _authReadContext.Users on r.AssignedToUserId equals u.Id into assigned
                                 from au in assigned.DefaultIfEmpty()
                                 where r.HotelId == hotelId && r.Status == RequestStatus.Pending
                                 orderby r.Priority descending, r.RequestedUtc ascending
                                 select new
                                 {
                                     Request = r,
                                     RoomNumber = room.Number,
                                     AssignedFirst = au != null ? au.FirstName : null,
                                     AssignedLast = au != null ? au.LastName : null
                                 }).ToListAsync(ct);

        var pendingResponses = pendingRows
            .Select(x => x.Request.ToDto(x.RoomNumber, x.AssignedFirst, x.AssignedLast))
            .ToList();

        return Result<IEnumerable<HousekeepingRequestResponse>>.Success(pendingResponses);
    }

    public async Task<Result<IEnumerable<HousekeepingRequestResponse>>> GetAllRequestsAsync(
        Guid hotelId,
        RequestStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting all housekeeping requests for hotel {HotelId}", hotelId);

        var query = _readContext.HousekeepingRequests
            .Where(r => r.HotelId == hotelId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(r => r.AssignedToUserId == assignedToUserId.Value);
        }

        var allRows = await (from r in query
                             join room in _hotelsReadContext.Rooms on new { r.RoomId, r.HotelId } equals new { RoomId = room.Id, room.HotelId }
                             join u in _authReadContext.Users on r.AssignedToUserId equals u.Id into assigned
                             from au in assigned.DefaultIfEmpty()
                             orderby r.RequestedUtc descending
                             select new
                             {
                                 Request = r,
                                 RoomNumber = room.Number,
                                 AssignedFirst = au != null ? au.FirstName : null,
                                 AssignedLast = au != null ? au.LastName : null
                             }).ToListAsync(ct);

        var allResponses = allRows
            .Select(x => x.Request.ToDto(x.RoomNumber, x.AssignedFirst, x.AssignedLast))
            .ToList();

        return Result<IEnumerable<HousekeepingRequestResponse>>.Success(allResponses);
    }

    public async Task<Result<IEnumerable<HousekeepingRequestResponse>>> GetMyRequestsAsync(
        Guid hotelId,
        RequestStatus? status = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting housekeeping requests for current user in hotel {HotelId}", hotelId);

        var userId = _currentUserContext.UserId;

        var query = _readContext.HousekeepingRequests
            .Where(r => r.HotelId == hotelId && r.RequestedBy == userId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var myRows = await (from r in query
                            join room in _hotelsReadContext.Rooms on new { r.RoomId, r.HotelId } equals new { RoomId = room.Id, room.HotelId }
                            join u in _authReadContext.Users on r.AssignedToUserId equals u.Id into assigned
                            from au in assigned.DefaultIfEmpty()
                            orderby r.RequestedUtc descending
                            select new
                            {
                                Request = r,
                                RoomNumber = room.Number,
                                AssignedFirst = au != null ? au.FirstName : null,
                                AssignedLast = au != null ? au.LastName : null
                            }).ToListAsync(ct);

        var myResponses = myRows
            .Select(x => x.Request.ToDto(x.RoomNumber, x.AssignedFirst, x.AssignedLast))
            .ToList();

        return Result<IEnumerable<HousekeepingRequestResponse>>.Success(myResponses);
    }

    public async Task<Result<IEnumerable<AssignableStaffResponse>>> GetAssignableStaffAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        // Validate request exists (scoped to hotel)
        var exists = await _readContext.HousekeepingRequests.AnyAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);
        if (!exists)
        {
            return Result<IEnumerable<AssignableStaffResponse>>.NotFound("Request not found");
        }

        var currentUserId = _currentUserContext.UserId;
        var isManager = _currentUserContext.HasRole(RoleNames.HousekeepingManager);
        var isStaff = _currentUserContext.HasRole(RoleNames.HousekeepingStaff);

        var result = new List<AssignableStaffResponse>();

        // Always include Assign to me
        // Get current user name
        var me = await _authReadContext.Users.Where(u => u.Id == currentUserId)
            .Select(u => new { u.Id, u.FirstName, u.LastName })
            .FirstOrDefaultAsync(ct);

        if (me != null)
        {
            result.Add(new AssignableStaffResponse
            {
                UserId = me.Id,
                FullName = $"{me.FirstName} {me.LastName}",
                IsSelf = true
            });
        }

        // Allow manager and any superior roles (via role hierarchy) to see staff list
        var housekeepingStaffRoleId = await _authReadContext.Roles
            .Where(r => r.Name == RoleNames.HousekeepingStaff)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(ct);

        var canManageStaff = false;
        if (housekeepingStaffRoleId != Guid.Empty)
        {
            var manageResult = await _roleHierarchyService.CanUserManageRoleAsync(currentUserId, housekeepingStaffRoleId, null, ct);
            canManageStaff = manageResult.IsSuccess && manageResult.Value;
        }

        if (isManager || canManageStaff)
        {
            // Avoid GroupBy/Distinct over complex projections - do it in two steps
            var staffUserIds = await _authReadContext.UserRoles
                .Where(ur => ur.Role.Name == RoleNames.HousekeepingStaff)
                .Select(ur => ur.UserId)
                .Distinct()
                .ToListAsync(ct);

            var staffUserRows = await _authReadContext.Users
                .Where(u => staffUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToListAsync(ct);

            var staffUsers = staffUserRows
                .Select(u => new AssignableStaffResponse
                {
                    UserId = u.Id,
                    FullName = u.FullName,
                    IsSelf = u.Id == currentUserId
                })
                .ToList();

            // Exclude current user from the list (we already added "Assign to me")
            result.AddRange(staffUsers.Where(s => s.UserId != currentUserId));
        }

        return Result<IEnumerable<AssignableStaffResponse>>.Success(result);
    }

    public async Task<Result> CancelRequestForGuestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Canceling request {RequestId} for guest", requestId);

        var userId = _currentUserContext.UserId;

        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Housekeeping request not found");
        }

        // Check ownership
        if (request.RequestedBy != userId)
        {
            return Result.Forbidden("You don't have access to cancel this request");
        }

        if (request.Status != RequestStatus.Pending)
        {
            return Result.BadRequest("Only pending requests can be canceled");
        }

        request.Status = RequestStatus.Cancelled;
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
        _logger.LogInformation("Submitting feedback for request {RequestId}", requestId);

        var userId = _currentUserContext.UserId;

        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);

        if (request == null)
        {
            return Result.NotFound("Housekeeping request not found");
        }

        // Check ownership
        if (request.RequestedBy != userId)
        {
            return Result.Forbidden("You don't have access to this request");
        }

        if (request.Status != RequestStatus.Completed)
        {
            return Result.BadRequest("Feedback can only be submitted for completed requests");
        }

        // Store rating in structured fields (not in Notes)
        request.Rating = rating;
        request.FeedbackComments = comments;
        request.RatedAtUtc = DateTime.UtcNow;
        request.RatedByUserId = userId;

        // Also append to Notes for backward compatibility (optional)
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

    private static int CalculateCleaningDuration(CleaningType cleaningType)
    {
        return cleaningType switch
        {
            CleaningType.Standard => 30,
            CleaningType.Deep => 60,
            CleaningType.Turn => 20,
            CleaningType.Checkout => 45,
            _ => 30
        };
    }
}

