using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;
using FIXFLOW.Common.ValidationAttributes;
namespace FIXFLOW.DAL.Entities;

public class AssetMaintenanceRecord 
{
    public int MaintenanceRecordId { get; set; }

    public int AssetId { get; set; }

    public int? RelatedTicketId { get; set; }

    public int? PerformedByTechnicianId { get; set; }

    public MaintenanceType MaintenanceType { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime MaintenanceDate { get; set; } = DateTime.UtcNow;

    public MaintenanceOutcome Outcome { get; set; }

    [Range(typeof(decimal),"0","79228162514264337593543950335")]
    public decimal? Cost { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Asset Asset { get; set; } = null!;

    public Ticket? RelatedTicket { get; set; }

    public Technician? PerformedByTechnician { get; set; }

    
}