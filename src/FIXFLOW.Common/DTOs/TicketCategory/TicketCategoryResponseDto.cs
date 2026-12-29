namespace FIXFLOW.Common.DTOs.TicketCategory;

public class TicketCategoryResponseDto
{
    public int TicketCategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}