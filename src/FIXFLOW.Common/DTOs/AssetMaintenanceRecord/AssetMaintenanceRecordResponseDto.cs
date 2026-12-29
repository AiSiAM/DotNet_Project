using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.AssetMaintenanceRecord;

public class AssetMaintenanceRecordResponseDto
{
    public int MaintenanceRecordId { get; set; }

    public int AssetId { get; set; }

    public string AssetName { get; set; } = string.Empty;

    public string AssetTag { get; set; } = string.Empty;

    public int? RelatedTicketId { get; set; }

    public int? PerformedByTechnicianId { get; set; }

    public string? TechnicianEmployeeCode { get; set; }

    public MaintenanceType MaintenanceType { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime MaintenanceDate { get; set; }

    public MaintenanceOutcome Outcome { get; set; }

    public decimal? Cost { get; set; }

    public DateTime CreatedAt { get; set; }
}