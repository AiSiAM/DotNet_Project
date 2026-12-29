using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;
using FIXFLOW.Common.ValidationAttributes;

namespace FIXFLOW.Common.DTOs.Asset;

public class UpdateAssetDto
{
    [Required, MaxLength(50)]
    public string AssetTag { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string AssetName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int AssetCategoryId { get; set; }

    [MaxLength(100)]
    public string? Manufacturer { get; set; }

    [MaxLength(100)]
    public string? ModelNumber { get; set; }

    [MaxLength(100)]
    public string? SerialNumber { get; set; }

    public DateTime? PurchaseDate { get; set; }

    [DateNotEarlierThan(
        nameof(PurchaseDate),
        ErrorMessage = "Warranty expiry cannot be earlier than purchase date.")]
    public DateTime? WarrantyExpiryDate { get; set; }

    [Range(1, int.MaxValue)]
    public int? LocationId { get; set; }

    [EnumDataType(typeof(AssetCondition))]
    public AssetCondition Condition { get; set; }

    public bool IsActive { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
}