using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AINoteApp.Application.Features.Entities;

public record GetFoldersByUserQuery(Guid UserId) : IRequest<IReadOnlyList<FolderDto>>;
public record CreateFolderCommand(string Name, string? Color, Guid? ParentId, Guid UserId) : IRequest<FolderDto>;
public record UpdateFolderCommand(Guid Id, string Name, string? Color, Guid? ParentId, Guid UserId) : IRequest<FolderDto>;
public record DeleteFolderCommand(Guid Id, Guid UserId) : IRequest;

public record GetTagsByUserQuery(Guid UserId) : IRequest<IReadOnlyList<TagDto>>;
public record CreateTagCommand(string Name, string? Color, Guid UserId) : IRequest<TagDto>;
public record UpdateTagCommand(Guid Id, string Name, string? Color, Guid UserId) : IRequest<TagDto>;
public record DeleteTagCommand(Guid Id, Guid UserId) : IRequest;

public record GetCommentsByNoteQuery(Guid NoteId, Guid UserId) : IRequest<IReadOnlyList<CommentDto>>;
public record CreateCommentCommand(Guid NoteId, Guid UserId, string Content, Guid? ParentId) : IRequest<CommentDto>;
public record UpdateCommentCommand(Guid Id, string Content, Guid UserId) : IRequest<CommentDto>;
public record DeleteCommentCommand(Guid Id, Guid UserId) : IRequest;

public record GetAttachmentsByNoteQuery(Guid NoteId, Guid UserId) : IRequest<IReadOnlyList<AttachmentDto>>;
public record CreateAttachmentCommand(Guid NoteId, Guid UserId, string FileUrl, string FileType, long FileSize, string? OcrText) : IRequest<AttachmentDto>;
public record UpdateAttachmentCommand(Guid Id, Guid UserId, string FileUrl, string FileType, long FileSize, string? OcrText) : IRequest<AttachmentDto>;
public record DeleteAttachmentCommand(Guid Id, Guid UserId) : IRequest;

public record GetMindmapsByNoteQuery(Guid NoteId, Guid UserId) : IRequest<IReadOnlyList<MindmapDto>>;
public record CreateMindmapCommand(Guid NoteId, Guid UserId, string MermaidCode) : IRequest<MindmapDto>;
public record UpdateMindmapCommand(Guid Id, Guid UserId, string MermaidCode) : IRequest<MindmapDto>;
public record DeleteMindmapCommand(Guid Id, Guid UserId) : IRequest;

public record GetWorkspacesByOwnerQuery(Guid OwnerId) : IRequest<IReadOnlyList<WorkspaceDto>>;
public record CreateWorkspaceCommand(Guid OwnerId, string Name, string? Description, PlanType PlanType) : IRequest<WorkspaceDto>;
public record UpdateWorkspaceCommand(Guid Id, Guid OwnerId, string Name, string? Description, PlanType PlanType) : IRequest<WorkspaceDto>;
public record DeleteWorkspaceCommand(Guid Id, Guid OwnerId) : IRequest;

public record GetSubscriptionsByUserQuery(Guid UserId) : IRequest<IReadOnlyList<SubscriptionDto>>;
public record CreateSubscriptionCommand(Guid UserId, PlanType PlanType, DateTime StartDate, DateTime EndDate, SubscriptionStatus Status) : IRequest<SubscriptionDto>;
public record UpdateSubscriptionCommand(Guid Id, PlanType PlanType, DateTime StartDate, DateTime EndDate, SubscriptionStatus Status) : IRequest<SubscriptionDto>;
public record DeleteSubscriptionCommand(Guid Id) : IRequest;

public record GetNotificationsByUserQuery(Guid UserId) : IRequest<IReadOnlyList<NotificationDto>>;
public record CreateNotificationCommand(Guid UserId, string Type, string Title, string Content) : IRequest<NotificationDto>;
public record MarkNotificationReadCommand(Guid Id, bool IsRead) : IRequest<NotificationDto>;
public record DeleteNotificationCommand(Guid Id) : IRequest;

public record GetAiLogsByUserQuery(Guid UserId) : IRequest<IReadOnlyList<AiLogDto>>;
public record CreateAiLogCommand(Guid UserId, Guid? NoteId, string ActionType, int TokensUsed) : IRequest<AiLogDto>;

