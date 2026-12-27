using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

namespace FIXFLOW.DAL.Entities;

public class Location
{
    public int LocationId { get; set; }

    [Required, MaxLength(100)]
    public string BuildingName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? FloorNumber { get; set; }

    [MaxLength(20)]
    public string? RoomNumber { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    // Navigation
    public ICollection<Asset> Assets { get; set; }
        = new List<Asset>();

    public ICollection<Ticket> Tickets { get; set; }
        = new List<Ticket>();
}