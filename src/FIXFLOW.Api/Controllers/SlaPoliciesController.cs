using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.SlaPolicy;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SlaPoliciesController : ControllerBase
{
    private readonly ISlaPolicyService _service;

    public SlaPoliciesController(ISlaPolicyService service)
    {
        _service = service;
    }

    // GET: api/SlaPolicies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SlaPolicyResponseDto>>> GetAll()
    {
        var policies = await _service.GetAllAsync();
        return Ok(policies);
    }

    // GET: api/SlaPolicies/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SlaPolicyResponseDto>> GetById(int id)
    {
        var policy = await _service.GetByIdAsync(id);

        if (policy == null)
            return NotFound(new { message = "SLA Policy not found." });

        return Ok(policy);
    }

    // POST: api/SlaPolicies
    [HttpPost]
    public async Task<ActionResult<SlaPolicyResponseDto>> Create(
        CreateSlaPolicyDto dto)
    {
        var policy = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = policy.SlaPolicyId },
            policy);
    }

    // PUT: api/SlaPolicies/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateSlaPolicyDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "SLA Policy not found." });

        return NoContent();
    }

    // DELETE: api/SlaPolicies/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "SLA Policy not found." });

        return NoContent();
    }
}