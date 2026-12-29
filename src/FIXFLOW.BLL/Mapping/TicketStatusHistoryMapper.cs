using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.TicketStatusHistory;

namespace FIXFLOW.BLL.Mapping;

public static class TicketStatusHistoryMapper
{
    public static TicketStatusHistoryResponseDto ToResponseDto(
        TicketStatusHistory history)
    {
        return new TicketStatusHistoryResponseDto
        {
            StatusHistoryId = history.StatusHistoryId,
            TicketId = history.TicketId,
            TicketNumber = history.Ticket.TicketNumber,
            ChangedByUserId = history.ChangedByUserId,
            ChangedByName = history.ChangedByUser.FullName,
            PreviousStatus = history.PreviousStatus,
            NewStatus = history.NewStatus,
            ChangeNote = history.ChangeNote,
            ChangedAt = history.ChangedAt
        };
    }
}