using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.TicketAssignment;

public class UpdateTicketAssignmentDto
{
    [MaxLength(1000)]
    public string? AssignmentNote { get; set; }
}