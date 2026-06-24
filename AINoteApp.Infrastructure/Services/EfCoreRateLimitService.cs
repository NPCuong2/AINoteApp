using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Enums;
using AINoteApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Services;

public class EfCoreRateLimitService : IRateLimitService
{
    private readonly AppDbContext _db;

    public EfCoreRateLimitService(AppDbContext db) => _db = db;

    public async Task<bool> CanUseAiAsync(Guid userId, string plan, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null || !user.IsActive)
            return false;

        ResetIfNeeded(user);
        return user.AiUsageToday < GetDailyLimit(ParsePlan(plan, user.PlanType));
    }

    public async Task IncrementUsageAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null)
            return;

        ResetIfNeeded(user);
        user.AiUsageToday += 1;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<int> GetRemainingAsync(Guid userId, string plan, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null)
            return 0;

        ResetIfNeeded(user);
        var limit = GetDailyLimit(ParsePlan(plan, user.PlanType));
        return Math.Max(0, limit - user.AiUsageToday);
    }

    private static void ResetIfNeeded(AINoteApp.Domain.Entities.User user)
    {
        var today = DateTime.UtcNow.Date;
        if (user.AiUsageResetDate >= today)
            return;

        user.AiUsageToday = 0;
        user.AiUsageResetDate = today;
    }

    private static PlanType ParsePlan(string plan, PlanType fallback)
        => Enum.TryParse<PlanType>(plan, ignoreCase: true, out var parsed) ? parsed : fallback;

    private static int GetDailyLimit(PlanType plan)
        => plan switch
        {
            PlanType.ProTeam => 2000,
            PlanType.Premium => 500,
            _ => 20
        };
}
