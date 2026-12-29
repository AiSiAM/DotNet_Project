using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.Ticket;

public class UpdateTicketDto
{
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int TicketCategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int? AssetId { get; set; }

    [Range(1, int.MaxValue)]
    public int? LocationId { get; set; }
}