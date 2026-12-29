using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.AssetCategory;

namespace FIXFLOW.BLL.Mapping;

public static class AssetCategoryMapper
{
    public static AssetCategory ToEntity(CreateAssetCategoryDto dto)
    {
        return new AssetCategory
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description
        };
    }

    public static void UpdateEntity(
        AssetCategory category,
        UpdateAssetCategoryDto dto)
    {
        category.CategoryName = dto.CategoryName;
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;
    }

    public static AssetCategoryResponseDto ToResponseDto(
        AssetCategory category)
    {
        return new AssetCategoryResponseDto
        {
            AssetCategoryId = category.AssetCategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}