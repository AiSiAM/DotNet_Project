using FIXFLOW.Common.DTOs.TicketAssignment;

namespace FIXFLOW.BLL.Interfaces;

public interface ITicketAssignmentService
{
    Task<IEnumerable<TicketAssignmentResponseDto>> GetAllAsync();

    Task<TicketAssignmentResponseDto?> GetByIdAsync(int id);

    Task<TicketAssignmentResponseDto> CreateAsync(
        CreateTicketAssignmentDto dto);

    Task<bool> UpdateAsync(
        int id, UpdateTicketAssignmentDto dto);

    Task<bool> UnassignAsync(int id);
}