using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;

namespace FIXFLOW.DAL.Entities;

public class Ticket : IValidatableObject
{
    public int TicketId { get; set; }

    [Required, MaxLength(30)]
    public string TicketNumber { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string RequesterUserId { get; set; } = string.Empty;

    public int TicketCategoryId { get; set; }

    public int? AssetId { get; set; }

    public int? LocationId { get; set; }

    public int SlaPolicyId { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? FirstRespondedAt { get; set; }

    public DateTime FirstResponseDueAt { get; set; }

    public DateTime ResolutionDueAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    // Navigation
    public AppUser Requester { get; set; } = null!;

    public TicketCategory TicketCategory { get; set; } = null!;

    public Asset? Asset { get; set; }

    public Location? Location { get; set; }

    public SlaPolicy SlaPolicy { get; set; } = null!;

    public ICollection<TicketAssignment> Assignments { get; set; }
        = new List<TicketAssignment>();

    public ICollection<TicketComment> Comments { get; set; }
        = new List<TicketComment>();

    public ICollection<TicketAttachment> Attachments { get; set; }
        = new List<TicketAttachment>();

    public ICollection<TicketStatusHistory> StatusHistory { get; set; }
        = new List<TicketStatusHistory>();

    public ICollection<AssetMaintenanceRecord> MaintenanceRecords { get; set; }
        = new List<AssetMaintenanceRecord>();

    // Manual validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FirstResponseDueAt > ResolutionDueAt)
        {
            yield return new ValidationResult(
                "First response deadline cannot be later than resolution deadline.",
                new[] { nameof(FirstResponseDueAt), nameof(ResolutionDueAt) });
        }

        if (UpdatedAt < CreatedAt)
        {
            yield return new ValidationResult(
                "UpdatedAt cannot be earlier than CreatedAt.",
                new[] { nameof(UpdatedAt) });
        }
    }
}