using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.TicketAssignment;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketAssignmentsController : ControllerBase
{
    private readonly ITicketAssignmentService _service;

    public TicketAssignmentsController(
        ITicketAssignmentService service)
    {
        _service = service;
    }

    // GET: api/TicketAssignments
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<TicketAssignmentResponseDto>>>
        GetAll()
    {
        var assignments = await _service.GetAllAsync();
        return Ok(assignments);
    }

    // GET: api/TicketAssignments/1
    [HttpGet("{id:int}")]
    public async Task<
        ActionResult<TicketAssignmentResponseDto>>
        GetById(int id)
    {
        var assignment = await _service.GetByIdAsync(id);

        if (assignment == null)
            return NotFound(new { message = "Assignment not found." });

        return Ok(assignment);
    }

    // POST: api/TicketAssignments
    [HttpPost]
    public async Task<
        ActionResult<TicketAssignmentResponseDto>>
        Create(CreateTicketAssignmentDto dto)
    {
        try
        {
            var assignment = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = assignment.AssignmentId },
                assignment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/TicketAssignments/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateTicketAssignmentDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new
            {
                message = "Active assignment not found."
            });

        return NoContent();
    }

    // DELETE: api/TicketAssignments/1
    // This unassigns the technician; it does not delete the record.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var unassigned = await _service.UnassignAsync(id);

            if (!unassigned)
                return NotFound(new { message = "Assignment not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}