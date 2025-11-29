using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Maintenance.Abstractions;
using RoomixOS.Application.Maintenance.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Maintenance.Mappers;
using RoomixOS.Application.Maintenance.Requests;
using RoomixOS.Application.Maintenance.Responses;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Domain.Maintenance.Entities;
using RoomixOS.Domain.Maintenance.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Maintenance.Services;

/// <summary>
/// Service for maintenance operations
/// </summary>
public sealed class MaintenanceService : IMaintenanceService
{
    private readonly IMaintenanceReadDbContext _readContext;
    private readonly IMaintenanceWriteDbContext _writeContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IHotelsReadDbContext _hotelsReadContext;
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IGuestExperienceReadDbContext _guestReadContext;
    private readonly IRoleHierarchyService _roleHierarchyService;
    private readonly ILogger<MaintenanceService> _logger;

    public MaintenanceService(
        IMaintenanceReadDbContext readContext,
        IMaintenanceWriteDbContext writeContext,
        ICurrentUserContext currentUserContext,
        ISubscriptionService subscriptionService,
        IHotelsReadDbContext hotelsReadContext,
        IAuthReadDbContext authReadContext,
        IGuestExperienceReadDbContext guestReadContext,
        IRoleHierarchyService roleHierarchyService,
        ILogger<MaintenanceService> logger)
    {
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _writeContext = writeContext ?? throw new ArgumentNullException(nameof(writeContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _subscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));
        _hotelsReadContext = hotelsReadContext ?? throw new ArgumentNullException(nameof(hotelsReadContext));
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _guestReadContext = guestReadContext ?? throw new ArgumentNullException(nameof(guestReadContext));
        _roleHierarchyService = roleHierarchyService ?? throw new ArgumentNullException(nameof(roleHierarchyService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // ==================== Request Operations ====================

    public async Task<Result<MaintenanceRequestDetailsResponse>> CreateRequestAsync(
        Guid hotelId,
        CreateMaintenanceRequestRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Creating maintenance request for hotel {HotelId}, room {RoomId}, type {RequestType}",
            hotelId, request.RoomId, request.RequestType);

        var featureCheck = await EnsureMaintenanceFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<MaintenanceRequestDetailsResponse>.Forbidden(featureCheck.Error ?? "Access forbidden");
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;
        var isGuest = _currentUserContext.HasRole("Guest");
        var isManager = _currentUserContext.HasRole(RoleNames.MaintenanceManager);

        // Validate RoomId based on user role
        if (isGuest)
        {
            // For guests: RoomId is required and must match their current session
            if (!request.RoomId.HasValue)
            {
                return Result<MaintenanceRequestDetailsResponse>.BadRequest("Room ID is required for guest requests");
            }

            // Validate guest session and room
            // Note: IsActive is a computed property, so we need to check the underlying conditions
            var now = DateTime.UtcNow;
            var session = await _guestReadContext.GuestLoginSessions
                .FirstOrDefaultAsync(s => s.GuestId == userId 
                    && s.HotelId == hotelId 
                    && s.Status == SessionStatus.Active
                    && !s.IsTerminated
                    && s.ExpiresAt > now, ct);

            if (session == null)
            {
                return Result<MaintenanceRequestDetailsResponse>.Unauthorized("Active guest session not found");
            }

            if (session.RoomId != request.RoomId.Value)
            {
                return Result<MaintenanceRequestDetailsResponse>.Forbidden("Room ID must match your assigned room");
            }

            // LocationDescription should be null for guests
            if (!string.IsNullOrEmpty(request.LocationDescription))
            {
                return Result<MaintenanceRequestDetailsResponse>.BadRequest("Location description should not be provided for room requests");
            }
        }
        else
        {
            // For managers/staff: RoomId is optional, but if null, LocationDescription is required
            if (!request.RoomId.HasValue && string.IsNullOrEmpty(request.LocationDescription))
            {
                return Result<MaintenanceRequestDetailsResponse>.BadRequest("Either Room ID or Location Description is required");
            }

            // If RoomId is provided, LocationDescription should be null
            if (request.RoomId.HasValue && !string.IsNullOrEmpty(request.LocationDescription))
            {
                return Result<MaintenanceRequestDetailsResponse>.BadRequest("Location description should not be provided when Room ID is provided");
            }

            // Check if user can create requests: either MaintenanceManager or any superior role (via role hierarchy)
            var canCreateRequest = isManager;
            
            if (!canCreateRequest)
            {
                // Check if user has a higher role that can manage maintenance staff
                var maintenanceStaffRoleId = await _authReadContext.Roles
                    .Where(r => r.Name == RoleNames.MaintenanceStaff)
                    .Select(r => r.Id)
                    .FirstOrDefaultAsync(ct);

                if (maintenanceStaffRoleId != Guid.Empty)
                {
                    var manageResult = await _roleHierarchyService.CanUserManageRoleAsync(userId, maintenanceStaffRoleId, null, ct);
                    canCreateRequest = manageResult.IsSuccess && manageResult.Value;
                }
            }

            if (!canCreateRequest)
            {
                return Result<MaintenanceRequestDetailsResponse>.Forbidden("Only maintenance managers or users with higher roles can create maintenance requests");
            }
        }

        // Auto-set priority for safety issues
        if (request.RequestType == MaintenanceRequestType.SafetyIssue)
        {
            request.Priority = MaintenancePriority.Critical;
            request.Urgency = MaintenanceUrgency.Immediate;
        }

        // Map request to entity
        var maintenanceRequest = request.ToEntity(hotelId, tenantId, userId);
        _writeContext.MaintenanceRequests.Add(maintenanceRequest);
        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Created maintenance request {RequestId} for hotel {HotelId}", maintenanceRequest.Id, hotelId);

        // Load related data for response
        var roomForDetails = request.RoomId.HasValue
            ? await _hotelsReadContext.Rooms
                .FirstOrDefaultAsync(x => x.Id == request.RoomId.Value && x.HotelId == hotelId, ct)
            : null;

        var response = maintenanceRequest.ToDetailsDto(roomForDetails?.Number);
        return Result<MaintenanceRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<MaintenanceRequestDetailsResponse>> GetRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting maintenance request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _readContext.MaintenanceRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result<MaintenanceRequestDetailsResponse>.NotFound($"Maintenance request {requestId} not found");
        }

        // If guest, validate ownership
        if (_currentUserContext.HasRole("Guest"))
        {
            if (request.RequestedBy != _currentUserContext.UserId)
            {
                return Result<MaintenanceRequestDetailsResponse>.Forbidden("You don't have access to this request");
            }
        }

        // Load related data
        string? roomNumber = null;
        if (request.RoomId.HasValue)
        {
            var room = await _hotelsReadContext.Rooms
                .FirstOrDefaultAsync(r => r.Id == request.RoomId.Value && r.HotelId == hotelId, ct);
            roomNumber = room?.Number;
        }

        (string? FirstName, string? LastName)? assigned = null;
        if (request.AssignedToUserId.HasValue)
        {
            var assignedTuple = await _authReadContext.Users
                .Where(u => u.Id == request.AssignedToUserId.Value)
                .Select(u => new ValueTuple<string?, string?>(u.FirstName, u.LastName))
                .FirstOrDefaultAsync(ct);
            if (assignedTuple.Item1 != null || assignedTuple.Item2 != null)
            {
                assigned = (assignedTuple.Item1, assignedTuple.Item2);
            }
        }

        var response = request.ToDetailsDto(roomNumber, assigned?.FirstName, assigned?.LastName);
        return Result<MaintenanceRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<MaintenanceRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        MaintenanceStatus newStatus,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Updating maintenance request {RequestId} status to {NewStatus}", requestId, newStatus);

        var request = await _writeContext.MaintenanceRequests
            .FirstOrDefaultAsync(r => r.HotelId == hotelId && r.Id == requestId, ct);

        if (request == null)
        {
            return Result<MaintenanceRequestDetailsResponse>.NotFound($"Maintenance request {requestId} not found");
        }

        // Validate status transition
        var oldStatus = request.Status;
        if (!IsValidStatusTransition(oldStatus, newStatus))
        {
            return Result<MaintenanceRequestDetailsResponse>.BadRequest($"Invalid status transition from {oldStatus} to {newStatus}");
        }

        // Update status and timestamps
        request.Status = newStatus;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        if (newStatus == MaintenanceStatus.InProgress && oldStatus != MaintenanceStatus.InProgress)
        {
            request.StartedAt = DateTime.UtcNow;
        }

        if (newStatus == MaintenanceStatus.Completed && oldStatus != MaintenanceStatus.Completed)
        {
            request.CompletedAt = DateTime.UtcNow;
        }

        await _writeContext.SaveChangesAsync(ct);

        // Load related data for response
        string? roomNumber = null;
        if (request.RoomId.HasValue)
        {
            var room = await _hotelsReadContext.Rooms
                .FirstOrDefaultAsync(r => r.Id == request.RoomId.Value && r.HotelId == hotelId, ct);
            roomNumber = room?.Number;
        }

        (string? FirstName, string? LastName)? assigned = null;
        if (request.AssignedToUserId.HasValue)
        {
            var assignedTuple = await _authReadContext.Users
                .Where(u => u.Id == request.AssignedToUserId.Value)
                .Select(u => new ValueTuple<string?, string?>(u.FirstName, u.LastName))
                .FirstOrDefaultAsync(ct);
            if (assignedTuple.Item1 != null || assignedTuple.Item2 != null)
            {
                assigned = (assignedTuple.Item1, assignedTuple.Item2);
            }
        }

        var response = request.ToDetailsDto(roomNumber, assigned?.FirstName, assigned?.LastName);
        return Result<MaintenanceRequestDetailsResponse>.Success(response);
    }

    // ==================== Staff Operations ====================

    public async Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to maintenance request {RequestId}", staffUserId, requestId);

        var request = await _writeContext.MaintenanceRequests
            .FirstOrDefaultAsync(r => r.HotelId == hotelId && r.Id == requestId, ct);

        if (request == null)
        {
            return Result.NotFound($"Maintenance request {requestId} not found");
        }

        // Validate staff user exists and has maintenance staff role
        var staffUser = await _authReadContext.Users
            .Where(u => u.Id == staffUserId)
            .FirstOrDefaultAsync(ct);

        if (staffUser == null)
        {
            return Result.NotFound($"Staff user {staffUserId} not found");
        }

        // Check if user has maintenance staff role
        var hasMaintenanceRole = await _authReadContext.UserRoles
            .AnyAsync(ur => ur.UserId == staffUserId &&
                           (ur.Role.Name == RoleNames.MaintenanceStaff || ur.Role.Name == RoleNames.MaintenanceManager), ct);

        if (!hasMaintenanceRole)
        {
            return Result.BadRequest("User does not have maintenance staff role");
        }

        request.AssignedToUserId = staffUserId;
        request.AssignedAt = DateTime.UtcNow;
        request.Status = MaintenanceStatus.Assigned;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Assigned staff {StaffUserId} to maintenance request {RequestId}", staffUserId, requestId);
        return Result.Success();
    }

