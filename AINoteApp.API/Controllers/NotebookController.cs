using AINoteApp.API.Authorization;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Features.NotebookLm;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/notebooks")]
public class NotebookController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;
    private readonly IRateLimitService _rateLimit;

    public NotebookController(IMediator mediator, ICurrentUserService currentUser, IRateLimitService rateLimit)
    {
        _mediator = mediator;
        _currentUser = currentUser;
        _rateLimit = rateLimit;
    }

    [HttpGet]
    [RequirePermission("notebooks.read")]
    public async Task<ActionResult<IReadOnlyList<NotebookDto>>> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetNotebooksQuery(_currentUser.UserId), ct));

    [HttpPost]
    [RequirePermission("notebooks.create")]
    public async Task<ActionResult<NotebookDto>> Create(CreateNotebookRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateNotebookCommand(_currentUser.UserId, request.Title, request.Description, request.Language), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    [RequirePermission("notebooks.read")]
    public async Task<ActionResult<NotebookDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetNotebookQuery(id, _currentUser.UserId), ct));

    [HttpPut("{id:guid}")]
    [RequirePermission("notebooks.update")]
    public async Task<ActionResult<NotebookDto>> Update(Guid id, UpdateNotebookRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateNotebookCommand(id, _currentUser.UserId, request.Title, request.Description, request.Language, request.IsShared), ct));

    [HttpDelete("{id:guid}")]
    [RequirePermission("notebooks.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteNotebookCommand(id, _currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/sources")]
    [RequirePermission("sources.manage")]
    public async Task<ActionResult<UploadSourceResultDto>> CreateSource(Guid id, CreateNotebookSourceRequest request, CancellationToken ct)
    {
        if (request.Type is SourceType.YouTubeTranscript or SourceType.ImageOcr)
            return StatusCode(StatusCodes.Status501NotImplemented, new { message = "Source type này chưa được implement đầy đủ." });

        var result = await _mediator.Send(new CreateSourceCommand(
            _currentUser.UserId,
            id,
            request.Title,
            request.Type,
            request.Content,
            request.ExternalUrl,
            request.Language), ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/sources/upload")]
    [RequirePermission("sources.manage")]
    [RequestSizeLimit(100_000_000)]
    public async Task<ActionResult<UploadSourceResultDto>> UploadSource(
        Guid id,
        IFormFile file,
        [FromForm] SourceType type,
        [FromForm] string? language,
        CancellationToken ct)
    {
        if (type is not (SourceType.Pdf or SourceType.Docx or SourceType.Pptx or SourceType.Txt or SourceType.Text))
            return StatusCode(StatusCodes.Status501NotImplemented, new { message = "Upload hiện hỗ trợ PDF, DOCX, PPTX, TXT." });

        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadSourceCommand(
            _currentUser.UserId,
            id,
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            type,
            language), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}/sources")]
    [RequirePermission("notebooks.read")]
    public async Task<ActionResult<IReadOnlyList<SourceDto>>> GetSources(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetSourcesQuery(id, _currentUser.UserId), ct));

    [HttpGet("{id:guid}/sources/{sourceId:guid}")]
    [RequirePermission("notebooks.read")]
    public async Task<ActionResult<SourceDto>> GetSource(Guid id, Guid sourceId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetSourceQuery(sourceId, _currentUser.UserId), ct));

    [HttpDelete("{id:guid}/sources/{sourceId:guid}")]
    [RequirePermission("sources.manage")]
    public async Task<IActionResult> DeleteSource(Guid id, Guid sourceId, CancellationToken ct)
    {
        await _mediator.Send(new DeleteSourceCommand(sourceId, _currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/chat")]
    [RequirePermission("ai.use")]
    public async Task<ActionResult<RagChatResponseDto>> Chat(Guid id, NotebookChatRequest request, CancellationToken ct)
    {
        if (!await CanUseAi(ct))
            return StatusCode(429, new { message = "Bạn đã dùng hết lượt AI hôm nay." });

        var result = await _mediator.Send(new AskNotebookCommand(_currentUser.UserId, id, request.ChatSessionId, request.Question, request.Language), ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}/chat-sessions")]
    [RequirePermission("notebooks.read")]
    public async Task<ActionResult<IReadOnlyList<ChatSessionDto>>> GetChatSessions(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetChatSessionsQuery(id, _currentUser.UserId), ct));

    [HttpGet("{id:guid}/chat-sessions/{sessionId:guid}/messages")]
    [RequirePermission("notebooks.read")]
    public async Task<ActionResult<IReadOnlyList<ChatMessageDto>>> GetChatMessages(Guid id, Guid sessionId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetChatMessagesQuery(sessionId, _currentUser.UserId), ct));

    [HttpPost("{id:guid}/study-artifacts")]
    [RequirePermission("ai.use")]
    public async Task<ActionResult<AIConversationDto>> StudyArtifacts(Guid id, NotebookArtifactRequest request, CancellationToken ct)
        => Ok(await GenerateArtifactAsync(id, request.Type, request.Focus, request.Language, request.Count, ct));

    [HttpPost("{id:guid}/flashcards")]
    [RequirePermission("ai.use")]
    public async Task<ActionResult<AIConversationDto>> Flashcards(Guid id, NotebookArtifactRequest request, CancellationToken ct)
        => Ok(await GenerateArtifactAsync(id, AiArtifactType.Flashcard, request.Focus, request.Language, request.Count, ct));

    [HttpPost("{id:guid}/quiz")]
    [RequirePermission("ai.use")]
    public async Task<IActionResult> Quiz(Guid id, CancellationToken ct)
        => StatusCode(StatusCodes.Status501NotImplemented, new { message = "Quiz generator chưa được implement thành artifact riêng." });

    [HttpPost("{id:guid}/mind-map")]
    [RequirePermission("ai.use")]
    public async Task<ActionResult<AIConversationDto>> MindMap(Guid id, NotebookArtifactRequest request, CancellationToken ct)
        => Ok(await GenerateArtifactAsync(id, AiArtifactType.Mindmap, request.Focus, request.Language, request.Count, ct));

    [HttpPost("{id:guid}/audio-overview")]
    [RequirePermission("ai.use")]
    public async Task<ActionResult<AIConversationDto>> AudioOverview(Guid id, NotebookArtifactRequest request, CancellationToken ct)
        => Ok(await GenerateArtifactAsync(id, AiArtifactType.PodcastScript, request.Focus, request.Language, request.Count, ct));

    [HttpPost("{id:guid}/video-overview")]
    [RequirePermission("ai.use")]
    public IActionResult VideoOverview(Guid id)
        => StatusCode(StatusCodes.Status501NotImplemented, new { message = "Video overview chưa tạo file/video thật." });

    private async Task<AIConversationDto> GenerateArtifactAsync(Guid notebookId, AiArtifactType type, string? focus, string? language, int? count, CancellationToken ct)
    {
        if (!await CanUseAi(ct))
            throw new InvalidOperationException("Bạn đã dùng hết lượt AI hôm nay.");

        var result = await _mediator.Send(new GenerateAiArtifactCommand(_currentUser.UserId, notebookId, type, focus, language, count), ct);
        await _rateLimit.IncrementUsageAsync(_currentUser.UserId, ct);
        return result;
    }

    private async Task<bool> CanUseAi(CancellationToken ct)
    {
        if (await _rateLimit.CanUseAiAsync(_currentUser.UserId, _currentUser.Plan, ct))
            return true;

        Response.Headers["X-RateLimit-Remaining"] = (await _rateLimit.GetRemainingAsync(_currentUser.UserId, _currentUser.Plan, ct)).ToString();
        return false;
    }
}

public record CreateNotebookSourceRequest(string Title, SourceType Type, string? Content, string? ExternalUrl, string? Language);
public record NotebookChatRequest(Guid? ChatSessionId, string Question, string? Language);
public record NotebookArtifactRequest(AiArtifactType Type, string? Focus, string? Language, int? Count);
