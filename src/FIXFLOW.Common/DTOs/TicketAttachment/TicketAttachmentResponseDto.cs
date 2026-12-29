namespace FIXFLOW.Common.DTOs.TicketAttachment;

public class TicketAttachmentResponseDto
{
    public int AttachmentId { get; set; }

    public int TicketId { get; set; }

    public string TicketNumber { get; set; } = string.Empty;

    public string UploadedByUserId { get; set; } = string.Empty;

    public string UploadedByName { get; set; } = string.Empty;

    public string OriginalFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; }
}