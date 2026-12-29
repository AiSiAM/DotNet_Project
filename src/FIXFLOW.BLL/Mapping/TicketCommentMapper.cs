using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.TicketComment;

namespace FIXFLOW.BLL.Mapping;

public static class TicketCommentMapper
{
    public static TicketComment ToEntity(
        CreateTicketCommentDto dto)
    {
        return new TicketComment
        {
            TicketId = dto.TicketId,
            AuthorUserId = dto.AuthorUserId,
            CommentText = dto.CommentText,
            IsInternal = dto.IsInternal,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static void UpdateEntity(
        TicketComment comment,
        UpdateTicketCommentDto dto)
    {
        comment.CommentText = dto.CommentText;
        comment.UpdatedAt = DateTime.UtcNow;
    }

    public static TicketCommentResponseDto ToResponseDto(
        TicketComment comment)
    {
        return new TicketCommentResponseDto
        {
            CommentId = comment.CommentId,
            TicketId = comment.TicketId,
            TicketNumber = comment.Ticket.TicketNumber,
            AuthorUserId = comment.AuthorUserId,
            AuthorName = comment.Author.FullName,
            CommentText = comment.CommentText,
            IsInternal = comment.IsInternal,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };
    }
}