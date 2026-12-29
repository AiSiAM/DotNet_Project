using FIXFLOW.BLL.Interfaces;
using FIXFLOW.Common.DTOs.TicketAttachment;
using FIXFLOW.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace FIXFLOW.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketAttachmentsController : ControllerBase
{
    private readonly ITicketAttachmentService _service;

    public TicketAttachmentsController(
        ITicketAttachmentService service)
    {
        _service = service;
    }

    // GET: api/TicketAttachments
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<TicketAttachmentResponseDto>>>
        GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // GET: api/TicketAttachments/ticket/1
    [HttpGet("ticket/{ticketId:int}")]
    public async Task<
        ActionResult<IEnumerable<TicketAttachmentResponseDto>>>
        GetByTicketId(int ticketId)
    {
        var attachments =
            await _service.GetByTicketIdAsync(ticketId);

        return Ok(attachments);
    }

    // GET: api/TicketAttachments/1
    [HttpGet("{id:int}")]
    public async Task<
        ActionResult<TicketAttachmentResponseDto>>
        GetById(int id)
    {
        var attachment = await _service.GetByIdAsync(id);

        if (attachment == null)
            return NotFound(new
            {
                message = "Attachment not found."
            });

        return Ok(attachment);
    }

    // POST: api/TicketAttachments
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<
        ActionResult<TicketAttachmentResponseDto>>
        Upload(
            [FromForm] UploadTicketAttachmentRequest request,
            CancellationToken cancellationToken)
    {
        if (request.File == null || request.File.Length == 0)
            return BadRequest(new
            {
                message = "Please select a file."
            });

        var dto = new CreateTicketAttachmentDto
        {
            TicketId = request.TicketId,
            UploadedByUserId = request.UploadedByUserId,
            OriginalFileName = request.File.FileName,
            ContentType = request.File.ContentType,
            FileSizeBytes = request.File.Length
        };

        try
        {
            await using var stream = request.File.OpenReadStream();

            var attachment = await _service.CreateAsync(
                dto, stream, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = attachment.AttachmentId },
                attachment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/TicketAttachments/1/download
    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var result = await _service.GetFileAsync(id);

        if (result == null)
            return NotFound(new
            {
                message = "Attachment or physical file not found."
            });

        return File(
            result.Value.Content,
            result.Value.Attachment.ContentType,
            result.Value.Attachment.OriginalFileName);
    }

    // DELETE: api/TicketAttachments/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new
            {
                message = "Attachment not found."
            });

        return NoContent();
    }
}