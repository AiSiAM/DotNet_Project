using FIXFLOW.Common.Enums;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

namespace FIXFLOW.DAL.Entities;

public class SlaPolicy : IValidatableObject
{
    public int SlaPolicyId { get; set; }

    [Required, MaxLength(120)]
    public string PolicyName { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; }

    [Range(1, int.MaxValue)]
    public int FirstResponseTargetMinutes { get; set; }

    [Range(1, int.MaxValue)]
    public int ResolutionTargetMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;

    public DateTime? EffectiveTo { get; set; }

    // Navigation
    public ICollection<Ticket> Tickets { get; set; }
        = new List<Ticket>();

    // Manual validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EffectiveTo.HasValue && EffectiveTo.Value < EffectiveFrom)
        {
            yield return new ValidationResult(
                "EffectiveTo cannot be earlier than EffectiveFrom.",
                new[] { nameof(EffectiveTo) });
        }
    }
}