using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.AppUser;

namespace FIXFLOW.BLL.Mapping;

public static class AppUserMapper
{
    public static AppUser ToEntity(CreateAppUserDto dto)
    {
        return new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            DepartmentId = dto.DepartmentId
        };
    }

    public static void UpdateEntity(
        AppUser user,
        UpdateAppUserDto dto)
    {
        user.FullName = dto.FullName;
        user.PhoneNumber = dto.PhoneNumber;
        user.DepartmentId = dto.DepartmentId;
        user.IsActive = dto.IsActive;
    }

    public static AppUserResponseDto ToResponseDto(AppUser user)
    {
        return new AppUserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.DepartmentName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}