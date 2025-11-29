using ClosedXML.Excel;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Models;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Services;

public class MenuExcelParserService : IMenuExcelParserService
{
    public (BulkMenuData Data, List<BulkUploadError> Errors) ParseExcelFile(Stream fileStream)
    {
        var data = new BulkMenuData();
        var errors = new List<BulkUploadError>();

        using var workbook = new XLWorkbook(fileStream);

        ParseMenusSheet(workbook, data, errors);
        ParseCategoriesSheet(workbook, data, errors);
        ParseItemsSheet(workbook, data, errors);

        return (data, errors);
    }

    private void ParseMenusSheet(XLWorkbook workbook, BulkMenuData data, List<BulkUploadError> errors)
    {
        const string sheetName = "1 Menus";
        var worksheet = workbook.Worksheets.FirstOrDefault(w =>
            w.Name == sheetName || w.Name == "Menus");

        if (worksheet == null)
        {
            errors.Add(new BulkUploadError
            {
                SheetName = sheetName,
                RowNumber = 0,
                Field = "Sheet",
                ErrorMessage = "Menus sheet not found. Expected sheet name: '1 Menus' or 'Menus'"
            });
            return;
        }

        var rows = worksheet.RangeUsed()?.RowsUsed().Skip(1); // Skip header
        if (rows == null) return;

        foreach (var row in rows)
        {
            var rowNumber = row.RowNumber();

            // Skip empty rows
            if (row.IsEmpty()) continue;

            var menuData = new MenuData
            {
                RowNumber = rowNumber,
                Name = GetCellValue(row, 1),
                Description = GetCellValue(row, 2),
                Type = GetCellValue(row, 3),
                IsActive = ParseBoolean(GetCellValue(row, 4), true),
                DisplayOrder = ParseInt(GetCellValue(row, 5), 0),
                CurrencyCode = GetCellValue(row, 6),
                AvailableFrom = GetCellValue(row, 7),
                AvailableUntil = GetCellValue(row, 8),
                AvailableDays = GetCellValue(row, 9),
                ImageUrl = GetCellValue(row, 10)
            };

            // Parse menu type
            if (!string.IsNullOrWhiteSpace(menuData.Type))
            {
                if (Enum.TryParse<MenuType>(menuData.Type, true, out var menuType))
                {
                    menuData.ParsedType = menuType;
                }
            }

            data.Menus.Add(menuData);
        }
    }

    private void ParseCategoriesSheet(XLWorkbook workbook, BulkMenuData data, List<BulkUploadError> errors)
    {
        const string sheetName = "2 Categories";
        var worksheet = workbook.Worksheets.FirstOrDefault(w =>
            w.Name == sheetName || w.Name == "Categories");

        if (worksheet == null)
        {
            errors.Add(new BulkUploadError
            {
                SheetName = sheetName,
                RowNumber = 0,
                Field = "Sheet",
                ErrorMessage = "Categories sheet not found. Expected sheet name: '2 Categories' or 'Categories'"
            });
            return;
        }

        var rows = worksheet.RangeUsed()?.RowsUsed().Skip(1); // Skip header
        if (rows == null) return;

        foreach (var row in rows)
        {
            var rowNumber = row.RowNumber();

            // Skip empty rows
            if (row.IsEmpty()) continue;

            var categoryData = new CategoryData
            {
                RowNumber = rowNumber,
                MenuName = GetCellValue(row, 1),
                CategoryName = GetCellValue(row, 2),
                Description = GetCellValue(row, 3),
                DisplayOrder = ParseInt(GetCellValue(row, 4), 0),
                IsVisible = ParseBoolean(GetCellValue(row, 5), true),
                Icon = GetCellValue(row, 6),
                BackgroundColor = GetCellValue(row, 7),
                TextColor = GetCellValue(row, 8),
                ImageUrl = GetCellValue(row, 9)
            };

            data.Categories.Add(categoryData);
        }
    }

