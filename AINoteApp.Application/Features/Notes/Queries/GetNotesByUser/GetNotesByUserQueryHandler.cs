using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Queries.GetNotesByUser;

public class GetNotesByUserQueryHandler : IRequestHandler<GetNotesByUserQuery, IEnumerable<NoteDto>>
{
    private readonly IUnitOfWork _uow;
    public GetNotesByUserQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<NoteDto>> Handle(GetNotesByUserQuery req, CancellationToken ct)
    {
        var notes = await _uow.Notes.GetByUserIdAsync(req.UserId, ct);
        return notes.Select(n => new NoteDto(n.Id, n.Title, n.Content,
            n.IsPinned, n.UserId, n.FolderId, n.CreatedAt, n.UpdatedAt));
    }
}
