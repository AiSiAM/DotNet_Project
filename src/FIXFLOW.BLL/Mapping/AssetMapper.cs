using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.Asset;

namespace FIXFLOW.BLL.Mapping;

public static class AssetMapper
{
    public static Asset ToEntity(CreateAssetDto dto)
    {
        return new Asset
        {
            AssetTag = dto.AssetTag,
            AssetName = dto.AssetName,
            AssetCategoryId = dto.AssetCategoryId,
            Manufacturer = dto.Manufacturer,
            ModelNumber = dto.ModelNumber,
            SerialNumber = dto.SerialNumber,
            PurchaseDate = dto.PurchaseDate,
            WarrantyExpiryDate = dto.WarrantyExpiryDate,
            LocationId = dto.LocationId,
            Condition = dto.Condition,
            Notes = dto.Notes
        };
    }

    public static void UpdateEntity(Asset asset, UpdateAssetDto dto)
    {
        asset.AssetTag = dto.AssetTag;
        asset.AssetName = dto.AssetName;
        asset.AssetCategoryId = dto.AssetCategoryId;
        asset.Manufacturer = dto.Manufacturer;
        asset.ModelNumber = dto.ModelNumber;
        asset.SerialNumber = dto.SerialNumber;
        asset.PurchaseDate = dto.PurchaseDate;
        asset.WarrantyExpiryDate = dto.WarrantyExpiryDate;
        asset.LocationId = dto.LocationId;
        asset.Condition = dto.Condition;
        asset.IsActive = dto.IsActive;
        asset.Notes = dto.Notes;
    }

    public static AssetResponseDto ToResponseDto(Asset asset)
    {
        return new AssetResponseDto
        {
            AssetId = asset.AssetId,
            AssetTag = asset.AssetTag,
            AssetName = asset.AssetName,
            AssetCategoryId = asset.AssetCategoryId,
            CategoryName = asset.AssetCategory.CategoryName,
            Manufacturer = asset.Manufacturer,
            ModelNumber = asset.ModelNumber,
            SerialNumber = asset.SerialNumber,
            PurchaseDate = asset.PurchaseDate,
            WarrantyExpiryDate = asset.WarrantyExpiryDate,
            LocationId = asset.LocationId,
            BuildingName = asset.Location?.BuildingName,
            FloorNumber = asset.Location?.FloorNumber,
            RoomNumber = asset.Location?.RoomNumber,
            Condition = asset.Condition,
            IsActive = asset.IsActive,
            Notes = asset.Notes,
            CreatedAt = asset.CreatedAt
        };
    }
}