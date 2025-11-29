using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.GuestExperience.Services;

/// <summary>
/// Service for managing guest order history and status
/// </summary>
public class GuestOrderService : IGuestOrderService
{
    private readonly IGuestExperienceReadDbContext _guestReadDb;
    private readonly IRestaurantReadDbContext _restaurantReadDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly ILogger<GuestOrderService> _logger;

    public GuestOrderService(
        IGuestExperienceReadDbContext guestReadDb,
        IRestaurantReadDbContext restaurantReadDb,
        ICurrentUserContext currentUser,
        ILogger<GuestOrderService> logger)
    {
        _guestReadDb = guestReadDb;
        _restaurantReadDb = restaurantReadDb;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<List<GuestOrderResponse>>> GetOrdersByGuestIdAsync(
        Guid guestId,
        CancellationToken cancellationToken = default)
    {
        // Get all carts that have been ordered by this guest
        var carts = await _guestReadDb.GuestCarts
            .Include(c => c.Items)
            .Where(c => c.GuestId == guestId &&
                       c.IsOrdered &&
                       c.RestaurantOrderId.HasValue)
            .OrderByDescending(c => c.OrderedAt)
            .ToListAsync(cancellationToken);

        var guestOrders = new List<GuestOrderResponse>();

        foreach (var cart in carts)
        {
            var restaurantOrder = await _restaurantReadDb.RestaurantOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == cart.RestaurantOrderId!.Value &&
                                        o.TenantId == cart.TenantId,
                                    cancellationToken);

            if (restaurantOrder != null)
            {
                guestOrders.Add(MapToGuestOrderResponse(restaurantOrder, cart));
            }
        }

        return Result<List<GuestOrderResponse>>.Success(guestOrders);
    }

    public async Task<Result<GuestOrderResponse>> GetGuestOrderByGuestAsync(
        Guid guestId,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        // Get the specific order for this guest
        var cart = await _guestReadDb.GuestCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.GuestId == guestId &&
                                    c.RestaurantOrderId == orderId &&
                                    c.IsOrdered,
                                cancellationToken);

        if (cart == null)
        {
            return Result<GuestOrderResponse>.Failure("Order not found");
        }

        // Debug logging
        _logger.LogError("Looking for RestaurantOrder with ID: {OrderId}, Cart TenantId: {CartTenantId}", orderId, cart.TenantId);

        // Use IgnoreQueryFilters to bypass global query filters and manually filter by tenant ID
        var restaurantOrder = await _restaurantReadDb.RestaurantOrders
            .IgnoreQueryFilters()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId &&
                                    o.TenantId == cart.TenantId &&
                                    o.DeletedAt == null,
                                cancellationToken);

        _logger.LogError("RestaurantOrder found: {Found}, OrderId: {OrderId}", restaurantOrder != null, orderId);

        if (restaurantOrder == null)
        {
            return Result<GuestOrderResponse>.Failure("Order details not found");
        }

        var guestOrder = MapToGuestOrderResponse(restaurantOrder, cart);
        return Result<GuestOrderResponse>.Success(guestOrder);
    }

    public async Task<Result<string>> GetOrderStatusByGuestAsync(
        Guid guestId,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var orderResult = await GetGuestOrderByGuestAsync(guestId, orderId, cancellationToken);

        if (!orderResult.IsSuccess)
        {
            return Result<string>.Failure(orderResult.Error ?? "Order not found");
        }

        return Result<string>.Success(orderResult.Value!.StatusMessage);
    }

    public async Task<Result<List<GuestOrderResponse>>> GetCurrentGuestOrdersAsync(
        CancellationToken cancellationToken = default)
    {
        var guestId = _currentUser.UserId;
        return await GetOrdersByGuestIdAsync(guestId, cancellationToken);
    }

    public async Task<Result<GuestOrderResponse>> GetCurrentGuestOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var guestId = _currentUser.UserId;
        return await GetGuestOrderByGuestAsync(guestId, orderId, cancellationToken);
    }

    public async Task<Result<string>> GetCurrentGuestOrderStatusAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var guestId = _currentUser.UserId;
        return await GetOrderStatusByGuestAsync(guestId, orderId, cancellationToken);
    }

    private static GuestOrderResponse MapToGuestOrderResponse(
        Domain.Restaurant.Entities.RestaurantOrder order,
        Domain.GuestExperience.Entities.GuestCart cart)
    {
        return new GuestOrderResponse
        {
            OrderId = order.Id,
            OrderNumber = cart.OrderNumber ?? $"ORD-{order.Id:N}",
            Status = order.Status.ToString(),
            StatusMessage = GetGuestFriendlyStatusMessage(order.Status),
            TotalAmount = order.TotalAmount,
            CurrencyCode = order.CurrencyCode,
            ItemCount = order.Items.Count,
            PlacedAt = order.PlacedAt,
            EstimatedDeliveryAt = order.ReadyAt ?? (order.PlacedAt.AddMinutes(order.EstimatedPrepMinutes)),
            DeliveredAt = order.DeliveredAt,
            OrderType = order.OrderType.ToString(),
            SpecialInstructions = order.Notes,
            Items = order.Items.Select(item => new GuestOrderItemResponse
            {
                Name = item.NameSnapshot,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.LineTotal,
                Notes = item.Notes
            }).ToList()
        };
    }

    private static string GetGuestFriendlyStatusMessage(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Pending => "We've received your order and it's being reviewed",
            OrderStatus.Accepted => "Your order has been confirmed and is being prepared",
            OrderStatus.Preparing => "Your food is being prepared by our kitchen team",
            OrderStatus.Ready => "Your order is ready for delivery!",
            OrderStatus.Delivered => "Your order has been delivered. Enjoy!",
            OrderStatus.Rejected => "Sorry, we couldn't fulfill your order at this time",
            OrderStatus.Cancelled => "Your order has been cancelled",
            _ => "Order status unknown"
        };
    }
}