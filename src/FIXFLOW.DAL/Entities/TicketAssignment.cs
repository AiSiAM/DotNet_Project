using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.DAL.Entities;

public class TicketAssignment : IValidatableObject
{
    public int AssignmentId { get; set; }

    public int TicketId { get; set; }

    public int TechnicianId { get; set; }

    [Required]
    public string AssignedByUserId { get; set; } = string.Empty;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UnassignedAt { get; set; }

    [MaxLength(1000)]
    public string? AssignmentNote { get; set; }

    // Navigation
    public Ticket Ticket { get; set; } = null!;

    public Technician Technician { get; set; } = null!;

    public AppUser AssignedByUser { get; set; } = null!;

    // Manual validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (UnassignedAt.HasValue && UnassignedAt.Value < AssignedAt)
        {
            yield return new ValidationResult(
                "UnassignedAt cannot be earlier than AssignedAt.",
                new[] { nameof(UnassignedAt) });
        }
    }
}