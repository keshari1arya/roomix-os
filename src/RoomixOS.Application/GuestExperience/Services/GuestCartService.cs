using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Mappers;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.GuestExperience.Services;

public class GuestCartService : IGuestCartService
{
    private readonly IGuestExperienceReadDbContext _readDb;
    private readonly IGuestExperienceWriteDbContext _writeDb;
    private readonly IRestaurantReadDbContext _restaurantReadDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly IOrderService _orderService;

    public GuestCartService(
        IGuestExperienceReadDbContext readDb,
        IGuestExperienceWriteDbContext writeDb,
        IRestaurantReadDbContext restaurantReadDb,
        ICurrentUserContext currentUser,
        IOrderService orderService)
    {
        _readDb = readDb;
        _writeDb = writeDb;
        _restaurantReadDb = restaurantReadDb;
        _currentUser = currentUser;
        _orderService = orderService;
    }

    public async Task<Result<GuestCartResponse>> GetCartAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        var cart = await _readDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId
                                && c.TenantId == _currentUser.TenantId
                                && c.DeletedAt == null
                                && c.IsOrdered == false,
             cancellationToken);

        if (cart == null)
        {
            // Create empty cart if none exists
            cart = new GuestCart
            {
                TenantId = _currentUser.TenantId,
                GuestId = guestId,
                HotelId = await GetHotelIdForGuest(guestId, cancellationToken),
                LastUpdatedAt = DateTime.UtcNow,
            };
            cart.ExpiresAt = DateTime.UtcNow.AddHours(48);

            await _writeDb.GuestCarts.AddAsync(cart, cancellationToken);
            await _writeDb.SaveChangesAsync(cancellationToken);
        }

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> AddItemAsync(Guid guestId, AddCartItemRequest request, CancellationToken cancellationToken = default)
    {
        // Get or create cart
        var cartResult = await GetCartAsync(guestId, cancellationToken);
        if (!cartResult.IsSuccess) return Result<GuestCartResponse>.Failure(cartResult.Error ?? "Failed to get cart");



        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .SingleOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null && c.IsOrdered == false, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        // Validate menu item exists and is available
        var menuItem = await _restaurantReadDb.MenuItems
            .SingleOrDefaultAsync(mi => mi.Id == request.MenuItemId && mi.TenantId == _currentUser.TenantId && mi.DeletedAt == null, cancellationToken);

        if (menuItem == null) return Result<GuestCartResponse>.NotFound("Menu item not found");
        if (!menuItem.IsOrderable) return Result<GuestCartResponse>.BadRequest("Menu item is not available for ordering");

        // If cart is empty, set its MenuId to the menu of the first item added
        if (!cart.Items.Any())
        {
            cart.MenuId = menuItem.MenuId;
        }

        // Check if cart already has items from a different menu
        if (cart.MenuId != menuItem.MenuId)
        {
            return Result<GuestCartResponse>.BadRequest($"Your cart has items from a different menu. Please clear your cart before adding items from the '{menuItem.Menu?.Name}' menu.");
        }

        // Check if item already exists in cart
        var existingItem = cart.Items.FirstOrDefault(i => i.MenuItemId == request.MenuItemId);
        if (existingItem != null)
        {
            // Update quantity
            existingItem.Quantity = request.Quantity;
            existingItem.SpecialInstructions = request.SpecialInstructions;
        }
        else
        {
            // Add new item
            var cartItem = new GuestCartItem
            {
                TenantId = _currentUser.TenantId,
                GuestCartId = cart.Id,
                MenuItemId = request.MenuItemId,
                NameSnapshot = menuItem.Name,
                PriceSnapshot = menuItem.GetPrice(Domain.Restaurant.Enums.OrderType.RoomService), // Default to RoomService
                Quantity = request.Quantity,
                SpecialInstructions = request.SpecialInstructions
            };

            await _writeDb.GuestCartItems.AddAsync(cartItem, cancellationToken);
        }

        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> UpdateItemAsync(Guid guestId, Guid itemId, UpdateCartItemRequest request, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return Result<GuestCartResponse>.NotFound("Cart item not found");

        item.Quantity = request.Quantity;
        item.SpecialInstructions = request.SpecialInstructions;

        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> RemoveItemAsync(Guid guestId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return Result<GuestCartResponse>.NotFound("Cart item not found");

        cart.Items.Remove(item);
        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> ClearCartAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        cart.Items.Clear();
        cart.SpecialInstructions = null;
        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> UpdateSpecialInstructionsAsync(Guid guestId, string? instructions, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        cart.SpecialInstructions = instructions;
        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> SetMenuAsync(Guid guestId, Guid? menuId, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        cart.MenuId = menuId;
        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }


    public async Task<Result<GuestCartResponse>> IncreaseItemQuantityAsync(Guid guestId, Guid menuItemId, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.MenuItemId == menuItemId);
        if (item == null) return Result<GuestCartResponse>.NotFound("Cart item not found");

        // Validate against menu item availability
        var menuItem = await _restaurantReadDb.MenuItems
            .FirstOrDefaultAsync(mi => mi.Id == item.MenuItemId && mi.TenantId == _currentUser.TenantId && mi.DeletedAt == null, cancellationToken);

        if (menuItem == null) return Result<GuestCartResponse>.NotFound("Menu item not found");
        if (!menuItem.IsOrderable) return Result<GuestCartResponse>.BadRequest("Menu item is not available for ordering");

        // Increase quantity by 1
        item.Quantity += 1;

        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    public async Task<Result<GuestCartResponse>> DecreaseItemQuantityAsync(Guid guestId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);

        if (cart == null) return Result<GuestCartResponse>.NotFound("Cart not found");

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return Result<GuestCartResponse>.NotFound("Cart item not found");

        // Decrease quantity by 1
        item.Quantity = Math.Max(0, item.Quantity - 1);

        if (item.Quantity == 0)
        {
            // Remove item if quantity becomes 0
            cart.Items.Remove(item);
        }

        Touch(cart);
        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result<GuestCartResponse>.Success(cart.ToResponse());
    }

    private async Task<Guid> GetHotelIdForGuest(Guid guestId, CancellationToken cancellationToken)
    {
        var guest = await _readDb.Guests
            .FirstOrDefaultAsync(g => g.Id == guestId && g.TenantId == _currentUser.TenantId && g.DeletedAt == null, cancellationToken);

        return guest?.HotelId ?? Guid.Empty;
    }

    public async Task<Result<OrderPlacedResponse>> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken cancellationToken = default)
    {
        var guestId = _currentUser.UserId;
        if (guestId == Guid.Empty)
        {
            return Result<OrderPlacedResponse>.Failure("Invalid guest session");
        }

        // Get the guest to validate they exist and get their details
        var guest = await _readDb.Guests
            .FirstOrDefaultAsync(g => g.Id == guestId &&
                                    g.TenantId == _currentUser.TenantId &&
                                    g.DeletedAt == null,
                                cancellationToken);

        if (guest == null)
        {
            return Result<OrderPlacedResponse>.Failure("Guest not found");
        }

        // Get the guest's cart
        var cart = await _writeDb.GuestCarts
            .Include(c => c.Items)
            .SingleOrDefaultAsync(c => c.GuestId == guestId &&
                                    c.TenantId == _currentUser.TenantId &&
                                    c.DeletedAt == null &&
                                    c.IsOrdered == false,
                                cancellationToken);

        if (cart == null)
        {
            return Result<OrderPlacedResponse>.Failure("Cart not found");
        }

        if (cart.IsOrdered)
            return Result<OrderPlacedResponse>.Conflict("This cart has already been ordered");
        if (!cart.Items.Any())
            return Result<OrderPlacedResponse>.BadRequest("Cart is empty");
        if (cart.ExpiresAt.HasValue && cart.ExpiresAt < DateTime.UtcNow)
            return Result<OrderPlacedResponse>.BadRequest("Cart has expired");


        // Parse OrderType from string
        if (!Enum.TryParse<OrderType>(request.OrderType, true, out var orderType))
        {
            orderType = OrderType.RoomService; // Default fallback
        }

        // Create restaurant order from cart (JWT-based - uses guest ID)
        var createOrderRequest = new CreateOrderFromCartRequest
        {
            GuestCartId = cart.Id,
            GuestId = guestId,
            OrderType = orderType,
            Notes = request.SpecialInstructions,
            ContactPhone = request.ContactPhone
        };

        var orderResult = await _orderService.CreateOrderFromGuestCartAsync(createOrderRequest, cancellationToken);

        if (!orderResult.IsSuccess)
        {
            return Result<OrderPlacedResponse>.Failure(orderResult.Error ?? "Failed to create restaurant order");
        }

        var restaurantOrder = orderResult.Value!;

        // Generate order number if not provided
        var orderNumber = $"ORD-{restaurantOrder.Id:N}"[..8].ToUpper();

        // Mark cart as ordered
        // cart.MarkAsOrdered(restaurantOrder.Id, orderNumber);
        cart.IsOrdered = true;
        cart.OrderedAt = DateTime.UtcNow;
        cart.RestaurantOrderId = restaurantOrder.Id;
        cart.OrderNumber = orderNumber;

        await _writeDb.SaveChangesAsync(cancellationToken);

        // Return order placed confirmation
        var response = new OrderPlacedResponse
        {
            OrderId = restaurantOrder.Id,
            OrderNumber = orderNumber,
            TotalAmount = restaurantOrder.TotalAmount,
            CurrencyCode = restaurantOrder.CurrencyCode,
            ItemCount = restaurantOrder.Items?.Count ?? 0,
            EstimatedPrepTimeMinutes = restaurantOrder.EstimatedPrepMinutes,
            PlacedAt = restaurantOrder.PlacedAt,
            EstimatedReadyAt = restaurantOrder.PlacedAt.AddMinutes(restaurantOrder.EstimatedPrepMinutes),
            Status = restaurantOrder.Status.ToString(),
            RoomNumber = guest.RoomNumber,
            OrderType = restaurantOrder.OrderType.ToString(),
            SpecialInstructions = restaurantOrder.Notes,
            ContactPhone = request.ContactPhone,
            Message = "Your order has been placed successfully! Our kitchen team will start preparing your food shortly."
        };

        return Result<OrderPlacedResponse>.Success(response);
    }

    private void Touch(GuestCart cart)
    {
        cart.LastUpdatedAt = DateTime.UtcNow;
    }
}
