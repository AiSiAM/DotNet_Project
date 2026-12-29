using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.Location;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationsController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    // GET: api/Locations
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationResponseDto>>> GetAll()
    {
        var locations = await _locationService.GetAllAsync();
        return Ok(locations);
    }

    // GET: api/Locations/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LocationResponseDto>> GetById(int id)
    {
        var location = await _locationService.GetByIdAsync(id);

        if (location == null)
            return NotFound(new { message = "Location not found." });

        return Ok(location);
    }

    // POST: api/Locations
    [HttpPost]
    public async Task<ActionResult<LocationResponseDto>> Create(
        CreateLocationDto dto)
    {
        var location = await _locationService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = location.LocationId },
            location);
    }

    // PUT: api/Locations/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateLocationDto dto)
    {
        var updated = await _locationService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "Location not found." });

        return NoContent();
    }

    // DELETE: api/Locations/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _locationService.GetByIdAsync(id);

        if (existing == null)
            return NotFound(new { message = "Location not found." });

        var deleted = await _locationService.DeleteAsync(id);

        if (!deleted)
            return Conflict(new
            {
                message = "Location is assigned to existing assets or tickets."
            });

        return NoContent();
    }
}