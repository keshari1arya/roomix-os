using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Room availability summary response
/// </summary>
public sealed record RoomAvailabilitySummaryResponse
{
    public int TotalRooms { get; init; }
    public int AvailableRooms { get; init; }
    public int OccupiedRooms { get; init; }
    public int OutOfOrderRooms { get; init; }
    public int MaintenanceRooms { get; init; }
    public int DirtyRooms { get; init; }
    public Dictionary<RoomType, int> RoomsByType { get; init; } = new();
    public Dictionary<RoomStatus, int> RoomsByStatus { get; init; } = new();
}

