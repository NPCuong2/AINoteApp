using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Persistence.Repositories;

public class FolderRepository : IFolderRepository
{
    private readonly AppDbContext _db;
    public FolderRepository(AppDbContext db) => _db = db;

    public async Task<Folder?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Folders.Include(f => f.Children).FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task<IEnumerable<Folder>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await _db.Folders.Where(f => f.UserId == userId).ToListAsync(ct);

    public async Task<Folder> CreateAsync(Folder folder, CancellationToken ct = default)
    {
        _db.Folders.Add(folder);
        return folder;
    }

    public async Task UpdateAsync(Folder folder, CancellationToken ct = default)
    {
        folder.UpdatedAt = DateTime.UtcNow;
        _db.Folders.Update(folder);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var folder = await _db.Folders.FindAsync(new object[] { id }, ct);
        if (folder != null) { folder.IsDeleted = true; folder.DeletedAt = DateTime.UtcNow; }
    }
}