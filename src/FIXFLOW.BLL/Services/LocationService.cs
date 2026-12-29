using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.Location;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class LocationService : ILocationService
{
    private readonly AppDbContext _context;

    public LocationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LocationResponseDto>> GetAllAsync()
    {
        var locations = await _context.Locations
            .AsNoTracking()
            .OrderBy(l => l.BuildingName)
            .ToListAsync();

        return locations.Select(LocationMapper.ToResponseDto);
    }

    public async Task<LocationResponseDto?> GetByIdAsync(int id)
    {
        var location = await _context.Locations
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LocationId == id);

        return location == null
            ? null
            : LocationMapper.ToResponseDto(location);
    }

    public async Task<LocationResponseDto> CreateAsync(CreateLocationDto dto)
    {
        var location = LocationMapper.ToEntity(dto);

        _context.Locations.Add(location);
        await _context.SaveChangesAsync();

        return LocationMapper.ToResponseDto(location);
    }

    public async Task<bool> UpdateAsync(int id, UpdateLocationDto dto)
    {
        var location = await _context.Locations.FindAsync(id);

        if (location == null)
            return false;

        LocationMapper.UpdateEntity(location, dto);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var location = await _context.Locations.FindAsync(id);

        if (location == null)
            return false;

        // Prevent deletion if referenced by assets or tickets
        bool isInUse =
            await _context.Assets.AnyAsync(a => a.LocationId == id) ||
            await _context.Tickets.AnyAsync(t => t.LocationId == id);

        if (isInUse)
            return false;

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();

        return true;
    }
}