using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class Attachment : BaseEntity
{
    public Guid NoteId { get; set; }
    public Note Note { get; set; } = null!;
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? OcrText { get; set; }
}