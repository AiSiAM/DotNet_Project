using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.TicketStatusHistory;
using FIXFLOW.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class TicketStatusHistoryService : ITicketStatusHistoryService
{
    private readonly AppDbContext _context;

    public TicketStatusHistoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TicketStatusHistoryResponseDto>>
        GetAllAsync()
    {
        var histories = await GetHistoryQuery()
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync();

        return histories.Select(
            TicketStatusHistoryMapper.ToResponseDto);
    }

    public async Task<IEnumerable<TicketStatusHistoryResponseDto>>
        GetByTicketIdAsync(int ticketId)
    {
        var histories = await GetHistoryQuery()
            .Where(h => h.TicketId == ticketId)
            .OrderBy(h => h.ChangedAt)
            .ToListAsync();

        return histories.Select(
            TicketStatusHistoryMapper.ToResponseDto);
    }

    public async Task<TicketStatusHistoryResponseDto?> GetByIdAsync(
        int id)
    {
        var history = await GetHistoryQuery()
            .FirstOrDefaultAsync(h => h.StatusHistoryId == id);

        return history == null
            ? null
            : TicketStatusHistoryMapper.ToResponseDto(history);
    }

    private IQueryable<FIXFLOW.DAL.Entities.TicketStatusHistory>
        GetHistoryQuery()
    {
        return _context.TicketStatusHistories
            .AsNoTracking()
            .Include(h => h.Ticket)
            .Include(h => h.ChangedByUser);
    }
}