using FIXFLOW.Common.DTOs.AssetMaintenanceRecord;

namespace FIXFLOW.BLL.Interfaces;

public interface IAssetMaintenanceRecordService
{
    Task<IEnumerable<AssetMaintenanceRecordResponseDto>> GetAllAsync();

    Task<AssetMaintenanceRecordResponseDto?> GetByIdAsync(int id);

    Task<AssetMaintenanceRecordResponseDto> CreateAsync(
        CreateAssetMaintenanceRecordDto dto);

    Task<bool> UpdateAsync(
        int id, UpdateAssetMaintenanceRecordDto dto);

    Task<bool> DeleteAsync(int id);
}