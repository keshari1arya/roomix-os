using FluentValidation;

namespace RoomixOS.Application.Restaurant.Request;

public class UpdateMenuCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public string? ImageUrl { get; set; }
    public string? Icon { get; set; }
    public bool IsVisible { get; set; } = true;
}

public class UpdateMenuCategoryRequestValidator : AbstractValidator<UpdateMenuCategoryRequest>
{
    public UpdateMenuCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description)
            .MaximumLength(1000).When(x => x.Description != null);
        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).When(x => x.ImageUrl != null);
        RuleFor(x => x.Icon)
            .MaximumLength(100).When(x => x.Icon != null);
    }
}



