using AINoteApp.Application.DTOs;
using AINoteApp.Domain.Entities;

namespace AINoteApp.Application.Features.NotebookLm;

internal static class NotebookMappings
{
    public static RoleDto ToDto(this Role x) => new(x.Id, x.Name, x.Description, x.IsSystem, x.CreatedAt, x.UpdatedAt);
    public static PermissionDto ToDto(this Permission x) => new(x.Id, x.Name, x.Resource, x.Action, x.Description, x.CreatedAt, x.UpdatedAt);
    public static RolePermissionDto ToDto(this RolePermission x) => new(x.Id, x.RoleId, x.PermissionId, x.CreatedAt);
    public static UserPermissionDto ToDto(this UserPermission x) => new(x.Id, x.UserId, x.PermissionId, x.IsGranted, x.CreatedAt);
    public static RefreshTokenDto ToDto(this RefreshToken x) => new(x.Id, x.UserId, x.ExpiresAt, x.RevokedAt, x.IsActive, x.CreatedAt);
    public static NotebookDto ToDto(this Notebook x) => new(x.Id, x.OwnerId, x.Title, x.Description, x.Language, x.IsShared, x.CreatedAt, x.UpdatedAt);
    public static SourceDto ToDto(this Source x) => new(x.Id, x.NotebookId, x.Title, x.Type, x.Status, x.ExternalUrl, x.FileName, x.ContentType, x.Language, x.ErrorMessage, x.SizeBytes, x.ChunkCount, x.LastIndexedAt, x.CreatedAt, x.UpdatedAt);
    public static SourceChunkDto ToDto(this SourceChunk x) => new(x.Id, x.SourceId, x.Index, x.Content, x.Locator, x.TokenEstimate);
    public static ChatSessionDto ToDto(this ChatSession x) => new(x.Id, x.NotebookId, x.UserId, x.Title, x.CreatedAt, x.UpdatedAt);
    public static ChatMessageDto ToDto(this ChatMessage x) => new(x.Id, x.ChatSessionId, x.Role, x.Content, x.MessageIndex, x.TokenCount, x.CreatedAt);
    public static CitationDto ToDto(this Citation x) => new(x.Id, x.ChatMessageId, x.SourceId, x.SourceChunkId, x.SourceTitle, x.Locator, x.Quote, x.Score);
    public static EmbeddingDto ToDto(this Embedding x) => new(x.Id, x.SourceId, x.SourceChunkId, x.Model, x.Dimensions, x.ContentHash, x.CreatedAt);
    public static FlashcardDto ToDto(this Flashcard x) => new(x.Id, x.NotebookId, x.SourceId, x.Front, x.Back, x.Difficulty, x.Tags, x.CreatedAt, x.UpdatedAt);
    public static StudyGuideDto ToDto(this StudyGuide x) => new(x.Id, x.NotebookId, x.Title, x.Content, x.Format, x.SourceIdsJson, x.CreatedAt, x.UpdatedAt);
    public static PodcastScriptDto ToDto(this PodcastScript x) => new(x.Id, x.NotebookId, x.Title, x.Script, x.VoiceStyle, x.EstimatedMinutes, x.CreatedAt, x.UpdatedAt);
    public static TimelineDto ToDto(this Timeline x) => new(x.Id, x.NotebookId, x.Title, x.EventsJson, x.SourceIdsJson, x.CreatedAt, x.UpdatedAt);
    public static AIConversationDto ToDto(this AIConversation x) => new(x.Id, x.NotebookId, x.UserId, x.Type, x.Prompt, x.Response, x.Model, x.CitationsJson, x.CreatedAt);
}
