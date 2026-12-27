using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;

namespace FIXFLOW.DAL.Entities;

public class TicketStatusHistory
{
    public int StatusHistoryId { get; set; }

    public int TicketId { get; set; }

    [Required]
    public string ChangedByUserId { get; set; } = string.Empty;

    public TicketStatus? PreviousStatus { get; set; }

    public TicketStatus NewStatus { get; set; }

    [MaxLength(1000)]
    public string? ChangeNote { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Ticket Ticket { get; set; } = null!;

    public AppUser ChangedByUser { get; set; } = null!;
}