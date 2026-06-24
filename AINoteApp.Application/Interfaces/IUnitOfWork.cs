using AINoteApp.Domain.Interfaces;

namespace AINoteApp.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    INoteRepository Notes { get; }
    IFolderRepository Folders { get; }
    IRoleRepository Roles { get; }
    IPermissionRepository Permissions { get; }
    IRolePermissionRepository RolePermissions { get; }
    IUserPermissionRepository UserPermissions { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    INotebookRepository Notebooks { get; }
    ISourceRepository Sources { get; }
    ISourceChunkRepository SourceChunks { get; }
    IChatSessionRepository ChatSessions { get; }
    IChatMessageRepository ChatMessages { get; }
    ICitationRepository Citations { get; }
    IEmbeddingRepository Embeddings { get; }
    IFlashcardRepository Flashcards { get; }
    IStudyGuideRepository StudyGuides { get; }
    IPodcastScriptRepository PodcastScripts { get; }
    ITimelineRepository Timelines { get; }
    IAIConversationRepository AIConversations { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
