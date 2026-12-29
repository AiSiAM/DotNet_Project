using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.AssetCategory;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetCategoriesController : ControllerBase
{
    private readonly IAssetCategoryService _service;

    public AssetCategoriesController(IAssetCategoryService service)
    {
        _service = service;
    }

    // GET: api/AssetCategories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetCategoryResponseDto>>> GetAll()
    {
        var categories = await _service.GetAllAsync();
        return Ok(categories);
    }

    // GET: api/AssetCategories/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetCategoryResponseDto>> GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);

        if (category == null)
            return NotFound(new { message = "Asset category not found." });

        return Ok(category);
    }

    // POST: api/AssetCategories
    [HttpPost]
    public async Task<ActionResult<AssetCategoryResponseDto>> Create(
        CreateAssetCategoryDto dto)
    {
        var category = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = category.AssetCategoryId },
            category);
    }

    // PUT: api/AssetCategories/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateAssetCategoryDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "Asset category not found." });

        return NoContent();
    }

    // DELETE: api/AssetCategories/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Asset category not found." });

        return NoContent();
    }
}