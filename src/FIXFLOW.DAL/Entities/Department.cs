using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.DAL.Entities;

public class Department
{
    public int DepartmentId { get; set; }

    [Required, MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
}