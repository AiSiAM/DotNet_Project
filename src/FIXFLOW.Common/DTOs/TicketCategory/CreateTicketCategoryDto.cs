using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.TicketCategory;

public class CreateTicketCategoryDto
{
    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}