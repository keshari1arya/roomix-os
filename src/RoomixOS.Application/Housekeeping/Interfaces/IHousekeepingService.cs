using RoomixOS.Application.Common;
using RoomixOS.Application.Housekeeping.Requests;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Interfaces;

/// <summary>
/// Service interface for managing housekeeping operations (cleaning and amenity requests)
/// </summary>
public interface IHousekeepingService
{
    // ==================== Unified Request Operations ====================

    /// <summary>
    /// Creates a housekeeping request (unified for both cleaning and amenity)
    /// </summary>
    Task<Result<HousekeepingRequestDetailsResponse>> CreateRequestAsync(
        Guid hotelId,
        CreateHousekeepingRequestRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Gets a specific housekeeping request by ID with full details
    /// </summary>
    Task<Result<HousekeepingRequestDetailsResponse>> GetRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Updates the status of a housekeeping request
    /// </summary>
    Task<Result<HousekeepingRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        RequestStatus newStatus,
        CancellationToken ct = default);

    // ==================== Staff Operations ====================

    /// <summary>
    /// Assigns a staff member to a housekeeping request
    /// </summary>
    Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default);

    /// <summary>
    /// Completes a housekeeping request
    /// </summary>
    Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? completionNotes = null,
        List<string>? deliveredItems = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets all pending requests (awaiting assignment)
    /// </summary>
    Task<Result<IEnumerable<HousekeepingRequestResponse>>> GetPendingRequestsAsync(
        Guid hotelId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets all housekeeping requests (both cleaning and amenity) with optional filters
    /// </summary>
    Task<Result<IEnumerable<HousekeepingRequestResponse>>> GetAllRequestsAsync(
        Guid hotelId,
        RequestStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Returns assignable staff for a request based on current user's role.
    /// Staff → only current user; Manager → current user + all housekeeping staff.
    /// </summary>
    Task<Result<IEnumerable<AssignableStaffResponse>>> GetAssignableStaffAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    // ==================== Guest Operations ====================

    /// <summary>
    /// Gets all housekeeping requests for the current guest (uses JWT authentication)
    /// </summary>
    Task<Result<IEnumerable<HousekeepingRequestResponse>>> GetMyRequestsAsync(
        Guid hotelId,
        RequestStatus? status = null,
        CancellationToken ct = default);

    /// <summary>
    /// Cancels a pending housekeeping request (guest operation using JWT authentication)
    /// </summary>
    Task<Result> CancelRequestForGuestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default);

    /// <summary>
    /// Submits feedback for a completed housekeeping request (guest operation using JWT authentication)
    /// </summary>
    Task<Result> SubmitFeedbackForGuestAsync(
        Guid hotelId,
        Guid requestId,
        int rating,
        string? comments = null,
        CancellationToken ct = default);
}
