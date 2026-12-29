using FIXFLOW.Common.DTOs.TicketAttachment;

namespace FIXFLOW.BLL.Interfaces;

public interface ITicketAttachmentService
{
    Task<IEnumerable<TicketAttachmentResponseDto>> GetAllAsync();

    Task<IEnumerable<TicketAttachmentResponseDto>> GetByTicketIdAsync(
        int ticketId);

    Task<TicketAttachmentResponseDto?> GetByIdAsync(int id);

    Task<TicketAttachmentResponseDto> CreateAsync(
        CreateTicketAttachmentDto dto,
        Stream fileStream,
        CancellationToken cancellationToken = default);

    Task<(TicketAttachmentResponseDto Attachment, Stream Content)?>
        GetFileAsync(int id);

    Task<bool> DeleteAsync(int id);
}