using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.Technician;

public class UpdateTechnicianDto
{
    [Required, MaxLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    public TechnicianAvailabilityStatus AvailabilityStatus { get; set; }
}