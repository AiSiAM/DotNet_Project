using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.AssetCategory;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class AssetCategoryService : IAssetCategoryService
{
    private readonly AppDbContext _context;

    public AssetCategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AssetCategoryResponseDto>> GetAllAsync()
    {
        var categories = await _context.AssetCategories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        return categories.Select(AssetCategoryMapper.ToResponseDto);
    }

    public async Task<AssetCategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _context.AssetCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.AssetCategoryId == id);

        return category == null
            ? null
            : AssetCategoryMapper.ToResponseDto(category);
    }

    public async Task<AssetCategoryResponseDto> CreateAsync(
        CreateAssetCategoryDto dto)
    {
        var category = AssetCategoryMapper.ToEntity(dto);

        _context.AssetCategories.Add(category);
        await _context.SaveChangesAsync();

        return AssetCategoryMapper.ToResponseDto(category);
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateAssetCategoryDto dto)
    {
        var category = await _context.AssetCategories.FindAsync(id);

        if (category == null)
            return false;

        AssetCategoryMapper.UpdateEntity(category, dto);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.AssetCategories.FindAsync(id);

        if (category == null)
            return false;

        // Soft delete
        category.IsActive = false;

        await _context.SaveChangesAsync();
        return true;
    }
}