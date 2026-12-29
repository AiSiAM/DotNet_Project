using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.AssetMaintenanceRecord;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class AssetMaintenanceRecordService
    : IAssetMaintenanceRecordService
{
    private readonly AppDbContext _context;

    public AssetMaintenanceRecordService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AssetMaintenanceRecordResponseDto>>
        GetAllAsync()
    {
        var records = await _context.AssetMaintenanceRecords
            .AsNoTracking()
            .Include(r => r.Asset)
            .Include(r => r.PerformedByTechnician)
            .OrderByDescending(r => r.MaintenanceDate)
            .ToListAsync();

        return records.Select(
            AssetMaintenanceRecordMapper.ToResponseDto);
    }

    public async Task<AssetMaintenanceRecordResponseDto?> GetByIdAsync(
        int id)
    {
        var record = await _context.AssetMaintenanceRecords
            .AsNoTracking()
            .Include(r => r.Asset)
            .Include(r => r.PerformedByTechnician)
            .FirstOrDefaultAsync(
                r => r.MaintenanceRecordId == id);

        return record == null
            ? null
            : AssetMaintenanceRecordMapper.ToResponseDto(record);
    }

    public async Task<AssetMaintenanceRecordResponseDto> CreateAsync(
        CreateAssetMaintenanceRecordDto dto)
    {
        await ValidateReferencesAsync(
            dto.AssetId,
            dto.RelatedTicketId,
            dto.PerformedByTechnicianId);

        var record =
            AssetMaintenanceRecordMapper.ToEntity(dto);

        _context.AssetMaintenanceRecords.Add(record);

        await _context.SaveChangesAsync();

        var createdRecord = await _context.AssetMaintenanceRecords
            .AsNoTracking()
            .Include(r => r.Asset)
            .Include(r => r.PerformedByTechnician)
            .FirstAsync(
                r => r.MaintenanceRecordId == record.MaintenanceRecordId);

        return AssetMaintenanceRecordMapper.ToResponseDto(createdRecord);
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateAssetMaintenanceRecordDto dto)
    {
        var record = await _context.AssetMaintenanceRecords
            .FirstOrDefaultAsync(r => r.MaintenanceRecordId == id);

        if (record == null)
            return false;

        await ValidateReferencesAsync(
            dto.AssetId,
            dto.RelatedTicketId,
            dto.PerformedByTechnicianId);

        AssetMaintenanceRecordMapper.UpdateEntity(record, dto);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var record = await _context.AssetMaintenanceRecords
            .FindAsync(id);

        if (record == null)
            return false;

        _context.AssetMaintenanceRecords.Remove(record);

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ValidateReferencesAsync(
        int assetId,
        int? relatedTicketId,
        int? technicianId)
    {
        var assetExists = await _context.Assets
            .AnyAsync(a => a.AssetId == assetId && a.IsActive);

        if (!assetExists)
            throw new InvalidOperationException(
                "Asset not found or inactive.");

        if (relatedTicketId.HasValue)
        {
            var ticketExists = await _context.Tickets
                .AnyAsync(t =>
                    t.TicketId == relatedTicketId.Value &&
                    t.AssetId == assetId);

            if (!ticketExists)
                throw new InvalidOperationException(
                    "Related ticket not found or does not belong to this asset.");
        }

        if (technicianId.HasValue)
        {
            var technicianExists = await _context.Technicians
                .AnyAsync(t =>
                    t.TechnicianId == technicianId.Value);

            if (!technicianExists)
                throw new InvalidOperationException(
                    "Technician not found.");
        }
    }
}