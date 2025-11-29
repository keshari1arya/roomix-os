using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Interfaces;

/// <summary>
/// Service for managing guest experience and QR code access
/// </summary>
public interface IGuestExperienceService
{
    // PIN Management
    Task<Result<GuestPINResponse>> GeneratePINAsync(Guid guestId, Guid hotelId, Guid roomId, string roomNumber, string generatedBy, CancellationToken cancellationToken = default);
    Task<Result<PinValidationResponse>> ValidatePINAsync(string qrCodeData, string pin, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<Result<GuestPINResponse>> ChangePINAsync(string newPin, CancellationToken cancellationToken = default);
    Task<Result<GuestPINResponse>> ResetPinByGuestAsync(string newPin, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default);
    Task<Result> DisablePINAsync(Guid guestId, Guid roomId, string reason, string disabledBy, CancellationToken cancellationToken = default);

    // Guest Session Management
    Task<Result<GuestLoginSessionResponse>> ValidateSessionAsync(CancellationToken cancellationToken = default);
    Task<Result<GuestLoginSessionResponse>> ExtendSessionAsync(int additionalMinutes = 120, CancellationToken cancellationToken = default);
    Task<Result> TerminateSessionAsync(string reason, CancellationToken cancellationToken = default);

    // Service Request Management
    Task<Result<ServiceRequestResponse>> CreateServiceRequestAsync(CreateServiceRequestRequest request, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequestResponse>> UpdateServiceRequestAsync(Guid serviceRequestId, UpdateServiceRequestRequest request, CancellationToken cancellationToken = default);
    Task<Result> SubmitServiceRequestFeedbackAsync(Guid serviceRequestId, SubmitServiceRequestFeedbackRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<ServiceRequestResponse>>> GetServiceRequestsAsync(Guid? guestId = null, ServiceRequestStatus? status = null, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequestResponse>> GetServiceRequestAsync(Guid serviceRequestId, CancellationToken cancellationToken = default);
    Task<Result<ServiceRequestStatsResponse>> GetServiceRequestStatsAsync(Guid? hotelId = null, CancellationToken cancellationToken = default);
    Task<Result<HotelAndRoomResponse>> GetHotelAndRoomAsync(string qrCodeData, CancellationToken cancellationToken = default);

    // Guest Profile
    Task<Result<GuestStayWindowResponse>> GetCurrentGuestStayWindowAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);
}
