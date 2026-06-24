using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class Folder : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }        // Màu hiển thị, VD: "#FF5733"
    public Guid? ParentId { get; set; }       // Folder con lồng nhau

    // Foreign Keys
    public Guid UserId { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Folder? Parent { get; set; }       // Self-reference: folder cha
    public ICollection<Folder> Children { get; set; } = new List<Folder>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}