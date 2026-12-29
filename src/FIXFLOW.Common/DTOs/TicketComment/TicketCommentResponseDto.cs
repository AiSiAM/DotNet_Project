namespace FIXFLOW.Common.DTOs.TicketComment;

public class TicketCommentResponseDto
{
    public int CommentId { get; set; }

    public int TicketId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;

    public string AuthorUserId { get; set; } = string.Empty;

    public string AuthorName { get; set; } = string.Empty;

    public string CommentText { get; set; } = string.Empty;

    public bool IsInternal { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}