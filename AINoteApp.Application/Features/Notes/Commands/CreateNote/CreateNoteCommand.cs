using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Commands.CreateNote;

public record CreateNoteCommand(
    string Title, string Content,
    Guid UserId, Guid? FolderId, bool IsPinned = false
) : IRequest<NoteDto>;
