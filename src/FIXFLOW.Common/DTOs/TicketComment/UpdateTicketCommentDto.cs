using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.TicketComment;

public class UpdateTicketCommentDto
{
    [Required, MaxLength(4000)]
    public string CommentText { get; set; } = string.Empty;
}