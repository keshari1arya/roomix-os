using RoomixOS.Domain.Common.Enums;

namespace RoomixOS.Application.Spa.Response;

public sealed record TherapistResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public Gender? Gender { get; init; }
    public string? Bio { get; init; }
    public IReadOnlyList<int> Specializations { get; init; } = Array.Empty<int>();
    public bool IsRemote { get; init; }
}