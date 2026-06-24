using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AINoteApp.Application.Features.NotebookLm;

public record GetNotebooksQuery(Guid OwnerId) : IRequest<IReadOnlyList<NotebookDto>>;
public record GetNotebookQuery(Guid Id, Guid OwnerId) : IRequest<NotebookDto>;
public record CreateNotebookCommand(Guid OwnerId, string Title, string? Description, string? Language) : IRequest<NotebookDto>;
public record UpdateNotebookCommand(Guid Id, Guid OwnerId, string Title, string? Description, string? Language, bool IsShared) : IRequest<NotebookDto>;
public record DeleteNotebookCommand(Guid Id, Guid OwnerId) : IRequest;

public record GetSourcesQuery(Guid NotebookId, Guid UserId) : IRequest<IReadOnlyList<SourceDto>>;
public record GetSourceQuery(Guid Id, Guid UserId) : IRequest<SourceDto>;
public record CreateSourceCommand(Guid UserId, Guid NotebookId, string Title, SourceType Type, string? Content, string? ExternalUrl, string? Language) : IRequest<UploadSourceResultDto>;
public record UploadSourceCommand(Guid UserId, Guid NotebookId, Stream Stream, string FileName, string? ContentType, long SizeBytes, SourceType Type, string? Language) : IRequest<UploadSourceResultDto>;
public record UpdateSourceCommand(Guid Id, Guid UserId, string Title, string? ExternalUrl, string? Language) : IRequest<SourceDto>;
public record DeleteSourceCommand(Guid Id, Guid UserId) : IRequest;

public record GetChatSessionsQuery(Guid NotebookId, Guid UserId) : IRequest<IReadOnlyList<ChatSessionDto>>;
public record GetChatSessionQuery(Guid Id, Guid UserId) : IRequest<ChatSessionDto>;
public record CreateChatSessionCommand(Guid UserId, Guid NotebookId, string? Title) : IRequest<ChatSessionDto>;
public record UpdateChatSessionCommand(Guid Id, Guid UserId, string Title) : IRequest<ChatSessionDto>;
public record DeleteChatSessionCommand(Guid Id, Guid UserId) : IRequest;

public record GetChatMessagesQuery(Guid ChatSessionId, Guid UserId) : IRequest<IReadOnlyList<ChatMessageDto>>;
public record GetChatMessageQuery(Guid Id, Guid UserId) : IRequest<ChatMessageDto>;
public record CreateChatMessageCommand(Guid UserId, Guid ChatSessionId, ChatMessageRole Role, string Content) : IRequest<ChatMessageDto>;
public record UpdateChatMessageCommand(Guid Id, Guid UserId, string Content) : IRequest<ChatMessageDto>;
public record DeleteChatMessageCommand(Guid Id, Guid UserId) : IRequest;

public record SearchNotebookQuery(Guid UserId, Guid NotebookId, string Query, string Mode, int Limit) : IRequest<IReadOnlyList<SearchResultDto>>;
public record AskNotebookCommand(Guid UserId, Guid NotebookId, Guid? ChatSessionId, string Question, string? Language) : IRequest<RagChatResponseDto>;
public record GenerateAiArtifactCommand(Guid UserId, Guid NotebookId, AiArtifactType Type, string? Focus, string? Language, int? Count) : IRequest<AIConversationDto>;

