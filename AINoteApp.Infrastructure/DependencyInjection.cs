using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Interfaces;
using AINoteApp.Infrastructure.AI;
using AINoteApp.Infrastructure.Identity;
using AINoteApp.Infrastructure.Persistence;
using AINoteApp.Infrastructure.Notebook;
using AINoteApp.Infrastructure.Persistence.Repositories;
using AINoteApp.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AINoteApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(opt =>
        {
            var connectionString = config.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrWhiteSpace(connectionString) &&
                (connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
                 connectionString.Contains("Username=", StringComparison.OrdinalIgnoreCase)))
            {
                opt.UseNpgsql(connectionString);
            }
            else
            {
                opt.UseSqlServer(connectionString);
            }
        });
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<IFolderRepository, FolderRepository>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<INoteTagRepository, NoteTagRepository>();
        services.AddScoped<IWorkspaceMemberRepository, WorkspaceMemberRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<INotebookRepository, NotebookRepository>();
        services.AddScoped<ISourceRepository, SourceRepository>();
        services.AddScoped<ISourceChunkRepository, SourceChunkRepository>();
        services.AddScoped<IChatSessionRepository, ChatSessionRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
        services.AddScoped<ICitationRepository, CitationRepository>();
        services.AddScoped<IEmbeddingRepository, EmbeddingRepository>();
        services.AddScoped<IFlashcardRepository, FlashcardRepository>();
        services.AddScoped<IStudyGuideRepository, StudyGuideRepository>();
        services.AddScoped<IPodcastScriptRepository, PodcastScriptRepository>();
        services.AddScoped<ITimelineRepository, TimelineRepository>();
        services.AddScoped<IAIConversationRepository, AIConversationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddHttpClient<IAiService, GeminiAiService>();
        services.AddHttpClient<IEmbeddingService, GeminiEmbeddingService>();
        services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
        services.AddScoped<IChunkingService, ChunkingService>();
        services.AddScoped<IRagSearchService, RagSearchService>();
        services.AddScoped<IRateLimitService, EfCoreRateLimitService>();
        return services;
    }
}
