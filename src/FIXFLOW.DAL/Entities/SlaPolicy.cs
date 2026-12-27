using FIXFLOW.Common.Enums;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using FIXFLOW.Common.ValidationAttributes;
namespace FIXFLOW.DAL.Entities;

public class SlaPolicy 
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

    [DateNotEarlierThan(nameof(EffectiveFrom),ErrorMessage = "EffectiveTo cannot be earlier than EffectiveFrom.")]
    public DateTime? EffectiveTo { get; set; }

    // Navigation
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    
}