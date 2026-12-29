using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.TicketComment;

public class CreateTicketCommentDto
{
    [Range(1, int.MaxValue)]
    public int TicketId { get; set; }

    [Required]
    public string AuthorUserId { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string CommentText { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;
}