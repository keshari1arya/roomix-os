using FluentValidation;
using Microsoft.AspNetCore.Http;
using RoomixOS.Domain.Assets.Constants;

namespace RoomixOS.Application.Assets.Request;

/// <summary>
/// Request DTO for uploading assets
/// </summary>
public class UploadAssetRequest
{
    /// <summary>
    /// The file to upload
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
    /// ID of the related entity (Hotel, User, etc.)
    /// </summary>
    public Guid? EntityId { get; set; }
    
    /// <summary>
    /// Alternative text for accessibility
    /// </summary>
    public string? AltText { get; set; }
    
    /// <summary>
    /// Whether the asset should be publicly accessible
    /// </summary>
    public bool IsPublic { get; set; } = false;
}

/// <summary>
/// Validator for UploadAssetRequest
/// </summary>
public class UploadAssetRequestValidator : AbstractValidator<UploadAssetRequest>
{
    public UploadAssetRequestValidator()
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
            
        RuleFor(x => x.AltText)
            .MaximumLength(500)
            .WithMessage("Alt text must not exceed 500 characters");
            
        RuleFor(x => x.EntityId)
            .NotEmpty()
            .When(x => RequiresEntityId(x.Category))
            .WithMessage("Entity ID is required for this asset category");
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
    
    private static bool RequiresEntityId(string category)
    {
        // System-wide assets don't require entity ID
        return category != AssetConstants.Categories.System;
    }
}