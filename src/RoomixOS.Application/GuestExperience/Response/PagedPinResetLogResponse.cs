namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Paginated response for PIN reset logs
/// </summary>
public class PagedPinResetLogResponse
{
    /// <summary>
    /// List of PIN reset log entries
    /// </summary>
    public List<PinResetLogResponse> Items { get; set; } = new();

    /// <summary>
    /// Total number of logs matching the filter
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Page size
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

