using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;

namespace RoomixOS.Application.Restaurant.Interfaces;

/// <summary>
/// Service interface for managing restaurants within hotels
/// </summary>
public interface IRestaurantManagementService
{
    /// <summary>
    /// Gets all restaurants for a specific hotel
    /// </summary>
    Task<Result<IEnumerable<RestaurantResponse>>> GetRestaurantsAsync(Guid hotelId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets a specific restaurant by ID
    /// </summary>
    Task<Result<RestaurantResponse>> GetRestaurantAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Creates a new restaurant in the specified hotel
    /// </summary>
    Task<Result<RestaurantResponse>> CreateRestaurantAsync(Guid hotelId, CreateRestaurantRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Updates an existing restaurant
    /// </summary>
    Task<Result<RestaurantResponse>> UpdateRestaurantAsync(Guid hotelId, Guid restaurantId, UpdateRestaurantRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sets the active status of a restaurant
    /// </summary>
    Task<Result> SetRestaurantActiveStatusAsync(Guid hotelId, Guid restaurantId, bool isActive, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Soft deletes a restaurant
    /// </summary>
    Task<Result> DeleteRestaurantAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets restaurants that are currently open
    /// </summary>
    Task<Result<IEnumerable<RestaurantResponse>>> GetOpenRestaurantsAsync(Guid hotelId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets restaurants by cuisine type
    /// </summary>
    Task<Result<IEnumerable<RestaurantResponse>>> GetRestaurantsByCuisineAsync(Guid hotelId, Domain.Restaurant.Enums.CuisineType cuisineType, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets all active restaurants for guest view
    /// </summary>
    Task<Result<IEnumerable<GuestRestaurantResponse>>> GetActiveRestaurantsForGuestAsync(Guid hotelId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets a specific restaurant for guest view
    /// </summary>
    Task<Result<GuestRestaurantResponse>> GetRestaurantForGuestAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default);
}
