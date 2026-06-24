using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class AiLog : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? NoteId { get; set; }
    public Note? Note { get; set; }
    public string ActionType { get; set; } = string.Empty; // summarize, translate, etc.
    public int TokensUsed { get; set; }
}