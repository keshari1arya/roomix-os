using System.Text;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Extensions;

/// <summary>
/// Extension methods for mapping between Hotel entities and DTOs
/// </summary>
public static class HotelMappingExtensions
{
    /// <summary>
    /// Converts CreateHotelRequest to Hotel entity
    /// </summary>
    public static Hotel ToEntity(this CreateHotelRequest request, Guid tenantId, Guid userId)
    {
        return new Hotel
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = request.Name,
            Description = request.Description,
            Code = request.Code.ToUpperInvariant(),
            Type = request.Type,
            StarRating = request.StarRating,
            Status = HotelStatus.Draft, // Start as draft
            IsActive = false,

            // Address
            AddressLine1 = request.AddressLine1,
            AddressLine2 = request.AddressLine2,
            City = request.City,
            State = request.State,
            Country = request.Country,
            PostalCode = request.PostalCode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,

            // Contact
            Phone = request.Phone,
            Phone2 = request.Phone2,
            Email = request.Email.ToLowerInvariant(),
            Website = request.Website,

            // Operational
            CheckInTime = request.CheckInTime,
            CheckOutTime = request.CheckOutTime,
            Currency = request.Currency.ToUpperInvariant(),
            TimeZone = request.TimeZone,
            Services = request.Services,

            // Manager
            ManagerName = request.ManagerName,
            ManagerEmail = request.ManagerEmail?.ToLowerInvariant(),
            ManagerPhone = request.ManagerPhone,

            // Assets (will be promoted after creation)
            LogoAssetId = request.LogoAssetId,
            BackgroundAssetId = request.BackgroundAssetId,

            // Audit
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };
    }

    /// <summary>
    /// Updates Hotel entity from UpdateHotelRequest
    /// </summary>
    public static void UpdateFromRequest(this Hotel hotel, UpdateHotelRequest request, Guid userId)
    {
        if (!string.IsNullOrEmpty(request.Name))
            hotel.Name = request.Name;

        if (request.Description is not null)
            hotel.Description = request.Description;

        if (request.Type.HasValue)
            hotel.Type = request.Type.Value;

        if (request.StarRating.HasValue)
            hotel.StarRating = request.StarRating.Value;

        // Address updates
        if (!string.IsNullOrEmpty(request.AddressLine1))
            hotel.AddressLine1 = request.AddressLine1;

        if (request.AddressLine2 is not null)
            hotel.AddressLine2 = request.AddressLine2;

        if (!string.IsNullOrEmpty(request.City))
            hotel.City = request.City;

        if (!string.IsNullOrEmpty(request.State))
            hotel.State = request.State;

        if (!string.IsNullOrEmpty(request.Country))
            hotel.Country = request.Country;

        if (!string.IsNullOrEmpty(request.PostalCode))
            hotel.PostalCode = request.PostalCode;

        if (request.Latitude.HasValue)
            hotel.Latitude = request.Latitude.Value;

        if (request.Longitude.HasValue)
            hotel.Longitude = request.Longitude.Value;

        // Contact updates
        if (!string.IsNullOrEmpty(request.Phone))
            hotel.Phone = request.Phone;

        if (request.Phone2 is not null)
            hotel.Phone2 = request.Phone2;

        if (!string.IsNullOrEmpty(request.Email))
            hotel.Email = request.Email.ToLowerInvariant();

        if (request.Website is not null)
            hotel.Website = request.Website;

        // Operational updates
        if (request.CheckInTime.HasValue)
            hotel.CheckInTime = request.CheckInTime.Value;

        if (request.CheckOutTime.HasValue)
            hotel.CheckOutTime = request.CheckOutTime.Value;

        if (!string.IsNullOrEmpty(request.Currency))
            hotel.Currency = request.Currency.ToUpperInvariant();

        if (!string.IsNullOrEmpty(request.TimeZone))
            hotel.TimeZone = request.TimeZone;

        if (request.Services.HasValue)
            hotel.Services = request.Services.Value;

        // Manager updates
        if (request.ManagerName is not null)
            hotel.ManagerName = request.ManagerName;

        if (request.ManagerEmail is not null)
            hotel.ManagerEmail = request.ManagerEmail?.ToLowerInvariant();

        if (request.ManagerPhone is not null)
            hotel.ManagerPhone = request.ManagerPhone;

        // Assets (will be promoted after update)
        if (request.LogoAssetId != hotel.LogoAssetId)
            hotel.LogoAssetId = request.LogoAssetId;

        if (request.BackgroundAssetId != hotel.BackgroundAssetId)
            hotel.BackgroundAssetId = request.BackgroundAssetId;

        // Audit
        hotel.UpdatedAt = DateTime.UtcNow;
        hotel.UpdatedBy = userId;
    }

    /// <summary>
    /// Converts Hotel entity to HotelResponse (sync version without asset URLs)
    /// </summary>
    public static HotelResponse ToResponse(this Hotel hotel)
    {
        return new HotelResponse
        {
            Id = hotel.Id,
            TenantId = hotel.TenantId,
            Name = hotel.Name,
            Description = hotel.Description,
            Code = hotel.Code,
            Type = hotel.Type,
            TypeName = hotel.Type.ToString(),
            StarRating = hotel.StarRating,
            Status = hotel.Status,
            StatusName = hotel.Status.ToString(),
            IsActive = hotel.IsActive,

            // Address
            FullAddress = BuildFullAddress(hotel),
            AddressLine1 = hotel.AddressLine1,
            AddressLine2 = hotel.AddressLine2,
            City = hotel.City,
            State = hotel.State,
            Country = hotel.Country,
            PostalCode = hotel.PostalCode,
            Latitude = hotel.Latitude,
            Longitude = hotel.Longitude,

            // Contact
            Phone = hotel.Phone,
            Phone2 = hotel.Phone2,
            Email = hotel.Email,
            Website = hotel.Website,

            // Operational
            CheckInTime = hotel.CheckInTime,
            CheckInTimeFormatted = hotel.CheckInTime.ToString("HH:mm"),
            CheckOutTime = hotel.CheckOutTime,
            CheckOutTimeFormatted = hotel.CheckOutTime.ToString("HH:mm"),
            Currency = hotel.Currency,
            TimeZone = hotel.TimeZone,
            Services = hotel.Services,
            ServicesList = GetServicesList(hotel.Services),

            // Manager
            ManagerName = hotel.ManagerName,
            ManagerEmail = hotel.ManagerEmail,
            ManagerPhone = hotel.ManagerPhone,

            // Assets
            LogoAssetId = hotel.LogoAssetId,
            BackgroundAssetId = hotel.BackgroundAssetId,
            LogoUrl = null, // Set by async version
            BackgroundUrl = null, // Set by async version

            // Statistics (would be calculated from rooms/reservations in real implementation)
            TotalRooms = 0, // TODO: Calculate from rooms
            AvailableRooms = 0,
            OccupiedRooms = 0,
            OccupancyRate = 0m,

            // Audit
            CreatedAt = hotel.CreatedAt,
            UpdatedAt = hotel.UpdatedAt,
            ActivatedAt = hotel.ActivatedAt,
            CreatedBy = hotel.CreatedBy,
            UpdatedBy = hotel.UpdatedBy
        };
    }

    /// <summary>
    /// Converts Hotel entity to HotelResponse with asset URLs (async version)
    /// </summary>
    public static async Task<HotelResponse> ToResponseWithAssetsAsync(this Hotel hotel, IAssetService assetService, int urlExpirationMinutes = 240)
    {
        var response = hotel.ToResponse();

        // Get presigned URLs for logo and background images
        string? logoUrl = null;
        string? backgroundUrl = null;

        if (hotel.LogoAssetId.HasValue)
        {
            var logoUrlResult = await assetService.GetAssetDownloadUrlAsync(hotel.LogoAssetId.Value, urlExpirationMinutes);
            if (logoUrlResult.IsSuccess)
            {
                logoUrl = logoUrlResult.Value;
            }
        }

        if (hotel.BackgroundAssetId.HasValue)
        {
            var backgroundUrlResult = await assetService.GetAssetDownloadUrlAsync(hotel.BackgroundAssetId.Value, urlExpirationMinutes);
            if (backgroundUrlResult.IsSuccess)
            {
                backgroundUrl = backgroundUrlResult.Value;
            }
        }

        // Return new response with asset URLs populated
        return response with
        {
            LogoUrl = logoUrl,
            BackgroundUrl = backgroundUrl
        };
    }

    /// <summary>
    /// Converts list of Hotel entities to HotelResponse list (sync version without asset URLs)
    /// </summary>
    public static IEnumerable<HotelResponse> ToResponseList(this IEnumerable<Hotel> hotels)
    {
        return hotels.Select(h => h.ToResponse());
    }

    /// <summary>
    /// Converts list of Hotel entities to HotelResponse list with asset URLs (async version)
    /// </summary>
    public static IEnumerable<HotelResponse> ToResponseListWithAssetsAsync(this IEnumerable<Hotel> hotels, IAssetService assetService, int urlExpirationMinutes = 240)
    {
        // var hotelList = hotels.ToList();

        // // Process in parallel with controlled concurrency
        // var semaphore = new SemaphoreSlim(10); // Limit to 10 concurrent operations
        // var tasks = hotelList.Select(async hotel =>
        // {
        //     await semaphore.WaitAsync();
        //     try
        //     {
        //         return await hotel.ToResponseWithAssetsAsync(assetService, urlExpirationMinutes);
        //     }
        //     finally
        //     {
        //         semaphore.Release();
        //     }
        // });

        // return await Task.WhenAll(tasks);
        // TODO: This is a temporary workaround to avoid concurrency issues. Better avoid service calls in mapping extensions.
        return hotels.Select(async h => await h.ToResponseWithAssetsAsync(assetService, urlExpirationMinutes))
                     .Select(t => t.Result); // Wait for each task to complete
    }

    /// <summary>
    /// Creates a mock HotelStatsResponse (in real implementation, this would query actual data)
    /// </summary>
    public static HotelStatsResponse ToStatsResponse(this Hotel hotel)
    {
        // In a real implementation, these statistics would be calculated from actual room and reservation data
        return new HotelStatsResponse
        {
            HotelId = hotel.Id,
            HotelName = hotel.Name,
            TotalRooms = 0, // Would come from hotel.Rooms.Count()
            AvailableRooms = 0, // Would be calculated
            OccupiedRooms = 0, // Would be calculated
            OutOfOrderRooms = 0, // Would be calculated
            MaintenanceRooms = 0, // Would be calculated
            OccupancyRate = 0m, // Would be calculated
            AvailableOccupancyRate = 0m, // Would be calculated
            TodayRevenue = 0m, // Would come from reservations/billing
            MonthRevenue = 0m, // Would come from reservations/billing
            YearRevenue = 0m, // Would come from reservations/billing
            AverageRoomRate = 0m, // Would be calculated
            RevPAR = 0m, // Would be calculated
            TodayCheckIns = 0, // Would come from reservations
            TodayCheckOuts = 0, // Would come from reservations
            TodayReservations = 0, // Would come from reservations
            TodayWalkIns = 0, // Would come from reservations
            GeneratedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Builds full formatted address from hotel entity
    /// </summary>
    private static string BuildFullAddress(Hotel hotel)
    {
        var sb = new StringBuilder();
        sb.Append(hotel.AddressLine1);

        if (!string.IsNullOrEmpty(hotel.AddressLine2))
            sb.Append($", {hotel.AddressLine2}");

        sb.Append($", {hotel.City}, {hotel.State} {hotel.PostalCode}, {hotel.Country}");

        return sb.ToString();
    }

    /// <summary>
    /// Converts ServiceDepartments enum to list of service names
    /// </summary>
    private static List<string> GetServicesList(ServiceDepartments services)
    {
        var servicesList = new List<string>();

        if (services.HasFlag(ServiceDepartments.Restaurant))
            servicesList.Add("Restaurant");

        if (services.HasFlag(ServiceDepartments.Spa))
            servicesList.Add("Spa");

        if (services.HasFlag(ServiceDepartments.Transport))
            servicesList.Add("Transport");

        if (services.HasFlag(ServiceDepartments.Housekeeping))
            servicesList.Add("Housekeeping");

        if (services.HasFlag(ServiceDepartments.Maintenance))
            servicesList.Add("Maintenance");

        if (services.HasFlag(ServiceDepartments.Laundry))
            servicesList.Add("Laundry");

        if (services.HasFlag(ServiceDepartments.Minibar))
            servicesList.Add("Minibar");

        return servicesList;
    }
}
