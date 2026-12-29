using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.AssetCategory;

public class UpdateAssetCategoryDto
{
    [Required]
    [MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }
}