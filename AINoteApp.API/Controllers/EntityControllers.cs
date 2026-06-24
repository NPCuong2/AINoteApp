using AINoteApp.Application.Features.Entities;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

public abstract class AuthorizedControllerBase : ControllerBase
{
    protected Guid CurrentUserId => HttpContext.RequestServices.GetRequiredService<ICurrentUserService>().UserId;
}

[Authorize]
[ApiController]
[Route("api/folders")]
public class FoldersController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public FoldersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetFoldersByUserQuery(CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFolderRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateFolderCommand(req.Name, req.Color, req.ParentId, CurrentUserId), ct);
        return CreatedAtAction(nameof(GetMine), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFolderRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateFolderCommand(id, req.Name, req.Color, req.ParentId, CurrentUserId), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteFolderCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/tags")]
public class TagsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public TagsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetTagsByUserQuery(CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTagRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTagCommand(req.Name, req.Color, CurrentUserId), ct);
        return CreatedAtAction(nameof(GetMine), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTagRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateTagCommand(id, req.Name, req.Color, CurrentUserId), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteTagCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/notes/{noteId:guid}/comments")]
public class CommentsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public CommentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetByNote(Guid noteId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetCommentsByNoteQuery(noteId, CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Create(Guid noteId, [FromBody] CreateCommentRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateCommentCommand(noteId, CurrentUserId, req.Content, req.ParentId), ct);
        return CreatedAtAction(nameof(GetByNote), new { noteId, id = result.Id }, result);
    }

    [HttpPut("~/api/comments/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCommentRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateCommentCommand(id, req.Content, CurrentUserId), ct));

    [HttpDelete("~/api/comments/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCommentCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/notes/{noteId:guid}/attachments")]
public class AttachmentsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public AttachmentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetByNote(Guid noteId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetAttachmentsByNoteQuery(noteId, CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Create(Guid noteId, [FromBody] CreateAttachmentRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateAttachmentCommand(noteId, CurrentUserId, req.FileUrl, req.FileType, req.FileSize, req.OcrText), ct);
        return CreatedAtAction(nameof(GetByNote), new { noteId, id = result.Id }, result);
    }

    [HttpPut("~/api/attachments/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAttachmentRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateAttachmentCommand(id, CurrentUserId, req.FileUrl, req.FileType, req.FileSize, req.OcrText), ct));

    [HttpDelete("~/api/attachments/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteAttachmentCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/notes/{noteId:guid}/mindmaps")]
public class MindmapsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public MindmapsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetByNote(Guid noteId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetMindmapsByNoteQuery(noteId, CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Create(Guid noteId, [FromBody] CreateMindmapRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateMindmapCommand(noteId, CurrentUserId, req.MermaidCode), ct);
        return CreatedAtAction(nameof(GetByNote), new { noteId, id = result.Id }, result);
    }

    [HttpPut("~/api/mindmaps/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMindmapRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateMindmapCommand(id, CurrentUserId, req.MermaidCode), ct));

    [HttpDelete("~/api/mindmaps/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteMindmapCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/workspaces")]
public class WorkspacesController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public WorkspacesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetWorkspacesByOwnerQuery(CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkspaceRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateWorkspaceCommand(CurrentUserId, req.Name, req.Description, req.PlanType), ct);
        return CreatedAtAction(nameof(GetMine), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWorkspaceRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateWorkspaceCommand(id, CurrentUserId, req.Name, req.Description, req.PlanType), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteWorkspaceCommand(id, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/notes/{noteId:guid}/tags")]
public class NoteTagsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public NoteTagsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetByNote(Guid noteId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetNoteTagsQuery(noteId, CurrentUserId), ct));

    [HttpPost("{tagId:guid}")]
    public async Task<IActionResult> Add(Guid noteId, Guid tagId, CancellationToken ct)
        => Ok(await _mediator.Send(new AddNoteTagCommand(noteId, tagId, CurrentUserId), ct));

    [HttpDelete("{tagId:guid}")]
    public async Task<IActionResult> Remove(Guid noteId, Guid tagId, CancellationToken ct)
    {
        await _mediator.Send(new RemoveNoteTagCommand(noteId, tagId, CurrentUserId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/workspaces/{workspaceId:guid}/members")]
public class WorkspaceMembersController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public WorkspaceMembersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetByWorkspace(Guid workspaceId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetWorkspaceMembersQuery(workspaceId, CurrentUserId), ct));

    [HttpPost]
    public async Task<IActionResult> Add(Guid workspaceId, [FromBody] AddWorkspaceMemberRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new AddWorkspaceMemberCommand(workspaceId, CurrentUserId, req.UserId, req.Role), ct));

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> Update(Guid workspaceId, Guid userId, [FromBody] UpdateWorkspaceMemberRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateWorkspaceMemberCommand(workspaceId, CurrentUserId, userId, req.Role), ct));

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Remove(Guid workspaceId, Guid userId, CancellationToken ct)
    {
        await _mediator.Send(new RemoveWorkspaceMemberCommand(workspaceId, CurrentUserId, userId), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/subscriptions")]
public class SubscriptionsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public SubscriptionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetSubscriptionsByUserQuery(CurrentUserId), ct));

    [Authorize(Roles = "Admin")]
    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetSubscriptionsByUserQuery(userId), ct));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubscriptionRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateSubscriptionCommand(req.UserId, req.PlanType, req.StartDate, req.EndDate, req.Status), ct);
        return CreatedAtAction(nameof(GetByUser), new { userId = result.UserId, id = result.Id }, result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSubscriptionRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateSubscriptionCommand(id, req.PlanType, req.StartDate, req.EndDate, req.Status), ct));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteSubscriptionCommand(id), ct);
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/notifications")]
public class NotificationsController : AuthorizedControllerBase
{
    private readonly IMediator _mediator;
    public NotificationsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await _mediator.Send(new GetNotificationsByUserQuery(CurrentUserId), ct));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNotificationRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateNotificationCommand(req.UserId, req.Type, req.Title, req.Content), ct);
        return CreatedAtAction(nameof(GetMine), new { id = result.Id }, result);
    }

    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, [FromBody] MarkNotificationReadRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new MarkNotificationReadCommand(id, req.IsRead), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteNotificationCommand(id), ct);
        return NoContent();
    }
}

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/ai-logs")]
public class AiLogsController : ControllerBase
{
    private readonly IMediator _mediator;
    public AiLogsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetAiLogsByUserQuery(userId), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAiLogRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new CreateAiLogCommand(req.UserId, req.NoteId, req.ActionType, req.TokensUsed), ct));
}

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/audit-logs")]
public class AuditLogsController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuditLogsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetAuditLogsByUserQuery(userId), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAuditLogRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new CreateAuditLogCommand(req.UserId, req.Action, req.TargetType, req.TargetId, req.IpAddress, req.UserAgent), ct));
}

