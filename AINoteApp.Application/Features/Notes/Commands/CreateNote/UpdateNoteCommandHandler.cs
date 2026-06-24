using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Commands.UpdateNote;

public class UpdateNoteCommandHandler : IRequestHandler<UpdateNoteCommand, NoteDto>
{
    private readonly IUnitOfWork _uow;
    public UpdateNoteCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<NoteDto> Handle(UpdateNoteCommand req, CancellationToken ct)
    {
        var note = await _uow.Notes.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException("Note", req.Id);
        if (note.UserId != req.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật note này.");

        note.Title = req.Title.Trim();
        note.Content = req.Content;
        note.IsPinned = req.IsPinned;
        note.FolderId = req.FolderId;
        await _uow.Notes.UpdateAsync(note, ct);
        await _uow.SaveChangesAsync(ct);

        return new NoteDto(note.Id, note.Title, note.Content,
            note.IsPinned, note.UserId, note.FolderId,
            note.CreatedAt, note.UpdatedAt);
    }
}
