using RoomixOS.Application.Common;
using RoomixOS.Application.Transport.DTOs.Admin;
using RoomixOS.Application.Transport.Requests;
using RoomixOS.Application.Transport.Requests.Admin;
using RoomixOS.Application.Transport.Responses;
using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Interfaces;

/// <summary>
/// Service interface for transport operations
/// </summary>
public interface ITransportService
{
    /// <summary>
    /// Create a new transport request
    /// </summary>
    Task<Result<TransportRequestDetailsResponse>> CreateRequestAsync(
        Guid hotelId,
        CreateTransportRequestRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Get a specific transport request by ID
    /// </summary>
    Task<Result<TransportRequestDetailsResponse>> GetRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Get all transport requests for the current user (guest)
    /// </summary>
    Task<Result<IEnumerable<TransportRequestResponse>>> GetMyRequestsAsync(
        Guid hotelId,
        TransportStatus? status = null,
        CancellationToken ct = default);

    /// <summary>
    /// Get all transport requests (for staff)
    /// </summary>
    Task<Result<IEnumerable<TransportRequestResponse>>> GetAllRequestsAsync(
        Guid hotelId,
        TransportStatus? status = null,
        Guid? assignedToUserId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Update transport request status
    /// </summary>
    Task<Result<TransportRequestDetailsResponse>> UpdateStatusAsync(
        Guid hotelId,
        Guid requestId,
        TransportStatus newStatus,
        CancellationToken ct = default);

    /// <summary>
    /// Cancel a transport request (guest action)
    /// </summary>
    Task<Result> CancelRequestForGuestAsync(
        Guid hotelId,
        Guid requestId,
        string? reason = null,
        CancellationToken ct = default);

    /// <summary>
    /// Submit feedback for a completed transport request
    /// </summary>
    Task<Result> SubmitFeedbackForGuestAsync(
        Guid hotelId,
        Guid requestId,
        int rating,
        string? comments = null,
        CancellationToken ct = default);

    /// <summary>
    /// Assign staff to a transport request
    /// </summary>
    Task<Result> AssignStaffAsync(
        Guid hotelId,
        Guid requestId,
        Guid staffUserId,
        CancellationToken ct = default);

    /// <summary>
    /// Complete a transport request
    /// </summary>
    Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        string? completionNotes = null,
        CancellationToken ct = default);

    // ========== ADMIN METHODS ==========

    /// <summary>
    /// Get pending/unassigned transport requests (admin view)
    /// </summary>
    Task<Result<IEnumerable<TransportRequestResponse>>> GetPendingRequestsAsync(
        Guid hotelId,
        CancellationToken ct = default);

    /// <summary>
    /// Get list of drivers available for assignment
    /// </summary>
    Task<Result<IEnumerable<AssignableDriverResponse>>> GetAssignableDriversAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Assign a driver to a transport request (manager action)
    /// </summary>
    Task<Result> AssignDriverAsync(
        Guid hotelId,
        Guid requestId,
        Guid driverUserId,
        CancellationToken ct = default);

    /// <summary>
    /// Accept and self-assign a transport request (driver action)
    /// </summary>
    Task<Result> AcceptRequestAsync(
        Guid hotelId,
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Update transport request status with additional details (admin action)
    /// </summary>
    Task<Result<TransportRequestDetailsResponse>> UpdateRequestStatusAsync(
        Guid hotelId,
        Guid requestId,
        UpdateTransportStatusRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Complete a transport request with detailed information (admin action)
    /// </summary>
    Task<Result> CompleteRequestAsync(
        Guid hotelId,
        Guid requestId,
        CompleteTransportRequest request,
        CancellationToken ct = default);
}
