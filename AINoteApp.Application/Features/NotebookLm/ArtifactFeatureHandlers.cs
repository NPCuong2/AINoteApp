using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AINoteApp.Application.Features.NotebookLm;

public record GetCitationsQuery() : IRequest<IReadOnlyList<CitationDto>>;
public record GetCitationQuery(Guid Id) : IRequest<CitationDto>;
public record CreateCitationCommand(Guid ChatMessageId, Guid SourceId, Guid? SourceChunkId, string SourceTitle, string? Locator, string Quote, double Score) : IRequest<CitationDto>;
public record UpdateCitationCommand(Guid Id, Guid ChatMessageId, Guid SourceId, Guid? SourceChunkId, string SourceTitle, string? Locator, string Quote, double Score) : IRequest<CitationDto>;
public record DeleteCitationCommand(Guid Id) : IRequest;

public record GetEmbeddingsQuery() : IRequest<IReadOnlyList<EmbeddingDto>>;
public record GetEmbeddingQuery(Guid Id) : IRequest<EmbeddingDto>;
public record CreateEmbeddingCommand(Guid SourceId, Guid SourceChunkId, string Model, string Text, string VectorJson, int Dimensions, string ContentHash) : IRequest<EmbeddingDto>;
public record UpdateEmbeddingCommand(Guid Id, string Model, string Text, string VectorJson, int Dimensions, string ContentHash) : IRequest<EmbeddingDto>;
public record DeleteEmbeddingCommand(Guid Id) : IRequest;

public record GetFlashcardsQuery(Guid NotebookId) : IRequest<IReadOnlyList<FlashcardDto>>;
public record GetFlashcardQuery(Guid Id) : IRequest<FlashcardDto>;
public record CreateFlashcardCommand(Guid NotebookId, Guid? SourceId, string Front, string Back, string? Difficulty, string? Tags) : IRequest<FlashcardDto>;
public record UpdateFlashcardCommand(Guid Id, Guid? SourceId, string Front, string Back, string? Difficulty, string? Tags) : IRequest<FlashcardDto>;
public record DeleteFlashcardCommand(Guid Id) : IRequest;

public record GetStudyGuidesQuery(Guid NotebookId) : IRequest<IReadOnlyList<StudyGuideDto>>;
public record GetStudyGuideQuery(Guid Id) : IRequest<StudyGuideDto>;
public record CreateStudyGuideCommand(Guid NotebookId, string Title, string Content, string? Format, string? SourceIdsJson) : IRequest<StudyGuideDto>;
public record UpdateStudyGuideCommand(Guid Id, string Title, string Content, string? Format, string? SourceIdsJson) : IRequest<StudyGuideDto>;
public record DeleteStudyGuideCommand(Guid Id) : IRequest;

public record GetPodcastScriptsQuery(Guid NotebookId) : IRequest<IReadOnlyList<PodcastScriptDto>>;
public record GetPodcastScriptQuery(Guid Id) : IRequest<PodcastScriptDto>;
public record CreatePodcastScriptCommand(Guid NotebookId, string Title, string Script, string? VoiceStyle, int EstimatedMinutes) : IRequest<PodcastScriptDto>;
public record UpdatePodcastScriptCommand(Guid Id, string Title, string Script, string? VoiceStyle, int EstimatedMinutes) : IRequest<PodcastScriptDto>;
public record DeletePodcastScriptCommand(Guid Id) : IRequest;

public record GetTimelinesQuery(Guid NotebookId) : IRequest<IReadOnlyList<TimelineDto>>;
public record GetTimelineQuery(Guid Id) : IRequest<TimelineDto>;
public record CreateTimelineCommand(Guid NotebookId, string Title, string EventsJson, string? SourceIdsJson) : IRequest<TimelineDto>;
public record UpdateTimelineCommand(Guid Id, string Title, string EventsJson, string? SourceIdsJson) : IRequest<TimelineDto>;
public record DeleteTimelineCommand(Guid Id) : IRequest;

