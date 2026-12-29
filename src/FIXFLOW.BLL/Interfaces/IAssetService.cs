using FIXFLOW.Common.DTOs.Asset;

namespace FIXFLOW.BLL.Interfaces;

public interface IAssetService
{
    Task<IEnumerable<AssetResponseDto>> GetAllAsync();

    Task<AssetResponseDto?> GetByIdAsync(int id);

    Task<AssetResponseDto> CreateAsync(CreateAssetDto dto);

    Task<bool> UpdateAsync(int id, UpdateAssetDto dto);

    Task<bool> DeleteAsync(int id);
}