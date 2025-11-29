using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Services;

public class KitchenService : IKitchenService
{
    private readonly IRestaurantReadDbContext _resturantReadDbContext;
    private readonly IRestaurantWriteDbContext _resturantWriteDbContext;
    private readonly ICurrentUserContext _currentUser;
    private readonly IRestaurantEventLoggingService _eventLoggingService;

    public KitchenService(IRestaurantReadDbContext readDb, IRestaurantWriteDbContext writeDb, ICurrentUserContext currentUser, IRestaurantEventLoggingService eventLoggingService)
    {
        _resturantReadDbContext = readDb;
        _resturantWriteDbContext = writeDb;
        _currentUser = currentUser;
        _eventLoggingService = eventLoggingService;
    }

    public async Task<Result<IEnumerable<KitchenOrderResponse>>> GetActiveOrdersAsync(Guid hotelId, OrderStatus? status, CancellationToken cancellationToken = default)
    {
        var query = _resturantReadDbContext.RestaurantOrders
            .Include(o => o.Items)
            .Where(o => o.TenantId == _currentUser.TenantId && o.HotelId == hotelId && o.DeletedAt == null);

        query = status.HasValue
        ? query.Where(o => o.Status == status.Value)
        : query.Where(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Accepted || o.Status == OrderStatus.Preparing);

        var list = await query.OrderBy(o => o.PlacedAt).ToListAsync(cancellationToken);

        var resp = list.Select(o => new KitchenOrderResponse
        {
            Id = o.Id,
            HotelId = o.HotelId,
            Status = o.Status,
            OrderType = o.OrderType,
            Priority = o.Priority,
            PlacedAt = o.PlacedAt,
            Notes = o.Notes,
            Items = o.Items.Select(i => new KitchenOrderItemResponse
            {
                MenuItemId = i.MenuItemId,
                Name = i.NameSnapshot,
                Quantity = i.Quantity,
                EstimatedPrepMinutes = i.EstimatedPrepMinutes
            }).ToList()
        });

        return Result<IEnumerable<KitchenOrderResponse>>.Success(resp);
    }

    public async Task<Result<KitchenOrderResponse>> UpdateOrderStatusAsync(Guid hotelId, Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _resturantWriteDbContext.RestaurantOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId
                                && o.HotelId == hotelId
                                && o.TenantId == _currentUser.TenantId
                                && o.DeletedAt == null, cancellationToken);
        if (order == null)
        {
            return Result<KitchenOrderResponse>.NotFound("Order not found");
        }

        // Transition rules - updated for delivery workflow
        bool allowed = order.Status switch
        {
            OrderStatus.Pending => request.Status is OrderStatus.Accepted or OrderStatus.Rejected,
            OrderStatus.Accepted => request.Status is OrderStatus.Preparing or OrderStatus.Rejected,
            OrderStatus.Preparing => request.Status is OrderStatus.Ready,
            OrderStatus.Ready => request.Status is OrderStatus.PickedUp or OrderStatus.Delivered, // Allow pickup or direct delivery
            OrderStatus.PickedUp => request.Status is OrderStatus.OutForDelivery,
            OrderStatus.OutForDelivery => request.Status is OrderStatus.Delivered,
            _ => false
        };

        if (!allowed)
        {
            return Result<KitchenOrderResponse>.BadRequest("Invalid status transition");
        }

        var from = order.Status;
        order.Status = request.Status;
        var now = DateTime.UtcNow;
        if (request.Status == OrderStatus.Accepted) order.AcceptedAt = now;
        if (request.Status == OrderStatus.Ready) order.ReadyAt = now;
        if (request.Status == OrderStatus.Delivered) order.DeliveredAt = now;

        await _resturantWriteDbContext.OrderStatusHistories.AddAsync(new OrderStatusHistory
        {
            TenantId = _currentUser.TenantId,
            RestaurantOrderId = order.Id,
            FromStatus = from,
            ToStatus = request.Status,
            ChangedAt = now,
            ChangedByStaffId = _currentUser.UserId,
            Reason = request.Reason
        }, cancellationToken);

