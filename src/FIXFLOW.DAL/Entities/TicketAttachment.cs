using System.ComponentModel.DataAnnotations;

namespace FIXFLOW.DAL.Entities;

public class TicketAttachment : IValidatableObject
{
    public int AttachmentId { get; set; }

    public int TicketId { get; set; }

    [Required]
    public string UploadedByUserId { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string StoredFileName { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string StorageKey { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Ticket Ticket { get; set; } = null!;

    public AppUser UploadedByUser { get; set; } = null!;

    // Manual validation
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FileSizeBytes <= 0)
        {
            yield return new ValidationResult(
                "File size must be greater than zero.",
                new[] { nameof(FileSizeBytes) });
        }
    }
}