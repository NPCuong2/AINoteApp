using AINoteApp.Application.Features.Notes.Commands.CreateNote;
using AINoteApp.Application.Features.Notes.Commands.DeleteNote;
using AINoteApp.Application.Features.Notes.Commands.UpdateNote;
using AINoteApp.Application.Features.Notes.Queries.GetNotesByUser;
using AINoteApp.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public NotesController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotes(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetNotesByUserQuery(_currentUser.UserId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNoteRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateNoteCommand(req.Title, req.Content, _currentUser.UserId, req.FolderId, req.IsPinned), ct);
        return CreatedAtAction(nameof(GetMyNotes), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateNoteRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new UpdateNoteCommand(id, req.Title, req.Content, req.IsPinned, req.FolderId, _currentUser.UserId), ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteNoteCommand(id, _currentUser.UserId), ct);
        return NoContent();
    }
}

public record CreateNoteRequest(string Title, string Content, Guid? FolderId, bool IsPinned = false);
public record UpdateNoteRequest(string Title, string Content, bool IsPinned, Guid? FolderId);
