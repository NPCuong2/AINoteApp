using AINoteApp.Domain.Entities;

namespace AINoteApp.Domain.Interfaces;

public interface IFolderRepository
{
    Task<Folder?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Folder>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Folder> CreateAsync(Folder folder, CancellationToken ct = default);
    Task UpdateAsync(Folder folder, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}