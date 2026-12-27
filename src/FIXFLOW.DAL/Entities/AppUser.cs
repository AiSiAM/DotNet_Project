using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

namespace FIXFLOW.DAL.Entities;

public class AppUser : IdentityUser
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Department? Department { get; set; }

    public Technician? Technician { get; set; }

    public ICollection<Ticket> RequestedTickets { get; set; }
        = new List<Ticket>();

    public ICollection<TicketAssignment> AssignmentsCreated { get; set; }
        = new List<TicketAssignment>();

    public ICollection<TicketComment> Comments { get; set; }
        = new List<TicketComment>();

    public ICollection<TicketAttachment> UploadedAttachments { get; set; }
        = new List<TicketAttachment>();

    public ICollection<TicketStatusHistory> StatusChanges { get; set; }
        = new List<TicketStatusHistory>();
}