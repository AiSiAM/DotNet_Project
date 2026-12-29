using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.AppUser;

public class UpdateAppUserDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Phone]
    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    public int? DepartmentId { get; set; }

    public bool IsActive { get; set; }
}