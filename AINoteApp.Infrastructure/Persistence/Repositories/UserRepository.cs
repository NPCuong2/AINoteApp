using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Interfaces;
using AINoteApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Users.Include(u => u.AssignedRole).FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken ct)
        => await _db.Users.IgnoreQueryFilters().Include(u => u.AssignedRole).FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        => await _db.Users.Include(u => u.AssignedRole).FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct)
        => await _db.Users.AsNoTracking().Include(u => u.AssignedRole).ToListAsync(ct);

    public async Task<IEnumerable<User>> GetAllIncludingDeletedAsync(CancellationToken ct)
        => await _db.Users.IgnoreQueryFilters().AsNoTracking().Include(u => u.AssignedRole).ToListAsync(ct);

    public async Task<User> CreateAsync(User user, CancellationToken ct)
    {
        await _db.Users.AddAsync(user, ct);
        return user;
    }

    public Task UpdateAsync(User user, CancellationToken ct)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _db.Users.Update(user);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var user = await GetByIdAsync(id, ct);
        if (user != null) { user.IsDeleted = true; user.DeletedAt = DateTime.UtcNow; }
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct)
        => await _db.Users.AnyAsync(u => u.Email == email, ct);
}
