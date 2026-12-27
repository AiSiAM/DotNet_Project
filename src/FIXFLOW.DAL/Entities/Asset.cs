using FIXFLOW.Common.Enums;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using FIXFLOW.Common.ValidationAttributes;
namespace FIXFLOW.DAL.Entities;

public class Asset
{
    public int AssetId { get; set; }

    [Required, MaxLength(50)]
    public string AssetTag { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string AssetName { get; set; } = string.Empty;

    public int AssetCategoryId { get; set; }

    [MaxLength(100)]
    public string? Manufacturer { get; set; }

    [MaxLength(100)]
    public string? ModelNumber { get; set; }

    [MaxLength(100)]
    public string? SerialNumber { get; set; }

    public DateTime? PurchaseDate { get; set; }

    [DateNotEarlierThan(nameof(PurchaseDate),ErrorMessage = "Warranty expiry cannot be earlier than purchase date.")]
    public DateTime? WarrantyExpiryDate { get; set; }
    public int? LocationId { get; set; }

    public AssetCondition Condition { get; set; }

    public bool IsActive { get; set; } = true;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public AssetCategory AssetCategory { get; set; } = null!;

    public Location? Location { get; set; }

    public ICollection<Ticket> Tickets { get; set; }= new List<Ticket>();

    public ICollection<AssetMaintenanceRecord> MaintenanceRecords { get; set; }= new List<AssetMaintenanceRecord>();

    
}