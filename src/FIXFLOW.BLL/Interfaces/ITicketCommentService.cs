using FIXFLOW.Common.DTOs.TicketComment;

namespace FIXFLOW.BLL.Interfaces;

public interface ITicketCommentService
{
    Task<IEnumerable<TicketCommentResponseDto>> GetAllAsync();

    Task<IEnumerable<TicketCommentResponseDto>> GetByTicketIdAsync(
        int ticketId);

    Task<TicketCommentResponseDto?> GetByIdAsync(int id);

    Task<TicketCommentResponseDto> CreateAsync(
        CreateTicketCommentDto dto);

    Task<bool> UpdateAsync(
        int id, UpdateTicketCommentDto dto);

    Task<bool> DeleteAsync(int id);
}