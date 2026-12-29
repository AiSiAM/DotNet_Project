using System.ComponentModel.DataAnnotations;
using FIXFLOW.Common.Enums;
using FIXFLOW.Common.ValidationAttributes;

namespace FIXFLOW.Common.DTOs.SlaPolicy;

public class UpdateSlaPolicyDto
{
    [Required, MaxLength(120)]
    public string PolicyName { get; set; } = string.Empty;

    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority Priority { get; set; }

    [Range(1, int.MaxValue)]
    public int FirstResponseTargetMinutes { get; set; }

    [Range(1, int.MaxValue)]
    public int ResolutionTargetMinutes { get; set; }

    public bool IsActive { get; set; }

    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;

    [DateNotEarlierThan(
        nameof(EffectiveFrom),
        ErrorMessage = "EffectiveTo cannot be earlier than EffectiveFrom.")]
    public DateTime? EffectiveTo { get; set; }
}