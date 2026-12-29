using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.AssetMaintenanceRecord;

namespace FIXFLOW.BLL.Mapping;

public static class AssetMaintenanceRecordMapper
{
    public static AssetMaintenanceRecord ToEntity(
        CreateAssetMaintenanceRecordDto dto)
    {
        return new AssetMaintenanceRecord
        {
            AssetId = dto.AssetId,
            RelatedTicketId = dto.RelatedTicketId,
            PerformedByTechnicianId = dto.PerformedByTechnicianId,
            MaintenanceType = dto.MaintenanceType,
            Description = dto.Description,
            MaintenanceDate = dto.MaintenanceDate,
            Outcome = dto.Outcome,
            Cost = dto.Cost
        };
    }

    public static void UpdateEntity(
        AssetMaintenanceRecord record,
        UpdateAssetMaintenanceRecordDto dto)
    {
        record.AssetId = dto.AssetId;
        record.RelatedTicketId = dto.RelatedTicketId;
        record.PerformedByTechnicianId = dto.PerformedByTechnicianId;
        record.MaintenanceType = dto.MaintenanceType;
        record.Description = dto.Description;
        record.MaintenanceDate = dto.MaintenanceDate;
        record.Outcome = dto.Outcome;
        record.Cost = dto.Cost;
    }

    public static AssetMaintenanceRecordResponseDto ToResponseDto(
        AssetMaintenanceRecord record)
    {
        return new AssetMaintenanceRecordResponseDto
        {
            MaintenanceRecordId = record.MaintenanceRecordId,
            AssetId = record.AssetId,
            AssetName = record.Asset.AssetName,
            AssetTag = record.Asset.AssetTag,
            RelatedTicketId = record.RelatedTicketId,
            PerformedByTechnicianId = record.PerformedByTechnicianId,
            TechnicianEmployeeCode =
                record.PerformedByTechnician?.EmployeeCode,
            MaintenanceType = record.MaintenanceType,
            Description = record.Description,
            MaintenanceDate = record.MaintenanceDate,
            Outcome = record.Outcome,
            Cost = record.Cost,
            CreatedAt = record.CreatedAt
        };
    }
}