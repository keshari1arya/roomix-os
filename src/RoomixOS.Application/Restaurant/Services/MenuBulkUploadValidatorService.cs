using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Models;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Enums;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace RoomixOS.Application.Restaurant.Services;

public class MenuBulkUploadValidatorService : IMenuBulkUploadValidatorService
{
    public (List<BulkUploadError> Errors, List<BulkUploadWarning> Warnings) ValidateData(BulkMenuData data)
    {
        var errors = new List<BulkUploadError>();
        var warnings = new List<BulkUploadWarning>();

        // Validate in order: Menus, Categories, Items
        ValidateMenus(data, errors, warnings);
        ValidateCategories(data, errors, warnings);
        ValidateItems(data, errors, warnings);

        return (errors, warnings);
    }

    private void ValidateMenus(BulkMenuData data, List<BulkUploadError> errors, List<BulkUploadWarning> warnings)
    {
        var sheetName = "Menus";
        var menuNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var menu in data.Menus)
        {
            // Required: Name
            if (string.IsNullOrWhiteSpace(menu.Name))
            {
                errors.Add(CreateError(sheetName, menu.RowNumber, "Name", "Name is required", menu.Name));
            }
            else
            {
                // Max length
                if (menu.Name.Length > 200)
                {
                    errors.Add(CreateError(sheetName, menu.RowNumber, "Name", "Name must not exceed 200 characters", menu.Name));
                }

                // Uniqueness within upload
                if (menuNames.Contains(menu.Name))
                {
                    errors.Add(CreateError(sheetName, menu.RowNumber, "Name", "Duplicate menu name found in upload", menu.Name));
                }
                else
                {
                    menuNames.Add(menu.Name);
                }
            }

            // Required: Type
            if (string.IsNullOrWhiteSpace(menu.Type))
            {
                errors.Add(CreateError(sheetName, menu.RowNumber, "Type", "Type is required", menu.Type));
            }
            else if (!menu.ParsedType.HasValue)
            {
                var validTypes = string.Join(", ", Enum.GetNames<MenuType>());
                errors.Add(CreateError(sheetName, menu.RowNumber, "Type", $"Invalid menu type. Valid values: {validTypes}", menu.Type));
            }

            // Optional: Description
            if (!string.IsNullOrWhiteSpace(menu.Description) && menu.Description.Length > 1000)
            {
                errors.Add(CreateError(sheetName, menu.RowNumber, "Description", "Description must not exceed 1000 characters", menu.Description));
            }

            // DisplayOrder
            if (menu.DisplayOrder < 0)
            {
                errors.Add(CreateError(sheetName, menu.RowNumber, "DisplayOrder", "DisplayOrder must be >= 0", menu.DisplayOrder.ToString()));
            }

            // CurrencyCode
            if (!string.IsNullOrWhiteSpace(menu.CurrencyCode) && menu.CurrencyCode.Length != 3)
            {
                warnings.Add(CreateWarning(sheetName, menu.RowNumber, "CurrencyCode", "CurrencyCode should be 3 characters (e.g., USD, EUR)"));
            }

            // Time validation
            if (!string.IsNullOrWhiteSpace(menu.AvailableFrom) && !IsValidTime(menu.AvailableFrom))
            {
                errors.Add(CreateError(sheetName, menu.RowNumber, "AvailableFrom", "Invalid time format. Use HH:MM (e.g., 08:00, 18:30)", menu.AvailableFrom));
            }

            if (!string.IsNullOrWhiteSpace(menu.AvailableUntil) && !IsValidTime(menu.AvailableUntil))
            {
                errors.Add(CreateError(sheetName, menu.RowNumber, "AvailableUntil", "Invalid time format. Use HH:MM (e.g., 08:00, 18:30)", menu.AvailableUntil));
            }

            // Days validation
            if (!string.IsNullOrWhiteSpace(menu.AvailableDays) && !IsValidDays(menu.AvailableDays))
            {
                warnings.Add(CreateWarning(sheetName, menu.RowNumber, "AvailableDays", "Days format should be comma-separated (e.g., Mon,Tue,Wed)"));
            }

            // ImageUrl
            if (!string.IsNullOrWhiteSpace(menu.ImageUrl))
            {
                if (menu.ImageUrl.Length > 500)
                {
                    errors.Add(CreateError(sheetName, menu.RowNumber, "ImageUrl", "ImageUrl must not exceed 500 characters", menu.ImageUrl));
                }
                else if (!IsValidUrl(menu.ImageUrl))
                {
                    warnings.Add(CreateWarning(sheetName, menu.RowNumber, "ImageUrl", "ImageUrl should be a valid URL (https://...)"));
                }
            }

            // Warnings for missing optional fields
            if (string.IsNullOrWhiteSpace(menu.Description))
            {
                warnings.Add(CreateWarning(sheetName, menu.RowNumber, "Description", "Description is empty"));
            }
        }
    }

    private void ValidateCategories(BulkMenuData data, List<BulkUploadError> errors, List<BulkUploadWarning> warnings)
    {
        var sheetName = "Categories";
        var menuNames = data.Menus.Select(m => m.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var categoryKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var category in data.Categories)
        {
            // Required: MenuName
            if (string.IsNullOrWhiteSpace(category.MenuName))
            {
                errors.Add(CreateError(sheetName, category.RowNumber, "MenuName", "MenuName is required", category.MenuName));
            }
            else if (!menuNames.Contains(category.MenuName))
            {
                errors.Add(CreateError(sheetName, category.RowNumber, "MenuName", "MenuName does not exist in Menus sheet", category.MenuName));
            }

            // Required: CategoryName
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                errors.Add(CreateError(sheetName, category.RowNumber, "CategoryName", "CategoryName is required", category.CategoryName));
            }
            else
            {
                // Max length
                if (category.CategoryName.Length > 200)
                {
                    errors.Add(CreateError(sheetName, category.RowNumber, "CategoryName", "CategoryName must not exceed 200 characters", category.CategoryName));
                }

                // Uniqueness within menu
                var key = $"{category.MenuName}|{category.CategoryName}";
                if (categoryKeys.Contains(key))
                {
                    errors.Add(CreateError(sheetName, category.RowNumber, "CategoryName", "Duplicate category name within the same menu", category.CategoryName));
                }
                else
                {
                    categoryKeys.Add(key);
                }
            }

            // Optional: Description
            if (!string.IsNullOrWhiteSpace(category.Description) && category.Description.Length > 1000)
            {
                errors.Add(CreateError(sheetName, category.RowNumber, "Description", "Description must not exceed 1000 characters", category.Description));
            }

            // DisplayOrder
            if (category.DisplayOrder < 0)
            {
                errors.Add(CreateError(sheetName, category.RowNumber, "DisplayOrder", "DisplayOrder must be >= 0", category.DisplayOrder.ToString()));
            }

            // Color validation
            if (!string.IsNullOrWhiteSpace(category.BackgroundColor) && !IsValidHexColor(category.BackgroundColor))
            {
                warnings.Add(CreateWarning(sheetName, category.RowNumber, "BackgroundColor", "BackgroundColor should be a valid hex color (e.g., #FF0000)"));
            }

            if (!string.IsNullOrWhiteSpace(category.TextColor) && !IsValidHexColor(category.TextColor))
            {
                warnings.Add(CreateWarning(sheetName, category.RowNumber, "TextColor", "TextColor should be a valid hex color (e.g., #FFFFFF)"));
            }

            // ImageUrl
            if (!string.IsNullOrWhiteSpace(category.ImageUrl))
            {
                if (category.ImageUrl.Length > 500)
                {
                    errors.Add(CreateError(sheetName, category.RowNumber, "ImageUrl", "ImageUrl must not exceed 500 characters", category.ImageUrl));
                }
                else if (!IsValidUrl(category.ImageUrl))
                {
                    warnings.Add(CreateWarning(sheetName, category.RowNumber, "ImageUrl", "ImageUrl should be a valid URL (https://...)"));
                }
            }
        }
    }

    private void ValidateItems(BulkMenuData data, List<BulkUploadError> errors, List<BulkUploadWarning> warnings)
    {
        var sheetName = "Items";
        var menuNames = data.Menus.Select(m => m.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var categoryKeys = data.Categories.Select(c => $"{c.MenuName}|{c.CategoryName}").ToHashSet(StringComparer.OrdinalIgnoreCase);
        var itemKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in data.Items)
        {
            // Required: MenuName
            if (string.IsNullOrWhiteSpace(item.MenuName))
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "MenuName", "MenuName is required", item.MenuName));
            }
            else if (!menuNames.Contains(item.MenuName))
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "MenuName", "MenuName does not exist in Menus sheet", item.MenuName));
            }

            // Required: CategoryName
            if (string.IsNullOrWhiteSpace(item.CategoryName))
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "CategoryName", "CategoryName is required", item.CategoryName));
            }
            else
            {
                var categoryKey = $"{item.MenuName}|{item.CategoryName}";
                if (!categoryKeys.Contains(categoryKey))
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "CategoryName", "CategoryName does not exist in Categories sheet for this menu", item.CategoryName));
                }
            }

            // Required: ItemName
            if (string.IsNullOrWhiteSpace(item.ItemName))
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "ItemName", "ItemName is required", item.ItemName));
            }
            else
            {
                // Max length
                if (item.ItemName.Length > 200)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "ItemName", "ItemName must not exceed 200 characters", item.ItemName));
                }

                // Uniqueness within category
                var itemKey = $"{item.MenuName}|{item.CategoryName}|{item.ItemName}";
                if (itemKeys.Contains(itemKey))
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "ItemName", "Duplicate item name within the same category", item.ItemName));
                }
                else
                {
                    itemKeys.Add(itemKey);
                }
            }

            // Optional: Description
            if (!string.IsNullOrWhiteSpace(item.Description) && item.Description.Length > 2000)
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "Description", "Description must not exceed 2000 characters", item.Description));
            }

            // Optional: Ingredients
            if (!string.IsNullOrWhiteSpace(item.Ingredients) && item.Ingredients.Length > 2000)
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "Ingredients", "Ingredients must not exceed 2000 characters", item.Ingredients));
            }

            // Required: BasePrice
            if (string.IsNullOrWhiteSpace(item.BasePrice))
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "BasePrice", "BasePrice is required", item.BasePrice));
            }
            else if (!item.ParsedBasePrice.HasValue)
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "BasePrice", "BasePrice must be a valid number", item.BasePrice));
            }
            else if (item.ParsedBasePrice.Value < 0)
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "BasePrice", "BasePrice must be >= 0", item.BasePrice));
            }

            // Optional: RoomServicePrice
            if (!string.IsNullOrWhiteSpace(item.RoomServicePrice))
            {
                if (!item.ParsedRoomServicePrice.HasValue)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "RoomServicePrice", "RoomServicePrice must be a valid number", item.RoomServicePrice));
                }
                else if (item.ParsedRoomServicePrice.Value < 0)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "RoomServicePrice", "RoomServicePrice must be >= 0", item.RoomServicePrice));
                }
            }

            // Stock validation
            if (!string.IsNullOrWhiteSpace(item.StockQuantity))
            {
                if (!item.ParsedStockQuantity.HasValue)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "StockQuantity", "StockQuantity must be a valid integer", item.StockQuantity));
                }
                else if (item.ParsedStockQuantity.Value < 0)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "StockQuantity", "StockQuantity must be >= 0", item.StockQuantity));
                }
            }

            if (!string.IsNullOrWhiteSpace(item.LowStockThreshold))
            {
                if (!item.ParsedLowStockThreshold.HasValue)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "LowStockThreshold", "LowStockThreshold must be a valid integer", item.LowStockThreshold));
                }
                else if (item.ParsedLowStockThreshold.Value < 0)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "LowStockThreshold", "LowStockThreshold must be >= 0", item.LowStockThreshold));
                }
            }

            // Spicy validation
            if (item.IsSpicy)
            {
                if (string.IsNullOrWhiteSpace(item.SpicyLevel))
                {
                    warnings.Add(CreateWarning(sheetName, item.RowNumber, "SpicyLevel", "SpicyLevel is recommended when IsSpicy is TRUE"));
                }
                else if (!item.ParsedSpicyLevel.HasValue)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "SpicyLevel", "SpicyLevel must be a valid integer", item.SpicyLevel));
                }
                else if (item.ParsedSpicyLevel.Value < 1 || item.ParsedSpicyLevel.Value > 5)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "SpicyLevel", "SpicyLevel must be between 1 and 5", item.SpicyLevel));
                }
            }

            // Preparation time
            if (!string.IsNullOrWhiteSpace(item.PreparationTimeMinutes))
            {
                if (!item.ParsedPreparationTimeMinutes.HasValue)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "PreparationTimeMinutes", "PreparationTimeMinutes must be a valid integer", item.PreparationTimeMinutes));
                }
                else if (item.ParsedPreparationTimeMinutes.Value < 0)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "PreparationTimeMinutes", "PreparationTimeMinutes must be >= 0", item.PreparationTimeMinutes));
                }
            }

            // DisplayOrder
            if (item.DisplayOrder < 0)
            {
                errors.Add(CreateError(sheetName, item.RowNumber, "DisplayOrder", "DisplayOrder must be >= 0", item.DisplayOrder.ToString()));
            }

            // JSON array fields validation
            if (!string.IsNullOrWhiteSpace(item.Tags) && !IsValidCommaSeparatedList(item.Tags))
            {
                warnings.Add(CreateWarning(sheetName, item.RowNumber, "Tags", "Tags should be comma-separated values"));
            }

            if (!string.IsNullOrWhiteSpace(item.DietaryRestrictions) && !IsValidCommaSeparatedList(item.DietaryRestrictions))
            {
                warnings.Add(CreateWarning(sheetName, item.RowNumber, "DietaryRestrictions", "DietaryRestrictions should be comma-separated values"));
            }

            if (!string.IsNullOrWhiteSpace(item.Allergens) && !IsValidCommaSeparatedList(item.Allergens))
            {
                warnings.Add(CreateWarning(sheetName, item.RowNumber, "Allergens", "Allergens should be comma-separated values"));
            }

            // Image URLs
            if (!string.IsNullOrWhiteSpace(item.ImageUrl))
            {
                if (item.ImageUrl.Length > 500)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "ImageUrl", "ImageUrl must not exceed 500 characters", item.ImageUrl));
                }
                else if (!IsValidUrl(item.ImageUrl))
                {
                    warnings.Add(CreateWarning(sheetName, item.RowNumber, "ImageUrl", "ImageUrl should be a valid URL (https://...)"));
                }
            }

            if (!string.IsNullOrWhiteSpace(item.ThumbnailUrl))
            {
                if (item.ThumbnailUrl.Length > 500)
                {
                    errors.Add(CreateError(sheetName, item.RowNumber, "ThumbnailUrl", "ThumbnailUrl must not exceed 500 characters", item.ThumbnailUrl));
                }
                else if (!IsValidUrl(item.ThumbnailUrl))
                {
                    warnings.Add(CreateWarning(sheetName, item.RowNumber, "ThumbnailUrl", "ThumbnailUrl should be a valid URL (https://...)"));
                }
            }
        }
    }

    private BulkUploadError CreateError(string sheetName, int rowNumber, string field, string message, string value)
    {
        return new BulkUploadError
        {
            SheetName = sheetName,
            RowNumber = rowNumber,
            Field = field,
            ErrorMessage = message,
            Value = value ?? string.Empty
        };
    }

    private BulkUploadWarning CreateWarning(string sheetName, int rowNumber, string field, string message)
    {
        return new BulkUploadWarning
        {
            SheetName = sheetName,
            RowNumber = rowNumber,
            Field = field,
            WarningMessage = message
        };
    }

    private bool IsValidTime(string time)
    {
        var timeRegex = new Regex(@"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$");
        return timeRegex.IsMatch(time);
    }

    private bool IsValidDays(string days)
    {
        if (string.IsNullOrWhiteSpace(days)) return false;
        var validDays = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        var dayList = days.Split(',').Select(d => d.Trim());
        return dayList.All(d => validDays.Contains(d, StringComparer.OrdinalIgnoreCase));
    }

    private bool IsValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    private bool IsValidHexColor(string color)
    {
        var colorRegex = new Regex(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$");
        return colorRegex.IsMatch(color);
    }

    private bool IsValidCommaSeparatedList(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.Contains(',');
    }
}
