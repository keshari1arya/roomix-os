namespace RoomixOS.Domain.Transport.Enums;

/// <summary>
/// Types of transport services available for guests
/// </summary>
public enum TransportType
{
    /// <summary>
    /// Airport transfer service (pickup or drop-off)
    /// </summary>
    AirportTransfer = 1,

    /// <summary>
    /// Local transportation (taxi, rideshare, hotel shuttle)
    /// </summary>
    LocalTransportation = 2,

    /// <summary>
    /// Car rental coordination
    /// </summary>
    CarRental = 3,

    /// <summary>
    /// Tour or excursion booking
    /// </summary>
    TourExcursion = 4
}
