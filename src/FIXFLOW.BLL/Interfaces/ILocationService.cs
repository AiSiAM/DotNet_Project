using FIXFLOW.Common.DTOs.Location;

namespace FIXFLOW.BLL.Interfaces;

public interface ILocationService
{
    Task<IEnumerable<LocationResponseDto>> GetAllAsync();
    Task<LocationResponseDto?> GetByIdAsync(int id);
    Task<LocationResponseDto> CreateAsync(CreateLocationDto dto);
    Task<bool> UpdateAsync(int id, UpdateLocationDto dto);
    Task<bool> DeleteAsync(int id);
}