    public async Task<Result> AcceptRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Staff accepting maintenance request {RequestId}", requestId);

        var request = await _writeContext.MaintenanceRequests
            .FirstOrDefaultAsync(r => r.HotelId == hotelId && r.Id == requestId, ct);

        if (request == null)
        {
            return Result.NotFound($"Maintenance request {requestId} not found");
        }

        // Validate request is pending
        if (request.Status != MaintenanceStatus.Pending)
        {
            return Result.BadRequest($"Request is not pending (current status: {request.Status})");
        }

        var currentUserId = _currentUserContext.UserId;

        // Validate current user has maintenance staff role
        var hasMaintenanceRole = await _authReadContext.UserRoles
            .AnyAsync(ur => ur.UserId == currentUserId &&
                           (ur.Role.Name == RoleNames.MaintenanceStaff || ur.Role.Name == RoleNames.MaintenanceManager), ct);

        if (!hasMaintenanceRole)
        {
            return Result.Forbidden("You must have maintenance staff role to accept requests");
        }

        request.AssignedToUserId = currentUserId;
        request.AssignedAt = DateTime.UtcNow;
        request.Status = MaintenanceStatus.Assigned;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = currentUserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Staff {UserId} accepted maintenance request {RequestId}", currentUserId, requestId);
        return Result.Success();
    }

    public async Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? completionNotes = null,
        string? resolutionDetails = null,
        int? actualDurationMinutes = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Completing maintenance request {RequestId}", requestId);

        var request = await _writeContext.MaintenanceRequests
            .FirstOrDefaultAsync(r => r.HotelId == hotelId && r.Id == requestId, ct);

        if (request == null)
        {
            return Result.NotFound($"Maintenance request {requestId} not found");
        }

        // Validate request is assigned to current user (or user is manager)
        var currentUserId = _currentUserContext.UserId;
        var isManager = _currentUserContext.HasRole(RoleNames.MaintenanceManager);

        if (!isManager && request.AssignedToUserId != currentUserId)
        {
            return Result.Forbidden("You can only complete requests assigned to you");
        }

        request.Status = MaintenanceStatus.Completed;
        request.CompletedAt = DateTime.UtcNow;
        request.CompletionNotes = completionNotes;
        request.ResolutionDetails = resolutionDetails;
        request.ActualDurationMinutes = actualDurationMinutes;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = currentUserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Completed maintenance request {RequestId}", requestId);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<MaintenanceRequestResponse>>> GetPendingRequestsAsync(
        Guid hotelId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting pending maintenance requests for hotel {HotelId}", hotelId);

        var query = _readContext.MaintenanceRequests
            .Where(r => r.HotelId == hotelId && r.Status == MaintenanceStatus.Pending)
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.RequestedAt);

        var requests = await query.ToListAsync(ct);

        var result = await EnrichRequestsWithDetails(requests, hotelId, ct);
        return Result<IEnumerable<MaintenanceRequestResponse>>.Success(result);
    }

    public async Task<Result<IEnumerable<MaintenanceRequestResponse>>> GetAllRequestsAsync(
        Guid hotelId,
        MaintenanceStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting all maintenance requests for hotel {HotelId}", hotelId);

        var query = _readContext.MaintenanceRequests
            .Where(r => r.HotelId == hotelId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (assignedToUserId.HasValue)
        {
            query = query.Where(r => r.AssignedToUserId == assignedToUserId.Value);
        }

        query = query.OrderByDescending(r => r.Priority)
            .ThenByDescending(r => r.RequestedAt);

        var requests = await query.ToListAsync(ct);

        var result = await EnrichRequestsWithDetails(requests, hotelId, ct);
        return Result<IEnumerable<MaintenanceRequestResponse>>.Success(result);
    }

    public async Task<Result<IEnumerable<AssignableMaintenanceStaffResponse>>> GetAssignableStaffAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        // Validate request exists (scoped to hotel)
        var exists = await _readContext.MaintenanceRequests.AnyAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);
        if (!exists)
        {
            return Result<IEnumerable<AssignableMaintenanceStaffResponse>>.NotFound("Request not found");
        }

        var currentUserId = _currentUserContext.UserId;
        var isManager = _currentUserContext.HasRole(RoleNames.MaintenanceManager);

        var result = new List<AssignableMaintenanceStaffResponse>();

        // Always include "Assign to me"
        var me = await _authReadContext.Users.Where(u => u.Id == currentUserId)
            .Select(u => new ValueTuple<Guid, string?, string?>(u.Id, u.FirstName, u.LastName))
            .FirstOrDefaultAsync(ct);

        if (me.Item1 != Guid.Empty)
        {
            result.Add(new AssignableMaintenanceStaffResponse
            {
                UserId = me.Item1,
                FullName = $"{me.Item2 ?? string.Empty} {me.Item3 ?? string.Empty}".Trim(),
                IsSelf = true
            });
        }

        // Allow manager and any superior roles (via role hierarchy) to see staff list
        var maintenanceStaffRoleId = await _authReadContext.Roles
            .Where(r => r.Name == RoleNames.MaintenanceStaff)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(ct);

        var canManageStaff = false;
        if (maintenanceStaffRoleId != Guid.Empty)
        {
            var manageResult = await _roleHierarchyService.CanUserManageRoleAsync(currentUserId, maintenanceStaffRoleId, null, ct);
            canManageStaff = manageResult.IsSuccess && manageResult.Value;
        }

        if (isManager || canManageStaff)
        {
            // Get all maintenance staff
            var staffUserIds = await _authReadContext.UserRoles
                .Where(ur => ur.Role.Name == RoleNames.MaintenanceStaff || ur.Role.Name == RoleNames.MaintenanceManager)
                .Select(ur => ur.UserId)
                .Distinct()
                .ToListAsync(ct);

            var staffUserRows = await _authReadContext.Users
                .Where(u => staffUserIds.Contains(u.Id))
                .Select(u => new ValueTuple<Guid, string?, string?>(u.Id, u.FirstName, u.LastName))
                .ToListAsync(ct);

            var staffUsers = staffUserRows
                .Select(u => new AssignableMaintenanceStaffResponse
                {
                    UserId = u.Item1,
                    FullName = $"{u.Item2 ?? string.Empty} {u.Item3 ?? string.Empty}".Trim(),
                    IsSelf = u.Item1 == currentUserId
                })
                .ToList();

            // Exclude current user from the list (we already added "Assign to me")
            result.AddRange(staffUsers.Where(s => s.UserId != currentUserId));
        }

        return Result<IEnumerable<AssignableMaintenanceStaffResponse>>.Success(result);
    }

    // ==================== Guest Operations ====================

    public async Task<Result<IEnumerable<MaintenanceRequestResponse>>> GetMyRequestsAsync(
        Guid hotelId,
        MaintenanceStatus? status = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting maintenance requests for current user in hotel {HotelId}", hotelId);

        var userId = _currentUserContext.UserId;

        var query = _readContext.MaintenanceRequests
            .Where(r => r.HotelId == hotelId && r.RequestedBy == userId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var myRows = await (from r in query
                            join room in _hotelsReadContext.Rooms on r.RoomId equals room.Id into roomJoin
                            from room in roomJoin.DefaultIfEmpty()
                            join u in _authReadContext.Users on r.AssignedToUserId equals u.Id into assigned
                            from au in assigned.DefaultIfEmpty()
                            orderby r.RequestedAt descending
                            select new
                            {
                                Request = r,
                                RoomNumber = room != null ? room.Number : null,
                                AssignedFirst = au != null ? au.FirstName : null,
                                AssignedLast = au != null ? au.LastName : null
                            }).ToListAsync(ct);

        var myResponses = myRows
            .Select(x => x.Request.ToDto(x.RoomNumber, x.AssignedFirst, x.AssignedLast))
            .ToList();

        return Result<IEnumerable<MaintenanceRequestResponse>>.Success(myResponses);
    }

    public async Task<Result> CancelRequestForGuestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Canceling maintenance request {RequestId} for guest", requestId);

        var request = await _writeContext.MaintenanceRequests
            .FirstOrDefaultAsync(r => r.HotelId == hotelId && r.Id == requestId, ct);

        if (request == null)
        {
            return Result.NotFound($"Maintenance request {requestId} not found");
        }

        // Validate ownership
        if (request.RequestedBy != _currentUserContext.UserId)
        {
            return Result.Forbidden("You can only cancel your own requests");
        }

        // Validate status
        if (request.Status != MaintenanceStatus.Pending)
        {
            return Result.BadRequest($"Cannot cancel request with status {request.Status}");
        }

        request.Status = MaintenanceStatus.Cancelled;
        request.CancellationReason = reason;
        request.CancelledAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Cancelled maintenance request {RequestId}", requestId);
        return Result.Success();
    }

    public async Task<Result> SubmitFeedbackForGuestAsync(
        Guid hotelId,
        Guid requestId,
        int rating,
        string? comments = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Submitting feedback for maintenance request {RequestId}", requestId);

        var request = await _writeContext.MaintenanceRequests
            .FirstOrDefaultAsync(r => r.HotelId == hotelId && r.Id == requestId, ct);

        if (request == null)
        {
            return Result.NotFound($"Maintenance request {requestId} not found");
        }

        // Validate ownership
        if (request.RequestedBy != _currentUserContext.UserId)
        {
            return Result.Forbidden("You can only submit feedback for your own requests");
        }

        // Validate status
        if (request.Status != MaintenanceStatus.Completed)
        {
            return Result.BadRequest("Feedback can only be submitted for completed requests");
        }

        request.SatisfactionRating = rating;
        request.GuestFeedback = comments;
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = _currentUserContext.UserId;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation("Submitted feedback for maintenance request {RequestId}", requestId);
        return Result.Success();
    }

    // ==================== Helper Methods ====================

    private async Task<Result<bool>> EnsureMaintenanceFeatureAsync(CancellationToken ct)
    {
        var hasFeature = await _subscriptionService.HasFeatureAsync(_currentUserContext.TenantId, FeatureType.MaintenanceServices, ct);
        if (!hasFeature.IsSuccess || !hasFeature.Value)
        {
            return Result<bool>.Forbidden("Maintenance services not available in your subscription plan");
        }
        return Result<bool>.Success(true);
    }

    private static bool IsValidStatusTransition(MaintenanceStatus oldStatus, MaintenanceStatus newStatus)
    {
        return oldStatus switch
        {
            MaintenanceStatus.Pending => newStatus == MaintenanceStatus.Assigned || newStatus == MaintenanceStatus.Cancelled || newStatus == MaintenanceStatus.Escalated,
            MaintenanceStatus.Assigned => newStatus == MaintenanceStatus.InProgress || newStatus == MaintenanceStatus.Pending || newStatus == MaintenanceStatus.Escalated,
            MaintenanceStatus.InProgress => newStatus == MaintenanceStatus.Completed || newStatus == MaintenanceStatus.Escalated,
            MaintenanceStatus.Completed => false, // Cannot change from completed
            MaintenanceStatus.Cancelled => false, // Cannot change from cancelled
            MaintenanceStatus.Escalated => newStatus == MaintenanceStatus.Assigned || newStatus == MaintenanceStatus.InProgress,
            _ => false
        };
    }

    private async Task<List<MaintenanceRequestResponse>> EnrichRequestsWithDetails(
        List<MaintenanceRequest> requests,
        Guid hotelId,
        CancellationToken ct)
    {
        var roomIds = requests.Where(r => r.RoomId.HasValue).Select(r => r.RoomId!.Value).Distinct().ToList();
        var assignedUserIds = requests.Where(r => r.AssignedToUserId.HasValue).Select(r => r.AssignedToUserId!.Value).Distinct().ToList();

        Dictionary<Guid, string> roomDict = new();
        Dictionary<Guid, (string? FirstName, string? LastName)> userDict = new();

        if (roomIds.Any())
        {
            var rooms = await _hotelsReadContext.Rooms
                .Where(r => roomIds.Contains(r.Id) && r.HotelId == hotelId)
                .Select(r => new ValueTuple<Guid, string>(r.Id, r.Number))
                .ToListAsync(ct);
            roomDict = rooms.ToDictionary(r => r.Item1, r => r.Item2);
        }

        if (assignedUserIds.Any())
        {
            var assignedUsers = await _authReadContext.Users
                .Where(u => assignedUserIds.Contains(u.Id))
                .Select(u => new ValueTuple<Guid, string?, string?>(u.Id, u.FirstName, u.LastName))
                .ToListAsync(ct);
            userDict = assignedUsers.ToDictionary(
                u => u.Item1,
                u => (u.Item2, u.Item3));
        }

        return requests.Select(r =>
        {
            var roomNumber = r.RoomId.HasValue && roomDict.ContainsKey(r.RoomId.Value) ? roomDict[r.RoomId.Value] : null;
            (string? FirstName, string? LastName)? assigned = r.AssignedToUserId.HasValue && userDict.ContainsKey(r.AssignedToUserId.Value)
                ? userDict[r.AssignedToUserId.Value]
                : null;
            return r.ToDto(roomNumber, assigned?.FirstName, assigned?.LastName);
        }).ToList();
    }
}

