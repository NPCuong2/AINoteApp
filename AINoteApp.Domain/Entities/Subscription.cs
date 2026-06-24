using AINoteApp.Domain.Common;
using AINoteApp.Domain.Enums;

namespace AINoteApp.Domain.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public PlanType PlanType { get; set; } = PlanType.Free;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
}