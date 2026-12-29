using FIXFLOW.Common.DTOs.AssetCategory;

namespace FIXFLOW.BLL.Interfaces;

public interface IAssetCategoryService
{
    Task<IEnumerable<AssetCategoryResponseDto>> GetAllAsync();

    Task<AssetCategoryResponseDto?> GetByIdAsync(int id);

    Task<AssetCategoryResponseDto> CreateAsync(
        CreateAssetCategoryDto dto);

    Task<bool> UpdateAsync(int id, UpdateAssetCategoryDto dto);

    Task<bool> DeleteAsync(int id);
}