namespace FIXFLOW.Common.DTOs.TicketAssignment;

public class TicketAssignmentResponseDto
{
    public int AssignmentId { get; set; }

    public int TicketId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;

    public string TicketTitle { get; set; } = string.Empty;

    public int TechnicianId { get; set; }

    public string TechnicianName { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string AssignedByUserId { get; set; } = string.Empty;

    public string AssignedByName { get; set; } = string.Empty;

    public DateTime AssignedAt { get; set; }

    public DateTime? UnassignedAt { get; set; }

    public string? AssignmentNote { get; set; }

    public bool IsActive => UnassignedAt == null;
}