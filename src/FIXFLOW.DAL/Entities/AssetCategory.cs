using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.DAL.Entities;

public class AssetCategory
{
    public int AssetCategoryId { get; set; }

    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Asset> Assets { get; set; }
        = new List<Asset>();
}