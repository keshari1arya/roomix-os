using ClosedXML.Excel;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Services;

public class MenuExcelTemplateService : IMenuExcelTemplateService
{
    public byte[] GenerateTemplate()
    {
        using var workbook = new XLWorkbook();

        CreateInstructionsSheet(workbook);
        CreateReferenceDataSheet(workbook);
        CreateMenusSheet(workbook);
        CreateCategoriesSheet(workbook);
        CreateItemsSheet(workbook);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private void CreateInstructionsSheet(XLWorkbook workbook)
    {
        var sheet = workbook.Worksheets.Add("Instructions");

        sheet.Cell("A1").Value = "Bulk Menu Upload Instructions";
        sheet.Cell("A1").Style.Font.FontSize = 18;
        sheet.Cell("A1").Style.Font.Bold = true;
        sheet.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
        sheet.Cell("A1").Style.Font.FontColor = XLColor.White;
        sheet.Range("A1:D1").Merge();

        var row = 3;

        sheet.Cell($"A{row}").Value = "Overview";
        sheet.Cell($"A{row}").Style.Font.FontSize = 14;
        sheet.Cell($"A{row}").Style.Font.Bold = true;
        row++;
        sheet.Cell($"A{row}").Value = "This template helps you upload menus, categories, and items for a restaurant.";
        row++;
        sheet.Cell($"A{row}").Value = "Follow the order: (1) Menus -> (2) Categories -> (3) Items.";
        row += 2;

        sheet.Cell($"A{row}").Value = "Upload Order";
        sheet.Cell($"A{row}").Style.Font.FontSize = 14;
        sheet.Cell($"A{row}").Style.Font.Bold = true;
        row++;
        sheet.Cell($"A{row}").Value = "1. Define menus in the Menus sheet.";
        row++;
        sheet.Cell($"A{row}").Value = "2. Create categories that reference those menus.";
        row++;
        sheet.Cell($"A{row}").Value = "3. Add menu items that reference categories.";
        row += 2;

        sheet.Cell($"A{row}").Value = "Rules and Validation";
        sheet.Cell($"A{row}").Style.Font.FontSize = 14;
        sheet.Cell($"A{row}").Style.Font.Bold = true;
        row++;

        var rules = new[]
        {
            "- Menu names must be unique.",
            "- Category names must be unique per menu.",
            "- Item names must be unique per category.",
            "- MenuName columns must match exactly across sheets.",
            "- Required fields end with an asterisk (*) in column headers.",
            "- Menu Type must be one of: Breakfast, Lunch, Dinner, AllDay, RoomService.",
            "- Prices must be numeric and greater than or equal to zero.",
            "- SpicyLevel must be between 1 and 5 when IsSpicy is TRUE.",
            "- Time format must be HH:MM (24-hour).",
            "- Boolean fields accept TRUE or FALSE (case-insensitive).",
            "- Comma-separated lists (tags, dietary, allergens) should not include extra spaces."
        };

        foreach (var rule in rules)
        {
            sheet.Cell($"A{row}").Value = rule;
            row++;
        }

        row++;

        sheet.Cell($"A{row}").Value = "Field Descriptions";
        sheet.Cell($"A{row}").Style.Font.FontSize = 14;
        sheet.Cell($"A{row}").Style.Font.Bold = true;
        row++;

        sheet.Cell($"A{row}").Value = "See the Reference Data sheet for:";
        row++;
        sheet.Cell($"A{row}").Value = "- Valid menu types";
        row++;
        sheet.Cell($"A{row}").Value = "- Common dietary restrictions";
        row++;
        sheet.Cell($"A{row}").Value = "- Common allergens";
        row++;
        sheet.Cell($"A{row}").Value = "- Time format examples";
        row += 2;

        sheet.Cell($"A{row}").Value = "Tips";
        sheet.Cell($"A{row}").Style.Font.FontSize = 14;
        sheet.Cell($"A{row}").Style.Font.Bold = true;
        row++;

        var tips = new[]
        {
            "- Use the sample rows as a starting point.",
            "- Keep the header row intact and do not rename columns.",
            "- Run the Validate Only mode first to identify issues.",
            "- DisplayOrder determines the display priority (0 = first).",
            "- Leave optional fields empty if they are not needed.",
            "- Provide full image URLs (https://...) when available."
        };

        foreach (var tip in tips)
        {
            sheet.Cell($"A{row}").Value = tip;
            row++;
        }

        sheet.Columns().AdjustToContents();
    }

    private void CreateReferenceDataSheet(XLWorkbook workbook)
    {
        var sheet = workbook.Worksheets.Add("Reference Data");

        sheet.Cell("A1").Value = "Valid Menu Types";
        sheet.Cell("A1").Style.Font.Bold = true;
        sheet.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromHtml("#70AD47");
        sheet.Cell("A1").Style.Font.FontColor = XLColor.White;

        var menuTypes = Enum.GetNames<MenuType>();
        for (var i = 0; i < menuTypes.Length; i++)
        {
            sheet.Cell(i + 2, 1).Value = menuTypes[i];
        }

        sheet.Cell("C1").Value = "Boolean Values";
        sheet.Cell("C1").Style.Font.Bold = true;
        sheet.Cell("C1").Style.Fill.BackgroundColor = XLColor.FromHtml("#70AD47");
        sheet.Cell("C1").Style.Font.FontColor = XLColor.White;
        sheet.Cell("C2").Value = "TRUE";
        sheet.Cell("C3").Value = "FALSE";

        sheet.Cell("E1").Value = "Common Dietary Restrictions";
        sheet.Cell("E1").Style.Font.Bold = true;
        sheet.Cell("E1").Style.Fill.BackgroundColor = XLColor.FromHtml("#FFC000");

        var dietaryRestrictions = new[]
        {
            "vegetarian", "vegan", "gluten-free", "dairy-free",
            "nut-free", "halal", "kosher", "keto", "paleo"
        };

        for (var i = 0; i < dietaryRestrictions.Length; i++)
        {
            sheet.Cell(i + 2, 5).Value = dietaryRestrictions[i];
        }

        sheet.Cell("G1").Value = "Common Allergens";
        sheet.Cell("G1").Style.Font.Bold = true;
        sheet.Cell("G1").Style.Fill.BackgroundColor = XLColor.FromHtml("#FF6B6B");
        sheet.Cell("G1").Style.Font.FontColor = XLColor.White;

        var allergens = new[]
        {
            "nuts", "peanuts", "dairy", "eggs", "soy", "wheat", "fish", "shellfish", "sesame"
        };

        for (var i = 0; i < allergens.Length; i++)
        {
            sheet.Cell(i + 2, 7).Value = allergens[i];
        }

        sheet.Cell("I1").Value = "Time Format Examples";
        sheet.Cell("I1").Style.Font.Bold = true;
        sheet.Cell("I1").Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
        sheet.Cell("I1").Style.Font.FontColor = XLColor.White;

        var timeExamples = new[]
        {
            "06:00 (6 AM)",
            "08:30 (8:30 AM)",
            "11:00 (11 AM)",
            "15:00 (3 PM)",
            "18:00 (6 PM)",
            "22:00 (10 PM)",
            "23:59 (11:59 PM)"
        };

        for (var i = 0; i < timeExamples.Length; i++)
        {
            sheet.Cell(i + 2, 9).Value = timeExamples[i];
        }

        sheet.Cell("K1").Value = "Days Format Examples";
        sheet.Cell("K1").Style.Font.Bold = true;
        sheet.Cell("K1").Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
        sheet.Cell("K1").Style.Font.FontColor = XLColor.White;
        sheet.Cell("K2").Value = "Mon,Tue,Wed,Thu,Fri,Sat,Sun";
        sheet.Cell("K3").Value = "Mon,Tue,Wed,Thu,Fri";
        sheet.Cell("K4").Value = "Sat,Sun";

        sheet.Columns().AdjustToContents();
    }

    private void CreateMenusSheet(XLWorkbook workbook)
    {
        var sheet = workbook.Worksheets.Add("1 Menus");

        var headers = new[]
        {
            "Name *", "Description", "Type *", "IsActive", "DisplayOrder",
            "CurrencyCode", "AvailableFrom", "AvailableUntil", "AvailableDays", "ImageUrl"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        var sampleData = new[]
        {
            new[] { "Breakfast Menu", "Morning selections", "Breakfast", "TRUE", "1", "USD", "06:00", "11:00", "Mon,Tue,Wed,Thu,Fri,Sat,Sun", "" },
            new[] { "Lunch Menu", "Midday specials", "Lunch", "TRUE", "2", "USD", "11:30", "15:00", "Mon,Tue,Wed,Thu,Fri,Sat,Sun", "" },
            new[] { "Dinner Menu", "Evening favorites", "Dinner", "TRUE", "3", "USD", "18:00", "22:00", "Mon,Tue,Wed,Thu,Fri,Sat,Sun", "" },
            new[] { "Room Service Menu", "Available all day", "RoomService", "TRUE", "4", "USD", "00:00", "23:59", "Mon,Tue,Wed,Thu,Fri,Sat,Sun", "" }
        };

        for (var row = 0; row < sampleData.Length; row++)
        {
            for (var col = 0; col < sampleData[row].Length; col++)
            {
                sheet.Cell(row + 2, col + 1).Value = sampleData[row][col];
            }
        }

        sheet.Columns().AdjustToContents();
        sheet.SheetView.FreezeRows(1);
    }

    private void CreateCategoriesSheet(XLWorkbook workbook)
    {
        var sheet = workbook.Worksheets.Add("2 Categories");

        var headers = new[]
        {
            "MenuName *", "CategoryName *", "Description", "DisplayOrder",
            "IsVisible", "Icon", "BackgroundColor", "TextColor", "ImageUrl"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#70AD47");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        var sampleData = new[]
        {
            new[] { "Breakfast Menu", "Hot Beverages", "Coffee, tea, and hot drinks", "1", "TRUE", "coffee", "#8B4513", "#FFFFFF", "" },
            new[] { "Breakfast Menu", "Eggs and Omelettes", "Freshly prepared egg dishes", "2", "TRUE", "eggs", "#FFD700", "#000000", "" },
            new[] { "Breakfast Menu", "Pastries and Bakery", "Fresh baked goods", "3", "TRUE", "pastry", "#FFA500", "#000000", "" },
            new[] { "Lunch Menu", "Appetizers", "Start your meal right", "1", "TRUE", "salad", "#90EE90", "#000000", "" },
            new[] { "Lunch Menu", "Main Course", "Hearty lunch selections", "2", "TRUE", "plate", "#FF6347", "#FFFFFF", "" },
            new[] { "Lunch Menu", "Desserts", "Sweet endings", "3", "TRUE", "dessert", "#FFB6C1", "#000000", "" },
            new[] { "Dinner Menu", "Soups", "Warm and comforting", "1", "TRUE", "soup", "#FFA07A", "#000000", "" },
            new[] { "Dinner Menu", "Steaks and Grills", "Premium grilled selections", "2", "TRUE", "steak", "#8B0000", "#FFFFFF", "" }
        };

        for (var row = 0; row < sampleData.Length; row++)
        {
            for (var col = 0; col < sampleData[row].Length; col++)
            {
                sheet.Cell(row + 2, col + 1).Value = sampleData[row][col];
            }
        }

        sheet.Columns().AdjustToContents();
        sheet.SheetView.FreezeRows(1);
    }

    private void CreateItemsSheet(XLWorkbook workbook)
    {
        var sheet = workbook.Worksheets.Add("3 Items");

        var headers = new[]
        {
            "MenuName *", "CategoryName *", "ItemName *", "Description", "Ingredients",
            "BasePrice *", "RoomServicePrice", "IsAvailable", "StockQuantity", "LowStockThreshold",
            "IsFeatured", "IsSpicy", "SpicyLevel", "PreparationTimeMinutes",
            "DisplayOrder", "Tags", "DietaryRestrictions", "Allergens", "ImageUrl", "ThumbnailUrl"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFC000");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.WrapText = true;
        }

        var sampleData = new[]
        {
            new[] { "Breakfast Menu", "Hot Beverages", "Espresso", "Rich Italian espresso", "Coffee beans", "3.50", "4.50", "TRUE", "100", "20", "FALSE", "FALSE", "", "5", "1", "coffee,hot,quick", "", "", "", "" },
            new[] { "Breakfast Menu", "Hot Beverages", "Cappuccino", "Classic cappuccino", "Espresso, steamed milk, foam", "4.50", "5.50", "TRUE", "100", "20", "TRUE", "FALSE", "", "7", "2", "coffee,hot,popular", "", "dairy", "", "" },
            new[] { "Breakfast Menu", "Eggs and Omelettes", "Vegetarian Omelette", "Three eggs with vegetables", "Eggs, vegetables, cheese", "8.50", "10.50", "TRUE", "50", "10", "FALSE", "FALSE", "", "15", "3", "breakfast,healthy", "vegetarian", "eggs,dairy", "", "" },
            new[] { "Breakfast Menu", "Eggs and Omelettes", "Spicy Omelette", "Eggs with jalapenos and salsa", "Eggs, jalapenos, salsa, cheese", "9.50", "11.50", "TRUE", "30", "10", "TRUE", "TRUE", "3", "15", "4", "breakfast,spicy", "vegetarian", "eggs,dairy", "", "" },
            new[] { "Lunch Menu", "Appetizers", "Caesar Salad", "Classic salad with dressing", "Romaine, parmesan, croutons", "7.50", "9.00", "TRUE", "", "", "TRUE", "FALSE", "", "10", "1", "salad,light,healthy", "vegetarian", "dairy,eggs,wheat", "", "" },
            new[] { "Lunch Menu", "Main Course", "Grilled Salmon", "Atlantic salmon with herbs", "Salmon, herbs, lemon", "18.50", "22.00", "TRUE", "20", "5", "TRUE", "FALSE", "", "25", "2", "fish,healthy,grilled", "gluten-free", "fish", "", "" },
            new[] { "Dinner Menu", "Steaks and Grills", "Ribeye Steak", "12oz ribeye steak", "Beef, seasoning", "32.00", "38.00", "TRUE", "15", "3", "TRUE", "FALSE", "", "30", "1", "steak,premium", "", "", "", "" },
            new[] { "Dinner Menu", "Steaks and Grills", "Spicy Grilled Chicken", "Chicken breast with spice rub", "Chicken, seasoning", "16.00", "19.00", "TRUE", "25", "5", "FALSE", "TRUE", "2", "20", "2", "chicken,spicy", "gluten-free,dairy-free", "", "", "" }
        };

        for (var row = 0; row < sampleData.Length; row++)
        {
            for (var col = 0; col < sampleData[row].Length; col++)
            {
                var value = sampleData[row][col];
                var cell = sheet.Cell(row + 2, col + 1);

                if ((col == 5 || col == 6 || col == 8 || col == 9 || col == 12 || col == 13 || col == 14) &&
                    !string.IsNullOrEmpty(value) &&
                    decimal.TryParse(value, out var numericValue))
                {
                    cell.Value = numericValue;
                }
                else
                {
                    cell.Value = value;
                }
            }
        }

        sheet.Columns().AdjustToContents();
        sheet.SheetView.FreezeRows(1);
    }
}
