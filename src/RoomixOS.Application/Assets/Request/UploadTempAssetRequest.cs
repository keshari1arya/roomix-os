using FluentValidation;
using Microsoft.AspNetCore.Http;
using RoomixOS.Domain.Assets.Constants;

namespace RoomixOS.Application.Assets.Request;

/// <summary>
/// Request DTO for uploading temporary assets that expire after 24 hours
/// </summary>
public class UploadTempAssetRequest
{
    /// <summary>
    /// The file to upload temporarily
    /// </summary>
    public required IFormFile File { get; set; }
    
    /// <summary>
    /// Asset type (e.g., "hotel-logo", "user-profile")
    /// </summary>
    public required string Type { get; set; } = string.Empty;
    
    /// <summary>
    /// Asset category (e.g., "hotel", "user")
    /// </summary>
    public required string Category { get; set; } = string.Empty;
    
    /// <summary>
    /// Session ID for grouping related temporary uploads
    /// If not provided, a new session will be created
    /// </summary>
    public string? SessionId { get; set; }
    
    /// <summary>
    /// Alternative text for accessibility
    /// </summary>
    public string? AltText { get; set; }
    
    /// <summary>
    /// Whether the asset should be publicly accessible when promoted
    /// </summary>
    public bool IsPublic { get; set; } = false;
    
    /// <summary>
    /// Whether to process the image (resize, optimize, generate thumbnails)
    /// </summary>
    public bool ProcessImage { get; set; } = true;
}

/// <summary>
/// Validator for UploadTempAssetRequest
/// </summary>
public class UploadTempAssetRequestValidator : AbstractValidator<UploadTempAssetRequest>
{
    public UploadTempAssetRequestValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required")
            .Must(BeValidFileSize)
            .WithMessage("File size exceeds maximum limit for the file type")
            .Must(BeValidContentType)
            .WithMessage("File type is not supported. Supported types: JPEG, PNG, WebP, GIF, SVG");
            
        RuleFor(x => x.Type)
            .NotEmpty()
            .WithMessage("Asset type is required")
            .MaximumLength(50)
            .WithMessage("Asset type must not exceed 50 characters");
            
        RuleFor(x => x.Category)
            .NotEmpty()
            .WithMessage("Asset category is required")
            .MaximumLength(50)
            .WithMessage("Asset category must not exceed 50 characters");
            
        RuleFor(x => x.SessionId)
            .MaximumLength(100)
            .WithMessage("Session ID must not exceed 100 characters")
            .Must(BeValidSessionId)
            .When(x => !string.IsNullOrEmpty(x.SessionId))
            .WithMessage("Session ID can only contain letters, numbers, hyphens, and underscores");
            
        RuleFor(x => x.AltText)
            .MaximumLength(500)
            .WithMessage("Alt text must not exceed 500 characters");
    }
    
    private static bool BeValidFileSize(IFormFile? file)
    {
        if (file == null) return false;
        
        var maxSize = AssetConstants.SizeLimits.GetMaxSizeForContentType(file.ContentType);
        return file.Length <= maxSize;
    }
    
    private static bool BeValidContentType(IFormFile? file)
    {
        if (file == null) return false;
        
        return AssetConstants.ContentTypes.SupportedImages.Contains(file.ContentType);
    }
    
    private static bool BeValidSessionId(string? sessionId)
    {
        if (string.IsNullOrEmpty(sessionId)) return true;
        
        // Allow only alphanumeric characters, hyphens, and underscores
        return sessionId.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_');
    }
}