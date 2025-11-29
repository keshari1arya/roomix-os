using RoomixOS.Application.Hotels.Response;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating HotelStatsResponse objects with valid defaults
/// </summary>
public class HotelStatsResponseBuilder
{
    private Guid _hotelId = Guid.NewGuid();
    private string _hotelName = "Test Hotel";
    private int _totalRooms = 100;
    private int _availableRooms = 75;
    private int _occupiedRooms = 25;
    private int _outOfOrderRooms = 0;
    private int _maintenanceRooms = 0;
    private decimal _occupancyRate = 25.0m;
    private decimal _availableOccupancyRate = 25.0m;
    private decimal _todayRevenue = 5000.0m;
    private decimal _monthRevenue = 150000.0m;
    private decimal _yearRevenue = 1800000.0m;
    private decimal _averageRoomRate = 200.0m;
    private decimal _revPAR = 50.0m;
    private int _todayCheckIns = 5;
    private int _todayCheckOuts = 3;
    private int _todayReservations = 8;
    private int _todayWalkIns = 2;
    private DateTime _generatedAt = DateTime.UtcNow;

    public HotelStatsResponseBuilder WithHotelId(Guid hotelId)
    {
        _hotelId = hotelId;
        return this;
    }

    public HotelStatsResponseBuilder WithHotelName(string hotelName)
    {
        _hotelName = hotelName;
        return this;
    }

    public HotelStatsResponseBuilder WithTotalRooms(int totalRooms)
    {
        _totalRooms = totalRooms;
        return this;
    }

    public HotelStatsResponseBuilder WithAvailableRooms(int availableRooms)
    {
        _availableRooms = availableRooms;
        return this;
    }

    public HotelStatsResponseBuilder WithOccupiedRooms(int occupiedRooms)
    {
        _occupiedRooms = occupiedRooms;
        return this;
    }

    public HotelStatsResponseBuilder WithOutOfOrderRooms(int outOfOrderRooms)
    {
        _outOfOrderRooms = outOfOrderRooms;
        return this;
    }

    public HotelStatsResponseBuilder WithMaintenanceRooms(int maintenanceRooms)
    {
        _maintenanceRooms = maintenanceRooms;
        return this;
    }

    public HotelStatsResponseBuilder WithOccupancyRate(decimal occupancyRate)
    {
        _occupancyRate = occupancyRate;
        return this;
    }

    public HotelStatsResponseBuilder WithAvailableOccupancyRate(decimal availableOccupancyRate)
    {
        _availableOccupancyRate = availableOccupancyRate;
        return this;
    }

    public HotelStatsResponseBuilder WithTodayRevenue(decimal todayRevenue)
    {
        _todayRevenue = todayRevenue;
        return this;
    }

    public HotelStatsResponseBuilder WithMonthRevenue(decimal monthRevenue)
    {
        _monthRevenue = monthRevenue;
        return this;
    }

    public HotelStatsResponseBuilder WithYearRevenue(decimal yearRevenue)
    {
        _yearRevenue = yearRevenue;
        return this;
    }

    public HotelStatsResponseBuilder WithAverageRoomRate(decimal averageRoomRate)
    {
        _averageRoomRate = averageRoomRate;
        return this;
    }

    public HotelStatsResponseBuilder WithRevPAR(decimal revPAR)
    {
        _revPAR = revPAR;
        return this;
    }

    public HotelStatsResponseBuilder WithTodayCheckIns(int todayCheckIns)
    {
        _todayCheckIns = todayCheckIns;
        return this;
    }

    public HotelStatsResponseBuilder WithTodayCheckOuts(int todayCheckOuts)
    {
        _todayCheckOuts = todayCheckOuts;
        return this;
    }

    public HotelStatsResponseBuilder WithTodayReservations(int todayReservations)
    {
        _todayReservations = todayReservations;
        return this;
    }

    public HotelStatsResponseBuilder WithTodayWalkIns(int todayWalkIns)
    {
        _todayWalkIns = todayWalkIns;
        return this;
    }

    public HotelStatsResponseBuilder WithGeneratedAt(DateTime generatedAt)
    {
        _generatedAt = generatedAt;
        return this;
    }

    public HotelStatsResponse Build()
    {
        return new HotelStatsResponse
        {
            HotelId = _hotelId,
            HotelName = _hotelName,
            TotalRooms = _totalRooms,
            AvailableRooms = _availableRooms,
            OccupiedRooms = _occupiedRooms,
            OutOfOrderRooms = _outOfOrderRooms,
            MaintenanceRooms = _maintenanceRooms,
            OccupancyRate = _occupancyRate,
            AvailableOccupancyRate = _availableOccupancyRate,
            TodayRevenue = _todayRevenue,
            MonthRevenue = _monthRevenue,
            YearRevenue = _yearRevenue,
            AverageRoomRate = _averageRoomRate,
            RevPAR = _revPAR,
            TodayCheckIns = _todayCheckIns,
            TodayCheckOuts = _todayCheckOuts,
            TodayReservations = _todayReservations,
            TodayWalkIns = _todayWalkIns,
            GeneratedAt = _generatedAt
        };
    }

    /// <summary>
    /// Creates high occupancy hotel stats
    /// </summary>
    public static HotelStatsResponse HighOccupancyStats() =>
        new HotelStatsResponseBuilder()
            .WithTotalRooms(200)
            .WithOccupiedRooms(180)
            .WithAvailableRooms(20)
            .WithOccupancyRate(90.0m)
            .WithAvailableOccupancyRate(90.0m)
            .WithTodayRevenue(36000.0m)
            .WithMonthRevenue(1080000.0m)
            .WithYearRevenue(12960000.0m)
            .WithTodayCheckIns(15)
            .WithTodayCheckOuts(12)
            .WithTodayReservations(20)
            .WithTodayWalkIns(5)
            .Build();

    /// <summary>
    /// Creates low occupancy hotel stats
    /// </summary>
    public static HotelStatsResponse LowOccupancyStats() =>
        new HotelStatsResponseBuilder()
            .WithTotalRooms(100)
            .WithOccupiedRooms(30)
            .WithAvailableRooms(65)
            .WithOutOfOrderRooms(3)
            .WithMaintenanceRooms(2)
            .WithOccupancyRate(30.0m)
            .WithAvailableOccupancyRate(31.6m) // 30/95 available rooms
            .WithTodayRevenue(6000.0m)
            .WithMonthRevenue(180000.0m)
            .WithYearRevenue(2160000.0m)
            .WithTodayCheckIns(8)
            .WithTodayCheckOuts(5)
            .WithTodayReservations(10)
            .WithTodayWalkIns(3)
            .Build();
}
