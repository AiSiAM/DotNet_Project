using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.Technician;

public class TechnicianResponseDto
{
    public int TechnicianId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public TechnicianAvailabilityStatus AvailabilityStatus { get; set; }

    public DateTime JoinedAt { get; set; }
}