using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;

namespace FIXFLOW.DAL.Entities;

public class Technician
{
    public int TechnicianId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    public TechnicianAvailabilityStatus AvailabilityStatus { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public AppUser User { get; set; } = null!;

    public ICollection<TicketAssignment> Assignments { get; set; }
        = new List<TicketAssignment>();

    public ICollection<AssetMaintenanceRecord> MaintenanceRecords { get; set; }
        = new List<AssetMaintenanceRecord>();
}