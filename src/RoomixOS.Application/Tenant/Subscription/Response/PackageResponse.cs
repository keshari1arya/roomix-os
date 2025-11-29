using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Response;

/// <summary>
/// Subscription package response
/// </summary>
public sealed record PackageResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public PackageTier Tier { get; init; }
    public decimal MonthlyPrice { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public bool IsDefault { get; init; }
    public List<FeatureType> Features { get; init; } = new();
}
