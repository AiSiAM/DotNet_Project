using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.Asset;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _service;

    public AssetsController(IAssetService service)
    {
        _service = service;
    }

    // GET: api/Assets
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetResponseDto>>> GetAll()
    {
        var assets = await _service.GetAllAsync();
        return Ok(assets);
    }

    // GET: api/Assets/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetResponseDto>> GetById(int id)
    {
        var asset = await _service.GetByIdAsync(id);

        if (asset == null)
            return NotFound(new { message = "Asset not found." });

        return Ok(asset);
    }

    // POST: api/Assets
    [HttpPost]
    public async Task<ActionResult<AssetResponseDto>> Create(
        CreateAssetDto dto)
    {
        try
        {
            var asset = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = asset.AssetId },
                asset);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/Assets/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateAssetDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Asset not found." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/Assets/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Asset not found." });

        return NoContent();
    }
}