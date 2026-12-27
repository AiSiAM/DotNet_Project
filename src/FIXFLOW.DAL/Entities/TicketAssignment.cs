using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.ValidationAttributes;
namespace FIXFLOW.DAL.Entities;

public class TicketAssignment 
{
    public int AssignmentId { get; set; }

    public int TicketId { get; set; }

    public int TechnicianId { get; set; }

    [Required]
    public string AssignedByUserId { get; set; } = string.Empty;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    [DateNotEarlierThan(nameof(AssignedAt),ErrorMessage = "UnassignedAt cannot be earlier than AssignedAt.")]
    public DateTime? UnassignedAt { get; set; }

    [MaxLength(1000)]
    public string? AssignmentNote { get; set; }

    // Navigation
    public Ticket Ticket { get; set; } = null!;

    public Technician Technician { get; set; } = null!;

    public AppUser AssignedByUser { get; set; } = null!;

    
}