public record GetAuditLogsByUserQuery(Guid UserId) : IRequest<IReadOnlyList<AuditLogDto>>;
public record CreateAuditLogCommand(Guid UserId, string Action, string TargetType, Guid? TargetId, string? IpAddress, string? UserAgent) : IRequest<AuditLogDto>;

public class FolderHandlers :
    IRequestHandler<GetFoldersByUserQuery, IReadOnlyList<FolderDto>>,
    IRequestHandler<CreateFolderCommand, FolderDto>,
    IRequestHandler<UpdateFolderCommand, FolderDto>,
    IRequestHandler<DeleteFolderCommand>
{
    private readonly IGenericRepository<Folder> _repo;
    private readonly IUnitOfWork _uow;

    public FolderHandlers(IGenericRepository<Folder> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<FolderDto>> Handle(GetFoldersByUserQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.UserId == request.UserId).Select(ToDto).ToList();

    public async Task<FolderDto> Handle(CreateFolderCommand request, CancellationToken ct)
    {
        var entity = new Folder { Name = request.Name.Trim(), Color = request.Color, ParentId = request.ParentId, UserId = request.UserId };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<FolderDto> Handle(UpdateFolderCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Folder", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật folder này.");
        entity.Name = request.Name.Trim();
        entity.Color = request.Color;
        entity.ParentId = request.ParentId;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteFolderCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Folder", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền xóa folder này.");
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static FolderDto ToDto(Folder x) => new(x.Id, x.Name, x.Color, x.ParentId, x.UserId, x.CreatedAt, x.UpdatedAt);
}

public class TagHandlers :
    IRequestHandler<GetTagsByUserQuery, IReadOnlyList<TagDto>>,
    IRequestHandler<CreateTagCommand, TagDto>,
    IRequestHandler<UpdateTagCommand, TagDto>,
    IRequestHandler<DeleteTagCommand>
{
    private readonly IGenericRepository<Tag> _repo;
    private readonly IUnitOfWork _uow;

    public TagHandlers(IGenericRepository<Tag> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<TagDto>> Handle(GetTagsByUserQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.UserId == request.UserId).Select(ToDto).ToList();

    public async Task<TagDto> Handle(CreateTagCommand request, CancellationToken ct)
    {
        var entity = new Tag { Name = request.Name.Trim(), Color = request.Color, UserId = request.UserId };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<TagDto> Handle(UpdateTagCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Tag", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật tag này.");
        entity.Name = request.Name.Trim();
        entity.Color = request.Color;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteTagCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Tag", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền xóa tag này.");
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static TagDto ToDto(Tag x) => new(x.Id, x.Name, x.Color, x.UserId, x.CreatedAt, x.UpdatedAt);
}

public class CommentHandlers :
    IRequestHandler<GetCommentsByNoteQuery, IReadOnlyList<CommentDto>>,
    IRequestHandler<CreateCommentCommand, CommentDto>,
    IRequestHandler<UpdateCommentCommand, CommentDto>,
    IRequestHandler<DeleteCommentCommand>
{
    private readonly IGenericRepository<Comment> _repo;
    private readonly IUnitOfWork _uow;

    public CommentHandlers(IGenericRepository<Comment> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(GetCommentsByNoteQuery request, CancellationToken ct)
    {
        await EnsureNoteOwnerAsync(request.NoteId, request.UserId, ct);
        return (await _repo.ListAsync(ct)).Where(x => x.NoteId == request.NoteId).Select(ToDto).ToList();
    }

    public async Task<CommentDto> Handle(CreateCommentCommand request, CancellationToken ct)
    {
        await EnsureNoteOwnerAsync(request.NoteId, request.UserId, ct);
        var entity = new Comment { NoteId = request.NoteId, UserId = request.UserId, Content = request.Content.Trim(), ParentId = request.ParentId };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<CommentDto> Handle(UpdateCommentCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Comment", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật comment này.");
        entity.Content = request.Content.Trim();
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteCommentCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Comment", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền xóa comment này.");
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static CommentDto ToDto(Comment x) => new(x.Id, x.NoteId, x.UserId, x.Content, x.ParentId, x.CreatedAt, x.UpdatedAt);

    private async Task EnsureNoteOwnerAsync(Guid noteId, Guid userId, CancellationToken ct)
    {
        var note = await _uow.Notes.GetByIdAsync(noteId, ct) ?? throw new NotFoundException("Note", noteId);
        if (note.UserId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập note này.");
    }
}

public class AttachmentHandlers :
    IRequestHandler<GetAttachmentsByNoteQuery, IReadOnlyList<AttachmentDto>>,
    IRequestHandler<CreateAttachmentCommand, AttachmentDto>,
    IRequestHandler<UpdateAttachmentCommand, AttachmentDto>,
    IRequestHandler<DeleteAttachmentCommand>
{
    private readonly IGenericRepository<Attachment> _repo;
    private readonly IUnitOfWork _uow;

    public AttachmentHandlers(IGenericRepository<Attachment> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<AttachmentDto>> Handle(GetAttachmentsByNoteQuery request, CancellationToken ct)
    {
        await EnsureNoteOwnerAsync(request.NoteId, request.UserId, ct);
        return (await _repo.ListAsync(ct)).Where(x => x.NoteId == request.NoteId).Select(ToDto).ToList();
    }

    public async Task<AttachmentDto> Handle(CreateAttachmentCommand request, CancellationToken ct)
    {
        await EnsureNoteOwnerAsync(request.NoteId, request.UserId, ct);
        var entity = new Attachment { NoteId = request.NoteId, FileUrl = request.FileUrl.Trim(), FileType = request.FileType.Trim(), FileSize = request.FileSize, OcrText = request.OcrText };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<AttachmentDto> Handle(UpdateAttachmentCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Attachment", request.Id);
        await EnsureNoteOwnerAsync(entity.NoteId, request.UserId, ct);
        entity.FileUrl = request.FileUrl.Trim();
        entity.FileType = request.FileType.Trim();
        entity.FileSize = request.FileSize;
        entity.OcrText = request.OcrText;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteAttachmentCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Attachment", request.Id);
        await EnsureNoteOwnerAsync(entity.NoteId, request.UserId, ct);
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static AttachmentDto ToDto(Attachment x) => new(x.Id, x.NoteId, x.FileUrl, x.FileType, x.FileSize, x.OcrText, x.CreatedAt, x.UpdatedAt);

    private async Task EnsureNoteOwnerAsync(Guid noteId, Guid userId, CancellationToken ct)
    {
        var note = await _uow.Notes.GetByIdAsync(noteId, ct) ?? throw new NotFoundException("Note", noteId);
        if (note.UserId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập note này.");
    }
}

public class MindmapHandlers :
    IRequestHandler<GetMindmapsByNoteQuery, IReadOnlyList<MindmapDto>>,
    IRequestHandler<CreateMindmapCommand, MindmapDto>,
    IRequestHandler<UpdateMindmapCommand, MindmapDto>,
    IRequestHandler<DeleteMindmapCommand>
{
    private readonly IGenericRepository<Mindmap> _repo;
    private readonly IUnitOfWork _uow;

    public MindmapHandlers(IGenericRepository<Mindmap> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<MindmapDto>> Handle(GetMindmapsByNoteQuery request, CancellationToken ct)
    {
        await EnsureNoteOwnerAsync(request.NoteId, request.UserId, ct);
        return (await _repo.ListAsync(ct)).Where(x => x.NoteId == request.NoteId).Select(ToDto).ToList();
    }

    public async Task<MindmapDto> Handle(CreateMindmapCommand request, CancellationToken ct)
    {
        await EnsureNoteOwnerAsync(request.NoteId, request.UserId, ct);
        var entity = new Mindmap { NoteId = request.NoteId, UserId = request.UserId, MermaidCode = request.MermaidCode.Trim() };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<MindmapDto> Handle(UpdateMindmapCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Mindmap", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật mindmap này.");
        entity.MermaidCode = request.MermaidCode.Trim();
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteMindmapCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Mindmap", request.Id);
        if (entity.UserId != request.UserId)
            throw new UnauthorizedAccessException("Bạn không có quyền xóa mindmap này.");
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static MindmapDto ToDto(Mindmap x) => new(x.Id, x.NoteId, x.UserId, x.MermaidCode, x.CreatedAt, x.UpdatedAt);

    private async Task EnsureNoteOwnerAsync(Guid noteId, Guid userId, CancellationToken ct)
    {
        var note = await _uow.Notes.GetByIdAsync(noteId, ct) ?? throw new NotFoundException("Note", noteId);
        if (note.UserId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập note này.");
    }
}

public class WorkspaceHandlers :
    IRequestHandler<GetWorkspacesByOwnerQuery, IReadOnlyList<WorkspaceDto>>,
    IRequestHandler<CreateWorkspaceCommand, WorkspaceDto>,
    IRequestHandler<UpdateWorkspaceCommand, WorkspaceDto>,
    IRequestHandler<DeleteWorkspaceCommand>
{
    private readonly IGenericRepository<Workspace> _repo;
    private readonly IUnitOfWork _uow;

    public WorkspaceHandlers(IGenericRepository<Workspace> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<WorkspaceDto>> Handle(GetWorkspacesByOwnerQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.OwnerId == request.OwnerId).Select(ToDto).ToList();

    public async Task<WorkspaceDto> Handle(CreateWorkspaceCommand request, CancellationToken ct)
    {
        var entity = new Workspace { OwnerId = request.OwnerId, Name = request.Name.Trim(), Description = request.Description, PlanType = request.PlanType };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<WorkspaceDto> Handle(UpdateWorkspaceCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Workspace", request.Id);
        if (entity.OwnerId != request.OwnerId)
            throw new UnauthorizedAccessException("Bạn không có quyền cập nhật workspace này.");
        entity.Name = request.Name.Trim();
        entity.Description = request.Description;
        entity.PlanType = request.PlanType;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteWorkspaceCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Workspace", request.Id);
        if (entity.OwnerId != request.OwnerId)
            throw new UnauthorizedAccessException("Bạn không có quyền xóa workspace này.");
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static WorkspaceDto ToDto(Workspace x) => new(x.Id, x.OwnerId, x.Name, x.Description, x.PlanType, x.CreatedAt, x.UpdatedAt);
}

public class SubscriptionHandlers :
    IRequestHandler<GetSubscriptionsByUserQuery, IReadOnlyList<SubscriptionDto>>,
    IRequestHandler<CreateSubscriptionCommand, SubscriptionDto>,
    IRequestHandler<UpdateSubscriptionCommand, SubscriptionDto>,
    IRequestHandler<DeleteSubscriptionCommand>
{
    private readonly IGenericRepository<Subscription> _repo;
    private readonly IUnitOfWork _uow;

    public SubscriptionHandlers(IGenericRepository<Subscription> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<SubscriptionDto>> Handle(GetSubscriptionsByUserQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.UserId == request.UserId).Select(ToDto).ToList();

    public async Task<SubscriptionDto> Handle(CreateSubscriptionCommand request, CancellationToken ct)
    {
        var entity = new Subscription { UserId = request.UserId, PlanType = request.PlanType, StartDate = request.StartDate, EndDate = request.EndDate, Status = request.Status };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<SubscriptionDto> Handle(UpdateSubscriptionCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Subscription", request.Id);
        entity.PlanType = request.PlanType;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.Status = request.Status;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteSubscriptionCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static SubscriptionDto ToDto(Subscription x) => new(x.Id, x.UserId, x.PlanType, x.StartDate, x.EndDate, x.Status, x.CreatedAt, x.UpdatedAt);
}

public class NotificationHandlers :
    IRequestHandler<GetNotificationsByUserQuery, IReadOnlyList<NotificationDto>>,
    IRequestHandler<CreateNotificationCommand, NotificationDto>,
    IRequestHandler<MarkNotificationReadCommand, NotificationDto>,
    IRequestHandler<DeleteNotificationCommand>
{
    private readonly IGenericRepository<Notification> _repo;
    private readonly IUnitOfWork _uow;

    public NotificationHandlers(IGenericRepository<Notification> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<NotificationDto>> Handle(GetNotificationsByUserQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.UserId == request.UserId).Select(ToDto).ToList();

    public async Task<NotificationDto> Handle(CreateNotificationCommand request, CancellationToken ct)
    {
        var entity = new Notification { UserId = request.UserId, Type = request.Type.Trim(), Title = request.Title.Trim(), Content = request.Content.Trim() };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<NotificationDto> Handle(MarkNotificationReadCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Notification", request.Id);
        entity.IsRead = request.IsRead;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(DeleteNotificationCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static NotificationDto ToDto(Notification x) => new(x.Id, x.UserId, x.Type, x.Title, x.Content, x.IsRead, x.CreatedAt, x.UpdatedAt);
}

public class AiLogHandlers :
    IRequestHandler<GetAiLogsByUserQuery, IReadOnlyList<AiLogDto>>,
    IRequestHandler<CreateAiLogCommand, AiLogDto>
{
    private readonly IGenericRepository<AiLog> _repo;
    private readonly IUnitOfWork _uow;

    public AiLogHandlers(IGenericRepository<AiLog> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<AiLogDto>> Handle(GetAiLogsByUserQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.UserId == request.UserId).Select(ToDto).ToList();

    public async Task<AiLogDto> Handle(CreateAiLogCommand request, CancellationToken ct)
    {
        var entity = new AiLog { UserId = request.UserId, NoteId = request.NoteId, ActionType = request.ActionType.Trim(), TokensUsed = request.TokensUsed };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    private static AiLogDto ToDto(AiLog x) => new(x.Id, x.UserId, x.NoteId, x.ActionType, x.TokensUsed, x.CreatedAt);
}

public class AuditLogHandlers :
    IRequestHandler<GetAuditLogsByUserQuery, IReadOnlyList<AuditLogDto>>,
    IRequestHandler<CreateAuditLogCommand, AuditLogDto>
{
    private readonly IGenericRepository<AuditLog> _repo;
    private readonly IUnitOfWork _uow;

    public AuditLogHandlers(IGenericRepository<AuditLog> repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<AuditLogDto>> Handle(GetAuditLogsByUserQuery request, CancellationToken ct)
        => (await _repo.ListAsync(ct)).Where(x => x.UserId == request.UserId).Select(ToDto).ToList();

    public async Task<AuditLogDto> Handle(CreateAuditLogCommand request, CancellationToken ct)
    {
        var entity = new AuditLog
        {
            UserId = request.UserId,
            Action = request.Action.Trim(),
            TargetType = request.TargetType.Trim(),
            TargetId = request.TargetId,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent
        };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    private static AuditLogDto ToDto(AuditLog x) => new(x.Id, x.UserId, x.Action, x.TargetType, x.TargetId, x.IpAddress, x.UserAgent, x.CreatedAt);
}

public class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
{
    public CreateFolderCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
}

public class UpdateFolderCommandValidator : AbstractValidator<UpdateFolderCommand>
{
    public UpdateFolderCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
}

public class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
{
    public CreateTagCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
}

public class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
{
    public UpdateTagCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
}

public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentCommandValidator() => RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
}

public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator() => RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
}

public class CreateAttachmentCommandValidator : AbstractValidator<CreateAttachmentCommand>
{
    public CreateAttachmentCommandValidator()
    {
        RuleFor(x => x.FileUrl).NotEmpty().MaximumLength(500);
        RuleFor(x => x.FileType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FileSize).GreaterThanOrEqualTo(0);
    }
}

public class UpdateAttachmentCommandValidator : AbstractValidator<UpdateAttachmentCommand>
{
    public UpdateAttachmentCommandValidator()
    {
        RuleFor(x => x.FileUrl).NotEmpty().MaximumLength(500);
        RuleFor(x => x.FileType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FileSize).GreaterThanOrEqualTo(0);
    }
}

public class CreateMindmapCommandValidator : AbstractValidator<CreateMindmapCommand>
{
    public CreateMindmapCommandValidator() => RuleFor(x => x.MermaidCode).NotEmpty();
}

public class UpdateMindmapCommandValidator : AbstractValidator<UpdateMindmapCommand>
{
    public UpdateMindmapCommandValidator() => RuleFor(x => x.MermaidCode).NotEmpty();
}

public class CreateWorkspaceCommandValidator : AbstractValidator<CreateWorkspaceCommand>
{
    public CreateWorkspaceCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
}

public class UpdateWorkspaceCommandValidator : AbstractValidator<UpdateWorkspaceCommand>
{
    public UpdateWorkspaceCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
}

public class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator() => RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
}

public class UpdateSubscriptionCommandValidator : AbstractValidator<UpdateSubscriptionCommand>
{
    public UpdateSubscriptionCommandValidator() => RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
}

public class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.Type).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}

public class CreateAiLogCommandValidator : AbstractValidator<CreateAiLogCommand>
{
    public CreateAiLogCommandValidator()
    {
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TokensUsed).GreaterThanOrEqualTo(0);
    }
}

public class CreateAuditLogCommandValidator : AbstractValidator<CreateAuditLogCommand>
{
    public CreateAuditLogCommandValidator()
    {
        RuleFor(x => x.Action).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TargetType).NotEmpty().MaximumLength(100);
    }
}
