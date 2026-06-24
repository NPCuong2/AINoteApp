using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Persistence.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly AppDbContext _db;
    public NoteRepository(AppDbContext db) => _db = db;

    public async Task<Note?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Notes.Include(n => n.NoteTags).ThenInclude(nt => nt.Tag)
                          .FirstOrDefaultAsync(n => n.Id == id, ct);

    public async Task<IEnumerable<Note>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _db.Notes.Where(n => n.UserId == userId).ToListAsync(ct);

    public async Task<Note> CreateAsync(Note note, CancellationToken ct = default)
    {
        _db.Notes.Add(note);
        return note;
    }

    public async Task UpdateAsync(Note note, CancellationToken ct = default)
    {
        note.UpdatedAt = DateTime.UtcNow;
        _db.Notes.Update(note);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var note = await _db.Notes.FindAsync(new object[] { id }, ct);
        if (note != null) { note.IsDeleted = true; note.DeletedAt = DateTime.UtcNow; }
    }
}