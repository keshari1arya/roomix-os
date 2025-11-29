using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Spa.Entities;

/// <summary>
/// Variant options for a SpaTreatment (e.g., 30/45/60/120 minutes) with optional variant-specific pricing
/// </summary>
public class SpaTreatmentVariant : BaseTenantEntity
{
    public Guid TreatmentId { get; set; }

    /// <summary>
    /// Optional label for UI (e.g., "Standard", "Extended")
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Duration in minutes for this variant
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Optional variant price override; if null, use treatment.BasePrice
    /// </summary>
    public decimal? VariantPrice { get; set; }

    /// <summary>
    /// Whether this is the default variant for the treatment
    /// </summary>
    public bool IsDefault { get; set; }

    // Navigation
    public virtual SpaTreatment Treatment { get; set; } = null!;
}