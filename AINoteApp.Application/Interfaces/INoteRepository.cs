using AINoteApp.Domain.Entities;

namespace AINoteApp.Domain.Interfaces;

public interface INoteRepository
{
    Task<Note?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Note>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Note> CreateAsync(Note note, CancellationToken ct = default);
    Task UpdateAsync(Note note, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}