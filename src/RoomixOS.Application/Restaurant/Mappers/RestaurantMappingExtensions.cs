using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Application.Restaurant.Mappers;

public static class RestaurantMappingExtensions
{
    // Restaurant
    public static RestaurantResponse ToResponse(this RoomixOS.Domain.Restaurant.Entities.Restaurant restaurant)
    {
        return new RestaurantResponse
        {
            Id = restaurant.Id,
            HotelId = restaurant.HotelId,
            Name = restaurant.Name,
            Description = restaurant.Description,
            Code = restaurant.Code,
            Type = restaurant.Type,
            CuisineType = restaurant.CuisineType,
            IsActive = restaurant.IsActive,
            OpeningTime = restaurant.OpeningTime,
            ClosingTime = restaurant.ClosingTime,
            SeatingCapacity = restaurant.SeatingCapacity,
            Location = restaurant.Location,
            ContactPhone = restaurant.ContactPhone,
            ContactEmail = restaurant.ContactEmail,
            ImageAssetId = restaurant.ImageAssetId,
            LogoAssetId = restaurant.LogoAssetId,
            ImageUrl = null, // Set by async version
            LogoUrl = null, // Set by async version
            DisplayOrder = restaurant.DisplayOrder,
            AcceptsReservations = restaurant.AcceptsReservations,
            AllowsRoomService = restaurant.AllowsRoomService,
            MenuCount = restaurant.ActiveMenusCount,
            IsOpenNow = restaurant.IsOpenNow(),
            CreatedAt = restaurant.CreatedAt,
            UpdatedAt = restaurant.UpdatedAt
        };
    }

    /// <summary>
    /// Converts Restaurant entity to RestaurantResponse with asset URLs (async version)
    /// </summary>
    public static async Task<RestaurantResponse> ToResponseWithAssetsAsync(this RoomixOS.Domain.Restaurant.Entities.Restaurant restaurant, IAssetService assetService, int urlExpirationMinutes = 240)
    {
        var response = restaurant.ToResponse();

        // Get presigned URLs for image and logo
        string? imageUrl = null;
        string? logoUrl = null;

        if (restaurant.ImageAssetId.HasValue)
        {
            var imageUrlResult = await assetService.GetAssetDownloadUrlAsync(restaurant.ImageAssetId.Value, urlExpirationMinutes);
            if (imageUrlResult.IsSuccess)
            {
                imageUrl = imageUrlResult.Value;
            }
        }

        if (restaurant.LogoAssetId.HasValue)
        {
            var logoUrlResult = await assetService.GetAssetDownloadUrlAsync(restaurant.LogoAssetId.Value, urlExpirationMinutes);
            if (logoUrlResult.IsSuccess)
            {
                logoUrl = logoUrlResult.Value;
            }
        }

        // Return response with asset URLs populated
        response.ImageUrl = imageUrl;
        response.LogoUrl = logoUrl;
        return response;
    }

