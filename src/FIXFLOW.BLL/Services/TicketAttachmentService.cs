using FIXFLOW.BLL.Interfaces;
using FIXFLOW.BLL.Mapping;
using FIXFLOW.Common.DTOs.TicketAttachment;
using FIXFLOW.DAL.Data;
using FIXFLOW.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.BLL.Services;

public class TicketAttachmentService : ITicketAttachmentService
{
    private const long MaxFileSize = 10 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".png", ".jpg", ".jpeg",
            ".txt", ".doc", ".docx"
        };

    private readonly AppDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public TicketAttachmentService(
        AppDbContext context,
        IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<IEnumerable<TicketAttachmentResponseDto>>
        GetAllAsync()
    {
        var attachments = await GetAttachmentQuery()
            .OrderByDescending(a => a.UploadedAt)
            .ToListAsync();

        return attachments.Select(
            TicketAttachmentMapper.ToResponseDto);
    }

    public async Task<IEnumerable<TicketAttachmentResponseDto>>
        GetByTicketIdAsync(int ticketId)
    {
        var attachments = await GetAttachmentQuery()
            .Where(a => a.TicketId == ticketId)
            .OrderByDescending(a => a.UploadedAt)
            .ToListAsync();

        return attachments.Select(
            TicketAttachmentMapper.ToResponseDto);
    }

    public async Task<TicketAttachmentResponseDto?> GetByIdAsync(int id)
    {
        var attachment = await GetAttachmentQuery()
            .FirstOrDefaultAsync(a => a.AttachmentId == id);

        return attachment == null
            ? null
            : TicketAttachmentMapper.ToResponseDto(attachment);
    }

    public async Task<TicketAttachmentResponseDto> CreateAsync(
        CreateTicketAttachmentDto dto,
        Stream fileStream,
        CancellationToken cancellationToken = default)
    {
        // File validation
        if (dto.FileSizeBytes <= 0 || dto.FileSizeBytes > MaxFileSize)
            throw new InvalidOperationException(
                "File size must be between 1 byte and 10 MB.");

        if (!fileStream.CanRead)
            throw new InvalidOperationException(
                "Uploaded file cannot be read.");

        var originalFileName = Path.GetFileName(dto.OriginalFileName);

        if (string.IsNullOrWhiteSpace(originalFileName) ||
            originalFileName.Length > 255)
        {
            throw new InvalidOperationException(
                "Invalid file name.");
        }

        var extension = Path.GetExtension(originalFileName);

        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException(
                "This file extension is not allowed.");

        // Ticket validation
        var ticketExists = await _context.Tickets
            .AnyAsync(t => t.TicketId == dto.TicketId,
                cancellationToken);

        if (!ticketExists)
            throw new InvalidOperationException("Ticket not found.");

        // Uploader validation
        var userExists = await _context.Users
            .AnyAsync(u =>
                u.Id == dto.UploadedByUserId &&
                u.IsActive,
                cancellationToken);

        if (!userExists)
            throw new InvalidOperationException(
                "Uploader not found or inactive.");

        // Generate secure server-side filename
        var storedFileName =
            $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        var storageKey =
            $"Tickets/{dto.TicketId}/{storedFileName}";

        var safeContentType = GetContentType(extension);

        if (fileStream.CanSeek)
            fileStream.Position = 0;

        // Save physical file first
        await _fileStorage.SaveAsync(
            fileStream, storageKey, cancellationToken);

        try
        {
            var attachment = TicketAttachmentMapper.ToEntity(
                dto,
                storedFileName,
                storageKey,
                safeContentType);

            attachment.OriginalFileName = originalFileName;

            _context.TicketAttachments.Add(attachment);

            await _context.SaveChangesAsync(cancellationToken);

            var createdAttachment = await GetAttachmentQuery()
                .FirstAsync(
                    a => a.AttachmentId == attachment.AttachmentId,
                    cancellationToken);

            return TicketAttachmentMapper.ToResponseDto(
                createdAttachment);
        }
        catch
        {
            // Remove physical file if database save fails.
            await _fileStorage.DeleteAsync(
                storageKey, cancellationToken);

            throw;
        }
    }

    public async Task<(TicketAttachmentResponseDto Attachment, Stream Content)?>
        GetFileAsync(int id)
    {
        var attachment = await GetAttachmentQuery()
            .FirstOrDefaultAsync(a => a.AttachmentId == id);

        if (attachment == null)
            return null;

        var stream = await _fileStorage.OpenReadAsync(
            attachment.StorageKey);

        if (stream == null)
            return null;

        return (
            TicketAttachmentMapper.ToResponseDto(attachment),
            stream
        );
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var attachment = await _context.TicketAttachments
            .FirstOrDefaultAsync(a => a.AttachmentId == id);

        if (attachment == null)
            return false;

        var storageKey = attachment.StorageKey;

        _context.TicketAttachments.Remove(attachment);

        await _context.SaveChangesAsync();

        await _fileStorage.DeleteAsync(storageKey);

        return true;
    }

    private IQueryable<TicketAttachment> GetAttachmentQuery()
    {
        return _context.TicketAttachments
            .AsNoTracking()
            .Include(a => a.Ticket)
            .Include(a => a.UploadedByUser);
    }

    private static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".txt" => "text/plain",
            ".doc" => "application/msword",
            ".docx" =>
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };
    }
}