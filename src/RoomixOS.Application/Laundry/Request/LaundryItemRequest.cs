using FluentValidation;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request details for a single laundry item
/// </summary>
public sealed class LaundryItemRequest
{
    /// <summary>
    /// Name/description of the item
    /// </summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// Type of laundry item
    /// </summary>
    public LaundryItemType ItemType { get; set; }

    /// <summary>
    /// Quantity of this item
    /// </summary>
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Whether this item requires special care (48-hour processing)
    /// </summary>
    public bool RequiresSpecialCare { get; set; }

    /// <summary>
    /// Declared value for this item (max $200 per item)
    /// </summary>
    public decimal DeclaredValue { get; set; }

    /// <summary>
    /// Notes specific to this item
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for LaundryItemRequest
/// </summary>
public sealed class LaundryItemRequestValidator : AbstractValidator<LaundryItemRequest>
{
    public LaundryItemRequestValidator()
    {
        RuleFor(x => x.ItemName)
            .NotEmpty()
            .WithMessage("Item name is required")
            .MaximumLength(200)
            .WithMessage("Item name cannot exceed 200 characters");

        RuleFor(x => x.ItemType)
            .IsInEnum()
            .WithMessage("Item type must be valid");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0")
            .LessThanOrEqualTo(50)
            .WithMessage("Quantity cannot exceed 50 per item");

        RuleFor(x => x.DeclaredValue)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Declared value cannot be negative")
            .LessThanOrEqualTo(200)
            .WithMessage("Declared value cannot exceed $200 per item");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 500 characters");
    }
}

