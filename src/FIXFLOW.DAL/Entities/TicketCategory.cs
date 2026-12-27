using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

namespace FIXFLOW.DAL.Entities;

public class TicketCategory
{
    public int TicketCategoryId { get; set; }

    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Ticket> Tickets { get; set; }
        = new List<Ticket>();
}