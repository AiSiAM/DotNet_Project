using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.AssetMaintenanceRecord;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetMaintenanceRecordsController : ControllerBase
{
    private readonly IAssetMaintenanceRecordService _service;

    public AssetMaintenanceRecordsController(
        IAssetMaintenanceRecordService service)
    {
        _service = service;
    }

    // GET: api/AssetMaintenanceRecords
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<AssetMaintenanceRecordResponseDto>>>
        GetAll()
    {
        var records = await _service.GetAllAsync();
        return Ok(records);
    }

    // GET: api/AssetMaintenanceRecords/1
    [HttpGet("{id:int}")]
    public async Task<
        ActionResult<AssetMaintenanceRecordResponseDto>>
        GetById(int id)
    {
        var record = await _service.GetByIdAsync(id);

        if (record == null)
            return NotFound(new
            {
                message = "Maintenance record not found."
            });

        return Ok(record);
    }

    // POST: api/AssetMaintenanceRecords
    [HttpPost]
    public async Task<
        ActionResult<AssetMaintenanceRecordResponseDto>>
        Create(CreateAssetMaintenanceRecordDto dto)
    {
        try
        {
            var record = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = record.MaintenanceRecordId },
                record);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/AssetMaintenanceRecords/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateAssetMaintenanceRecordDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new
                {
                    message = "Maintenance record not found."
                });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/AssetMaintenanceRecords/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new
            {
                message = "Maintenance record not found."
            });

        return NoContent();
    }
}