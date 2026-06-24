using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Interfaces;
using AINoteApp.Infrastructure.Persistence.Repositories;

namespace AINoteApp.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public IUserRepository Users { get; }
    public INoteRepository Notes { get; }
    public IFolderRepository Folders { get; }
    public IRoleRepository Roles { get; }
    public IPermissionRepository Permissions { get; }
    public IRolePermissionRepository RolePermissions { get; }
    public IUserPermissionRepository UserPermissions { get; }
    public IRefreshTokenRepository RefreshTokens { get; }
    public INotebookRepository Notebooks { get; }
    public ISourceRepository Sources { get; }
    public ISourceChunkRepository SourceChunks { get; }
    public IChatSessionRepository ChatSessions { get; }
    public IChatMessageRepository ChatMessages { get; }
    public ICitationRepository Citations { get; }
    public IEmbeddingRepository Embeddings { get; }
    public IFlashcardRepository Flashcards { get; }
    public IStudyGuideRepository StudyGuides { get; }
    public IPodcastScriptRepository PodcastScripts { get; }
    public ITimelineRepository Timelines { get; }
    public IAIConversationRepository AIConversations { get; }

    public UnitOfWork(AppDbContext db, IUserRepository users,
        INoteRepository notes, IFolderRepository folders,
        IRoleRepository roles, IPermissionRepository permissions,
        IRolePermissionRepository rolePermissions, IUserPermissionRepository userPermissions,
        IRefreshTokenRepository refreshTokens, INotebookRepository notebooks,
        ISourceRepository sources, ISourceChunkRepository sourceChunks,
        IChatSessionRepository chatSessions,
        IChatMessageRepository chatMessages, ICitationRepository citations,
        IEmbeddingRepository embeddings, IFlashcardRepository flashcards,
        IStudyGuideRepository studyGuides, IPodcastScriptRepository podcastScripts,
        ITimelineRepository timelines, IAIConversationRepository aiConversations)
    {
        _db = db;
        Users = users;
        Notes = notes;
        Folders = folders;
        Roles = roles;
        Permissions = permissions;
        RolePermissions = rolePermissions;
        UserPermissions = userPermissions;
        RefreshTokens = refreshTokens;
        Notebooks = notebooks;
        Sources = sources;
        SourceChunks = sourceChunks;
        ChatSessions = chatSessions;
        ChatMessages = chatMessages;
        Citations = citations;
        Embeddings = embeddings;
        Flashcards = flashcards;
        StudyGuides = studyGuides;
        PodcastScripts = podcastScripts;
        Timelines = timelines;
        AIConversations = aiConversations;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _db.SaveChangesAsync(ct);

    public void Dispose() => _db.Dispose();
}
