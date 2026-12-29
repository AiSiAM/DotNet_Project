using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.TicketAssignment;

namespace FIXFLOW.BLL.Mapping;

public static class TicketAssignmentMapper
{
    public static TicketAssignment ToEntity(
        CreateTicketAssignmentDto dto)
    {
        return new TicketAssignment
        {
            TicketId = dto.TicketId,
            TechnicianId = dto.TechnicianId,
            AssignedByUserId = dto.AssignedByUserId,
            AssignmentNote = dto.AssignmentNote,
            AssignedAt = DateTime.UtcNow,
            UnassignedAt = null
        };
    }

    public static void UpdateEntity(
        TicketAssignment assignment,
        UpdateTicketAssignmentDto dto)
    {
        assignment.AssignmentNote = dto.AssignmentNote;
    }

    public static TicketAssignmentResponseDto ToResponseDto(
        TicketAssignment assignment)
    {
        return new TicketAssignmentResponseDto
        {
            AssignmentId = assignment.AssignmentId,
            TicketId = assignment.TicketId,
            TicketNumber = assignment.Ticket.TicketNumber,
            TicketTitle = assignment.Ticket.Title,
            TechnicianId = assignment.TechnicianId,
            TechnicianName = assignment.Technician.User.FullName,
            EmployeeCode = assignment.Technician.EmployeeCode,
            AssignedByUserId = assignment.AssignedByUserId,
            AssignedByName = assignment.AssignedByUser.FullName,
            AssignedAt = assignment.AssignedAt,
            UnassignedAt = assignment.UnassignedAt,
            AssignmentNote = assignment.AssignmentNote
        };
    }
}