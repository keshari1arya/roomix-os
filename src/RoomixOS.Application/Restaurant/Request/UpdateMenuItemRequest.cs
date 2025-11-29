using FluentValidation;

namespace RoomixOS.Application.Restaurant.Request;

public class UpdateMenuItemRequest
{
    public Guid MenuCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Ingredients { get; set; }
    public decimal BasePrice { get; set; }
    public decimal? RoomServicePrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool IsSpicy { get; set; }
    public int SpicyLevel { get; set; }
    public int PreparationTimeMinutes { get; set; }
    public int DisplayOrder { get; set; }
    public Guid? ImageAssetId { get; init; }
    public Guid? ThumbnailAssetId { get; init; }
    public string? DietaryRestrictions { get; set; }
    public string? Allergens { get; set; }
}

public class UpdateMenuItemRequestValidator : AbstractValidator<UpdateMenuItemRequest>
{
    public UpdateMenuItemRequestValidator()
    {
        RuleFor(x => x.MenuCategoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description != null);
        RuleFor(x => x.Ingredients).MaximumLength(2000).When(x => x.Ingredients != null);
        RuleFor(x => x.BasePrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RoomServicePrice).GreaterThanOrEqualTo(0).When(x => x.RoomServicePrice.HasValue);
        RuleFor(x => x.SpicyLevel).InclusiveBetween(0, 5);
        RuleFor(x => x.PreparationTimeMinutes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ImageAssetId).NotEmpty().When(x => x.ImageAssetId.HasValue);
        RuleFor(x => x.ThumbnailAssetId).NotEmpty().When(x => x.ThumbnailAssetId.HasValue);
    }
}



