namespace RoomixOS.Application.Spa.Response;

public sealed record TreatmentResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int DurationMinutes { get; init; }
    public decimal BasePrice { get; init; }
    public string CurrencyCode { get; init; } = "USD";
    public int TreatmentType { get; init; }
    public Guid? DefaultVariantId { get; init; }
    public IReadOnlyList<TreatmentVariantResponse> Variants { get; init; } = Array.Empty<TreatmentVariantResponse>();
    public Guid? PrimaryImageAssetId { get; init; }
    public IReadOnlyList<Guid> ImageAssetIds { get; init; } = Array.Empty<Guid>();
    public IReadOnlyList<string> ImageUrls { get; init; } = Array.Empty<string>();
}
