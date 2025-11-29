using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Mappers;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using GuestLoginSession = RoomixOS.Domain.GuestExperience.Entities.GuestLoginSession;
using Guest = RoomixOS.Domain.GuestExperience.Entities.Guest;
using GuestCart = RoomixOS.Domain.GuestExperience.Entities.GuestCart;
using Menu = RoomixOS.Domain.Restaurant.Entities.Menu;
using MenuItem = RoomixOS.Domain.Restaurant.Entities.MenuItem;

namespace RoomixOS.Application.Restaurant.Services;

public class OrderService : IOrderService
{
    private readonly IRestaurantReadDbContext _readDb;
    private readonly IRestaurantWriteDbContext _writeDb;
    private readonly IGuestExperienceReadDbContext _guestReadDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IRestaurantEventLoggingService _eventLoggingService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IRestaurantReadDbContext readDb,
        IRestaurantWriteDbContext writeDb,
        IGuestExperienceReadDbContext guestReadDb,
        ICurrentUserContext currentUser,
        ISubscriptionService subscriptionService,
        IRestaurantEventLoggingService eventLoggingService,
        ILogger<OrderService> logger)
    {
        _readDb = readDb;
        _writeDb = writeDb;
        _guestReadDb = guestReadDb;
        _currentUser = currentUser;
        _subscriptionService = subscriptionService;
        _eventLoggingService = eventLoggingService;
        _logger = logger;
    }

    private async Task<Result<bool>> EnsureFeatureAsync(CancellationToken ct)
    {
        var has = await _subscriptionService.HasFeatureAsync(_currentUser.TenantId, FeatureType.RestaurantServices, ct);
        if (!has.IsSuccess || has.Value != true) return Result<bool>.Forbidden("Restaurant services not available");
        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateRestaurantAsync(Guid hotelId, Guid restaurantId, CancellationToken ct)
    {
        var restaurantExists = await _readDb.Restaurants
            .AnyAsync(r => r.Id == restaurantId && r.HotelId == hotelId && r.TenantId == _currentUser.TenantId && r.DeletedAt == null, ct);
        if (!restaurantExists) return Result<bool>.NotFound("Restaurant not found");
        return Result<bool>.Success(true);
    }

    public async Task<Result<RestaurantOrderResponse>> CreateOrderAsync(Guid hotelId, Guid restaurantId, CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantOrderResponse>.Forbidden(feature.Error ?? "Forbidden");

        // Validate restaurant
        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<RestaurantOrderResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        // Get guest ID from JWT (ICurrentUserContext.UserId contains GuestId for guests)
        var guestId = _currentUser.UserId;
        if (guestId == Guid.Empty)
            return Result<RestaurantOrderResponse>.Unauthorized("Guest ID not found in token");

        // Validate guest session using GuestId from JWT
        var session = await _guestReadDb.GuestLoginSessions
            .FirstOrDefaultAsync(s => s.GuestId == guestId && s.TenantId == _currentUser.TenantId && s.IsActive, cancellationToken);
        if (session == null || !session.IsActive || session.HotelId != hotelId)
            return Result<RestaurantOrderResponse>.Unauthorized("Invalid or inactive session");

        // Validate menu belongs to restaurant
        var menu = await _readDb.Menus.FirstOrDefaultAsync(m => m.Id == request.MenuId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.TenantId == _currentUser.TenantId && m.IsActive && m.DeletedAt == null, cancellationToken);
        if (menu == null) return Result<RestaurantOrderResponse>.NotFound("Menu not found or inactive");

        if (request.Items == null || request.Items.Count == 0)
            return Result<RestaurantOrderResponse>.BadRequest("At least one item is required");

        var itemIds = request.Items.Select(i => i.MenuItemId).ToList();
        var items = await _readDb.MenuItems
            .Where(i => itemIds.Contains(i.Id) && i.MenuId == menu.Id && i.HotelId == hotelId && i.TenantId == _currentUser.TenantId && i.DeletedAt == null)
            .ToListAsync(cancellationToken);

        if (items.Count != itemIds.Count)
            return Result<RestaurantOrderResponse>.BadRequest("One or more items are invalid");

        // Validate availability and compute prices
        decimal total = 0;
        int estimatedPrep = 0;

        var order = new RestaurantOrder
        {
            TenantId = _currentUser.TenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menu.Id,
            OrderType = request.OrderType,
            Status = OrderStatus.Pending,
            Priority = 0,
            TotalAmount = 0,
            CurrencyCode = menu.CurrencyCode,
            Notes = request.Notes,
            EstimatedPrepMinutes = 0,
            PlacedAt = DateTime.UtcNow
        };

        foreach (var reqItem in request.Items)
        {
            var item = items.First(i => i.Id == reqItem.MenuItemId);
            if (!item.IsOrderable)
                return Result<RestaurantOrderResponse>.BadRequest($"Item not available: {item.Name}");

            var unitPrice = item.GetPrice(request.OrderType);
            var lineTotal = unitPrice * reqItem.Quantity;
            total += lineTotal;
            estimatedPrep = Math.Max(estimatedPrep, item.PreparationTimeMinutes);

            order.Items.Add(new RestaurantOrderItem
            {
                TenantId = _currentUser.TenantId,
                HotelId = hotelId,
                RestaurantOrderId = order.Id,
                MenuItemId = item.Id,
                NameSnapshot = item.Name,
                UnitPrice = unitPrice,
                Quantity = reqItem.Quantity,
                LineTotal = lineTotal,
                Notes = reqItem.Notes,
                EstimatedPrepMinutes = item.PreparationTimeMinutes
            });
        }

        order.TotalAmount = total;
        order.EstimatedPrepMinutes = estimatedPrep;

        // Initial status history
        order.StatusHistory.Add(new OrderStatusHistory
        {
            TenantId = _currentUser.TenantId,
            RestaurantOrderId = order.Id,
            FromStatus = null,
            ToStatus = OrderStatus.Pending,
            ChangedAt = DateTime.UtcNow,
            ChangedByStaffId = _currentUser.UserId
        });

        await _writeDb.RestaurantOrders.AddAsync(order, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);

        // Log order placed event
        await _eventLoggingService.LogOrderEventAsync(
            order,
            RestaurantEventType.OrderPlaced,
            actorRole: "Guest",
            description: $"Order placed with {order.Items.Count} item(s)",
            cancellationToken: cancellationToken);

        return Result<RestaurantOrderResponse>.Success(order.ToResponse());
    }

    public async Task<Result<RestaurantOrderResponse>> GetOrderAsync(Guid hotelId, Guid restaurantId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantOrderResponse>.Forbidden(feature.Error ?? "Forbidden");

        // Validate restaurant
        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<RestaurantOrderResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var order = await _readDb.RestaurantOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == _currentUser.TenantId && o.HotelId == hotelId && o.RestaurantId == restaurantId && o.DeletedAt == null, cancellationToken);

        if (order == null) return Result<RestaurantOrderResponse>.NotFound("Order not found");
        return Result<RestaurantOrderResponse>.Success(order.ToResponse());
    }

    public async Task<Result<IEnumerable<RestaurantOrderResponse>>> GetOrdersAsync(Guid hotelId, Guid restaurantId, int page = 1, int pageSize = 10, string? status = null, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<RestaurantOrderResponse>>.Forbidden(feature.Error ?? "Forbidden");

        // Validate pagination parameters
        if (page < 1)
        {
            return Result<IEnumerable<RestaurantOrderResponse>>.BadRequest("Page number must be greater than 0");
        }

        if (pageSize < 1)
        {
            return Result<IEnumerable<RestaurantOrderResponse>>.BadRequest("Page size must be greater than 0");
        }

        if (pageSize > 100)
        {
            return Result<IEnumerable<RestaurantOrderResponse>>.BadRequest("Page size cannot exceed 100");
        }

        // Validate restaurant
        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<IEnumerable<RestaurantOrderResponse>>.NotFound(restaurant.Error ?? "Restaurant not found");

        var query = _readDb.RestaurantOrders
            .Include(o => o.Items)
            .Where(o => o.TenantId == _currentUser.TenantId && o.HotelId == hotelId && o.RestaurantId == restaurantId && o.DeletedAt == null);

        // Apply filters
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
        {
            query = query.Where(o => o.Status == orderStatus);
        }

        if (startDate.HasValue)
        {
            query = query.Where(o => o.PlacedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(o => o.PlacedAt <= endDate.Value);
        }

        // Apply pagination
        var orders = await query
            .OrderByDescending(o => o.PlacedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var responses = orders.Select(o => o.ToResponse());
        return Result<IEnumerable<RestaurantOrderResponse>>.Success(responses);
    }

    public async Task<Result<RestaurantOrderResponse>> UpdateOrderStatusAsync(Guid hotelId, Guid restaurantId, Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantOrderResponse>.Forbidden(feature.Error ?? "Forbidden");

        // Validate restaurant
        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<RestaurantOrderResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        // Get the order from write context for tracking
        var order = await _writeDb.RestaurantOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == _currentUser.TenantId && o.HotelId == hotelId && o.RestaurantId == restaurantId && o.DeletedAt == null, cancellationToken);

        if (order == null)
            return Result<RestaurantOrderResponse>.NotFound("Order not found");

        // Validate status transition (basic validation)
        if (!IsValidStatusTransition(order.Status, request.Status))
        {
            return Result<RestaurantOrderResponse>.BadRequest($"Invalid status transition from {order.Status} to {request.Status}");
        }

        var fromStatus = order.Status;
        var now = DateTime.UtcNow;

        // Update the order status
        order.Status = request.Status;
        order.UpdatedAt = now;
        order.UpdatedBy = _currentUser.UserId;

        // Set timestamps based on status
        switch (request.Status)
        {
            case OrderStatus.Accepted:
                order.AcceptedAt = now;
                break;
            case OrderStatus.Ready:
                order.ReadyAt = now;
                break;
            case OrderStatus.Delivered:
                order.DeliveredAt = now;
                break;
        }

        await _writeDb.OrderStatusHistories.AddAsync(new OrderStatusHistory
        {
            TenantId = _currentUser.TenantId,
            RestaurantOrderId = order.Id,
            FromStatus = fromStatus,
            ToStatus = request.Status,
            ChangedAt = now,
            ChangedByStaffId = _currentUser.UserId,
            Reason = request.Reason
        }, cancellationToken);

        await _writeDb.SaveChangesAsync(cancellationToken);

        // Log status change event
        var eventType = request.Status switch
        {
            OrderStatus.Accepted => RestaurantEventType.OrderAccepted,
            OrderStatus.Preparing => RestaurantEventType.PreparationStarted,
            OrderStatus.Ready => RestaurantEventType.OrderReady,
            OrderStatus.PickedUp => RestaurantEventType.OrderPickedUp,
            OrderStatus.OutForDelivery => RestaurantEventType.OrderOutForDelivery,
            OrderStatus.Delivered => RestaurantEventType.OrderDelivered,
            OrderStatus.Rejected => RestaurantEventType.OrderRejected,
            OrderStatus.Cancelled => RestaurantEventType.OrderCancelled,
            _ => RestaurantEventType.OrderAccepted
        };

        await _eventLoggingService.LogOrderEventAsync(
            order,
            eventType,
            staffId: _currentUser.UserId,
            actorRole: "Staff",
            description: request.Reason,
            cancellationToken: cancellationToken);

        // Update performance metrics if delivered
        if (request.Status == OrderStatus.Delivered)
        {
            await _eventLoggingService.UpdateOrderPerformanceMetricsAsync(order.Id, cancellationToken);
        }

        _logger.LogInformation("Updated order {OrderId} status to {Status}", orderId, request.Status);
        return Result<RestaurantOrderResponse>.Success(order.ToResponse());
    }

    private static bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
    {
        return currentStatus switch
        {
            OrderStatus.Pending => newStatus == OrderStatus.Accepted || newStatus == OrderStatus.Cancelled,
            OrderStatus.Accepted => newStatus == OrderStatus.Preparing || newStatus == OrderStatus.Cancelled,
            OrderStatus.Preparing => newStatus == OrderStatus.Ready || newStatus == OrderStatus.Cancelled,
            OrderStatus.Ready => newStatus == OrderStatus.Delivered || newStatus == OrderStatus.Cancelled,
            OrderStatus.Delivered => false, // Final status
            OrderStatus.Cancelled => false, // Final status
            _ => false
        };
    }

    public async Task<Result<RestaurantOrderResponse>> CreateOrderFromGuestCartAsync(CreateOrderFromCartRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantOrderResponse>.Forbidden(feature.Error ?? "Forbidden");

        // Validate guest and get guest cart
        var guestResult = await ValidateGuestAsync(request.GuestId, cancellationToken);
        if (!guestResult.IsSuccess) return Result<RestaurantOrderResponse>.NotFound(guestResult.Error!);
        var guest = guestResult.Value!;

        var cartResult = await GetValidatedCartAsync(request.GuestCartId, request.GuestId, cancellationToken);
        if (!cartResult.IsSuccess)
        {
            return Result<RestaurantOrderResponse>.FromFailure(cartResult.Error!, cartResult.ErrorCode);
        }
        var cart = cartResult.Value!;

        // Validate menu and items
        var menuResult = await GetValidatedMenuAsync(cart.MenuId, cart.HotelId, cancellationToken);
        if (!menuResult.IsSuccess) return Result<RestaurantOrderResponse>.NotFound(menuResult.Error!);
        var menu = menuResult.Value!;

        var itemsResult = await GetValidatedMenuItemsAsync(cart, menu, cancellationToken);
        if (!itemsResult.IsSuccess) return Result<RestaurantOrderResponse>.BadRequest(itemsResult.Error!);
        var menuItems = itemsResult.Value!;

        // Create and populate the restaurant order
        var restaurantOrder = CreateRestaurantOrderFromCart(cart, menu, request);
        var (totalAmount, maxPrepTime) = AddOrderItemsFromCart(restaurantOrder, cart, menuItems, request.OrderType);

        restaurantOrder.TotalAmount = totalAmount;
        restaurantOrder.EstimatedPrepMinutes = maxPrepTime;

        AddInitialOrderStatusHistory(restaurantOrder);

        // Save and return
        await _writeDb.RestaurantOrders.AddAsync(restaurantOrder, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);

        // Log order placed event
        await _eventLoggingService.LogOrderEventAsync(
            restaurantOrder,
            RestaurantEventType.OrderPlaced,
            actorRole: "Guest",
            description: $"Order placed from cart with {restaurantOrder.Items.Count} item(s)",
            cancellationToken: cancellationToken);

        return Result<RestaurantOrderResponse>.Success(restaurantOrder.ToResponse());
    }

    #region Private Helper Methods for Cart Order Creation

    /// <summary>
    /// Validates guest and returns guest if valid
    /// </summary>
    private async Task<Result<Guest>> ValidateGuestAsync(Guid guestId, CancellationToken cancellationToken)
    {
        var guest = await _guestReadDb.Guests
            .FirstOrDefaultAsync(g => g.Id == guestId &&
                                    g.TenantId == _currentUser.TenantId &&
                                    g.IsCheckedIn &&
                                    g.DeletedAt == null,
                                cancellationToken);

        return guest == null
            ? Result<Guest>.Failure("Guest not found or not checked in")
            : Result<Guest>.Success(guest);
    }

    /// <summary>
    /// Gets and validates guest cart for ordering
    /// </summary>
    private async Task<Result<GuestCart>> GetValidatedCartAsync(Guid cartId, Guid guestId, CancellationToken cancellationToken)
    {
        var cart = await _guestReadDb.GuestCarts
            .Include(c => c.Items)
            .Include(c => c.Guest)
            .SingleOrDefaultAsync(c => c.Id == cartId &&
                                    c.TenantId == _currentUser.TenantId &&
                                    c.GuestId == guestId &&
                                    c.DeletedAt == null &&
                                    c.IsOrdered == false,
                                cancellationToken);

        if (cart == null)
            return Result<GuestCart>.NotFound("Cart not found");

        if (cart.IsOrdered)
            return Result<GuestCart>.Conflict("This cart has already been ordered");
        if (!cart.Items.Any())
            return Result<GuestCart>.BadRequest("Cart is empty");
        if (cart.ExpiresAt.HasValue && cart.ExpiresAt < DateTime.UtcNow)
            return Result<GuestCart>.BadRequest("Cart has expired");


        return Result<GuestCart>.Success(cart);
    }

    /// <summary>
    /// Gets and validates menu for ordering
    /// </summary>
    private async Task<Result<Menu>> GetValidatedMenuAsync(Guid? menuId, Guid hotelId, CancellationToken cancellationToken)
    {
        if (!menuId.HasValue)
            return Result<Menu>.BadRequest("Cart does not have a selected menu");

        var menu = await _readDb.Menus
            .FirstOrDefaultAsync(m => m.Id == menuId.Value &&
                                    m.HotelId == hotelId &&
                                    m.TenantId == _currentUser.TenantId &&
                                    m.IsActive &&
                                    m.DeletedAt == null,
                                cancellationToken);

        return menu == null
            ? Result<Menu>.Failure("Menu not found or inactive")
            : Result<Menu>.Success(menu);
    }

    /// <summary>
    /// Gets and validates menu items for cart items
    /// </summary>
    private async Task<Result<List<MenuItem>>> GetValidatedMenuItemsAsync(
        GuestCart cart,
        Menu menu,
        CancellationToken cancellationToken)
    {
        var itemIds = cart.Items.Select(i => i.MenuItemId).ToList();
        var menuItems = await _readDb.MenuItems
            .Where(i => itemIds.Contains(i.Id) &&
                       i.MenuId == menu.Id &&
                       i.HotelId == cart.HotelId &&
                       i.TenantId == _currentUser.TenantId &&
                       i.DeletedAt == null)
            .ToListAsync(cancellationToken);

        if (menuItems.Count != itemIds.Count)
            return Result<List<MenuItem>>.Failure("One or more cart items are no longer available");

        // Validate all items are still orderable
        var unavailableItems = menuItems.Where(i => !i.IsOrderable).ToList();
        if (unavailableItems.Any())
        {
            var itemNames = string.Join(", ", unavailableItems.Select(i => i.Name));
            return Result<List<MenuItem>>.Failure($"Items no longer available: {itemNames}");
        }

        return Result<List<MenuItem>>.Success(menuItems);
    }

    /// <summary>
    /// Creates restaurant order entity from cart
    /// </summary>
    private RestaurantOrder CreateRestaurantOrderFromCart(
        GuestCart cart,
        Menu menu,
        CreateOrderFromCartRequest request)
    {
        var totalAmount = cart.Items.Sum(i => i.TotalPrice);
        return new RestaurantOrder
        {
            TenantId = _currentUser.TenantId,
            HotelId = cart.HotelId,
            RestaurantId = menu.RestaurantId, // Set the restaurant ID from the menu
            MenuId = menu.Id,
            OrderType = request.OrderType,
            Status = OrderStatus.Pending,
            Priority = 0,
            TotalAmount = totalAmount,
            CurrencyCode = menu.CurrencyCode,
            Notes = request.Notes ?? cart.SpecialInstructions,
            EstimatedPrepMinutes = 0, // Will be calculated separately
            PlacedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Adds order items from cart and returns totals
    /// </summary>
    private (decimal TotalAmount, int MaxPrepTime) AddOrderItemsFromCart(
        RestaurantOrder restaurantOrder,
        GuestCart cart,
        List<MenuItem> menuItems,
        OrderType orderType)
    {
        decimal totalAmount = 0;
        int maxPrepTime = 0;

        foreach (var cartItem in cart.Items)
        {
            var menuItem = menuItems.First(mi => mi.Id == cartItem.MenuItemId);

            // Use current menu item price (might have changed since cart was created)
            var currentPrice = menuItem.GetPrice(orderType);
            var lineTotal = currentPrice * cartItem.Quantity;

            totalAmount += lineTotal;
            maxPrepTime = Math.Max(maxPrepTime, menuItem.PreparationTimeMinutes);

            restaurantOrder.Items.Add(new RestaurantOrderItem
            {
                TenantId = _currentUser.TenantId,
                HotelId = cart.HotelId,
                RestaurantOrderId = restaurantOrder.Id,
                MenuItemId = menuItem.Id,
                NameSnapshot = menuItem.Name,
                UnitPrice = currentPrice,
                Quantity = cartItem.Quantity,
                LineTotal = lineTotal,
                Notes = cartItem.SpecialInstructions,
                EstimatedPrepMinutes = menuItem.PreparationTimeMinutes
            });
        }

        return (totalAmount, maxPrepTime);
    }

    /// <summary>
    /// Adds initial status history for guest-placed order
    /// </summary>
    private void AddInitialOrderStatusHistory(RestaurantOrder restaurantOrder)
    {
        restaurantOrder.StatusHistory.Add(new OrderStatusHistory
        {
            TenantId = _currentUser.TenantId,
            RestaurantOrderId = restaurantOrder.Id,
            FromStatus = null,
            ToStatus = OrderStatus.Pending,
            ChangedAt = DateTime.UtcNow,
            ChangedByStaffId = null, // Guest-initiated order
            Reason = "Order placed by guest via cart"
        });
    }

    #endregion
}

