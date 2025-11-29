using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Extensions;

/// <summary>
/// Extension methods for mapping between Room entities and DTOs
/// </summary>
public static class RoomMappingExtensions
{
    /// <summary>
    /// Maps Room entity to RoomResponse
    /// </summary>
    public static RoomResponse ToResponse(this Room room)
    {
        return new RoomResponse
        {
            Id = room.Id,
            HotelId = room.HotelId,
            RoomNumber = room.Number,
            Floor = room.Floor,
            Type = room.Type,
            Status = room.Status,
            BaseRate = room.BaseRate,
            MaxOccupancy = room.MaxOccupancy,
            Size = (int)(room.SizeSquareMeters ?? 0),
            Description = room.Description,
            Amenities = new List<RoomAmenity> { room.AmenitiesFlags },
            IsSmokingAllowed = false, // No smoking amenity in enum, would need to be added
            HasBalcony = room.AmenitiesFlags.HasFlag(RoomAmenity.Balcony),
            HasView = room.AmenitiesFlags.HasFlag(RoomAmenity.SeaView) || room.AmenitiesFlags.HasFlag(RoomAmenity.CityView) || room.AmenitiesFlags.HasFlag(RoomAmenity.MountainView) || room.AmenitiesFlags.HasFlag(RoomAmenity.GardenView),
            SpecialInstructions = room.Notes,
            CreatedAt = room.CreatedAt,
            UpdatedAt = room.UpdatedAt,
            IsActive = room.IsActive,
            HotelName = room.Hotel?.Name ?? string.Empty,
            HotelCode = room.Hotel?.Code ?? string.Empty
        };
    }

    /// <summary>
    /// Maps CreateRoomRequest to Room entity
    /// </summary>
    public static Room ToEntity(this CreateRoomRequest request)
    {
        // Convert amenities list to flags
        var amenitiesFlags = RoomAmenity.None;
        foreach (var amenity in request.Amenities)
        {
            amenitiesFlags |= amenity;
        }

        return new Room
        {
            Id = Guid.NewGuid(),
            HotelId = request.HotelId,
            Number = request.RoomNumber,
            Floor = request.Floor,
            Type = request.Type,
            Status = request.Status,
            BaseRate = request.BaseRate,
            MaxOccupancy = request.MaxOccupancy,
            SizeSquareMeters = request.Size,
            Description = request.Description,
            AmenitiesFlags = amenitiesFlags,
            Notes = request.SpecialInstructions ?? string.Empty,
            IsActive = true
        };
    }

    /// <summary>
    /// Maps UpdateRoomRequest to Room entity (for updates)
    /// </summary>
    public static void UpdateFromRequest(this Room room, UpdateRoomRequest request)
    {
        room.Number = request.RoomNumber;
        room.Floor = request.Floor;
        room.Type = request.Type;
        room.Status = request.Status;
        room.BaseRate = request.BaseRate;
        room.MaxOccupancy = request.MaxOccupancy;
        room.SizeSquareMeters = request.Size;
        room.Description = request.Description;
        
        // Convert amenities list to flags
        var amenitiesFlags = RoomAmenity.None;
        foreach (var amenity in request.Amenities)
        {
            amenitiesFlags |= amenity;
        }
        room.AmenitiesFlags = amenitiesFlags;
        
        room.Notes = request.SpecialInstructions ?? string.Empty;
    }

    /// <summary>
    /// Maps collection of Room entities to collection of RoomResponse
    /// </summary>
    public static List<RoomResponse> ToResponse(this IEnumerable<Room> rooms)
    {
        return rooms.Select(room => room.ToResponse()).ToList();
    }

    /// <summary>
    /// Creates a Room entity from common properties and room number
    /// </summary>
    public static Room ToEntity(this BulkRoomCommonProperties commonProperties, Guid hotelId, string roomNumber)
    {
        // Convert amenities list to flags
        var amenitiesFlags = RoomAmenity.None;
        foreach (var amenity in commonProperties.Amenities)
        {
            amenitiesFlags |= amenity;
        }

        return new Room
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            Number = roomNumber,
            Floor = commonProperties.Floor,
            Type = commonProperties.Type,
            Status = commonProperties.Status,
            BaseRate = commonProperties.BaseRate,
            MaxOccupancy = commonProperties.MaxOccupancy,
            SizeSquareMeters = commonProperties.Size,
            Description = commonProperties.Description,
            AmenitiesFlags = amenitiesFlags,
            Notes = commonProperties.SpecialInstructions ?? string.Empty,
            IsActive = true,
            Currency = commonProperties.Currency
        };
    }
}
