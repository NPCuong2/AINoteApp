using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class Note : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsPinned { get; set; } = false;

    // Foreign Keys
    public Guid UserId { get; set; }
    public Guid? FolderId { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Folder? Folder { get; set; }
    public string? Tags { get; set; }
    public ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}