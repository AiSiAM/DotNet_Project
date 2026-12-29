using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.Location;

public class CreateLocationDto
{
    [Required]
    [MaxLength(100)]
    public string BuildingName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? FloorNumber { get; set; }

    [MaxLength(20)]
    public string? RoomNumber { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}