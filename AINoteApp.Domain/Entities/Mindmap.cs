using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class Mindmap : BaseEntity
{
    public Guid NoteId { get; set; }
    public Note Note { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string MermaidCode { get; set; } = string.Empty;
}