public record GetAIConversationsQuery(Guid NotebookId) : IRequest<IReadOnlyList<AIConversationDto>>;
public record GetAIConversationQuery(Guid Id) : IRequest<AIConversationDto>;
public record CreateAIConversationCommand(Guid NotebookId, Guid UserId, AiArtifactType Type, string Prompt, string Response, string? Model, string? CitationsJson) : IRequest<AIConversationDto>;
public record UpdateAIConversationCommand(Guid Id, AiArtifactType Type, string Prompt, string Response, string? Model, string? CitationsJson) : IRequest<AIConversationDto>;
public record DeleteAIConversationCommand(Guid Id) : IRequest;

public class CitationHandlers :
    IRequestHandler<GetCitationsQuery, IReadOnlyList<CitationDto>>,
    IRequestHandler<GetCitationQuery, CitationDto>,
    IRequestHandler<CreateCitationCommand, CitationDto>,
    IRequestHandler<UpdateCitationCommand, CitationDto>,
    IRequestHandler<DeleteCitationCommand>
{
    private readonly ICitationRepository _repo;
    private readonly IUnitOfWork _uow;
    public CitationHandlers(ICitationRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<CitationDto>> Handle(GetCitationsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<CitationDto> Handle(GetCitationQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Citation", request.Id)).ToDto();
    public async Task<CitationDto> Handle(CreateCitationCommand request, CancellationToken ct)
    {
        var entity = new Citation { ChatMessageId = request.ChatMessageId, SourceId = request.SourceId, SourceChunkId = request.SourceChunkId, SourceTitle = request.SourceTitle.Trim(), Locator = request.Locator, Quote = request.Quote.Trim(), Score = request.Score };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<CitationDto> Handle(UpdateCitationCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Citation", request.Id);
        entity.ChatMessageId = request.ChatMessageId; entity.SourceId = request.SourceId; entity.SourceChunkId = request.SourceChunkId; entity.SourceTitle = request.SourceTitle.Trim(); entity.Locator = request.Locator; entity.Quote = request.Quote.Trim(); entity.Score = request.Score;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeleteCitationCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class EmbeddingHandlers :
    IRequestHandler<GetEmbeddingsQuery, IReadOnlyList<EmbeddingDto>>,
    IRequestHandler<GetEmbeddingQuery, EmbeddingDto>,
    IRequestHandler<CreateEmbeddingCommand, EmbeddingDto>,
    IRequestHandler<UpdateEmbeddingCommand, EmbeddingDto>,
    IRequestHandler<DeleteEmbeddingCommand>
{
    private readonly IEmbeddingRepository _repo;
    private readonly IUnitOfWork _uow;
    public EmbeddingHandlers(IEmbeddingRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<EmbeddingDto>> Handle(GetEmbeddingsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<EmbeddingDto> Handle(GetEmbeddingQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Embedding", request.Id)).ToDto();
    public async Task<EmbeddingDto> Handle(CreateEmbeddingCommand request, CancellationToken ct)
    {
        var entity = new Embedding { SourceId = request.SourceId, SourceChunkId = request.SourceChunkId, Model = request.Model.Trim(), Text = request.Text, VectorJson = request.VectorJson, Dimensions = request.Dimensions, ContentHash = request.ContentHash };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<EmbeddingDto> Handle(UpdateEmbeddingCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Embedding", request.Id);
        entity.Model = request.Model.Trim(); entity.Text = request.Text; entity.VectorJson = request.VectorJson; entity.Dimensions = request.Dimensions; entity.ContentHash = request.ContentHash;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeleteEmbeddingCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class FlashcardHandlers :
    IRequestHandler<GetFlashcardsQuery, IReadOnlyList<FlashcardDto>>,
    IRequestHandler<GetFlashcardQuery, FlashcardDto>,
    IRequestHandler<CreateFlashcardCommand, FlashcardDto>,
    IRequestHandler<UpdateFlashcardCommand, FlashcardDto>,
    IRequestHandler<DeleteFlashcardCommand>
{
    private readonly IFlashcardRepository _repo;
    private readonly IUnitOfWork _uow;
    public FlashcardHandlers(IFlashcardRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<FlashcardDto>> Handle(GetFlashcardsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Where(x => x.NotebookId == request.NotebookId).Select(x => x.ToDto()).ToList();
    public async Task<FlashcardDto> Handle(GetFlashcardQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Flashcard", request.Id)).ToDto();
    public async Task<FlashcardDto> Handle(CreateFlashcardCommand request, CancellationToken ct)
    {
        var entity = new Flashcard { NotebookId = request.NotebookId, SourceId = request.SourceId, Front = request.Front.Trim(), Back = request.Back.Trim(), Difficulty = request.Difficulty, Tags = request.Tags };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<FlashcardDto> Handle(UpdateFlashcardCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Flashcard", request.Id);
        entity.SourceId = request.SourceId; entity.Front = request.Front.Trim(); entity.Back = request.Back.Trim(); entity.Difficulty = request.Difficulty; entity.Tags = request.Tags;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeleteFlashcardCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class StudyGuideHandlers :
    IRequestHandler<GetStudyGuidesQuery, IReadOnlyList<StudyGuideDto>>,
    IRequestHandler<GetStudyGuideQuery, StudyGuideDto>,
    IRequestHandler<CreateStudyGuideCommand, StudyGuideDto>,
    IRequestHandler<UpdateStudyGuideCommand, StudyGuideDto>,
    IRequestHandler<DeleteStudyGuideCommand>
{
    private readonly IStudyGuideRepository _repo;
    private readonly IUnitOfWork _uow;
    public StudyGuideHandlers(IStudyGuideRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<StudyGuideDto>> Handle(GetStudyGuidesQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Where(x => x.NotebookId == request.NotebookId).Select(x => x.ToDto()).ToList();
    public async Task<StudyGuideDto> Handle(GetStudyGuideQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("StudyGuide", request.Id)).ToDto();
    public async Task<StudyGuideDto> Handle(CreateStudyGuideCommand request, CancellationToken ct)
    {
        var entity = new StudyGuide { NotebookId = request.NotebookId, Title = request.Title.Trim(), Content = request.Content, Format = request.Format, SourceIdsJson = request.SourceIdsJson };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<StudyGuideDto> Handle(UpdateStudyGuideCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("StudyGuide", request.Id);
        entity.Title = request.Title.Trim(); entity.Content = request.Content; entity.Format = request.Format; entity.SourceIdsJson = request.SourceIdsJson;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeleteStudyGuideCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class PodcastScriptHandlers :
    IRequestHandler<GetPodcastScriptsQuery, IReadOnlyList<PodcastScriptDto>>,
    IRequestHandler<GetPodcastScriptQuery, PodcastScriptDto>,
    IRequestHandler<CreatePodcastScriptCommand, PodcastScriptDto>,
    IRequestHandler<UpdatePodcastScriptCommand, PodcastScriptDto>,
    IRequestHandler<DeletePodcastScriptCommand>
{
    private readonly IPodcastScriptRepository _repo;
    private readonly IUnitOfWork _uow;
    public PodcastScriptHandlers(IPodcastScriptRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<PodcastScriptDto>> Handle(GetPodcastScriptsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Where(x => x.NotebookId == request.NotebookId).Select(x => x.ToDto()).ToList();
    public async Task<PodcastScriptDto> Handle(GetPodcastScriptQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("PodcastScript", request.Id)).ToDto();
    public async Task<PodcastScriptDto> Handle(CreatePodcastScriptCommand request, CancellationToken ct)
    {
        var entity = new PodcastScript { NotebookId = request.NotebookId, Title = request.Title.Trim(), Script = request.Script, VoiceStyle = request.VoiceStyle, EstimatedMinutes = request.EstimatedMinutes };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<PodcastScriptDto> Handle(UpdatePodcastScriptCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("PodcastScript", request.Id);
        entity.Title = request.Title.Trim(); entity.Script = request.Script; entity.VoiceStyle = request.VoiceStyle; entity.EstimatedMinutes = request.EstimatedMinutes;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeletePodcastScriptCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class TimelineHandlers :
    IRequestHandler<GetTimelinesQuery, IReadOnlyList<TimelineDto>>,
    IRequestHandler<GetTimelineQuery, TimelineDto>,
    IRequestHandler<CreateTimelineCommand, TimelineDto>,
    IRequestHandler<UpdateTimelineCommand, TimelineDto>,
    IRequestHandler<DeleteTimelineCommand>
{
    private readonly ITimelineRepository _repo;
    private readonly IUnitOfWork _uow;
    public TimelineHandlers(ITimelineRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<TimelineDto>> Handle(GetTimelinesQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Where(x => x.NotebookId == request.NotebookId).Select(x => x.ToDto()).ToList();
    public async Task<TimelineDto> Handle(GetTimelineQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Timeline", request.Id)).ToDto();
    public async Task<TimelineDto> Handle(CreateTimelineCommand request, CancellationToken ct)
    {
        var entity = new Timeline { NotebookId = request.NotebookId, Title = request.Title.Trim(), EventsJson = request.EventsJson, SourceIdsJson = request.SourceIdsJson };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<TimelineDto> Handle(UpdateTimelineCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Timeline", request.Id);
        entity.Title = request.Title.Trim(); entity.EventsJson = request.EventsJson; entity.SourceIdsJson = request.SourceIdsJson;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeleteTimelineCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class AIConversationHandlers :
    IRequestHandler<GetAIConversationsQuery, IReadOnlyList<AIConversationDto>>,
    IRequestHandler<GetAIConversationQuery, AIConversationDto>,
    IRequestHandler<CreateAIConversationCommand, AIConversationDto>,
    IRequestHandler<UpdateAIConversationCommand, AIConversationDto>,
    IRequestHandler<DeleteAIConversationCommand>
{
    private readonly IAIConversationRepository _repo;
    private readonly IUnitOfWork _uow;
    public AIConversationHandlers(IAIConversationRepository repo, IUnitOfWork uow) { _repo = repo; _uow = uow; }
    public async Task<IReadOnlyList<AIConversationDto>> Handle(GetAIConversationsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Where(x => x.NotebookId == request.NotebookId).Select(x => x.ToDto()).ToList();
    public async Task<AIConversationDto> Handle(GetAIConversationQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("AIConversation", request.Id)).ToDto();
    public async Task<AIConversationDto> Handle(CreateAIConversationCommand request, CancellationToken ct)
    {
        var entity = new AIConversation { NotebookId = request.NotebookId, UserId = request.UserId, Type = request.Type, Prompt = request.Prompt, Response = request.Response, Model = request.Model, CitationsJson = request.CitationsJson };
        await _repo.CreateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task<AIConversationDto> Handle(UpdateAIConversationCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("AIConversation", request.Id);
        entity.Type = request.Type; entity.Prompt = request.Prompt; entity.Response = request.Response; entity.Model = request.Model; entity.CitationsJson = request.CitationsJson;
        await _repo.UpdateAsync(entity, ct); await _uow.SaveChangesAsync(ct); return entity.ToDto();
    }
    public async Task Handle(DeleteAIConversationCommand request, CancellationToken ct) { await _repo.DeleteAsync(request.Id, ct); await _uow.SaveChangesAsync(ct); }
}

public class CreateFlashcardCommandValidator : AbstractValidator<CreateFlashcardCommand>
{
    public CreateFlashcardCommandValidator()
    {
        RuleFor(x => x.Front).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Back).NotEmpty().MaximumLength(4000);
    }
}

public class CreateStudyGuideCommandValidator : AbstractValidator<CreateStudyGuideCommand>
{
    public CreateStudyGuideCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty();
    }
}

public class CreatePodcastScriptCommandValidator : AbstractValidator<CreatePodcastScriptCommand>
{
    public CreatePodcastScriptCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Script).NotEmpty();
        RuleFor(x => x.EstimatedMinutes).InclusiveBetween(1, 240);
    }
}

public class CreateTimelineCommandValidator : AbstractValidator<CreateTimelineCommand>
{
    public CreateTimelineCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EventsJson).NotEmpty();
    }
}
