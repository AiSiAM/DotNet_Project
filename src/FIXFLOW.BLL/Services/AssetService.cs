using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.Asset;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class AssetService : IAssetService
{
    private readonly AppDbContext _context;

    public AssetService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AssetResponseDto>> GetAllAsync()
    {
        var assets = await _context.Assets
            .AsNoTracking()
            .Include(a => a.AssetCategory)
            .Include(a => a.Location)
            .OrderBy(a => a.AssetName)
            .ToListAsync();

        return assets.Select(AssetMapper.ToResponseDto);
    }

    public async Task<AssetResponseDto?> GetByIdAsync(int id)
    {
        var asset = await _context.Assets
            .AsNoTracking()
            .Include(a => a.AssetCategory)
            .Include(a => a.Location)
            .FirstOrDefaultAsync(a => a.AssetId == id);

        return asset == null
            ? null
            : AssetMapper.ToResponseDto(asset);
    }

    public async Task<AssetResponseDto> CreateAsync(CreateAssetDto dto)
    {
        var categoryExists = await _context.AssetCategories
            .AnyAsync(c =>
                c.AssetCategoryId == dto.AssetCategoryId &&
                c.IsActive);

        if (!categoryExists)
            throw new InvalidOperationException(
                "Asset category not found or inactive.");

        if (dto.LocationId.HasValue)
        {
            var locationExists = await _context.Locations
                .AnyAsync(l => l.LocationId == dto.LocationId);

            if (!locationExists)
                throw new InvalidOperationException(
                    "Selected location does not exist.");
        }

        var tagExists = await _context.Assets
            .AnyAsync(a => a.AssetTag == dto.AssetTag);

        if (tagExists)
            throw new InvalidOperationException(
                "Asset tag already exists.");

        var asset = AssetMapper.ToEntity(dto);

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        var createdAsset = await _context.Assets
            .AsNoTracking()
            .Include(a => a.AssetCategory)
            .Include(a => a.Location)
            .FirstAsync(a => a.AssetId == asset.AssetId);

        return AssetMapper.ToResponseDto(createdAsset);
    }

    public async Task<bool> UpdateAsync(int id, UpdateAssetDto dto)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.AssetId == id);

        if (asset == null)
            return false;

        var categoryExists = await _context.AssetCategories
            .AnyAsync(c =>
                c.AssetCategoryId == dto.AssetCategoryId &&
                c.IsActive);

        if (!categoryExists)
            throw new InvalidOperationException(
                "Asset category not found or inactive.");

        if (dto.LocationId.HasValue)
        {
            var locationExists = await _context.Locations
                .AnyAsync(l => l.LocationId == dto.LocationId);

            if (!locationExists)
                throw new InvalidOperationException(
                    "Selected location does not exist.");
        }

        var duplicateTag = await _context.Assets
            .AnyAsync(a =>
                a.AssetTag == dto.AssetTag &&
                a.AssetId != id);

        if (duplicateTag)
            throw new InvalidOperationException(
                "Asset tag already exists.");

        AssetMapper.UpdateEntity(asset, dto);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var asset = await _context.Assets.FindAsync(id);

        if (asset == null)
            return false;

        // Soft delete: preserve ticket and maintenance history.
        asset.IsActive = false;

        await _context.SaveChangesAsync();
        return true;
    }
}