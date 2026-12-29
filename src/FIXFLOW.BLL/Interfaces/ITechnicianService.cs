using FIXFLOW.Common.DTOs.Technician;

namespace FIXFLOW.BLL.Interfaces;

public interface ITechnicianService
{
    Task<IEnumerable<TechnicianResponseDto>> GetAllAsync();
    Task<TechnicianResponseDto?> GetByIdAsync(int id);
    Task<TechnicianResponseDto> CreateAsync(CreateTechnicianDto dto);
    Task<bool> UpdateAsync(int id, UpdateTechnicianDto dto);
    Task<bool> DeleteAsync(int id);
}