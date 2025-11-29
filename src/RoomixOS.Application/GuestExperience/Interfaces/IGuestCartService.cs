using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;

namespace RoomixOS.Application.GuestExperience.Interfaces;

/// <summary>
/// Service for managing guest shopping carts
/// </summary>
public interface IGuestCartService
{
    /// <summary>
    /// Gets the cart for a specific guest
    /// </summary>
    Task<Result<GuestCartResponse>> GetCartAsync(Guid guestId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds an item to the guest's cart
    /// </summary>
    Task<Result<GuestCartResponse>> AddItemAsync(Guid guestId, AddCartItemRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an item in the guest's cart
    /// </summary>
    Task<Result<GuestCartResponse>> UpdateItemAsync(Guid guestId, Guid itemId, UpdateCartItemRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an item from the guest's cart
    /// </summary>
    Task<Result<GuestCartResponse>> RemoveItemAsync(Guid guestId, Guid itemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all items from the guest's cart
    /// </summary>
    Task<Result<GuestCartResponse>> ClearCartAsync(Guid guestId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the special instructions for the entire cart
    /// </summary>
    Task<Result<GuestCartResponse>> UpdateSpecialInstructionsAsync(Guid guestId, string? instructions, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the current menu for the cart
    /// </summary>
    Task<Result<GuestCartResponse>> SetMenuAsync(Guid guestId, Guid? menuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Increases the quantity of a specific cart item by 1
    /// </summary>
    Task<Result<GuestCartResponse>> IncreaseItemQuantityAsync(Guid guestId, Guid menuItemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Decreases the quantity of a specific cart item by 1
    /// </summary>
    Task<Result<GuestCartResponse>> DecreaseItemQuantityAsync(Guid guestId, Guid itemId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Places an order from the guest's cart
    /// </summary>
    Task<Result<OrderPlacedResponse>> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken cancellationToken = default);

}
