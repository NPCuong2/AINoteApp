using AINoteApp.Domain.Entities;

namespace AINoteApp.Application.Interfaces;

public interface INoteTagRepository
{
    Task<IReadOnlyList<NoteTag>> GetByNoteAsync(Guid noteId, CancellationToken ct = default);
    Task<NoteTag?> GetAsync(Guid noteId, Guid tagId, CancellationToken ct = default);
    Task AddAsync(NoteTag noteTag, CancellationToken ct = default);
    Task DeleteAsync(Guid noteId, Guid tagId, CancellationToken ct = default);
}

public interface IWorkspaceMemberRepository
{
    Task<IReadOnlyList<WorkspaceMember>> GetByWorkspaceAsync(Guid workspaceId, CancellationToken ct = default);
    Task<WorkspaceMember?> GetAsync(Guid workspaceId, Guid userId, CancellationToken ct = default);
    Task AddAsync(WorkspaceMember member, CancellationToken ct = default);
    Task UpdateAsync(WorkspaceMember member, CancellationToken ct = default);
    Task DeleteAsync(Guid workspaceId, Guid userId, CancellationToken ct = default);
}
