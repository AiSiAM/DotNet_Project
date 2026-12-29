using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.Asset;

public class AssetResponseDto
{
    public int AssetId { get; set; }

    public string AssetTag { get; set; } = string.Empty;

    public string AssetName { get; set; } = string.Empty;

    public int AssetCategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? Manufacturer { get; set; }

    public string? ModelNumber { get; set; }

    public string? SerialNumber { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public DateTime? WarrantyExpiryDate { get; set; }

    public int? LocationId { get; set; }

    public string? BuildingName { get; set; }

    public string? FloorNumber { get; set; }

    public string? RoomNumber { get; set; }

    public AssetCondition Condition { get; set; }

    public bool IsActive { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}