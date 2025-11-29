using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Guest feedback and ratings for restaurant orders
/// Supports multi-dimensional ratings for detailed analytics
/// </summary>
public class RestaurantOrderFeedback : BaseTenantEntity
{
    public Guid OrderId { get; set; }
    public Guid HotelId { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid GuestId { get; set; }

    // Multi-dimensional ratings (1-5 scale, all optional for guest flexibility)
    /// <summary>
    /// Rating for food quality (1-5)
    /// </summary>
    public int? FoodQualityRating { get; set; }

    /// <summary>
    /// Rating for service speed (1-5)
    /// </summary>
    public int? ServiceSpeedRating { get; set; }

    /// <summary>
    /// Rating for delivery experience (1-5)
    /// </summary>
    public int? DeliveryExperienceRating { get; set; }

    /// <summary>
    /// Rating for food presentation (1-5)
    /// </summary>
    public int? PresentationRating { get; set; }

    /// <summary>
    /// Rating for value for money (1-5)
    /// </summary>
    public int? ValueForMoneyRating { get; set; }

    /// <summary>
    /// Overall rating (1-5) - can be calculated average or separately provided
    /// </summary>
    public int? OverallRating { get; set; }

    // Textual feedback
    /// <summary>
    /// Guest review text (up to 2000 characters)
    /// </summary>
    public string? Review { get; set; }

    /// <summary>
    /// Specific complaint details if any
    /// </summary>
    public string? ComplaintDetails { get; set; }

    // Media attachments
    /// <summary>
    /// JSON array of photo URLs uploaded by guest
    /// </summary>
    public string? PhotoUrls { get; set; }

    // Staff-specific ratings (optional)
    /// <summary>
    /// Rating for chef/kitchen staff (1-5)
    /// </summary>
    public int? ChefRating { get; set; }

    /// <summary>
    /// Rating for delivery staff (1-5)
    /// </summary>
    public int? DeliveryStaffRating { get; set; }

    // Timing
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    // Management response tracking
    /// <summary>
    /// Response from management/staff to guest feedback
    /// </summary>
    public string? ManagementResponse { get; set; }

    public DateTime? RespondedAt { get; set; }
    public Guid? RespondedByStaffId { get; set; }

    // Flags
    /// <summary>
    /// Whether this feedback has been acknowledged by staff
    /// </summary>
    public bool IsAcknowledged { get; set; }

    /// <summary>
    /// Whether this is a complaint requiring follow-up
    /// </summary>
    public bool IsComplaint { get; set; }

    /// <summary>
    /// Whether the complaint has been resolved
    /// </summary>
    public bool IsResolved { get; set; }

    public DateTime? ResolvedAt { get; set; }

    // Navigation properties
    public virtual RestaurantOrder Order { get; set; } = null!;

    // Business methods
    /// <summary>
    /// Calculates average rating from all provided dimension ratings
    /// </summary>
    public decimal? CalculateAverageRating()
    {
        var ratings = new List<int>();
        if (FoodQualityRating.HasValue) ratings.Add(FoodQualityRating.Value);
        if (ServiceSpeedRating.HasValue) ratings.Add(ServiceSpeedRating.Value);
        if (DeliveryExperienceRating.HasValue) ratings.Add(DeliveryExperienceRating.Value);
        if (PresentationRating.HasValue) ratings.Add(PresentationRating.Value);
        if (ValueForMoneyRating.HasValue) ratings.Add(ValueForMoneyRating.Value);

        return ratings.Any() ? (decimal)ratings.Average() : null;
    }

    /// <summary>
    /// Determines if feedback is positive (average rating is 4 or higher)
    /// </summary>
    public bool IsPositiveFeedback()
    {
        var avg = OverallRating ?? CalculateAverageRating();
        return avg.HasValue && avg.Value >= 4;
    }

    /// <summary>
    /// Determines if feedback is negative (average rating is 2 or lower)
    /// </summary>
    public bool IsNegativeFeedback()
    {
        var avg = OverallRating ?? CalculateAverageRating();
        return avg.HasValue && avg.Value <= 2;
    }
}
