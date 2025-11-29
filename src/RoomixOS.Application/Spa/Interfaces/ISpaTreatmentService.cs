using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;

namespace RoomixOS.Application.Spa.Interfaces;

/// <summary>
/// Service for managing Spa treatments and variants
/// </summary>
public interface ISpaTreatmentService
{
    Task<Result<IReadOnlyList<TreatmentResponse>>> GetTreatmentsAsync(Guid hotelId, CancellationToken ct = default);
    Task<Result<TreatmentResponse>> CreateTreatmentAsync(Guid hotelId, CreateTreatmentRequest request, CancellationToken ct = default);
    Task<Result<TreatmentResponse>> GetTreatmentAsync(Guid hotelId, Guid id, CancellationToken ct = default);
    Task<Result<TreatmentResponse>> UpdateTreatmentAsync(Guid hotelId, Guid id, UpdateTreatmentRequest request, CancellationToken ct = default);
    Task<Result> DeleteTreatmentAsync(Guid hotelId, Guid id, CancellationToken ct = default);
    Task<Result<TreatmentVariantResponse>> CreateTreatmentVariantAsync(Guid hotelId, Guid treatmentId, CreateTreatmentVariantRequest request, CancellationToken ct = default);
    Task<Result<TreatmentVariantResponse>> UpdateTreatmentVariantAsync(Guid hotelId, Guid treatmentId, Guid variantId, UpdateTreatmentVariantRequest request, CancellationToken ct = default);
    Task<Result> DeleteTreatmentVariantAsync(Guid hotelId, Guid treatmentId, Guid variantId, CancellationToken ct = default);
    Task<Result<TreatmentResponse>> UpdateTreatmentImagesAsync(Guid hotelId, Guid treatmentId, UpdateTreatmentImagesRequest request, CancellationToken ct = default);
}

