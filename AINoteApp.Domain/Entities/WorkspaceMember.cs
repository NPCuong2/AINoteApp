using AINoteApp.Domain.Enums;

namespace AINoteApp.Domain.Entities;

public class WorkspaceMember
{
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public WorkspaceMemberRole Role { get; set; } = WorkspaceMemberRole.Viewer;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
