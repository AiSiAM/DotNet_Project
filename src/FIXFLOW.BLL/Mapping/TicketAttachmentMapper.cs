using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.TicketAttachment;

namespace FIXFLOW.BLL.Mapping;

public static class TicketAttachmentMapper
{
    public static TicketAttachment ToEntity(
        CreateTicketAttachmentDto dto,
        string storedFileName,
        string storageKey,
        string safeContentType)
    {
        return new TicketAttachment
        {
            TicketId = dto.TicketId,
            UploadedByUserId = dto.UploadedByUserId,
            OriginalFileName = Path.GetFileName(dto.OriginalFileName),
            StoredFileName = storedFileName,
            StorageKey = storageKey,
            ContentType = safeContentType,
            FileSizeBytes = dto.FileSizeBytes,
            UploadedAt = DateTime.UtcNow
        };
    }

    public static TicketAttachmentResponseDto ToResponseDto(
        TicketAttachment attachment)
    {
        return new TicketAttachmentResponseDto
        {
            AttachmentId = attachment.AttachmentId,
            TicketId = attachment.TicketId,
            TicketNumber = attachment.Ticket.TicketNumber,
            UploadedByUserId = attachment.UploadedByUserId,
            UploadedByName = attachment.UploadedByUser.FullName,
            OriginalFileName = attachment.OriginalFileName,
            ContentType = attachment.ContentType,
            FileSizeBytes = attachment.FileSizeBytes,
            UploadedAt = attachment.UploadedAt
        };
    }
}