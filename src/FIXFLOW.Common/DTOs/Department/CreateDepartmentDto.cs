using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.Department;

public class CreateDepartmentDto
{
    [Required]
    [MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}