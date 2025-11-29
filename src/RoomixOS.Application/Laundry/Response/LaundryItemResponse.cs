using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Response;

/// <summary>
/// Response DTO for a laundry item
/// </summary>
public sealed class LaundryItemResponse
{
    public Guid Id { get; set; }
    public Guid LaundryRequestId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public LaundryItemType ItemType { get; set; }
    public int Quantity { get; set; }
    public bool RequiresSpecialCare { get; set; }
    public decimal DeclaredValue { get; set; }
    public string? PhotoUrl { get; set; }
    public LaundryItemStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

