using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.SlaPolicy;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class SlaPolicyService : ISlaPolicyService
{
    private readonly AppDbContext _context;

    public SlaPolicyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SlaPolicyResponseDto>> GetAllAsync()
    {
        var policies = await _context.SlaPolicies
            .AsNoTracking()
            .OrderBy(p => p.Priority)
            .ToListAsync();

        return policies.Select(SlaPolicyMapper.ToResponseDto);
    }

    public async Task<SlaPolicyResponseDto?> GetByIdAsync(int id)
    {
        var policy = await _context.SlaPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.SlaPolicyId == id);

        return policy == null
            ? null
            : SlaPolicyMapper.ToResponseDto(policy);
    }

    public async Task<SlaPolicyResponseDto> CreateAsync(
        CreateSlaPolicyDto dto)
    {
        var policy = SlaPolicyMapper.ToEntity(dto);

        _context.SlaPolicies.Add(policy);
        await _context.SaveChangesAsync();

        return SlaPolicyMapper.ToResponseDto(policy);
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateSlaPolicyDto dto)
    {
        var policy = await _context.SlaPolicies
            .FirstOrDefaultAsync(p => p.SlaPolicyId == id);

        if (policy == null)
            return false;

        SlaPolicyMapper.UpdateEntity(policy, dto);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var policy = await _context.SlaPolicies
            .FirstOrDefaultAsync(p => p.SlaPolicyId == id);

        if (policy == null)
            return false;

        // Soft delete: preserve existing ticket relationships.
        policy.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }
}