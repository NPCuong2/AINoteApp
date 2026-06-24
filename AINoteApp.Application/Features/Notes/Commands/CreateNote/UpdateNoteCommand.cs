using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Commands.UpdateNote;

public record UpdateNoteCommand(
    Guid Id, string Title, string Content,
    bool IsPinned, Guid? FolderId, Guid UserId
) : IRequest<NoteDto>;
