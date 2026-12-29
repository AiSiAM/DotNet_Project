using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.TicketComment;
using FIXFLOW.DAL.Data;
using FIXFLOW.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class TicketCommentService : ITicketCommentService
{
    private readonly AppDbContext _context;

    public TicketCommentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TicketCommentResponseDto>> GetAllAsync()
    {
        var comments = await GetCommentQuery()
            .Where(c => !c.IsInternal)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return comments.Select(TicketCommentMapper.ToResponseDto);
    }

    public async Task<IEnumerable<TicketCommentResponseDto>>
        GetByTicketIdAsync(int ticketId)
    {
        var comments = await GetCommentQuery()
            .Where(c => c.TicketId == ticketId && !c.IsInternal)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        return comments.Select(TicketCommentMapper.ToResponseDto);
    }

    public async Task<TicketCommentResponseDto?> GetByIdAsync(int id)
    {
        var comment = await GetCommentQuery()
            .FirstOrDefaultAsync(c =>
                c.CommentId == id && !c.IsInternal);

        return comment == null
            ? null
            : TicketCommentMapper.ToResponseDto(comment);
    }

    public async Task<TicketCommentResponseDto> CreateAsync(
        CreateTicketCommentDto dto)
    {
        var ticketExists = await _context.Tickets
            .AnyAsync(t => t.TicketId == dto.TicketId);

        if (!ticketExists)
            throw new InvalidOperationException("Ticket not found.");

        var authorExists = await _context.Users
            .AnyAsync(u =>
                u.Id == dto.AuthorUserId &&
                u.IsActive);

        if (!authorExists)
            throw new InvalidOperationException(
                "Comment author not found or inactive.");

        var comment = TicketCommentMapper.ToEntity(dto);

        _context.TicketComments.Add(comment);

        await _context.SaveChangesAsync();

        var createdComment = await GetCommentQuery()
            .FirstAsync(c => c.CommentId == comment.CommentId);

        return TicketCommentMapper.ToResponseDto(createdComment);
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateTicketCommentDto dto)
    {
        var comment = await _context.TicketComments
            .FirstOrDefaultAsync(c => c.CommentId == id);

        if (comment == null)
            return false;

        TicketCommentMapper.UpdateEntity(comment, dto);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var comment = await _context.TicketComments
            .FirstOrDefaultAsync(c => c.CommentId == id);

        if (comment == null)
            return false;

        _context.TicketComments.Remove(comment);

        await _context.SaveChangesAsync();

        return true;
    }

    private IQueryable<TicketComment> GetCommentQuery()
    {
        return _context.TicketComments
            .AsNoTracking()
            .Include(c => c.Ticket)
            .Include(c => c.Author);
    }
}