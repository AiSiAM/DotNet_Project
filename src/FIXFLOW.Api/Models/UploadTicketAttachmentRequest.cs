using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FIXFLOW.Api.Models;

public class UploadTicketAttachmentRequest
{
    [Range(1, int.MaxValue)]
    public int TicketId { get; set; }

    [Required]
    public string UploadedByUserId { get; set; } = string.Empty;

    [Required]
    public IFormFile File { get; set; } = null!;
}