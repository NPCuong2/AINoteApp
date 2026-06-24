using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NotebookEntity = AINoteApp.Domain.Entities.Notebook;

namespace AINoteApp.Infrastructure.Persistence.Repositories;

public class RoleRepository : GenericRepository<Role>, IRoleRepository
{
    private readonly AppDbContext _db;
    public RoleRepository(AppDbContext db) : base(db) => _db = db;
    public Task<Role?> GetByNameAsync(string name, CancellationToken ct = default)
        => _db.Roles.FirstOrDefaultAsync(x => x.Name == name, ct);
}

public class PermissionRepository : GenericRepository<Permission>, IPermissionRepository
{
    private readonly AppDbContext _db;
    public PermissionRepository(AppDbContext db) : base(db) => _db = db;
    public Task<Permission?> GetByNameAsync(string name, CancellationToken ct = default)
        => _db.Permissions.FirstOrDefaultAsync(x => x.Name == name, ct);
}

public class RolePermissionRepository : GenericRepository<RolePermission>, IRolePermissionRepository
{
    public RolePermissionRepository(AppDbContext db) : base(db) { }
}

public class UserPermissionRepository : GenericRepository<UserPermission>, IUserPermissionRepository
{
    public UserPermissionRepository(AppDbContext db) : base(db) { }
}

public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
{
    private readonly AppDbContext _db;
    public RefreshTokenRepository(AppDbContext db) : base(db) => _db = db;
    public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default)
        => _db.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);
}

public class NotebookRepository : GenericRepository<NotebookEntity>, INotebookRepository
{
    private readonly AppDbContext _db;
    public NotebookRepository(AppDbContext db) : base(db) => _db = db;
    public async Task<IReadOnlyList<NotebookEntity>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default)
        => await _db.Notebooks.Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt).ToListAsync(ct);
}

public class SourceRepository : GenericRepository<Source>, ISourceRepository
{
    private readonly AppDbContext _db;
    public SourceRepository(AppDbContext db) : base(db) => _db = db;
    public async Task<IReadOnlyList<Source>> ListByNotebookAsync(Guid notebookId, CancellationToken ct = default)
        => await _db.Sources.Where(x => x.NotebookId == notebookId).OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt).ToListAsync(ct);
}

public class SourceChunkRepository : GenericRepository<SourceChunk>, ISourceChunkRepository
{
    private readonly AppDbContext _db;
    public SourceChunkRepository(AppDbContext db) : base(db) => _db = db;
    public async Task<IReadOnlyList<SourceChunk>> ListBySourceAsync(Guid sourceId, CancellationToken ct = default)
        => await _db.SourceChunks.Where(x => x.SourceId == sourceId).OrderBy(x => x.Index).ToListAsync(ct);
}

public class ChatSessionRepository : GenericRepository<ChatSession>, IChatSessionRepository
{
    public ChatSessionRepository(AppDbContext db) : base(db) { }
}

public class ChatMessageRepository : GenericRepository<ChatMessage>, IChatMessageRepository
{
    public ChatMessageRepository(AppDbContext db) : base(db) { }
}

public class CitationRepository : GenericRepository<Citation>, ICitationRepository
{
    public CitationRepository(AppDbContext db) : base(db) { }
}

public class EmbeddingRepository : GenericRepository<Embedding>, IEmbeddingRepository
{
    public EmbeddingRepository(AppDbContext db) : base(db) { }
}

public class FlashcardRepository : GenericRepository<Flashcard>, IFlashcardRepository
{
    public FlashcardRepository(AppDbContext db) : base(db) { }
}

public class StudyGuideRepository : GenericRepository<StudyGuide>, IStudyGuideRepository
{
    public StudyGuideRepository(AppDbContext db) : base(db) { }
}

public class PodcastScriptRepository : GenericRepository<PodcastScript>, IPodcastScriptRepository
{
    public PodcastScriptRepository(AppDbContext db) : base(db) { }
}

public class TimelineRepository : GenericRepository<Timeline>, ITimelineRepository
{
    public TimelineRepository(AppDbContext db) : base(db) { }
}

public class AIConversationRepository : GenericRepository<AIConversation>, IAIConversationRepository
{
    public AIConversationRepository(AppDbContext db) : base(db) { }
}
