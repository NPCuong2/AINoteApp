using AINoteApp.API.Authorization;
using AINoteApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[Authorize]
[RequirePermission("ai.use")]
[ApiController]
[Route("api/ai")]
public class AiController : ControllerBase
{
    private readonly IAiService _ai;
    private readonly IRateLimitService _rateLimit;
    private readonly ICurrentUserService _currentUser;

    public AiController(IAiService ai, IRateLimitService rateLimit, ICurrentUserService currentUser)
    {
        _ai = ai;
        _rateLimit = rateLimit;
        _currentUser = currentUser;
    }

    private async Task<bool> CheckRateLimit(CancellationToken ct)
    {
        if (await _rateLimit.CanUseAiAsync(_currentUser.UserId, _currentUser.Plan, ct))
            return true;

        var remaining = await _rateLimit.GetRemainingAsync(_currentUser.UserId, _currentUser.Plan, ct);
        Response.Headers["X-RateLimit-Remaining"] = remaining.ToString();
        return false;
    }

    [HttpPost("summarize")]
    public async Task<IActionResult> Summarize([FromBody] AiRequest req, CancellationToken ct)
    {
        if (!await CheckRateLimit(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });
        var result = await _ai.SummarizeAsync(req.Content, ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(new { result });
    }

    [HttpPost("continue-writing")]
    public async Task<IActionResult> ContinueWriting([FromBody] AiRequest req, CancellationToken ct)
    {
        if (!await CheckRateLimit(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });
        var result = await _ai.ContinueWritingAsync(req.Content, ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(new { result });
    }

    [HttpPost("fix-grammar")]
    public async Task<IActionResult> FixGrammar([FromBody] AiRequest req, CancellationToken ct)
    {
        if (!await CheckRateLimit(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });
        var result = await _ai.FixGrammarAsync(req.Content, ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(new { result });
    }

    [HttpPost("translate")]
    public async Task<IActionResult> Translate([FromBody] TranslateRequest req, CancellationToken ct)
    {
        if (!await CheckRateLimit(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });
        var result = await _ai.TranslateAsync(req.Content, req.TargetLanguage, ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(new { result });
    }

    [HttpPost("suggest-title")]
    public async Task<IActionResult> SuggestTitle([FromBody] AiRequest req, CancellationToken ct)
    {
        if (!await CheckRateLimit(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });
        var result = await _ai.SuggestTitlesAsync(req.Content, ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(new { titles = result });
    }

    [HttpPost("auto-tag")]
    public async Task<IActionResult> AutoTag([FromBody] AiRequest req, CancellationToken ct)
    {
        if (!await CheckRateLimit(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });
        var result = await _ai.AutoTagAsync(req.Content, ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(new { tags = result });
    }
}

public record AiRequest(string Content);
public record TranslateRequest(string Content, string TargetLanguage);
