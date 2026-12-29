using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.TicketStatusHistory;

public class TicketStatusHistoryResponseDto
{
    public int StatusHistoryId { get; set; }

    public int TicketId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;

    public string ChangedByUserId { get; set; } = string.Empty;

    public string ChangedByName { get; set; } = string.Empty;

    public TicketStatus? PreviousStatus { get; set; }

    public TicketStatus NewStatus { get; set; }

    public string? ChangeNote { get; set; }

    public DateTime ChangedAt { get; set; }
}