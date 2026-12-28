using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.Department;

namespace FIXFLOW.BLL.Mapping;

public static class DepartmentMapper
{
    public static Department ToEntity(CreateDepartmentDto dto)
    {
        return new Department
        {
            DepartmentName = dto.DepartmentName,
            Description = dto.Description
        };
    }

    public static void UpdateEntity(
        Department department,
        UpdateDepartmentDto dto)
    {
        department.DepartmentName = dto.DepartmentName;
        department.Description = dto.Description;
        department.IsActive = dto.IsActive;
    }

    public static DepartmentResponseDto ToResponseDto(
        Department department)
    {
        return new DepartmentResponseDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName,
            Description = department.Description,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt
        };
    }
}