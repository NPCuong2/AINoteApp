using AINoteApp.Domain.Entities;

namespace AINoteApp.Application.Interfaces;

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<Role?> GetByNameAsync(string name, CancellationToken ct = default);
}

public interface IPermissionRepository : IGenericRepository<Permission>
{
    Task<Permission?> GetByNameAsync(string name, CancellationToken ct = default);
}

public interface IRolePermissionRepository : IGenericRepository<RolePermission>
{
}

public interface IUserPermissionRepository : IGenericRepository<UserPermission>
{
}

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);
}

public interface INotebookRepository : IGenericRepository<Notebook>
{
    Task<IReadOnlyList<Notebook>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default);
}

public interface ISourceRepository : IGenericRepository<Source>
{
    Task<IReadOnlyList<Source>> ListByNotebookAsync(Guid notebookId, CancellationToken ct = default);
}

public interface ISourceChunkRepository : IGenericRepository<SourceChunk>
{
    Task<IReadOnlyList<SourceChunk>> ListBySourceAsync(Guid sourceId, CancellationToken ct = default);
}

public interface IChatSessionRepository : IGenericRepository<ChatSession>
{
}

public interface IChatMessageRepository : IGenericRepository<ChatMessage>
{
}

public interface ICitationRepository : IGenericRepository<Citation>
{
}

public interface IEmbeddingRepository : IGenericRepository<Embedding>
{
}

public interface IFlashcardRepository : IGenericRepository<Flashcard>
{
}

public interface IStudyGuideRepository : IGenericRepository<StudyGuide>
{
}

public interface IPodcastScriptRepository : IGenericRepository<PodcastScript>
{
}

public interface ITimelineRepository : IGenericRepository<Timeline>
{
}

public interface IAIConversationRepository : IGenericRepository<AIConversation>
{
}
