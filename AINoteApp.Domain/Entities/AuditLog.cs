using AINoteApp.Domain.Common;

namespace AINoteApp.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Action { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public Guid? TargetId { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}