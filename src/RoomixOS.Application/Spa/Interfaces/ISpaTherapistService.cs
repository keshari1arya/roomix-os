using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;

namespace RoomixOS.Application.Spa.Interfaces;

/// <summary>
/// Service for managing Spa therapists
/// </summary>
public interface ISpaTherapistService
{
    Task<Result<CheckEmailForTherapistResponse>> CheckEmailForTherapistAsync(Guid hotelId, string email, CancellationToken ct = default);
    Task<Result<TherapistResponse>> CreateTherapistAsync(Guid hotelId, CreateTherapistRequest request, CancellationToken ct = default);
    Task<Result<TherapistResponse>> UpdateTherapistAsync(Guid hotelId, Guid id, UpdateTherapistRequest request, CancellationToken ct = default);
    Task<Result> DeleteTherapistAsync(Guid hotelId, Guid id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TherapistResponse>>> GetTherapistsAdminAsync(Guid hotelId, bool? isActive = null, int? specialization = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TimeSlotResponse>>> GetAvailabilityAsync(Guid hotelId, Guid therapistId, DateOnly date, CancellationToken ct = default);
}

