using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.Technician;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TechniciansController : ControllerBase
{
    private readonly ITechnicianService _service;

    public TechniciansController(ITechnicianService service)
    {
        _service = service;
    }

    // GET: api/Technicians
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TechnicianResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // GET: api/Technicians/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TechnicianResponseDto>> GetById(int id)
    {
        var technician = await _service.GetByIdAsync(id);

        if (technician == null)
            return NotFound(new { message = "Technician not found." });

        return Ok(technician);
    }

    // POST: api/Technicians
    [HttpPost]
    public async Task<ActionResult<TechnicianResponseDto>> Create(
        CreateTechnicianDto dto)
    {
        try
        {
            var technician = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = technician.TechnicianId },
                technician);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/Technicians/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateTechnicianDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Technician not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/Technicians/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Technician not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}