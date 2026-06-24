namespace AINoteApp.Application.Interfaces;

public interface IRateLimitService
{
    Task<bool> CanUseAiAsync(Guid userId, string plan, CancellationToken ct = default);
    Task IncrementUsageAsync(Guid userId, CancellationToken ct = default);
    Task<int> GetRemainingAsync(Guid userId, string plan, CancellationToken ct = default);
}