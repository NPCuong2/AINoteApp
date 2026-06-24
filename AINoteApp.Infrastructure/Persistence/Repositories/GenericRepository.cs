using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    private readonly AppDbContext _db;

    public GenericRepository(AppDbContext db) => _db = db;

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Set<TEntity>().FirstOrDefaultAsync(entity => entity.Id == id && !entity.IsDeleted, ct);

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken ct = default)
        => await _db.Set<TEntity>().Where(entity => !entity.IsDeleted).ToListAsync(ct);

    public Task<TEntity> CreateAsync(TEntity entity, CancellationToken ct = default)
    {
        _db.Set<TEntity>().Add(entity);
        return Task.FromResult(entity);
    }

    public Task UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _db.Set<TEntity>().Update(entity);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct);
        if (entity is null)
        {
            return;
        }

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
    }
}
