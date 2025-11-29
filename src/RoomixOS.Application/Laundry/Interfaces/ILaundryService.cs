using RoomixOS.Application.Common;
using RoomixOS.Application.Laundry.Request;
using RoomixOS.Application.Laundry.Response;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Interfaces;

/// <summary>
/// Service interface for managing laundry operations
/// </summary>
public interface ILaundryService
{
    // ==================== Guest Operations ====================

    /// <summary>
    /// Creates a new laundry request with items
    /// </summary>
    Task<Result<LaundryRequestDetailsResponse>> CreateLaundryRequestAsync(
        Guid hotelId,
        CreateLaundryRequestRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Gets a specific laundry request by ID with full details
    /// </summary>
    Task<Result<LaundryRequestDetailsResponse>> GetLaundryRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets all laundry requests for the current guest
    /// </summary>
    Task<Result<IEnumerable<LaundryRequestResponse>>> GetMyLaundryRequestsAsync(
        Guid hotelId,
        LaundryRequestStatus? status = null,
        CancellationToken ct = default);

    /// <summary>
    /// Cancels a pending laundry request (guest operation)
    /// </summary>
    Task<Result> CancelLaundryRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a photo to a laundry item
    /// </summary>
    Task<Result> AddItemPhotoAsync(
        Guid hotelId,
        Guid requestId,
        Guid itemId,
        AddItemPhotoRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Confirms delivery with guest signature
    /// </summary>
    Task<Result> ConfirmDeliveryAsync(
        Guid hotelId,
        Guid requestId,
        ConfirmDeliveryRequest request,
        CancellationToken ct = default);

    // ==================== Staff Operations ====================

    /// <summary>
    /// Gets the processing queue for staff dashboard
    /// </summary>
    Task<Result<IEnumerable<ProcessingQueueResponse>>> GetProcessingQueueAsync(
        Guid hotelId,
        LaundryRequestStatus? status = null,
        CancellationToken ct = default);

    /// <summary>
    /// Assigns a staff member to a laundry request
    /// </summary>
    Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default);

    /// <summary>
    /// Updates the status of a laundry request
    /// </summary>
    Task<Result<LaundryRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        UpdateLaundryRequestStatusRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Logs a processing stage for a laundry request
    /// </summary>
    Task<Result> LogProcessingStageAsync(
        Guid hotelId,
        Guid requestId,
        ProcessingStage stage,
        string? notes = null,
        CancellationToken ct = default);

    /// <summary>
    /// Returns assignable staff for a request based on current user's role.
    /// Staff → only current user; Manager → current user + all laundry staff.
    /// </summary>
    Task<Result<IEnumerable<AssignableLaundryStaffResponse>>> GetAssignableStaffAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);
}

