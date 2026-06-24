using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Queries.GetNotesByUser;

public record GetNotesByUserQuery(Guid UserId) : IRequest<IEnumerable<NoteDto>>;
