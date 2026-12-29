using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.TicketAssignment;

public class CreateTicketAssignmentDto
{
    [Range(1, int.MaxValue)]
    public int TicketId { get; set; }

    [Range(1, int.MaxValue)]
    public int TechnicianId { get; set; }

    [Required]
    public string AssignedByUserId { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? AssignmentNote { get; set; }
}