public class NotebookHandlers :
    IRequestHandler<GetNotebooksQuery, IReadOnlyList<NotebookDto>>,
    IRequestHandler<GetNotebookQuery, NotebookDto>,
    IRequestHandler<CreateNotebookCommand, NotebookDto>,
    IRequestHandler<UpdateNotebookCommand, NotebookDto>,
    IRequestHandler<DeleteNotebookCommand>
{
    private readonly INotebookRepository _repo;
    private readonly IUnitOfWork _uow;

    public NotebookHandlers(INotebookRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<NotebookDto>> Handle(GetNotebooksQuery request, CancellationToken ct)
        => (await _repo.ListByOwnerAsync(request.OwnerId, ct)).Select(x => x.ToDto()).ToList();

    public async Task<NotebookDto> Handle(GetNotebookQuery request, CancellationToken ct)
    {
        var notebook = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Notebook", request.Id);
        EnsureOwner(notebook, request.OwnerId);
        return notebook.ToDto();
    }

    public async Task<NotebookDto> Handle(CreateNotebookCommand request, CancellationToken ct)
    {
        var entity = new Notebook
        {
            OwnerId = request.OwnerId,
            Title = request.Title.Trim(),
            Description = request.Description,
            Language = string.IsNullOrWhiteSpace(request.Language) ? "vi" : request.Language.Trim()
        };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<NotebookDto> Handle(UpdateNotebookCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Notebook", request.Id);
        EnsureOwner(entity, request.OwnerId);
        entity.Title = request.Title.Trim();
        entity.Description = request.Description;
        entity.Language = string.IsNullOrWhiteSpace(request.Language) ? entity.Language : request.Language.Trim();
        entity.IsShared = request.IsShared;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteNotebookCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Notebook", request.Id);
        EnsureOwner(entity, request.OwnerId);
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static void EnsureOwner(Notebook notebook, Guid userId)
    {
        if (notebook.OwnerId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập notebook này.");
    }
}

public class SourceHandlers :
    IRequestHandler<GetSourcesQuery, IReadOnlyList<SourceDto>>,
    IRequestHandler<GetSourceQuery, SourceDto>,
    IRequestHandler<CreateSourceCommand, UploadSourceResultDto>,
    IRequestHandler<UploadSourceCommand, UploadSourceResultDto>,
    IRequestHandler<UpdateSourceCommand, SourceDto>,
    IRequestHandler<DeleteSourceCommand>
{
    private readonly IUnitOfWork _uow;
    private readonly IDocumentIngestionService _ingestion;
    private readonly IChunkingService _chunking;
    private readonly IEmbeddingService _embedding;

    public SourceHandlers(IUnitOfWork uow, IDocumentIngestionService ingestion, IChunkingService chunking, IEmbeddingService embedding)
    {
        _uow = uow;
        _ingestion = ingestion;
        _chunking = chunking;
        _embedding = embedding;
    }

    public async Task<IReadOnlyList<SourceDto>> Handle(GetSourcesQuery request, CancellationToken ct)
    {
        await EnsureNotebookOwner(request.NotebookId, request.UserId, ct);
        return (await _uow.Sources.ListByNotebookAsync(request.NotebookId, ct)).Select(x => x.ToDto()).ToList();
    }

    public async Task<SourceDto> Handle(GetSourceQuery request, CancellationToken ct)
    {
        var entity = await _uow.Sources.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Source", request.Id);
        await EnsureNotebookOwner(entity.NotebookId, request.UserId, ct);
        return entity.ToDto();
    }

    public async Task<UploadSourceResultDto> Handle(CreateSourceCommand request, CancellationToken ct)
    {
        await EnsureNotebookOwner(request.NotebookId, request.UserId, ct);
        var content = await BuildContentAsync(request.Type, request.Content, request.ExternalUrl, ct);
        return await PersistIndexedSourceAsync(request.NotebookId, request.Title, request.Type, content, request.ExternalUrl, null, null, Encoding.UTF8.GetByteCount(content), request.Language, ct);
    }

    public async Task<UploadSourceResultDto> Handle(UploadSourceCommand request, CancellationToken ct)
    {
        await EnsureNotebookOwner(request.NotebookId, request.UserId, ct);
        var content = await _ingestion.ExtractTextAsync(request.Stream, request.FileName, request.ContentType, request.Type, ct);
        return await PersistIndexedSourceAsync(request.NotebookId, request.FileName, request.Type, content, null, request.FileName, request.ContentType, request.SizeBytes, request.Language, ct);
    }

    public async Task<SourceDto> Handle(UpdateSourceCommand request, CancellationToken ct)
    {
        var entity = await _uow.Sources.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Source", request.Id);
        await EnsureNotebookOwner(entity.NotebookId, request.UserId, ct);
        entity.Title = request.Title.Trim();
        entity.ExternalUrl = request.ExternalUrl;
        entity.Language = request.Language;
        await _uow.Sources.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteSourceCommand request, CancellationToken ct)
    {
        var entity = await _uow.Sources.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Source", request.Id);
        await EnsureNotebookOwner(entity.NotebookId, request.UserId, ct);
        await _uow.Sources.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private async Task<string> BuildContentAsync(SourceType type, string? content, string? externalUrl, CancellationToken ct)
    {
        if (type == SourceType.Url)
            return await _ingestion.ExtractUrlAsync(externalUrl ?? throw new ValidationException("ExternalUrl is required for URL sources."), ct);
        if (type == SourceType.YouTubeTranscript)
            return await _ingestion.ExtractYouTubeTranscriptAsync(content ?? externalUrl ?? throw new ValidationException("Transcript text or URL is required."), ct);

        return content ?? string.Empty;
    }

    private async Task<UploadSourceResultDto> PersistIndexedSourceAsync(
        Guid notebookId,
        string title,
        SourceType type,
        string content,
        string? externalUrl,
        string? fileName,
        string? contentType,
        long sizeBytes,
        string? language,
        CancellationToken ct)
    {
        var source = new Source
        {
            NotebookId = notebookId,
            Title = title.Trim(),
            Type = type,
            Status = SourceProcessingStatus.Processing,
            Content = content,
            ExternalUrl = externalUrl,
            FileName = fileName,
            ContentType = contentType,
            Language = language,
            SizeBytes = sizeBytes,
            SourceHash = Hash(content)
        };
        await _uow.Sources.CreateAsync(source, ct);

        var chunks = _chunking.Chunk(source.Id, content);
        foreach (var chunk in chunks)
        {
            await _uow.SourceChunks.CreateAsync(chunk, ct);
            var vector = await _embedding.EmbedAsync(chunk.Content, ct);
            await _uow.Embeddings.CreateAsync(new Embedding
            {
                SourceId = source.Id,
                SourceChunkId = chunk.Id,
                Model = _embedding.Model,
                Text = chunk.Content,
                VectorJson = JsonSerializer.Serialize(vector),
                Dimensions = vector.Length,
                ContentHash = Hash(chunk.Content)
            }, ct);
        }

        source.ChunkCount = chunks.Count;
        source.Status = SourceProcessingStatus.Ready;
        source.LastIndexedAt = DateTime.UtcNow;
        await _uow.SaveChangesAsync(ct);
        return new UploadSourceResultDto(source.ToDto(), chunks.Select(x => x.ToDto()).ToList());
    }

    private async Task EnsureNotebookOwner(Guid notebookId, Guid userId, CancellationToken ct)
    {
        var notebook = await _uow.Notebooks.GetByIdAsync(notebookId, ct) ?? throw new NotFoundException("Notebook", notebookId);
        if (notebook.OwnerId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập notebook này.");
    }

    private static string Hash(string content)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
}

public class ChatHandlers :
    IRequestHandler<GetChatSessionsQuery, IReadOnlyList<ChatSessionDto>>,
    IRequestHandler<GetChatSessionQuery, ChatSessionDto>,
    IRequestHandler<CreateChatSessionCommand, ChatSessionDto>,
    IRequestHandler<UpdateChatSessionCommand, ChatSessionDto>,
    IRequestHandler<DeleteChatSessionCommand>,
    IRequestHandler<GetChatMessagesQuery, IReadOnlyList<ChatMessageDto>>,
    IRequestHandler<GetChatMessageQuery, ChatMessageDto>,
    IRequestHandler<CreateChatMessageCommand, ChatMessageDto>,
    IRequestHandler<UpdateChatMessageCommand, ChatMessageDto>,
    IRequestHandler<DeleteChatMessageCommand>,
    IRequestHandler<AskNotebookCommand, RagChatResponseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IRagSearchService _search;
    private readonly IAiService _ai;

    public ChatHandlers(IUnitOfWork uow, IRagSearchService search, IAiService ai)
    {
        _uow = uow;
        _search = search;
        _ai = ai;
    }

    public async Task<IReadOnlyList<ChatSessionDto>> Handle(GetChatSessionsQuery request, CancellationToken ct)
    {
        await EnsureNotebookOwner(request.NotebookId, request.UserId, ct);
        return (await _uow.ChatSessions.ListAsync(ct)).Where(x => x.NotebookId == request.NotebookId && x.UserId == request.UserId).Select(x => x.ToDto()).ToList();
    }

    public async Task<ChatSessionDto> Handle(GetChatSessionQuery request, CancellationToken ct)
    {
        var entity = await _uow.ChatSessions.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("ChatSession", request.Id);
        await EnsureNotebookOwner(entity.NotebookId, request.UserId, ct);
        return entity.ToDto();
    }

    public async Task<ChatSessionDto> Handle(CreateChatSessionCommand request, CancellationToken ct)
    {
        await EnsureNotebookOwner(request.NotebookId, request.UserId, ct);
        var entity = new ChatSession { NotebookId = request.NotebookId, UserId = request.UserId, Title = string.IsNullOrWhiteSpace(request.Title) ? "New chat" : request.Title.Trim() };
        await _uow.ChatSessions.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<ChatSessionDto> Handle(UpdateChatSessionCommand request, CancellationToken ct)
    {
        var entity = await _uow.ChatSessions.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("ChatSession", request.Id);
        await EnsureNotebookOwner(entity.NotebookId, request.UserId, ct);
        entity.Title = request.Title.Trim();
        await _uow.ChatSessions.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteChatSessionCommand request, CancellationToken ct)
    {
        var entity = await _uow.ChatSessions.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("ChatSession", request.Id);
        await EnsureNotebookOwner(entity.NotebookId, request.UserId, ct);
        await _uow.ChatSessions.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ChatMessageDto>> Handle(GetChatMessagesQuery request, CancellationToken ct)
    {
        var session = await _uow.ChatSessions.GetByIdAsync(request.ChatSessionId, ct) ?? throw new NotFoundException("ChatSession", request.ChatSessionId);
        await EnsureNotebookOwner(session.NotebookId, request.UserId, ct);
        return (await _uow.ChatMessages.ListAsync(ct)).Where(x => x.ChatSessionId == request.ChatSessionId).OrderBy(x => x.MessageIndex).Select(x => x.ToDto()).ToList();
    }

    public async Task<ChatMessageDto> Handle(GetChatMessageQuery request, CancellationToken ct)
    {
        var entity = await _uow.ChatMessages.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("ChatMessage", request.Id);
        var session = await _uow.ChatSessions.GetByIdAsync(entity.ChatSessionId, ct) ?? throw new NotFoundException("ChatSession", entity.ChatSessionId);
        await EnsureNotebookOwner(session.NotebookId, request.UserId, ct);
        return entity.ToDto();
    }

    public async Task<ChatMessageDto> Handle(CreateChatMessageCommand request, CancellationToken ct)
    {
        var session = await _uow.ChatSessions.GetByIdAsync(request.ChatSessionId, ct) ?? throw new NotFoundException("ChatSession", request.ChatSessionId);
        await EnsureNotebookOwner(session.NotebookId, request.UserId, ct);
        var nextIndex = (await _uow.ChatMessages.ListAsync(ct)).Count(x => x.ChatSessionId == request.ChatSessionId);
        var entity = new ChatMessage { ChatSessionId = request.ChatSessionId, Role = request.Role, Content = request.Content.Trim(), MessageIndex = nextIndex, TokenCount = EstimateTokens(request.Content) };
        await _uow.ChatMessages.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<ChatMessageDto> Handle(UpdateChatMessageCommand request, CancellationToken ct)
    {
        var entity = await _uow.ChatMessages.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("ChatMessage", request.Id);
        var session = await _uow.ChatSessions.GetByIdAsync(entity.ChatSessionId, ct) ?? throw new NotFoundException("ChatSession", entity.ChatSessionId);
        await EnsureNotebookOwner(session.NotebookId, request.UserId, ct);
        entity.Content = request.Content.Trim();
        entity.TokenCount = EstimateTokens(entity.Content);
        await _uow.ChatMessages.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteChatMessageCommand request, CancellationToken ct)
    {
        var entity = await _uow.ChatMessages.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("ChatMessage", request.Id);
        var session = await _uow.ChatSessions.GetByIdAsync(entity.ChatSessionId, ct) ?? throw new NotFoundException("ChatSession", entity.ChatSessionId);
        await EnsureNotebookOwner(session.NotebookId, request.UserId, ct);
        await _uow.ChatMessages.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<RagChatResponseDto> Handle(AskNotebookCommand request, CancellationToken ct)
    {
        await EnsureNotebookOwner(request.NotebookId, request.UserId, ct);
        var session = request.ChatSessionId.HasValue
            ? await _uow.ChatSessions.GetByIdAsync(request.ChatSessionId.Value, ct) ?? throw new NotFoundException("ChatSession", request.ChatSessionId.Value)
            : new ChatSession { NotebookId = request.NotebookId, UserId = request.UserId, Title = Trim(request.Question, 80) };

        if (!request.ChatSessionId.HasValue)
            await _uow.ChatSessions.CreateAsync(session, ct);

        var existingMessages = (await _uow.ChatMessages.ListAsync(ct)).Where(x => x.ChatSessionId == session.Id).ToList();
        var userMessage = new ChatMessage { ChatSessionId = session.Id, Role = ChatMessageRole.User, Content = request.Question.Trim(), MessageIndex = existingMessages.Count, TokenCount = EstimateTokens(request.Question) };
        await _uow.ChatMessages.CreateAsync(userMessage, ct);

        var searchResults = await _search.SearchAsync(request.NotebookId, request.Question, "hybrid", 8, ct);
        var context = string.Join("\n\n", searchResults.Select(x => $"[{x.SourceTitle} - {x.Locator}] {x.Snippet}"));
        var answer = await _ai.GenerateAsync($"Answer in {request.Language ?? "Vietnamese"}. Use only the cited notebook sources. Include short citation markers in prose.\n\nSources:\n{context}\n\nQuestion: {request.Question}", ct);
        var assistantMessage = new ChatMessage
        {
            ChatSessionId = session.Id,
            Role = ChatMessageRole.Assistant,
            Content = answer,
            MessageIndex = existingMessages.Count + 1,
            TokenCount = EstimateTokens(answer)
        };
        await _uow.ChatMessages.CreateAsync(assistantMessage, ct);

        var citations = new List<Citation>();
        foreach (var result in searchResults.Take(6))
        {
            var citation = new Citation
            {
                ChatMessageId = assistantMessage.Id,
                SourceId = result.SourceId,
                SourceChunkId = result.SourceChunkId,
                SourceTitle = result.SourceTitle,
                Locator = result.Locator,
                Quote = result.Snippet,
                Score = result.Score
            };
            citations.Add(citation);
            await _uow.Citations.CreateAsync(citation, ct);
        }

        await _uow.SaveChangesAsync(ct);
        return new RagChatResponseDto(session.ToDto(), userMessage.ToDto(), assistantMessage.ToDto(), citations.Select(x => x.ToDto()).ToList());
    }

    private async Task EnsureNotebookOwner(Guid notebookId, Guid userId, CancellationToken ct)
    {
        var notebook = await _uow.Notebooks.GetByIdAsync(notebookId, ct) ?? throw new NotFoundException("Notebook", notebookId);
        if (notebook.OwnerId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập notebook này.");
    }

    private static int EstimateTokens(string value) => Math.Max(1, value.Length / 4);
    private static string Trim(string value, int length) => value.Length <= length ? value : value[..length];
}

public class SearchHandler : IRequestHandler<SearchNotebookQuery, IReadOnlyList<SearchResultDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IRagSearchService _search;

    public SearchHandler(IUnitOfWork uow, IRagSearchService search)
    {
        _uow = uow;
        _search = search;
    }

    public async Task<IReadOnlyList<SearchResultDto>> Handle(SearchNotebookQuery request, CancellationToken ct)
    {
        var notebook = await _uow.Notebooks.GetByIdAsync(request.NotebookId, ct) ?? throw new NotFoundException("Notebook", request.NotebookId);
        if (notebook.OwnerId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập notebook này.");
        return await _search.SearchAsync(request.NotebookId, request.Query, request.Mode, request.Limit, ct);
    }
}

public class GenerateAiArtifactHandler : IRequestHandler<GenerateAiArtifactCommand, AIConversationDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IRagSearchService _search;
    private readonly IAiService _ai;

    public GenerateAiArtifactHandler(IUnitOfWork uow, IRagSearchService search, IAiService ai)
    {
        _uow = uow;
        _search = search;
        _ai = ai;
    }

    public async Task<AIConversationDto> Handle(GenerateAiArtifactCommand request, CancellationToken ct)
    {
        var notebook = await _uow.Notebooks.GetByIdAsync(request.NotebookId, ct) ?? throw new NotFoundException("Notebook", request.NotebookId);
        if (notebook.OwnerId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập notebook này.");

        var searchResults = await _search.SearchAsync(request.NotebookId, request.Focus ?? request.Type.ToString(), "hybrid", 12, ct);
        var context = string.Join("\n\n", searchResults.Select(x => $"[{x.SourceTitle} - {x.Locator}] {x.Snippet}"));
        var prompt = BuildArtifactPrompt(request.Type, request.Focus, request.Language, request.Count, context);
        var response = await _ai.GenerateAsync(prompt, ct);
        var citationsJson = JsonSerializer.Serialize(searchResults.Take(8));

        var conversation = new AIConversation
        {
            NotebookId = request.NotebookId,
            UserId = request.UserId,
            Type = request.Type,
            Prompt = prompt,
            Response = response,
            Model = "gemini",
            CitationsJson = citationsJson
        };
        await _uow.AIConversations.CreateAsync(conversation, ct);

        await PersistArtifactAsync(request, response, ct);
        await _uow.SaveChangesAsync(ct);
        return conversation.ToDto();
    }

    private async Task PersistArtifactAsync(GenerateAiArtifactCommand request, string response, CancellationToken ct)
    {
        switch (request.Type)
        {
            case AiArtifactType.StudyGuide:
            case AiArtifactType.Summary:
            case AiArtifactType.Faq:
            case AiArtifactType.Mindmap:
                await _uow.StudyGuides.CreateAsync(new StudyGuide { NotebookId = request.NotebookId, Title = request.Type.ToString(), Content = response, Format = "markdown" }, ct);
                break;
            case AiArtifactType.PodcastScript:
                await _uow.PodcastScripts.CreateAsync(new PodcastScript { NotebookId = request.NotebookId, Title = "Podcast Script", Script = response, VoiceStyle = "two-host", EstimatedMinutes = Math.Clamp(request.Count ?? 8, 1, 60) }, ct);
                break;
            case AiArtifactType.Timeline:
                await _uow.Timelines.CreateAsync(new Timeline { NotebookId = request.NotebookId, Title = "Timeline", EventsJson = JsonSerializer.Serialize(new[] { response }) }, ct);
                break;
            case AiArtifactType.Flashcard:
                await _uow.Flashcards.CreateAsync(new Flashcard { NotebookId = request.NotebookId, Front = request.Focus ?? "Key concept", Back = response, Difficulty = "medium" }, ct);
                break;
        }
    }

    private static string BuildArtifactPrompt(AiArtifactType type, string? focus, string? language, int? count, string context)
        => $"Create a NotebookLM-style {type} in {language ?? "Vietnamese"}. Focus: {focus ?? "all important concepts"}. Count/length preference: {count?.ToString() ?? "default"}. Use citations from the supplied context when useful.\n\nContext:\n{context}";
}

public class CreateNotebookCommandValidator : AbstractValidator<CreateNotebookCommand>
{
    public CreateNotebookCommandValidator() => RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
}

public class UpdateNotebookCommandValidator : AbstractValidator<UpdateNotebookCommand>
{
    public UpdateNotebookCommandValidator() => RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
}

public class CreateSourceCommandValidator : AbstractValidator<CreateSourceCommand>
{
    public CreateSourceCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(250);
        RuleFor(x => x.NotebookId).NotEmpty();
    }
}

public class UploadSourceCommandValidator : AbstractValidator<UploadSourceCommand>
{
    public UploadSourceCommandValidator()
    {
        RuleFor(x => x.NotebookId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(260);
        RuleFor(x => x.SizeBytes).GreaterThanOrEqualTo(0);
    }
}

public class AskNotebookCommandValidator : AbstractValidator<AskNotebookCommand>
{
    public AskNotebookCommandValidator()
    {
        RuleFor(x => x.NotebookId).NotEmpty();
        RuleFor(x => x.Question).NotEmpty().MaximumLength(8000);
    }
}

public class SearchNotebookQueryValidator : AbstractValidator<SearchNotebookQuery>
{
    public SearchNotebookQueryValidator()
    {
        RuleFor(x => x.NotebookId).NotEmpty();
        RuleFor(x => x.Query).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Limit).InclusiveBetween(1, 50);
    }
}
