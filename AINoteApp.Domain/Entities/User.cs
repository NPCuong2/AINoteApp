using AINoteApp.Domain.Common;
using AINoteApp.Domain.Enums;

namespace AINoteApp.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public Guid? RoleId { get; set; }
    public PlanType PlanType { get; set; } = PlanType.Free;
    public bool IsActive { get; set; } = true;
    public int AiUsageToday { get; set; } = 0;
    public DateTime AiUsageResetDate { get; set; } = DateTime.UtcNow.Date;

    // Navigation properties
    public Role? AssignedRole { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    public ICollection<Notebook> Notebooks { get; set; } = new List<Notebook>();
    public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
    public ICollection<AIConversation> AIConversations { get; set; } = new List<AIConversation>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Folder> Folders { get; set; } = new List<Folder>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Mindmap> Mindmaps { get; set; } = new List<Mindmap>();
    public ICollection<AiLog> AiLogs { get; set; } = new List<AiLog>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<Workspace> OwnedWorkspaces { get; set; } = new List<Workspace>();
    public ICollection<WorkspaceMember> WorkspaceMemberships { get; set; } = new List<WorkspaceMember>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
