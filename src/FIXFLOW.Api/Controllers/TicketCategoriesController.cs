using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.TicketCategory;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketCategoriesController : ControllerBase
{
    private readonly ITicketCategoryService _service;

    public TicketCategoriesController(ITicketCategoryService service)
    {
        _service = service;
    }

    // GET: api/TicketCategories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketCategoryResponseDto>>>
        GetAll()
    {
        var categories = await _service.GetAllAsync();
        return Ok(categories);
    }

    // GET: api/TicketCategories/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketCategoryResponseDto>>
        GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);

        if (category == null)
            return NotFound(new
            {
                message = "Ticket category not found."
            });

        return Ok(category);
    }

    // POST: api/TicketCategories
    [HttpPost]
    public async Task<ActionResult<TicketCategoryResponseDto>>
        Create(CreateTicketCategoryDto dto)
    {
        try
        {
            var category = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.TicketCategoryId },
                category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/TicketCategories/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateTicketCategoryDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new
                {
                    message = "Ticket category not found."
                });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/TicketCategories/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new
            {
                message = "Ticket category not found."
            });

        return NoContent();
    }
}