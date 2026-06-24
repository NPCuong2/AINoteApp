using AINoteApp.Domain.Common;
using AINoteApp.Domain.Enums;

namespace AINoteApp.Domain.Entities;

public class Workspace : BaseEntity
{
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public PlanType PlanType { get; set; } = PlanType.Free;
    public ICollection<WorkspaceMember> Members { get; set; } = new List<WorkspaceMember>();
}