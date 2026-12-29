using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.TicketComment;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketCommentsController : ControllerBase
{
    private readonly ITicketCommentService _service;

    public TicketCommentsController(ITicketCommentService service)
    {
        _service = service;
    }

    // GET: api/TicketComments
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<TicketCommentResponseDto>>>
        GetAll()
    {
        var comments = await _service.GetAllAsync();
        return Ok(comments);
    }

    // GET: api/TicketComments/ticket/1
    [HttpGet("ticket/{ticketId:int}")]
    public async Task<
        ActionResult<IEnumerable<TicketCommentResponseDto>>>
        GetByTicketId(int ticketId)
    {
        var comments = await _service.GetByTicketIdAsync(ticketId);
        return Ok(comments);
    }

    // GET: api/TicketComments/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketCommentResponseDto>> GetById(
        int id)
    {
        var comment = await _service.GetByIdAsync(id);

        if (comment == null)
            return NotFound(new { message = "Public comment not found." });

        return Ok(comment);
    }

    // POST: api/TicketComments
    [HttpPost]
    public async Task<ActionResult<TicketCommentResponseDto>> Create(
        CreateTicketCommentDto dto)
    {
        try
        {
            var comment = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = comment.CommentId },
                comment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/TicketComments/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateTicketCommentDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "Comment not found." });

        return NoContent();
    }

    // DELETE: api/TicketComments/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Comment not found." });

        return NoContent();
    }
}