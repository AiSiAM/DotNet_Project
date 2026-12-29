using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.TicketCategory;

namespace FIXFLOW.BLL.Mapping;

public static class TicketCategoryMapper
{
    public static TicketCategory ToEntity(
        CreateTicketCategoryDto dto)
    {
        return new TicketCategory
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description
        };
    }

    public static void UpdateEntity(
        TicketCategory category,
        UpdateTicketCategoryDto dto)
    {
        category.CategoryName = dto.CategoryName;
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;
    }

    public static TicketCategoryResponseDto ToResponseDto(
        TicketCategory category)
    {
        return new TicketCategoryResponseDto
        {
            TicketCategoryId = category.TicketCategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}