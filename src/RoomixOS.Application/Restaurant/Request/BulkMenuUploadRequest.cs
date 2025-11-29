using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace RoomixOS.Application.Restaurant.Request;

public class BulkMenuUploadRequest
{
    public IFormFile File { get; set; } = null!;
    public BulkUploadMode Mode { get; set; } = BulkUploadMode.Create;
    public bool ValidateOnly { get; set; } = false;
}

public enum BulkUploadMode
{
    /// <summary>
    /// Only create new records, skip duplicates
    /// </summary>
    Create = 0,

    /// <summary>
    /// Update existing by name, create new ones
    /// </summary>
    Update = 1,

    /// <summary>
    /// Delete existing menus and create fresh
    /// </summary>
    Replace = 2
}

public class BulkMenuUploadRequestValidator : AbstractValidator<BulkMenuUploadRequest>
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10MB
    private static readonly string[] AllowedExtensions = { ".xlsx", ".xls" };
    private static readonly string[] AllowedContentTypes =
    {
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/vnd.ms-excel"
    };

    public BulkMenuUploadRequestValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required");

        RuleFor(x => x.File.Length)
            .LessThanOrEqualTo(MaxFileSizeBytes)
            .WithMessage($"File size must not exceed {MaxFileSizeBytes / 1024 / 1024}MB")
            .When(x => x.File != null);

        RuleFor(x => x.File.FileName)
            .Must(fileName => AllowedExtensions.Any(ext => fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
            .WithMessage($"File must be an Excel file ({string.Join(", ", AllowedExtensions)})")
            .When(x => x.File != null);

        RuleFor(x => x.File.ContentType)
            .Must(contentType => AllowedContentTypes.Contains(contentType))
            .WithMessage($"Invalid content type. Allowed: {string.Join(", ", AllowedContentTypes)}")
            .When(x => x.File != null);
    }
}
