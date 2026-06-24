using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Persistence.Repositories;

public class NoteTagRepository : INoteTagRepository
{
    private readonly AppDbContext _db;

    public NoteTagRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<NoteTag>> GetByNoteAsync(Guid noteId, CancellationToken ct = default)
        => await _db.NoteTags.Where(x => x.NoteId == noteId).ToListAsync(ct);

    public async Task<NoteTag?> GetAsync(Guid noteId, Guid tagId, CancellationToken ct = default)
        => await _db.NoteTags.FirstOrDefaultAsync(x => x.NoteId == noteId && x.TagId == tagId, ct);

    public Task AddAsync(NoteTag noteTag, CancellationToken ct = default)
    {
        _db.NoteTags.Add(noteTag);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid noteId, Guid tagId, CancellationToken ct = default)
    {
        var entity = await GetAsync(noteId, tagId, ct);
        if (entity is not null)
        {
            _db.NoteTags.Remove(entity);
        }
    }
}

public class WorkspaceMemberRepository : IWorkspaceMemberRepository
{
    private readonly AppDbContext _db;

    public WorkspaceMemberRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<WorkspaceMember>> GetByWorkspaceAsync(Guid workspaceId, CancellationToken ct = default)
        => await _db.WorkspaceMembers.Where(x => x.WorkspaceId == workspaceId).ToListAsync(ct);

    public async Task<WorkspaceMember?> GetAsync(Guid workspaceId, Guid userId, CancellationToken ct = default)
        => await _db.WorkspaceMembers.FirstOrDefaultAsync(x => x.WorkspaceId == workspaceId && x.UserId == userId, ct);

    public Task AddAsync(WorkspaceMember member, CancellationToken ct = default)
    {
        _db.WorkspaceMembers.Add(member);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(WorkspaceMember member, CancellationToken ct = default)
    {
        _db.WorkspaceMembers.Update(member);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid workspaceId, Guid userId, CancellationToken ct = default)
    {
        var entity = await GetAsync(workspaceId, userId, ct);
        if (entity is not null)
        {
            _db.WorkspaceMembers.Remove(entity);
        }
    }
}
