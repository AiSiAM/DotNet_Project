using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;

namespace FIXFLOW.DAL.Entities;

public class AssetMaintenanceRecord : IValidatableObject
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

    public decimal? Cost { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Asset Asset { get; set; } = null!;

    public Ticket? RelatedTicket { get; set; }

    public Technician? PerformedByTechnician { get; set; }

    // Manual validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Cost.HasValue && Cost.Value < 0)
        {
            yield return new ValidationResult(
                "Maintenance cost cannot be negative.",
                new[] { nameof(Cost) });
        }
    }
}