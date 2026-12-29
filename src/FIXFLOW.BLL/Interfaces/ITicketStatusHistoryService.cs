using FIXFLOW.Common.DTOs.TicketStatusHistory;

namespace FIXFLOW.BLL.Interfaces;

public interface ITicketStatusHistoryService
{
    Task<IEnumerable<TicketStatusHistoryResponseDto>> GetAllAsync();

    Task<IEnumerable<TicketStatusHistoryResponseDto>> GetByTicketIdAsync(
        int ticketId);

    Task<TicketStatusHistoryResponseDto?> GetByIdAsync(int id);
}