public record CreateFolderRequest(string Name, string? Color, Guid? ParentId);
public record UpdateFolderRequest(string Name, string? Color, Guid? ParentId);
public record CreateTagRequest(string Name, string? Color);
public record UpdateTagRequest(string Name, string? Color);
public record CreateCommentRequest(string Content, Guid? ParentId);
public record UpdateCommentRequest(string Content);
public record CreateAttachmentRequest(string FileUrl, string FileType, long FileSize, string? OcrText);
public record UpdateAttachmentRequest(string FileUrl, string FileType, long FileSize, string? OcrText);
public record CreateMindmapRequest(string MermaidCode);
public record UpdateMindmapRequest(string MermaidCode);
public record CreateWorkspaceRequest(string Name, string? Description, PlanType PlanType);
public record UpdateWorkspaceRequest(string Name, string? Description, PlanType PlanType);
public record CreateSubscriptionRequest(Guid UserId, PlanType PlanType, DateTime StartDate, DateTime EndDate, SubscriptionStatus Status);
public record UpdateSubscriptionRequest(PlanType PlanType, DateTime StartDate, DateTime EndDate, SubscriptionStatus Status);
public record CreateNotificationRequest(Guid UserId, string Type, string Title, string Content);
public record MarkNotificationReadRequest(bool IsRead);
public record CreateAiLogRequest(Guid UserId, Guid? NoteId, string ActionType, int TokensUsed);
public record CreateAuditLogRequest(Guid UserId, string Action, string TargetType, Guid? TargetId, string? IpAddress, string? UserAgent);
public record AddWorkspaceMemberRequest(Guid UserId, WorkspaceMemberRole Role);
public record UpdateWorkspaceMemberRequest(WorkspaceMemberRole Role);
