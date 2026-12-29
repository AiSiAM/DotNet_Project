using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.Technician;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class TechnicianService : ITechnicianService
{
    private readonly AppDbContext _context;

    public TechnicianService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TechnicianResponseDto>> GetAllAsync()
    {
        var technicians = await _context.Technicians
            .AsNoTracking()
            .Include(t => t.User)
            .OrderBy(t => t.User.FullName)
            .ToListAsync();

        return technicians.Select(TechnicianMapper.ToResponseDto);
    }

    public async Task<TechnicianResponseDto?> GetByIdAsync(int id)
    {
        var technician = await _context.Technicians
            .AsNoTracking()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TechnicianId == id);

        return technician == null
            ? null
            : TechnicianMapper.ToResponseDto(technician);
    }

    public async Task<TechnicianResponseDto> CreateAsync(
        CreateTechnicianDto dto)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == dto.UserId && u.IsActive);

        if (!userExists)
            throw new InvalidOperationException(
                "Active user not found.");

        var userAlreadyTechnician = await _context.Technicians
            .AnyAsync(t => t.UserId == dto.UserId);

        if (userAlreadyTechnician)
            throw new InvalidOperationException(
                "This user is already registered as a technician.");

        var employeeCodeExists = await _context.Technicians
            .AnyAsync(t => t.EmployeeCode == dto.EmployeeCode);

        if (employeeCodeExists)
            throw new InvalidOperationException(
                "Employee code already exists.");

        var technician = TechnicianMapper.ToEntity(dto);

        _context.Technicians.Add(technician);
        await _context.SaveChangesAsync();

        await _context.Entry(technician)
            .Reference(t => t.User)
            .LoadAsync();

        return TechnicianMapper.ToResponseDto(technician);
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateTechnicianDto dto)
    {
        var technician = await _context.Technicians
            .FirstOrDefaultAsync(t => t.TechnicianId == id);

        if (technician == null)
            return false;

        var duplicateCode = await _context.Technicians
            .AnyAsync(t =>
                t.EmployeeCode == dto.EmployeeCode &&
                t.TechnicianId != id);

        if (duplicateCode)
            throw new InvalidOperationException(
                "Employee code already exists.");

        TechnicianMapper.UpdateEntity(technician, dto);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var technician = await _context.Technicians
            .FirstOrDefaultAsync(t => t.TechnicianId == id);

        if (technician == null)
            return false;

        var hasHistory =
            await _context.TicketAssignments
                .AnyAsync(a => a.TechnicianId == id) ||
            await _context.AssetMaintenanceRecords
                .AnyAsync(m => m.PerformedByTechnicianId == id);

        if (hasHistory)
            throw new InvalidOperationException(
                "Technician has assignment or maintenance history and cannot be deleted.");

        _context.Technicians.Remove(technician);
        await _context.SaveChangesAsync();

        return true;
    }
}