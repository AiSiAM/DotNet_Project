using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.Common.DTOs.TicketAttachment;

public class CreateTicketAttachmentDto
{
    [Range(1, int.MaxValue)]
    public int TicketId { get; set; }

    [Required]
    public string UploadedByUserId { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string ContentType { get; set; } = string.Empty;

    [Range(1, 10485760)]
    public long FileSizeBytes { get; set; }
}