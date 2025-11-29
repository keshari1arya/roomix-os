namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Paginated response for guest list
/// </summary>
public class PagedGuestListResponse
{
    /// <summary>
    /// List of guests
    /// </summary>
    public List<GuestListResponse> Items { get; set; } = new();

    /// <summary>
    /// Total number of guests matching the filter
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

