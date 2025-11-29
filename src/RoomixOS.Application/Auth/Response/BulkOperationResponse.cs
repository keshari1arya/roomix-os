namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response DTO for bulk operations
/// </summary>
public class BulkOperationResponse
{
    /// <summary>
    /// Success message describing the operation result
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Number of items successfully processed
    /// </summary>
    public int ProcessedCount { get; set; }
    
    /// <summary>
    /// Total number of items requested for processing
    /// </summary>
    public int RequestedCount { get; set; }
    
    /// <summary>
    /// Indicates if all items were processed successfully
    /// </summary>
    public bool AllProcessed => ProcessedCount == RequestedCount;
}
