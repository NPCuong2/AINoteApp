using System.ComponentModel.DataAnnotations.Schema;
using AINoteApp.Domain.Common;
using AINoteApp.Domain.Enums;

namespace AINoteApp.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class Permission : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
}

public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public class UserPermission : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PermissionId { get; set; }
    public bool IsGranted { get; set; } = true;
    public User User { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? CreatedByIp { get; set; }
    public string? RevokedByIp { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public User User { get; set; } = null!;

    [NotMapped]
    public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;
}

public class Notebook : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Language { get; set; } = "vi";
    public bool IsShared { get; set; }
    public User Owner { get; set; } = null!;
    public ICollection<Source> Sources { get; set; } = new List<Source>();
    public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
    public ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
    public ICollection<StudyGuide> StudyGuides { get; set; } = new List<StudyGuide>();
    public ICollection<PodcastScript> PodcastScripts { get; set; } = new List<PodcastScript>();
    public ICollection<Timeline> Timelines { get; set; } = new List<Timeline>();
    public ICollection<AIConversation> AIConversations { get; set; } = new List<AIConversation>();
}

public class Source : BaseEntity
{
    public Guid NotebookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public SourceType Type { get; set; }
    public SourceProcessingStatus Status { get; set; } = SourceProcessingStatus.Pending;
    public string? Content { get; set; }
    public string? ExternalUrl { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public string? StoragePath { get; set; }
    public string? Language { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SourceHash { get; set; }
    public long SizeBytes { get; set; }
    public int ChunkCount { get; set; }
    public DateTime? LastIndexedAt { get; set; }
    public Notebook Notebook { get; set; } = null!;
    public ICollection<SourceChunk> Chunks { get; set; } = new List<SourceChunk>();
    public ICollection<Embedding> Embeddings { get; set; } = new List<Embedding>();
}

public class SourceChunk : BaseEntity
{
    public Guid SourceId { get; set; }
    public int Index { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Locator { get; set; }
    public int TokenEstimate { get; set; }
    public Source Source { get; set; } = null!;
    public Embedding? Embedding { get; set; }
}

public class ChatSession : BaseEntity
{
    public Guid NotebookId { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Notebook Notebook { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

public class ChatMessage : BaseEntity
{
    public Guid ChatSessionId { get; set; }
    public ChatMessageRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public int MessageIndex { get; set; }
    public int TokenCount { get; set; }
    public ChatSession ChatSession { get; set; } = null!;
    public ICollection<Citation> Citations { get; set; } = new List<Citation>();
}

public class Citation : BaseEntity
{
    public Guid ChatMessageId { get; set; }
    public Guid SourceId { get; set; }
    public Guid? SourceChunkId { get; set; }
    public string SourceTitle { get; set; } = string.Empty;
    public string? Locator { get; set; }
    public string Quote { get; set; } = string.Empty;
    public double Score { get; set; }
    public ChatMessage ChatMessage { get; set; } = null!;
    public Source Source { get; set; } = null!;
    public SourceChunk? SourceChunk { get; set; }
}

public class Embedding : BaseEntity
{
    public Guid SourceId { get; set; }
    public Guid SourceChunkId { get; set; }
    public string Model { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string VectorJson { get; set; } = "[]";
    public int Dimensions { get; set; }
    public string ContentHash { get; set; } = string.Empty;
    public Source Source { get; set; } = null!;
    public SourceChunk SourceChunk { get; set; } = null!;
}

public class Flashcard : BaseEntity
{
    public Guid NotebookId { get; set; }
    public Guid? SourceId { get; set; }
    public string Front { get; set; } = string.Empty;
    public string Back { get; set; } = string.Empty;
    public string? Difficulty { get; set; }
    public string? Tags { get; set; }
    public Notebook Notebook { get; set; } = null!;
    public Source? Source { get; set; }
}

public class StudyGuide : BaseEntity
{
    public Guid NotebookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Format { get; set; }
    public string? SourceIdsJson { get; set; }
    public Notebook Notebook { get; set; } = null!;
}

public class PodcastScript : BaseEntity
{
    public Guid NotebookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Script { get; set; } = string.Empty;
    public string? VoiceStyle { get; set; }
    public int EstimatedMinutes { get; set; }
    public Notebook Notebook { get; set; } = null!;
}

public class Timeline : BaseEntity
{
    public Guid NotebookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EventsJson { get; set; } = "[]";
    public string? SourceIdsJson { get; set; }
    public Notebook Notebook { get; set; } = null!;
}

public class AIConversation : BaseEntity
{
    public Guid NotebookId { get; set; }
    public Guid UserId { get; set; }
    public AiArtifactType Type { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public string? Model { get; set; }
    public string? CitationsJson { get; set; }
    public Notebook Notebook { get; set; } = null!;
    public User User { get; set; } = null!;
}
