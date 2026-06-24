using MediatR;

namespace AINoteApp.Application.Features.Notes.Commands.DeleteNote;

public record DeleteNoteCommand(Guid Id, Guid UserId) : IRequest;