    public static RoomixOS.Domain.Restaurant.Entities.Restaurant ToEntity(this CreateRestaurantRequest request, Guid hotelId)
    {
        return new RoomixOS.Domain.Restaurant.Entities.Restaurant
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            Name = request.Name,
            Description = request.Description,
            Code = request.Code,
            Type = request.Type,
            CuisineType = request.CuisineType,
            IsActive = true,
            OpeningTime = request.OpeningTime,
            ClosingTime = request.ClosingTime,
            OperatingDays = request.OperatingDays,
            SeatingCapacity = request.SeatingCapacity,
            Location = request.Location,
            ContactPhone = request.ContactPhone,
            ContactEmail = request.ContactEmail,
            ImageAssetId = request.ImageAssetId,
            LogoAssetId = request.LogoAssetId,
            DisplayOrder = request.DisplayOrder,
            AcceptsReservations = request.AcceptsReservations,
            AllowsRoomService = request.AllowsRoomService,
            CreatedAt = DateTime.UtcNow
        };
    }
    // Menu
    public static MenuResponse ToResponse(this Menu entity)
    {
        return new MenuResponse
        {
            Id = entity.Id,
            HotelId = entity.HotelId,
            Name = entity.Name,
            Description = entity.Description,
            Type = entity.Type,
            IsActive = entity.IsActive,
            DisplayOrder = entity.DisplayOrder,
            ImageUrl = entity.ImageUrl,
            CategoryCount = entity.Categories?.Count(c => c.DeletedAt == null) ?? 0,
            ItemCount = entity.Items?.Count(i => i.DeletedAt == null) ?? 0
        };
    }

    public static Menu ToEntity(this CreateMenuRequest request, Guid hotelId, Guid restaurantId)
    {
        return new Menu
        {
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            ImageUrl = request.ImageUrl
        };
    }

    public static void Apply(this UpdateMenuRequest request, Menu entity)
    {
        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.Type = request.Type;
        entity.IsActive = request.IsActive;
        entity.DisplayOrder = request.DisplayOrder;
        entity.ImageUrl = request.ImageUrl;
    }

    // MenuCategory
    public static MenuCategoryResponse ToResponse(this MenuCategory entity)
    {
        return new MenuCategoryResponse
        {
            Id = entity.Id,
            MenuId = entity.MenuId,
            HotelId = entity.HotelId,
            Name = entity.Name,
            Description = entity.Description,
            DisplayOrder = entity.DisplayOrder,
            IsVisible = entity.IsVisible,
            ImageUrl = entity.ImageUrl,
            Icon = entity.Icon
        };
    }

    public static MenuCategory ToEntity(this CreateMenuCategoryRequest request, Guid hotelId, Guid restaurantId, Guid menuId)
    {
        return new MenuCategory
        {
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = request.Name,
            Description = request.Description,
            DisplayOrder = request.DisplayOrder,
            ImageUrl = request.ImageUrl,
            Icon = request.Icon,
            IsVisible = true
        };
    }

    public static void Apply(this UpdateMenuCategoryRequest request, MenuCategory entity)
    {
        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.DisplayOrder = request.DisplayOrder;
        entity.ImageUrl = request.ImageUrl;
        entity.Icon = request.Icon;
        entity.IsVisible = request.IsVisible;
    }

    // MenuItem
    public static MenuItemResponse ToResponse(this MenuItem entity)
    {
        return new MenuItemResponse
        {
            Id = entity.Id,
            MenuId = entity.MenuId,
            MenuCategoryId = entity.MenuCategoryId,
            HotelId = entity.HotelId,
            Name = entity.Name,
            Description = entity.Description,
            Ingredients = entity.Ingredients,
            BasePrice = entity.BasePrice,
            RoomServicePrice = entity.RoomServicePrice,
            IsAvailable = entity.IsAvailable,
            IsFeatured = entity.IsFeatured,
            IsSpicy = entity.IsSpicy,
            SpicyLevel = entity.SpicyLevel,
            PreparationTimeMinutes = entity.PreparationTimeMinutes,
            DisplayOrder = entity.DisplayOrder,
            ImageAssetId = entity.ImageAssetId,
            ThumbnailAssetId = entity.ThumbnailAssetId,
            ImageUrl = null, // Set by async version
            ThumbnailUrl = null, // Set by async version
            DietaryRestrictions = entity.DietaryRestrictions,
            Allergens = entity.Allergens
        };
    }

    public static MenuItem ToEntity(this CreateMenuItemRequest request, Guid hotelId, Guid restaurantId, Guid menuId)
    {
        return new MenuItem
        {
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = request.MenuCategoryId,
            Name = request.Name,
            Description = request.Description,
            Ingredients = request.Ingredients,
            BasePrice = request.BasePrice,
            RoomServicePrice = request.RoomServicePrice ?? request.BasePrice,
            IsAvailable = request.IsAvailable,
            IsFeatured = request.IsFeatured,
            IsSpicy = request.IsSpicy,
            SpicyLevel = request.SpicyLevel,
            PreparationTimeMinutes = request.PreparationTimeMinutes,
            DisplayOrder = request.DisplayOrder,
            ImageAssetId = request.ImageAssetId,
            ThumbnailAssetId = request.ThumbnailAssetId,
            DietaryRestrictions = request.DietaryRestrictions,
            Allergens = request.Allergens
        };
    }

    public static void Apply(this UpdateMenuItemRequest request, MenuItem entity)
    {
        entity.MenuCategoryId = request.MenuCategoryId;
        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.Ingredients = request.Ingredients;
        entity.BasePrice = request.BasePrice;
        entity.RoomServicePrice = request.RoomServicePrice ?? request.BasePrice;
        entity.IsAvailable = request.IsAvailable;
        entity.IsFeatured = request.IsFeatured;
        entity.IsSpicy = request.IsSpicy;
        entity.SpicyLevel = request.SpicyLevel;
        entity.PreparationTimeMinutes = request.PreparationTimeMinutes;
        entity.DisplayOrder = request.DisplayOrder;
        entity.ImageAssetId = request.ImageAssetId;
        entity.ThumbnailAssetId = request.ThumbnailAssetId;
        entity.DietaryRestrictions = request.DietaryRestrictions;
        entity.Allergens = request.Allergens;
    }

    /// <summary>
    /// Converts MenuItem entity to MenuItemResponse with asset URLs (async version)
    /// </summary>
    public static async Task<MenuItemResponse> ToResponseWithAssetsAsync(this MenuItem entity, IAssetService assetService, int urlExpirationMinutes = 240)
    {
        var response = entity.ToResponse();

        // Get presigned URLs for image and thumbnail
        string? imageUrl = null;
        string? thumbnailUrl = null;

        if (entity.ImageAssetId.HasValue)
        {
            var imageUrlResult = await assetService.GetAssetDownloadUrlAsync(entity.ImageAssetId.Value, urlExpirationMinutes);
            if (imageUrlResult.IsSuccess)
            {
                imageUrl = imageUrlResult.Value;
            }
        }

        if (entity.ThumbnailAssetId.HasValue)
        {
            var thumbnailUrlResult = await assetService.GetAssetDownloadUrlAsync(entity.ThumbnailAssetId.Value, urlExpirationMinutes);
            if (thumbnailUrlResult.IsSuccess)
            {
                thumbnailUrl = thumbnailUrlResult.Value;
            }
        }

        // Return response with asset URLs populated
        response.ImageUrl = imageUrl;
        response.ThumbnailUrl = thumbnailUrl;
        return response;
    }

    // Orders
    public static RestaurantOrderResponse ToResponse(this RestaurantOrder entity)
    {
        var response = new RestaurantOrderResponse
        {
            Id = entity.Id,
            HotelId = entity.HotelId,
            MenuId = entity.MenuId,
            OrderType = entity.OrderType,
            Status = entity.Status,
            Priority = entity.Priority,
            TotalAmount = entity.TotalAmount,
            CurrencyCode = entity.CurrencyCode,
            Notes = entity.Notes,
            EstimatedPrepMinutes = entity.EstimatedPrepMinutes,
            PlacedAt = entity.PlacedAt,
            AcceptedAt = entity.AcceptedAt,
            ReadyAt = entity.ReadyAt,
            DeliveredAt = entity.DeliveredAt
        };

        if (entity.Items != null)
        {
            foreach (var item in entity.Items)
            {
                response.Items.Add(new RestaurantOrderItemResponse
                {
                    Id = item.Id,
                    MenuItemId = item.MenuItemId,
                    Name = item.NameSnapshot,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    LineTotal = item.LineTotal,
                    Notes = item.Notes,
                    EstimatedPrepMinutes = item.EstimatedPrepMinutes
                });
            }
        }

        return response;
    }
}


