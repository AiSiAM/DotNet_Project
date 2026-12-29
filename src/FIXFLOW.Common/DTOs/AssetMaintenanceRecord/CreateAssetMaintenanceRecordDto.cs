using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.AssetMaintenanceRecord;

public class CreateAssetMaintenanceRecordDto
{
    [Range(1, int.MaxValue)]
    public int AssetId { get; set; }

    [Range(1, int.MaxValue)]
    public int? RelatedTicketId { get; set; }

    [Range(1, int.MaxValue)]
    public int? PerformedByTechnicianId { get; set; }

    [EnumDataType(typeof(MaintenanceType))]
    public MaintenanceType MaintenanceType { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime MaintenanceDate { get; set; } = DateTime.UtcNow;

    [EnumDataType(typeof(MaintenanceOutcome))]
    public MaintenanceOutcome Outcome { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? Cost { get; set; }
}