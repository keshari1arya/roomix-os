namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Response DTO for hotel statistics
/// </summary>
public sealed record HotelStatsResponse
{
    /// <summary>Hotel ID</summary>
    public required Guid HotelId { get; init; }

    /// <summary>Hotel name</summary>
    public required string HotelName { get; init; }

    /// <summary>Total number of rooms</summary>
    public required int TotalRooms { get; init; }

    /// <summary>Number of available rooms</summary>
    public required int AvailableRooms { get; init; }

    /// <summary>Number of occupied rooms</summary>
    public required int OccupiedRooms { get; init; }

    /// <summary>Number of out-of-order rooms</summary>
    public required int OutOfOrderRooms { get; init; }

    /// <summary>Number of maintenance rooms</summary>
    public required int MaintenanceRooms { get; init; }

    /// <summary>Current occupancy percentage</summary>
    public required decimal OccupancyRate { get; init; }

    /// <summary>Available occupancy percentage (excluding OOO and maintenance)</summary>
    public required decimal AvailableOccupancyRate { get; init; }

    /// <summary>Revenue for today</summary>
    public required decimal TodayRevenue { get; init; }

    /// <summary>Revenue for this month</summary>
    public required decimal MonthRevenue { get; init; }

    /// <summary>Revenue for this year</summary>
    public required decimal YearRevenue { get; init; }

    /// <summary>Average room rate</summary>
    public required decimal AverageRoomRate { get; init; }

    /// <summary>Revenue per available room</summary>
    public required decimal RevPAR { get; init; }

    /// <summary>Number of check-ins today</summary>
    public required int TodayCheckIns { get; init; }

    /// <summary>Number of check-outs today</summary>
    public required int TodayCheckOuts { get; init; }

    /// <summary>Number of reservations today</summary>
    public required int TodayReservations { get; init; }

    /// <summary>Number of walk-ins today</summary>
    public required int TodayWalkIns { get; init; }

    /// <summary>Statistics generation timestamp</summary>
    public required DateTime GeneratedAt { get; init; }
}
