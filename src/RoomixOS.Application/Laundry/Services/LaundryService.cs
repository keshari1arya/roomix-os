using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Laundry.Abstractions;
using RoomixOS.Application.Laundry.Interfaces;
using RoomixOS.Application.Laundry.Mappers;
using RoomixOS.Application.Laundry.Request;
using RoomixOS.Application.Laundry.Response;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Laundry.Entities;
using RoomixOS.Domain.Laundry.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Laundry.Services;

/// <summary>
/// Service for laundry operations
/// </summary>
public sealed class LaundryService : ILaundryService
{
    private readonly ILaundryReadDbContext _readContext;
    private readonly ILaundryWriteDbContext _writeContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IHotelsReadDbContext _hotelsReadContext;
    private readonly IRoleHierarchyService _roleHierarchyService;
    private readonly ILogger<LaundryService> _logger;

    public LaundryService(
        ILaundryReadDbContext readContext,
        ILaundryWriteDbContext writeContext,
        ICurrentUserContext currentUserContext,
        ISubscriptionService subscriptionService,
        IAuthReadDbContext authReadContext,
        IHotelsReadDbContext hotelsReadContext,
        IRoleHierarchyService roleHierarchyService,
        ILogger<LaundryService> logger)
    {
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _writeContext = writeContext ?? throw new ArgumentNullException(nameof(writeContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _subscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _hotelsReadContext = hotelsReadContext ?? throw new ArgumentNullException(nameof(hotelsReadContext));
        _roleHierarchyService = roleHierarchyService ?? throw new ArgumentNullException(nameof(roleHierarchyService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Ensures the current tenant has laundry services feature
    /// </summary>
    private async Task<Result<bool>> EnsureLaundryFeatureAsync(CancellationToken ct)
    {
        var hasFeature = await _subscriptionService.HasFeatureAsync(_currentUserContext.TenantId, FeatureType.LaundryServices, ct);
        if (!hasFeature.IsSuccess || hasFeature.Value != true)
        {
            return Result<bool>.Forbidden("Laundry services not available in your subscription plan");
        }
        return Result<bool>.Success(true);
    }

    // ==================== Guest Operations ====================

    public async Task<Result<LaundryRequestDetailsResponse>> CreateLaundryRequestAsync(
        Guid hotelId,
        CreateLaundryRequestRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Creating laundry request for hotel {HotelId}, room {RoomId}, service type {ServiceType}",
            hotelId, request.RoomId, request.ServiceType);

        var featureCheck = await EnsureLaundryFeatureAsync(ct);
        if (!featureCheck.IsSuccess)
        {
            return Result<LaundryRequestDetailsResponse>.Forbidden(featureCheck.Error ?? "Access forbidden");
        }

        // Business rule: Express services only 6 AM - 10 PM
        if (request.ExpressOption == LaundryExpressOption.TwoHour || request.ExpressOption == LaundryExpressOption.SameDay)
        {
            if (request.PickupScheduledFor.HasValue)
            {
                var time = request.PickupScheduledFor.Value.TimeOfDay;
                var startTime = new TimeSpan(6, 0, 0); // 6 AM
                var endTime = new TimeSpan(22, 0, 0); // 10 PM

                if (time < startTime || time > endTime)
                {
                    return Result<LaundryRequestDetailsResponse>.BadRequest("Express services are only available between 6 AM and 10 PM");
                }
            }
        }

        // Business rule: Max 15 items for express orders
        var totalItems = request.Items.Sum(i => i.Quantity);
        if ((request.ExpressOption == LaundryExpressOption.TwoHour || request.ExpressOption == LaundryExpressOption.SameDay) && totalItems > 15)
        {
            return Result<LaundryRequestDetailsResponse>.BadRequest("Express orders (2-hour and same-day) cannot exceed 15 items total");
        }

        // Business rule: Lost item compensation max $200 per item
        var itemsExceedingMax = request.Items.Where(i => i.DeclaredValue > 200).ToList();
        if (itemsExceedingMax.Any())
        {
            return Result<LaundryRequestDetailsResponse>.BadRequest($"Declared value cannot exceed $200 per item. Items exceeding limit: {string.Join(", ", itemsExceedingMax.Select(i => i.ItemName))}");
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        // Map request to entity
        var laundryRequest = request.ToEntity(hotelId, tenantId, userId);
        _writeContext.LaundryRequests.Add(laundryRequest);

        // Create laundry items
        foreach (var itemRequest in request.Items)
        {
            var laundryItem = itemRequest.ToEntity(laundryRequest.Id, tenantId, userId);
            _writeContext.LaundryItems.Add(laundryItem);
        }

        await _writeContext.SaveChangesAsync(ct);

        // Load related entities for response
        var items = await _writeContext.LaundryItems
            .Where(i => i.LaundryRequestId == laundryRequest.Id)
            .ToListAsync(ct);

        var response = laundryRequest.ToDetailsDto(items);
        return Result<LaundryRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<LaundryRequestDetailsResponse>> GetLaundryRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting laundry request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _readContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result<LaundryRequestDetailsResponse>.NotFound($"Laundry request {requestId} not found");
        }

        // If guest, validate ownership
        if (_currentUserContext.HasRole("Guest"))
        {
            if (request.RequestedBy != _currentUserContext.UserId)
            {
                return Result<LaundryRequestDetailsResponse>.Forbidden("You don't have access to this request");
            }
        }

        // Load related entities
        var items = await _readContext.LaundryItems
            .Where(i => i.LaundryRequestId == requestId)
            .ToListAsync(ct);

        var processingLogs = await _readContext.LaundryProcessingLogs
            .Where(l => l.LaundryRequestId == requestId)
            .OrderBy(l => l.ProcessedAt)
            .ToListAsync(ct);

        var response = request.ToDetailsDto(items, processingLogs);
        return Result<LaundryRequestDetailsResponse>.Success(response);
    }

    public async Task<Result<IEnumerable<LaundryRequestResponse>>> GetMyLaundryRequestsAsync(
        Guid hotelId,
        LaundryRequestStatus? status = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting laundry requests for current user in hotel {HotelId}", hotelId);

        var userId = _currentUserContext.UserId;

        var query = _readContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.RequestedBy == userId);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var requests = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

        var responses = requests.Select(r => r.ToDto()).ToList();
        return Result<IEnumerable<LaundryRequestResponse>>.Success(responses);
    }

    public async Task<Result> CancelLaundryRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Canceling laundry request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var request = await _writeContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result.NotFound($"Laundry request {requestId} not found");
        }

        // Validate ownership
        if (request.RequestedBy != _currentUserContext.UserId)
        {
            return Result.Forbidden("You don't have permission to cancel this request");
        }

        // Only allow cancellation if request is pending or scheduled
        if (request.Status != LaundryRequestStatus.Pending && request.Status != LaundryRequestStatus.Scheduled)
        {
            return Result.BadRequest($"Cannot cancel request in {request.Status} status");
        }

        request.Status = LaundryRequestStatus.Cancelled;
        if (!string.IsNullOrEmpty(reason))
        {
            request.Notes = string.IsNullOrEmpty(request.Notes)
                ? $"Cancelled: {reason}"
                : $"{request.Notes}\nCancelled: {reason}";
        }

        await _writeContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> AddItemPhotoAsync(
        Guid hotelId,
        Guid requestId,
        Guid itemId,
        AddItemPhotoRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Adding photo to item {ItemId} in request {RequestId}", itemId, requestId);

        var laundryRequest = await _readContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (laundryRequest == null)
        {
            return Result.NotFound($"Laundry request {requestId} not found");
        }

        // Validate ownership
        if (laundryRequest.RequestedBy != _currentUserContext.UserId)
        {
            return Result.Forbidden("You don't have permission to modify this request");
        }

        var item = await _writeContext.LaundryItems
            .Where(i => i.LaundryRequestId == requestId && i.Id == itemId)
            .FirstOrDefaultAsync(ct);

        if (item == null)
        {
            return Result.NotFound($"Laundry item {itemId} not found");
        }

        item.PhotoUrl = request.PhotoUrl;
        await _writeContext.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> ConfirmDeliveryAsync(
        Guid hotelId,
        Guid requestId,
        ConfirmDeliveryRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Confirming delivery for request {RequestId} in hotel {HotelId}", requestId, hotelId);

        var laundryRequest = await _writeContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (laundryRequest == null)
        {
            return Result.NotFound($"Laundry request {requestId} not found");
        }

        // Validate ownership
        if (laundryRequest.RequestedBy != _currentUserContext.UserId)
        {
            return Result.Forbidden("You don't have permission to confirm delivery for this request");
        }

        if (laundryRequest.Status != LaundryRequestStatus.OutForDelivery && laundryRequest.Status != LaundryRequestStatus.ReadyForDelivery)
        {
            return Result.BadRequest($"Cannot confirm delivery for request in {laundryRequest.Status} status");
        }

        laundryRequest.GuestSignature = request.Signature;
        laundryRequest.GuestSignatureAt = DateTime.UtcNow;
        laundryRequest.Status = LaundryRequestStatus.Delivered;
        laundryRequest.DeliveryCompletedAt = DateTime.UtcNow;

        if (!string.IsNullOrEmpty(request.DeliveryNotes))
        {
            laundryRequest.Notes = string.IsNullOrEmpty(laundryRequest.Notes)
                ? $"Delivery notes: {request.DeliveryNotes}"
                : $"{laundryRequest.Notes}\nDelivery notes: {request.DeliveryNotes}";
        }

        await _writeContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    // ==================== Staff Operations ====================

    public async Task<Result<IEnumerable<ProcessingQueueResponse>>> GetProcessingQueueAsync(
        Guid hotelId,
        LaundryRequestStatus? status = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting processing queue for hotel {HotelId}", hotelId);

        var baseQuery = _readContext.LaundryRequests
            .Where(r => r.HotelId == hotelId);

        if (status.HasValue)
        {
            baseQuery = baseQuery.Where(r => r.Status == status.Value);
        }

        // Load requests with items first
        var requests = await baseQuery
            .Include(r => r.Items)
            .OrderByDescending(r => r.ExpressOption == LaundryExpressOption.TwoHour)
            .ThenByDescending(r => r.ExpressOption == LaundryExpressOption.SameDay)
            .ThenBy(r => r.PickupScheduledFor ?? r.CreatedAt)
            .ToListAsync(ct);

        // Get room IDs and user IDs for joins
        var roomIds = requests.Select(r => r.RoomId).Distinct().ToList();
        var assignedUserIds = requests.Where(r => r.AssignedToUserId.HasValue).Select(r => r.AssignedToUserId!.Value).Distinct().ToList();

        // Load rooms and users
        var rooms = await _hotelsReadContext.Rooms
            .Where(room => roomIds.Contains(room.Id) && room.HotelId == hotelId)
            .Select(room => new { room.Id, room.Number })
            .ToListAsync(ct);

        // Load users (query will return empty list if no assigned user IDs)
        var userList = await _authReadContext.Users
            .Where(u => assignedUserIds.Contains(u.Id))
            .Select(u => new { u.Id, u.FirstName, u.LastName })
            .ToListAsync(ct);

        // Create lookup dictionaries
        var roomLookup = rooms.ToDictionary(r => r.Id, r => r.Number);
        var userLookup = userList.ToDictionary(u => u.Id, u => u);

        // Map to responses with room number and assigned user name
        var responses = requests.Select(r =>
        {
            var roomNumber = roomLookup.TryGetValue(r.RoomId, out var number) ? number : null;
            string? assignedFirst = null;
            string? assignedLast = null;
            if (r.AssignedToUserId.HasValue && userLookup.TryGetValue(r.AssignedToUserId.Value, out var user))
            {
                assignedFirst = user.FirstName;
                assignedLast = user.LastName;
            }
            return r.ToQueueDto(roomNumber, assignedFirst, assignedLast);
        }).ToList();

        return Result<IEnumerable<ProcessingQueueResponse>>.Success(responses);
    }

    public async Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Assigning staff {StaffUserId} to request {RequestId}", staffUserId, requestId);

        var request = await _writeContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (request == null)
        {
            return Result.NotFound($"Laundry request {requestId} not found");
        }

        request.AssignedToUserId = staffUserId;
        if (request.Status == LaundryRequestStatus.Pending)
        {
            request.Status = LaundryRequestStatus.Scheduled;
        }

        await _writeContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<LaundryRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        UpdateLaundryRequestStatusRequest request,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Updating status of request {RequestId} to {Status}", requestId, request.Status);

        var laundryRequest = await _writeContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (laundryRequest == null)
        {
            return Result<LaundryRequestDetailsResponse>.NotFound($"Laundry request {requestId} not found");
        }

        // Update status
        laundryRequest.Status = request.Status;

        // Set timestamps based on status
        if (request.Status == LaundryRequestStatus.PickedUp && !laundryRequest.PickupCompletedAt.HasValue)
        {
            laundryRequest.PickupCompletedAt = DateTime.UtcNow;
        }

        if (request.Status == LaundryRequestStatus.Delivered && !laundryRequest.DeliveryCompletedAt.HasValue)
        {
            laundryRequest.DeliveryCompletedAt = DateTime.UtcNow;
        }

        if (!string.IsNullOrEmpty(request.Notes))
        {
            laundryRequest.Notes = string.IsNullOrEmpty(laundryRequest.Notes)
                ? request.Notes
                : $"{laundryRequest.Notes}\n{request.Notes}";
        }

        await _writeContext.SaveChangesAsync(ct);

        // Load related entities for response
        var items = await _readContext.LaundryItems
            .Where(i => i.LaundryRequestId == requestId)
            .ToListAsync(ct);

        var processingLogs = await _readContext.LaundryProcessingLogs
            .Where(l => l.LaundryRequestId == requestId)
            .OrderBy(l => l.ProcessedAt)
            .ToListAsync(ct);

        var response = laundryRequest.ToDetailsDto(items, processingLogs);
        return Result<LaundryRequestDetailsResponse>.Success(response);
    }

    public async Task<Result> LogProcessingStageAsync(
        Guid hotelId,
        Guid requestId,
        ProcessingStage stage,
        string? notes = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Logging processing stage {Stage} for request {RequestId}", stage, requestId);

        var laundryRequest = await _readContext.LaundryRequests
            .Where(r => r.HotelId == hotelId && r.Id == requestId)
            .FirstOrDefaultAsync(ct);

        if (laundryRequest == null)
        {
            return Result.NotFound($"Laundry request {requestId} not found");
        }

        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        var processingLog = new LaundryProcessingLog
        {
            Id = Guid.NewGuid(),
            LaundryRequestId = requestId,
            Stage = stage,
            ProcessedBy = userId,
            ProcessedAt = DateTime.UtcNow,
            Notes = notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };

        _writeContext.LaundryProcessingLogs.Add(processingLog);

        // Update request status based on processing stage
        if (stage == ProcessingStage.Received && laundryRequest.Status == LaundryRequestStatus.Scheduled)
        {
            laundryRequest.Status = LaundryRequestStatus.PickedUp;
            laundryRequest.PickupCompletedAt = DateTime.UtcNow;
        }
        else if (stage == ProcessingStage.Packaged && laundryRequest.Status == LaundryRequestStatus.InProgress)
        {
            laundryRequest.Status = LaundryRequestStatus.ReadyForDelivery;
        }

        await _writeContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<AssignableLaundryStaffResponse>>> GetAssignableStaffAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default)
    {
        // Validate request exists (scoped to hotel)
        var exists = await _readContext.LaundryRequests.AnyAsync(r => r.Id == requestId && r.HotelId == hotelId, ct);
        if (!exists)
        {
            return Result<IEnumerable<AssignableLaundryStaffResponse>>.NotFound("Request not found");
        }

        var currentUserId = _currentUserContext.UserId;
        var result = new List<AssignableLaundryStaffResponse>();

        // Always include "Assign to me"
        var me = await _authReadContext.Users.Where(u => u.Id == currentUserId)
            .Select(u => new ValueTuple<Guid, string?, string?>(u.Id, u.FirstName, u.LastName))
            .FirstOrDefaultAsync(ct);

        if (me.Item1 != Guid.Empty)
        {
            result.Add(new AssignableLaundryStaffResponse
            {
                UserId = me.Item1,
                FullName = $"{me.Item2 ?? string.Empty} {me.Item3 ?? string.Empty}".Trim(),
                IsSelf = true
            });
        }

        // Check if user is a manager or has permission to manage laundry staff
        // For Laundry, we'll check if user has Laundry.Manage permission or is a top-level role
        var isManager = _currentUserContext.HasRole(RoleNames.LaundryManager) ||
                        _currentUserContext.HasRole(RoleNames.HotelManager) ||
                        _currentUserContext.HasRole(RoleNames.HotelAdmin) ||
                        _currentUserContext.HasRole(RoleNames.TenantAdmin) ||
                        _currentUserContext.HasRole(RoleNames.SystemAdministrator);

        // Also check if user can manage staff via role hierarchy
        // Get users with Laundry permissions (View, Assign, Accept, etc.)
        var laundryPermissionActions = new[] { "View", "Assign", "Accept", "Manage" };
        var laundryPermissionIds = await _authReadContext.Permissions
            .Where(p => p.Resource == "Laundry" && laundryPermissionActions.Contains(p.Action))
            .Select(p => p.Id)
            .ToListAsync(ct);

        var canManageStaff = false;
        if (laundryPermissionIds.Any())
        {
            // Check if current user has Laundry.Manage permission
            var userHasManagePermission = await _authReadContext.UserRoles
                .Where(ur => ur.UserId == currentUserId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Where(rp => laundryPermissionIds.Contains(rp.PermissionId) && rp.Permission.Action == "Manage")
                .AnyAsync(ct);

            if (userHasManagePermission)
            {
                canManageStaff = true;
            }
            else
            {
                // Check role hierarchy - if user can manage any role that has Laundry permissions
                var rolesWithLaundryPermissions = await _authReadContext.Roles
                    .Where(r => r.RolePermissions.Any(rp => laundryPermissionIds.Contains(rp.PermissionId)))
                    .Select(r => r.Id)
                    .ToListAsync(ct);

                foreach (var roleId in rolesWithLaundryPermissions)
                {
                    var manageResult = await _roleHierarchyService.CanUserManageRoleAsync(currentUserId, roleId, null, ct);
                    if (manageResult.IsSuccess && manageResult.Value)
                    {
                        canManageStaff = true;
                        break;
                    }
                }
            }
        }

        if (isManager || canManageStaff)
        {
            // Get all users with Laundry roles (LaundryStaff or LaundryManager)
            var laundryRoleNames = new[] { RoleNames.LaundryStaff, RoleNames.LaundryManager };
            var laundryRoleIds = await _authReadContext.Roles
                .Where(r => laundryRoleNames.Contains(r.Name))
                .Select(r => r.Id)
                .ToListAsync(ct);

            var staffUserIds = await _authReadContext.UserRoles
                .Where(ur => laundryRoleIds.Contains(ur.RoleId))
                .Select(ur => ur.UserId)
                .Distinct()
                .ToListAsync(ct);

            var staffUserRows = await _authReadContext.Users
                .Where(u => staffUserIds.Contains(u.Id))
                .Select(u => new ValueTuple<Guid, string?, string?>(u.Id, u.FirstName, u.LastName))
                .ToListAsync(ct);

            var staffUsers = staffUserRows
                .Select(u => new AssignableLaundryStaffResponse
                {
                    UserId = u.Item1,
                    FullName = $"{u.Item2 ?? string.Empty} {u.Item3 ?? string.Empty}".Trim(),
                    IsSelf = u.Item1 == currentUserId
                })
                .ToList();

            // Exclude current user from the list (we already added "Assign to me")
            result.AddRange(staffUsers.Where(s => s.UserId != currentUserId));
        }

        return Result<IEnumerable<AssignableLaundryStaffResponse>>.Success(result);
    }
}

