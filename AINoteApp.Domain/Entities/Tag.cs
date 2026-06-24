using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class Tag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();
}