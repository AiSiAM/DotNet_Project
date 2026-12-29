using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.SlaPolicy;

namespace FIXFLOW.BLL.Mapping;

public static class SlaPolicyMapper
{
    public static SlaPolicy ToEntity(CreateSlaPolicyDto dto)
    {
        return new SlaPolicy
        {
            PolicyName = dto.PolicyName,
            Priority = dto.Priority,
            FirstResponseTargetMinutes = dto.FirstResponseTargetMinutes,
            ResolutionTargetMinutes = dto.ResolutionTargetMinutes,
            EffectiveFrom = dto.EffectiveFrom,
            EffectiveTo = dto.EffectiveTo
        };
    }

    public static void UpdateEntity(
        SlaPolicy policy,
        UpdateSlaPolicyDto dto)
    {
        policy.PolicyName = dto.PolicyName;
        policy.Priority = dto.Priority;
        policy.FirstResponseTargetMinutes = dto.FirstResponseTargetMinutes;
        policy.ResolutionTargetMinutes = dto.ResolutionTargetMinutes;
        policy.IsActive = dto.IsActive;
        policy.EffectiveFrom = dto.EffectiveFrom;
        policy.EffectiveTo = dto.EffectiveTo;
    }

    public static SlaPolicyResponseDto ToResponseDto(SlaPolicy policy)
    {
        return new SlaPolicyResponseDto
        {
            SlaPolicyId = policy.SlaPolicyId,
            PolicyName = policy.PolicyName,
            Priority = policy.Priority,
            FirstResponseTargetMinutes = policy.FirstResponseTargetMinutes,
            ResolutionTargetMinutes = policy.ResolutionTargetMinutes,
            IsActive = policy.IsActive,
            EffectiveFrom = policy.EffectiveFrom,
            EffectiveTo = policy.EffectiveTo
        };
    }
}