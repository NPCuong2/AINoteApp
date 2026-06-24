using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Commands.CreateNote;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, NoteDto>
{
    private readonly IUnitOfWork _uow;
    public CreateNoteCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<NoteDto> Handle(CreateNoteCommand req, CancellationToken ct)
    {
        var note = new Note
        {
            Title = req.Title.Trim(),
            Content = req.Content,
            UserId = req.UserId,
            FolderId = req.FolderId,
            IsPinned = req.IsPinned
        };
        await _uow.Notes.CreateAsync(note, ct);
        await _uow.SaveChangesAsync(ct);
        return new NoteDto(note.Id, note.Title, note.Content,
            note.IsPinned, note.UserId, note.FolderId,
            note.CreatedAt, note.UpdatedAt);
    }
}
