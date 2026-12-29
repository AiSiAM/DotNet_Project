using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.TicketStatusHistory;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketStatusHistoriesController : ControllerBase
{
    private readonly ITicketStatusHistoryService _service;

    public TicketStatusHistoriesController(
        ITicketStatusHistoryService service)
    {
        _service = service;
    }

    // GET: api/TicketStatusHistories
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<TicketStatusHistoryResponseDto>>>
        GetAll()
    {
        var histories = await _service.GetAllAsync();
        return Ok(histories);
    }

    // GET: api/TicketStatusHistories/ticket/1
    [HttpGet("ticket/{ticketId:int}")]
    public async Task<
        ActionResult<IEnumerable<TicketStatusHistoryResponseDto>>>
        GetByTicketId(int ticketId)
    {
        var histories =
            await _service.GetByTicketIdAsync(ticketId);

        return Ok(histories);
    }

    // GET: api/TicketStatusHistories/1
    [HttpGet("{id:int}")]
    public async Task<
        ActionResult<TicketStatusHistoryResponseDto>>
        GetById(int id)
    {
        var history = await _service.GetByIdAsync(id);

        if (history == null)
            return NotFound(new
            {
                message = "Status history not found."
            });

        return Ok(history);
    }
}