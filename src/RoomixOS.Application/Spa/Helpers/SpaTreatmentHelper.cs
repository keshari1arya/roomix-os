using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Helpers;

/// <summary>
/// Helper class for treatment-related operations
/// </summary>
public static class SpaTreatmentHelper
{
    /// <summary>
    /// Gets the effective treatment duration, considering variant or default variant
    /// </summary>
    /// <param name="treatment">The treatment entity</param>
    /// <param name="variantId">Optional variant ID. If null, uses default variant or treatment duration</param>
    /// <returns>The resolved duration in minutes</returns>
    public static int GetTreatmentDuration(SpaTreatment treatment, Guid? variantId)
    {
        if (variantId.HasValue)
        {
            var variant = treatment.Variants?.FirstOrDefault(v => v.Id == variantId.Value);
            if (variant != null)
                return variant.DurationMinutes;
        }
        else
        {
            // Use default variant if available
            var defaultVariant = treatment.Variants?.FirstOrDefault(v => v.IsDefault);
            if (defaultVariant != null)
                return defaultVariant.DurationMinutes;
        }

        // Fall back to treatment duration
        return treatment.DurationMinutes;
    }
}

