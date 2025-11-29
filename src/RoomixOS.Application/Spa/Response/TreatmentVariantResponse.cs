namespace RoomixOS.Application.Spa.Response;

public sealed record TreatmentVariantResponse
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public int DurationMinutes { get; init; }
    public decimal? VariantPrice { get; init; }
    public bool IsDefault { get; init; }
}