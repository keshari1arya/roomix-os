using RoomixOS.Domain.Common;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Domain.Spa.Entities;

/// <summary>
/// Represents a spa treatment offering
/// </summary>
public class SpaTreatment : BaseTenantEntity
{
    public Guid HotelId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>
    /// Standard duration of the treatment in minutes
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Base price for the treatment
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// ISO currency code (e.g., USD)
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    public TreatmentType TreatmentType { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Primary image asset ID for main display
    /// </summary>
    public Guid? PrimaryImageAssetId { get; set; }

    /// <summary>
    /// Image asset IDs stored as JSON array (for multiple treatment images)
    /// </summary>
    public string? ImageAssetIds { get; set; }

    // Navigation
    public virtual ICollection<SpaAppointment> Appointments { get; set; } = new List<SpaAppointment>();
    public virtual ICollection<SpaTreatmentVariant> Variants { get; set; } = new List<SpaTreatmentVariant>();
}
