using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.Technician;

namespace FIXFLOW.BLL.Mapping;

public static class TechnicianMapper
{
    public static Technician ToEntity(CreateTechnicianDto dto)
    {
        return new Technician
        {
            UserId = dto.UserId,
            EmployeeCode = dto.EmployeeCode,
            Specialization = dto.Specialization,
            AvailabilityStatus = dto.AvailabilityStatus
        };
    }

    public static void UpdateEntity(
        Technician technician,
        UpdateTechnicianDto dto)
    {
        technician.EmployeeCode = dto.EmployeeCode;
        technician.Specialization = dto.Specialization;
        technician.AvailabilityStatus = dto.AvailabilityStatus;
    }

    public static TechnicianResponseDto ToResponseDto(
        Technician technician)
    {
        return new TechnicianResponseDto
        {
            TechnicianId = technician.TechnicianId,
            UserId = technician.UserId,
            FullName = technician.User.FullName,
            Email = technician.User.Email ?? string.Empty,
            EmployeeCode = technician.EmployeeCode,
            Specialization = technician.Specialization,
            AvailabilityStatus = technician.AvailabilityStatus,
            JoinedAt = technician.JoinedAt
        };
    }
}