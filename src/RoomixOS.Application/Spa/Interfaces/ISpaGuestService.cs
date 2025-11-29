using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;

namespace RoomixOS.Application.Spa.Interfaces;

/// <summary>
/// Service for guest-facing Spa operations (booking, availability, appointments)
/// </summary>
public interface ISpaGuestService
{
    Task<Result<IReadOnlyList<TreatmentResponse>>> GetTreatmentsAsync(Guid hotelId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TimeSlotResponse>>> GetAvailabilityByDateAsync(Guid hotelId, DateOnly date, Guid? treatmentId = null, Guid? variantId = null, CancellationToken ct = default);
    Task<Result<AppointmentResponse>> BookAppointmentAsync(Guid hotelId, BookAppointmentRequest request, CancellationToken ct = default);
    Task<Result> CancelAppointmentAsync(Guid hotelId, CancelAppointmentRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AppointmentResponse>>> GetAppointmentsForCurrentGuestAsync(Guid hotelId, CancellationToken ct = default);
}