        await _resturantWriteDbContext.SaveChangesAsync(cancellationToken);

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
            _ => RestaurantEventType.OrderAccepted
        };

        await _eventLoggingService.LogOrderEventAsync(
            order,
            eventType,
            staffId: _currentUser.UserId,
            actorRole: "Kitchen",
            description: request.Reason,
            cancellationToken: cancellationToken);

        // Update performance metrics if delivered
        if (request.Status == OrderStatus.Delivered)
        {
            await _eventLoggingService.UpdateOrderPerformanceMetricsAsync(order.Id, cancellationToken);
        }

        var resp = new KitchenOrderResponse
        {
            Id = order.Id,
            HotelId = order.HotelId,
            Status = order.Status,
            OrderType = order.OrderType,
            Priority = order.Priority,
            PlacedAt = order.PlacedAt,
            Notes = order.Notes,
            Items = [.. order.Items.Select(i => new KitchenOrderItemResponse
                    {
                        MenuItemId = i.MenuItemId,
                        Name = i.NameSnapshot,
                        Quantity = i.Quantity,
                        EstimatedPrepMinutes = i.EstimatedPrepMinutes
                    })
                ]
        };

        return Result<KitchenOrderResponse>.Success(resp);
    }

    public async Task<Result<IEnumerable<KitchenOrderResponse>>> GetKitchenOrdersAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        // Kitchen workflow: Orders from Pending to Ready
        var kitchenStatuses = new OrderStatus[] { OrderStatus.Pending, OrderStatus.Accepted, OrderStatus.Preparing, OrderStatus.Ready };
        
        var query = _resturantReadDbContext.RestaurantOrders
            .Include(o => o.Items)
            .Where(o => o.TenantId == _currentUser.TenantId 
                     && o.HotelId == hotelId 
                     && o.RestaurantId == restaurantId 
                     && o.DeletedAt == null
                     && kitchenStatuses.Contains(o.Status));

        var list = await query.OrderBy(o => o.PlacedAt).ToListAsync(cancellationToken);

        var resp = list.Select(o => new KitchenOrderResponse
        {
            Id = o.Id,
            HotelId = o.HotelId,
            Status = o.Status,
            OrderType = o.OrderType,
            Priority = o.Priority,
            PlacedAt = o.PlacedAt,
            Notes = o.Notes,
            Items = o.Items.Select(i => new KitchenOrderItemResponse
            {
                MenuItemId = i.MenuItemId,
                Name = i.NameSnapshot,
                Quantity = i.Quantity,
                EstimatedPrepMinutes = i.EstimatedPrepMinutes
            }).ToList()
        });

        return Result<IEnumerable<KitchenOrderResponse>>.Success(resp);
    }

    public async Task<Result<IEnumerable<KitchenOrderResponse>>> GetDeliveryOrdersAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        // Delivery workflow: Orders from Ready to Delivered
        var deliveryStatuses = new OrderStatus[] { OrderStatus.Ready, OrderStatus.PickedUp, OrderStatus.OutForDelivery, OrderStatus.Delivered };
        
        var query = _resturantReadDbContext.RestaurantOrders
            .Include(o => o.Items)
            .Where(o => o.TenantId == _currentUser.TenantId 
                     && o.HotelId == hotelId 
                     && o.RestaurantId == restaurantId 
                     && o.DeletedAt == null
                     && deliveryStatuses.Contains(o.Status));

        var list = await query.OrderBy(o => o.PlacedAt).ToListAsync(cancellationToken);

        var resp = list.Select(o => new KitchenOrderResponse
        {
            Id = o.Id,
            HotelId = o.HotelId,
            Status = o.Status,
            OrderType = o.OrderType,
            Priority = o.Priority,
            PlacedAt = o.PlacedAt,
            Notes = o.Notes,
            Items = o.Items.Select(i => new KitchenOrderItemResponse
            {
                MenuItemId = i.MenuItemId,
                Name = i.NameSnapshot,
                Quantity = i.Quantity,
                EstimatedPrepMinutes = i.EstimatedPrepMinutes
            }).ToList()
        });

        return Result<IEnumerable<KitchenOrderResponse>>.Success(resp);
    }
}



