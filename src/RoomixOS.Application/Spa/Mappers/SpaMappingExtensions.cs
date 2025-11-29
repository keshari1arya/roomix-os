using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Domain.Common.Enums;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Mappers;

public static class SpaMappingExtensions
{
    public static TreatmentResponse ToDto(this SpaTreatment e, IReadOnlyList<Guid>? imageAssetIds = null, IReadOnlyList<string>? imageUrls = null) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Description = e.Description,
        DurationMinutes = e.DurationMinutes,
        BasePrice = e.BasePrice,
        CurrencyCode = e.CurrencyCode,
        TreatmentType = (int)e.TreatmentType,
        DefaultVariantId = e.Variants.FirstOrDefault(v => v.IsDefault)?.Id,
        Variants = e.Variants.OrderBy(v => v.DurationMinutes).Select(v => new TreatmentVariantResponse
        {
            Id = v.Id,
            Name = v.Name,
            DurationMinutes = v.DurationMinutes,
            VariantPrice = v.VariantPrice,
            IsDefault = v.IsDefault
        }).ToList(),
        PrimaryImageAssetId = e.PrimaryImageAssetId,
        ImageAssetIds = imageAssetIds ?? ParseImageAssetIds(e.ImageAssetIds),
        ImageUrls = imageUrls ?? Array.Empty<string>()
    };

    public static TherapistResponse ToDto(this Therapist t, string fullName, Gender? gender, IReadOnlyList<int> specializations) => new()
    {
        Id = t.Id,
        UserId = t.UserId,
        FullName = fullName,
        Gender = gender,
        Bio = t.Bio,
        Specializations = specializations,
        IsRemote = t.IsRemote
    };

    public static AppointmentResponse ToDto(this SpaAppointment a, string treatmentName = "", string therapistName = "", string guestName = "") => new()
    {
        Id = a.Id,
        TreatmentId = a.TreatmentId,
        TherapistId = a.TherapistId,
        RoomId = a.RoomId,
        StartUtc = a.StartUtc,
        EndUtc = a.EndUtc,
        SessionDurationMinutes = a.SessionDurationMinutes,
        Status = a.Status,
        CustomizationNotes = a.CustomizationNotes,
        Rating = a.Rating,
        Review = a.Review,
        RatedAt = a.RatedAt,
        TreatmentName = treatmentName,
        TherapistName = therapistName,
        GuestName = !string.IsNullOrWhiteSpace(a.GuestName) ? a.GuestName! : guestName,
        GuestPhone = a.GuestPhone,
        GuestEmail = a.GuestEmail,
        RoomNumber = a.RoomNumber,
        IsWalkIn = a.IsWalkIn,
        CanRate = a.Status == RoomixOS.Domain.Spa.Enums.AppointmentStatus.Completed && !a.Rating.HasValue,
        AssignedBy = a.AssignedBy,
        AssignedAt = a.AssignedAt
    };

    public static IReadOnlyList<Guid> ParseImageAssetIds(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return Array.Empty<Guid>();

        var ids = new List<Guid>();
        try
        {
            // Try to parse as JSON array
            var parsed = System.Text.Json.JsonSerializer.Deserialize<List<Guid>>(json);
            if (parsed != null)
            {
                ids.AddRange(parsed);
            }
        }
        catch
        {
            // If JSON parsing fails, try comma-separated GUIDs
            var parts = json.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                if (Guid.TryParse(part.Trim(), out var guid))
                {
                    ids.Add(guid);
                }
            }
        }

        return ids;
    }

    /// <summary>
    /// Converts SpaTreatment entity to TreatmentResponse with asset URLs (async version)
    /// </summary>
    public static async Task<TreatmentResponse> ToResponseWithAssetsAsync(this SpaTreatment treatment, IAssetService assetService, IReadOnlyList<Guid>? imageAssetIds = null, int urlExpirationMinutes = Domain.Spa.Constants.SpaConstants.AssetUrlExpirationMinutes)
    {
        var parsedAssetIds = imageAssetIds ?? ParseImageAssetIds(treatment.ImageAssetIds);
        var response = treatment.ToDto(parsedAssetIds, Array.Empty<string>());

        var imageUrls = new List<string>();

        // Load primary image URL if available
        if (treatment.PrimaryImageAssetId.HasValue)
        {
            var primaryUrlResult = await assetService.GetAssetDownloadUrlAsync(treatment.PrimaryImageAssetId.Value, urlExpirationMinutes);
            if (primaryUrlResult.IsSuccess && !string.IsNullOrWhiteSpace(primaryUrlResult.Value))
            {
                // Add primary image first
                imageUrls.Insert(0, primaryUrlResult.Value);
            }
        }

        // Load URLs for all image assets
        foreach (var assetId in parsedAssetIds)
        {
            // Skip if already added as primary
            if (treatment.PrimaryImageAssetId.HasValue && assetId == treatment.PrimaryImageAssetId.Value)
                continue;

            var urlResult = await assetService.GetAssetDownloadUrlAsync(assetId, urlExpirationMinutes);
            if (urlResult.IsSuccess && !string.IsNullOrWhiteSpace(urlResult.Value))
            {
                imageUrls.Add(urlResult.Value);
            }
        }

        // Return response with image URLs populated
        return response with
        {
            ImageUrls = imageUrls
        };
    }
}