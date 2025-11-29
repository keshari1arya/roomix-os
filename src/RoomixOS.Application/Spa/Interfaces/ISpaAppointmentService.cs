using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;

namespace RoomixOS.Application.Spa.Interfaces;

/// <summary>
/// Service for managing Spa appointments (assignments, updates, ratings)
/// </summary>
public interface ISpaAppointmentService
{
    Task<Result<AppointmentResponse>> UpdateAppointmentAsync(Guid hotelId, Guid appointmentId, UpdateAppointmentRequest request, CancellationToken ct = default);
    Task<Result> RateAppointmentAsync(Guid hotelId, RateAppointmentRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AppointmentResponse>>> GetMyAppointmentsAsync(Guid hotelId, DateTime? dateFrom, DateTime? dateTo, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AppointmentResponse>>> GetDashboardAppointmentsAsync(Guid hotelId, GetAppointmentsRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AppointmentResponse>>> GetAvailableAppointmentsAsync(Guid hotelId, CancellationToken ct = default);
    Task<Result> AssignAppointmentsAsync(Guid hotelId, AssignAppointmentsRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TimeSlotResponse>>> GetInstantAvailabilityAsync(Guid hotelId, Guid treatmentId, DateOnly date, Guid? therapistId, Guid? variantId, CancellationToken ct = default);
    Task<Result<AppointmentResponse>> CreateInstantAppointmentAsync(Guid hotelId, InstantBookAppointmentRequest request, CancellationToken ct = default);
}

