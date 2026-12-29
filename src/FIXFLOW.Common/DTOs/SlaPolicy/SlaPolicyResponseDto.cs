using FIXFLOW.Common.Enums;

namespace FIXFLOW.Common.DTOs.SlaPolicy;

public class SlaPolicyResponseDto
{
    public int SlaPolicyId { get; set; }

    public string PolicyName { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; }

    public int FirstResponseTargetMinutes { get; set; }

    public int ResolutionTargetMinutes { get; set; }

    public bool IsActive { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }
}