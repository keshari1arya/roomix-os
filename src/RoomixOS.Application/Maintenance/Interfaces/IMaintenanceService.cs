using RoomixOS.Application.Common;
using RoomixOS.Application.Maintenance.Requests;
using RoomixOS.Application.Maintenance.Responses;
using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Application.Maintenance.Interfaces;

/// <summary>
/// Service interface for managing maintenance operations
/// </summary>
public interface IMaintenanceService
{
    // ==================== Request Operations ====================

    /// <summary>
    /// Creates a maintenance request
    /// For guests: RoomId is required and must match guest's current room
    /// For managers/staff: RoomId is optional (can create for any room or non-room locations)
    /// </summary>
    Task<Result<MaintenanceRequestDetailsResponse>> CreateRequestAsync(
        Guid hotelId,
        CreateMaintenanceRequestRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Gets a specific maintenance request by ID with full details
    /// </summary>
    Task<Result<MaintenanceRequestDetailsResponse>> GetRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Updates the status of a maintenance request
    /// </summary>
    Task<Result<MaintenanceRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        MaintenanceStatus newStatus,
        CancellationToken ct = default);

    // ==================== Staff Operations ====================

    /// <summary>
    /// Assigns a staff member to a maintenance request (manager action)
    /// </summary>
    Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default);

    /// <summary>
    /// Accepts and self-assigns a maintenance request (staff action)
    /// </summary>
    Task<Result> AcceptRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Completes a maintenance request
    /// </summary>
    Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? completionNotes = null,
        string? resolutionDetails = null,
        int? actualDurationMinutes = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets all pending requests (awaiting assignment)
    /// </summary>
    Task<Result<IEnumerable<MaintenanceRequestResponse>>> GetPendingRequestsAsync(
        Guid hotelId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets all maintenance requests with optional filters
    /// </summary>
    Task<Result<IEnumerable<MaintenanceRequestResponse>>> GetAllRequestsAsync(
        Guid hotelId,
        MaintenanceStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Returns assignable staff for a request based on current user's role.
    /// Staff → only current user; Manager → current user + all maintenance staff.
    /// </summary>
    Task<Result<IEnumerable<AssignableMaintenanceStaffResponse>>> GetAssignableStaffAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    // ==================== Guest Operations ====================

    /// <summary>
    /// Gets all maintenance requests for the current guest (uses JWT authentication)
    /// </summary>
    Task<Result<IEnumerable<MaintenanceRequestResponse>>> GetMyRequestsAsync(
        Guid hotelId,
        MaintenanceStatus? status = null,
        CancellationToken ct = default);

    /// <summary>
    /// Cancels a pending maintenance request (guest operation using JWT authentication)
    /// </summary>
    Task<Result> CancelRequestForGuestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default);

    /// <summary>
    /// Submits feedback for a completed maintenance request (guest operation using JWT authentication)
    /// </summary>
    Task<Result> SubmitFeedbackForGuestAsync(
        Guid hotelId,
        Guid requestId,
        int rating,
        string? comments = null,
        CancellationToken ct = default);
}

