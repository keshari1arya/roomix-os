using RoomixOS.Application.Tenant.Subscription.Response;

namespace RoomixOS.Application.Tenant.Subscription.Response;

/// <summary>
/// Response for successful subscription purchase (mock payment)
/// </summary>
public sealed record SubscriptionPurchaseResponse
{
    /// <summary>
    /// Purchase success status
    /// </summary>
    public bool Success { get; init; }
    
    /// <summary>
    /// Created subscription details
    /// </summary>
    public TenantSubscriptionResponse Subscription { get; init; } = null!;
    
    /// <summary>
    /// Mock payment transaction ID
    /// </summary>
    public string TransactionId { get; init; } = string.Empty;
    
    /// <summary>
    /// Purchase confirmation message
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// Trial information (if applicable)
    /// </summary>
    public TrialInfo? Trial { get; init; }
    
    /// <summary>
    /// Next steps after purchase
    /// </summary>
    public List<string> NextSteps { get; init; } = new();
}

/// <summary>
/// Trial period information
/// </summary>
public sealed record TrialInfo
{
    public bool IsTrialActive { get; init; }
    public DateTime TrialStartDate { get; init; }
    public DateTime TrialEndDate { get; init; }
    public int TrialDaysRemaining { get; init; }
}
