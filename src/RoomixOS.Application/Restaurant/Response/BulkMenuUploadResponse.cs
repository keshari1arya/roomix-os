namespace RoomixOS.Application.Restaurant.Response;

public class BulkMenuUploadResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public BulkUploadStatistics Statistics { get; set; } = new();
    public List<BulkUploadError> Errors { get; set; } = new();
    public List<BulkUploadWarning> Warnings { get; set; } = new();
}

public class BulkUploadStatistics
{
    public int MenusCreated { get; set; }
    public int MenusUpdated { get; set; }
    public int MenusSkipped { get; set; }

    public int CategoriesCreated { get; set; }
    public int CategoriesUpdated { get; set; }
    public int CategoriesSkipped { get; set; }

    public int ItemsCreated { get; set; }
    public int ItemsUpdated { get; set; }
    public int ItemsSkipped { get; set; }

    public int TotalProcessed => MenusCreated + MenusUpdated + MenusSkipped +
                                  CategoriesCreated + CategoriesUpdated + CategoriesSkipped +
                                  ItemsCreated + ItemsUpdated + ItemsSkipped;

    public int TotalErrors { get; set; }
    public int TotalWarnings { get; set; }
}

public class BulkUploadError
{
    public string SheetName { get; set; } = string.Empty;
    public int RowNumber { get; set; }
    public string Field { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"[{SheetName}:Row {RowNumber}] {Field}: {ErrorMessage} (Value: '{Value}')";
    }
}

public class BulkUploadWarning
{
    public string SheetName { get; set; } = string.Empty;
    public int RowNumber { get; set; }
    public string Field { get; set; } = string.Empty;
    public string WarningMessage { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"[{SheetName}:Row {RowNumber}] {Field}: {WarningMessage}";
    }
}
