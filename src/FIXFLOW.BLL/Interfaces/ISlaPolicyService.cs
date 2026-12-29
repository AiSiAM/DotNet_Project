using FIXFLOW.Common.DTOs.SlaPolicy;

namespace FIXFLOW.BLL.Interfaces;

public interface ISlaPolicyService
{
    Task<IEnumerable<SlaPolicyResponseDto>> GetAllAsync();

    Task<SlaPolicyResponseDto?> GetByIdAsync(int id);

    Task<SlaPolicyResponseDto> CreateAsync(CreateSlaPolicyDto dto);

    Task<bool> UpdateAsync(int id, UpdateSlaPolicyDto dto);

    Task<bool> DeleteAsync(int id);
}