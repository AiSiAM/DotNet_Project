using FIXFLOW.Common.ValidationAttributes;
using System.ComponentModel.DataAnnotations;


namespace FIXFLOW.DAL.Entities;

public class TicketComment 
{
    public int CommentId { get; set; }

    public int TicketId { get; set; }

    [Required]
    public string AuthorUserId { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string CommentText { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DateNotEarlierThan(nameof(CreatedAt))]
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public Ticket Ticket { get; set; } = null!;

    public AppUser Author { get; set; } = null!;

    
}