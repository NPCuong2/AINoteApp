using AINoteApp.Domain.Enums;

namespace AINoteApp.Application.DTOs;

public record RoleDto(Guid Id, string Name, string? Description, bool IsSystem, DateTime CreatedAt, DateTime? UpdatedAt);
public record PermissionDto(Guid Id, string Name, string Resource, string Action, string? Description, DateTime CreatedAt, DateTime? UpdatedAt);
public record RolePermissionDto(Guid Id, Guid RoleId, Guid PermissionId, DateTime CreatedAt);
public record UserPermissionDto(Guid Id, Guid UserId, Guid PermissionId, bool IsGranted, DateTime CreatedAt);
public record RefreshTokenDto(Guid Id, Guid UserId, DateTime ExpiresAt, DateTime? RevokedAt, bool IsActive, DateTime CreatedAt);

public record NotebookDto(Guid Id, Guid OwnerId, string Title, string? Description, string Language, bool IsShared, DateTime CreatedAt, DateTime? UpdatedAt);
public record SourceDto(
    Guid Id,
    Guid NotebookId,
    string Title,
    SourceType Type,
    SourceProcessingStatus Status,
    string? ExternalUrl,
    string? FileName,
    string? ContentType,
    string? Language,
    string? ErrorMessage,
    long SizeBytes,
    int ChunkCount,
    DateTime? LastIndexedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record SourceChunkDto(Guid Id, Guid SourceId, int Index, string Content, string? Locator, int TokenEstimate);
public record ChatSessionDto(Guid Id, Guid NotebookId, Guid UserId, string Title, DateTime CreatedAt, DateTime? UpdatedAt);
public record ChatMessageDto(Guid Id, Guid ChatSessionId, ChatMessageRole Role, string Content, int MessageIndex, int TokenCount, DateTime CreatedAt);
public record CitationDto(Guid Id, Guid ChatMessageId, Guid SourceId, Guid? SourceChunkId, string SourceTitle, string? Locator, string Quote, double Score);
public record EmbeddingDto(Guid Id, Guid SourceId, Guid SourceChunkId, string Model, int Dimensions, string ContentHash, DateTime CreatedAt);
public record FlashcardDto(Guid Id, Guid NotebookId, Guid? SourceId, string Front, string Back, string? Difficulty, string? Tags, DateTime CreatedAt, DateTime? UpdatedAt);
public record StudyGuideDto(Guid Id, Guid NotebookId, string Title, string Content, string? Format, string? SourceIdsJson, DateTime CreatedAt, DateTime? UpdatedAt);
public record PodcastScriptDto(Guid Id, Guid NotebookId, string Title, string Script, string? VoiceStyle, int EstimatedMinutes, DateTime CreatedAt, DateTime? UpdatedAt);
public record TimelineDto(Guid Id, Guid NotebookId, string Title, string EventsJson, string? SourceIdsJson, DateTime CreatedAt, DateTime? UpdatedAt);
public record AIConversationDto(Guid Id, Guid NotebookId, Guid UserId, AiArtifactType Type, string Prompt, string Response, string? Model, string? CitationsJson, DateTime CreatedAt);

public record UploadSourceResultDto(SourceDto Source, IReadOnlyList<SourceChunkDto> Chunks);
public record SearchResultDto(Guid SourceId, Guid SourceChunkId, string SourceTitle, string? Locator, string Snippet, double Score);
public record RagChatResponseDto(ChatSessionDto Session, ChatMessageDto UserMessage, ChatMessageDto AssistantMessage, IReadOnlyList<CitationDto> Citations);

public record CreateNotebookRequest(string Title, string? Description, string? Language);
public record UpdateNotebookRequest(string Title, string? Description, string? Language, bool IsShared);
public record CreateSourceRequest(Guid NotebookId, string Title, SourceType Type, string? Content, string? ExternalUrl, string? Language);
public record UpdateSourceRequest(string Title, string? ExternalUrl, string? Language);
public record CreateChatSessionRequest(Guid NotebookId, string? Title);
public record ChatRequest(Guid NotebookId, Guid? ChatSessionId, string Question, string? Language);
public record SearchRequest(Guid NotebookId, string Query, string Mode, int? Limit);
public record GenerateArtifactRequest(Guid NotebookId, AiArtifactType Type, string? Focus, string? Language, int? Count);