    private void ParseItemsSheet(XLWorkbook workbook, BulkMenuData data, List<BulkUploadError> errors)
    {
        const string sheetName = "3 Items";
        var worksheet = workbook.Worksheets.FirstOrDefault(w =>
            w.Name == sheetName || w.Name == "Items");

        if (worksheet == null)
        {
            errors.Add(new BulkUploadError
            {
                SheetName = sheetName,
                RowNumber = 0,
                Field = "Sheet",
                ErrorMessage = "Items sheet not found. Expected sheet name: '3 Items' or 'Items'"
            });
            return;
        }

        var rows = worksheet.RangeUsed()?.RowsUsed().Skip(1); // Skip header
        if (rows == null) return;

        foreach (var row in rows)
        {
            var rowNumber = row.RowNumber();

            // Skip empty rows
            if (row.IsEmpty()) continue;

            var itemData = new ItemData
            {
                RowNumber = rowNumber,
                MenuName = GetCellValue(row, 1),
                CategoryName = GetCellValue(row, 2),
                ItemName = GetCellValue(row, 3),
                Description = GetCellValue(row, 4),
                Ingredients = GetCellValue(row, 5),
                BasePrice = GetCellValue(row, 6),
                RoomServicePrice = GetCellValue(row, 7),
                IsAvailable = ParseBoolean(GetCellValue(row, 8), true),
                StockQuantity = GetCellValue(row, 9),
                LowStockThreshold = GetCellValue(row, 10),
                IsFeatured = ParseBoolean(GetCellValue(row, 11), false),
                IsSpicy = ParseBoolean(GetCellValue(row, 12), false),
                SpicyLevel = GetCellValue(row, 13),
                PreparationTimeMinutes = GetCellValue(row, 14),
                DisplayOrder = ParseInt(GetCellValue(row, 15), 0),
                Tags = GetCellValue(row, 16),
                DietaryRestrictions = GetCellValue(row, 17),
                Allergens = GetCellValue(row, 18),
                ImageUrl = GetCellValue(row, 19),
                ThumbnailUrl = GetCellValue(row, 20)
            };

            // Parse numeric fields
            if (!string.IsNullOrWhiteSpace(itemData.BasePrice))
            {
                if (decimal.TryParse(itemData.BasePrice, out var basePrice))
                {
                    itemData.ParsedBasePrice = basePrice;
                }
            }

            if (!string.IsNullOrWhiteSpace(itemData.RoomServicePrice))
            {
                if (decimal.TryParse(itemData.RoomServicePrice, out var roomServicePrice))
                {
                    itemData.ParsedRoomServicePrice = roomServicePrice;
                }
            }

            if (!string.IsNullOrWhiteSpace(itemData.StockQuantity))
            {
                if (int.TryParse(itemData.StockQuantity, out var stock))
                {
                    itemData.ParsedStockQuantity = stock;
                }
            }

            if (!string.IsNullOrWhiteSpace(itemData.LowStockThreshold))
            {
                if (int.TryParse(itemData.LowStockThreshold, out var threshold))
                {
                    itemData.ParsedLowStockThreshold = threshold;
                }
            }

            if (!string.IsNullOrWhiteSpace(itemData.SpicyLevel))
            {
                if (int.TryParse(itemData.SpicyLevel, out var level))
                {
                    itemData.ParsedSpicyLevel = level;
                }
            }

            if (!string.IsNullOrWhiteSpace(itemData.PreparationTimeMinutes))
            {
                if (int.TryParse(itemData.PreparationTimeMinutes, out var time))
                {
                    itemData.ParsedPreparationTimeMinutes = time;
                }
            }

            data.Items.Add(itemData);
        }
    }

    private string GetCellValue(IXLRow row, int columnNumber)
    {
        var cell = row.Cell(columnNumber);

        if (cell.IsEmpty())
            return string.Empty;

        // Handle different cell types
        if (cell.HasFormula)
            return cell.CachedValue.ToString().Trim();

        return cell.Value.ToString().Trim();
    }

    private string GetCellValue(IXLRangeRow row, int columnNumber)
    {
        var cell = row.Cell(columnNumber);

        if (cell.IsEmpty())
            return string.Empty;

        // Handle different cell types
        if (cell.HasFormula)
            return cell.CachedValue.ToString().Trim();

        return cell.Value.ToString().Trim();
    }

    private bool ParseBoolean(string value, bool defaultValue)
    {
        if (string.IsNullOrWhiteSpace(value))
            return defaultValue;

        value = value.ToLowerInvariant().Trim();

        return value switch
        {
            "true" or "yes" or "1" or "y" => true,
            "false" or "no" or "0" or "n" => false,
            _ => defaultValue
        };
    }

    private int ParseInt(string value, int defaultValue)
    {
        if (string.IsNullOrWhiteSpace(value))
            return defaultValue;

        return int.TryParse(value, out var result) ? result : defaultValue;
    }
}
