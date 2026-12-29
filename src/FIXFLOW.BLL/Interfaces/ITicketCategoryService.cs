using FIXFLOW.Common.DTOs.TicketCategory;

namespace FIXFLOW.BLL.Interfaces;

public interface ITicketCategoryService
{
    Task<IEnumerable<TicketCategoryResponseDto>> GetAllAsync();

    Task<TicketCategoryResponseDto?> GetByIdAsync(int id);

    Task<TicketCategoryResponseDto> CreateAsync(
        CreateTicketCategoryDto dto);

    Task<bool> UpdateAsync(int id, UpdateTicketCategoryDto dto);

    Task<bool> DeleteAsync(int id);
}