using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.TicketCategory;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class TicketCategoryService : ITicketCategoryService
{
    private readonly AppDbContext _context;

    public TicketCategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TicketCategoryResponseDto>>
        GetAllAsync()
    {
        var categories = await _context.TicketCategories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        return categories.Select(
            TicketCategoryMapper.ToResponseDto);
    }

    public async Task<TicketCategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _context.TicketCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.TicketCategoryId == id);

        return category == null
            ? null
            : TicketCategoryMapper.ToResponseDto(category);
    }

    public async Task<TicketCategoryResponseDto> CreateAsync(
        CreateTicketCategoryDto dto)
    {
        var nameExists = await _context.TicketCategories
            .AnyAsync(c => c.CategoryName == dto.CategoryName);

        if (nameExists)
            throw new InvalidOperationException(
                "Ticket category name already exists.");

        var category = TicketCategoryMapper.ToEntity(dto);

        _context.TicketCategories.Add(category);
        await _context.SaveChangesAsync();

        return TicketCategoryMapper.ToResponseDto(category);
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateTicketCategoryDto dto)
    {
        var category = await _context.TicketCategories
            .FirstOrDefaultAsync(c => c.TicketCategoryId == id);

        if (category == null)
            return false;

        var duplicateName = await _context.TicketCategories
            .AnyAsync(c =>
                c.CategoryName == dto.CategoryName &&
                c.TicketCategoryId != id);

        if (duplicateName)
            throw new InvalidOperationException(
                "Ticket category name already exists.");

        TicketCategoryMapper.UpdateEntity(category, dto);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.TicketCategories
            .FirstOrDefaultAsync(c => c.TicketCategoryId == id);

        if (category == null)
            return false;

        // Soft delete: preserve existing ticket relationships.
        category.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }
}