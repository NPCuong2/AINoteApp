using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Notes.Commands.DeleteNote;

public class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand>
{
    private readonly IUnitOfWork _uow;
    public DeleteNoteCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(DeleteNoteCommand req, CancellationToken ct)
    {
        var note = await _uow.Notes.GetByIdAsync(req.Id, ct)
            ?? throw new NotFoundException("Note", req.Id);
        if (note.UserId != req.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền xóa note này.");

        await _uow.Notes.DeleteAsync(req.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}
