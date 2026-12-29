namespace FIXFLOW.Common.DTOs.Location;

public class LocationResponseDto
{
    public int LocationId { get; set; }

    public string BuildingName { get; set; } = string.Empty;

    public string? FloorNumber { get; set; }

    public string? RoomNumber { get; set; }

    public string? Description { get; set; }
}