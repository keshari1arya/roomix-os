using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Configurable data retention policies for restaurant analytics data
/// Allows tenant/hotel-specific retention periods for compliance and cost management
/// </summary>
public class RestaurantDataRetentionPolicy : BaseTenantEntity
{
    public Guid HotelId { get; set; }

    // Retention periods (in days, null = unlimited retention)
    /// <summary>
    /// How long to retain order records (null = forever)
    /// </summary>
    public int? OrderRetentionDays { get; set; }

    /// <summary>
    /// How long to retain event logs (null = forever)
    /// </summary>
    public int? EventLogRetentionDays { get; set; }

    /// <summary>
    /// How long to retain customer feedback (null = forever)
    /// </summary>
    public int? FeedbackRetentionDays { get; set; }

    /// <summary>
    /// How long to retain inventory logs (null = forever)
    /// </summary>
    public int? InventoryLogRetentionDays { get; set; }

    /// <summary>
    /// How long to retain menu change logs (null = forever)
    /// </summary>
    public int? MenuChangeLogRetentionDays { get; set; }

    /// <summary>
    /// How long to retain status history records (null = forever)
    /// </summary>
    public int? StatusHistoryRetentionDays { get; set; }

    // Archive settings
    /// <summary>
    /// Whether to archive old data instead of deleting it
    /// </summary>
    public bool EnableArchiving { get; set; }

    /// <summary>
    /// After how many days should data be archived (moved to cold storage)
    /// </summary>
    public int? ArchiveAfterDays { get; set; }

    /// <summary>
    /// Storage location for archived data (e.g., S3 bucket, Azure Blob)
    /// </summary>
    public string? ArchiveStorageLocation { get; set; }

    // Compliance flags
    /// <summary>
    /// Whether GDPR compliance is required (affects personal data retention)
    /// </summary>
    public bool RequiresGDPRCompliance { get; set; }

    /// <summary>
    /// Whether to anonymize data instead of deleting it
    /// </summary>
    public bool RequiresDataAnonymization { get; set; }

    /// <summary>
    /// After how many days should personal data be anonymized
    /// </summary>
    public int? AnonymizeAfterDays { get; set; }

    // Auto-cleanup settings
    /// <summary>
    /// Whether automatic cleanup is enabled
    /// </summary>
    public bool EnableAutoCleanup { get; set; }

    /// <summary>
    /// Time of day (UTC) when cleanup should run (e.g., "02:00:00")
    /// </summary>
    public TimeOnly? CleanupScheduleTime { get; set; }

    /// <summary>
    /// Last time cleanup was executed
    /// </summary>
    public DateTime? LastCleanupAt { get; set; }

    // Additional settings
    /// <summary>
    /// Additional retention policy settings as JSON
    /// </summary>
    public string? Metadata { get; set; }

    // Business methods
    /// <summary>
    /// Checks if a record should be deleted based on retention policy
    /// </summary>
    public bool ShouldDelete(DateTime recordDate, int? retentionDays)
    {
        if (!retentionDays.HasValue) return false; // Unlimited retention

        var cutoffDate = DateTime.UtcNow.AddDays(-retentionDays.Value);
        return recordDate < cutoffDate;
    }

    /// <summary>
    /// Checks if a record should be archived
    /// </summary>
    public bool ShouldArchive(DateTime recordDate)
    {
        if (!EnableArchiving || !ArchiveAfterDays.HasValue) return false;

        var archiveCutoff = DateTime.UtcNow.AddDays(-ArchiveAfterDays.Value);
        return recordDate < archiveCutoff;
    }

    /// <summary>
    /// Checks if personal data should be anonymized
    /// </summary>
    public bool ShouldAnonymize(DateTime recordDate)
    {
        if (!RequiresDataAnonymization || !AnonymizeAfterDays.HasValue) return false;

        var anonymizeCutoff = DateTime.UtcNow.AddDays(-AnonymizeAfterDays.Value);
        return recordDate < anonymizeCutoff;
    }

    /// <summary>
    /// Gets the effective retention days for a specific data type
    /// </summary>
    public int? GetRetentionDays(string dataType)
    {
        return dataType.ToLower() switch
        {
            "order" => OrderRetentionDays,
            "event" => EventLogRetentionDays,
            "feedback" => FeedbackRetentionDays,
            "inventory" => InventoryLogRetentionDays,
            "menuchange" => MenuChangeLogRetentionDays,
            "statushistory" => StatusHistoryRetentionDays,
            _ => null
        };
    }
}
