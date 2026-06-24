using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AINoteApp.Application.Features.Entities;

public record GetNoteTagsQuery(Guid NoteId, Guid UserId) : IRequest<IReadOnlyList<NoteTagDto>>;
public record AddNoteTagCommand(Guid NoteId, Guid TagId, Guid UserId) : IRequest<NoteTagDto>;
public record RemoveNoteTagCommand(Guid NoteId, Guid TagId, Guid UserId) : IRequest;

public record GetWorkspaceMembersQuery(Guid WorkspaceId, Guid ActorUserId) : IRequest<IReadOnlyList<WorkspaceMemberDto>>;
public record AddWorkspaceMemberCommand(Guid WorkspaceId, Guid ActorUserId, Guid UserId, WorkspaceMemberRole Role) : IRequest<WorkspaceMemberDto>;
public record UpdateWorkspaceMemberCommand(Guid WorkspaceId, Guid ActorUserId, Guid UserId, WorkspaceMemberRole Role) : IRequest<WorkspaceMemberDto>;
public record RemoveWorkspaceMemberCommand(Guid WorkspaceId, Guid ActorUserId, Guid UserId) : IRequest;

public class NoteTagHandlers :
    IRequestHandler<GetNoteTagsQuery, IReadOnlyList<NoteTagDto>>,
    IRequestHandler<AddNoteTagCommand, NoteTagDto>,
    IRequestHandler<RemoveNoteTagCommand>
{
    private readonly INoteTagRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly IGenericRepository<Tag> _tags;

    public NoteTagHandlers(INoteTagRepository repo, IUnitOfWork uow, IGenericRepository<Tag> tags)
    {
        _repo = repo;
        _uow = uow;
        _tags = tags;
    }

    public async Task<IReadOnlyList<NoteTagDto>> Handle(GetNoteTagsQuery request, CancellationToken ct)
    {
        await EnsureNoteAndTagOwnerAsync(request.NoteId, null, request.UserId, ct);
        return (await _repo.GetByNoteAsync(request.NoteId, ct)).Select(ToDto).ToList();
    }

    public async Task<NoteTagDto> Handle(AddNoteTagCommand request, CancellationToken ct)
    {
        await EnsureNoteAndTagOwnerAsync(request.NoteId, request.TagId, request.UserId, ct);
        var existing = await _repo.GetAsync(request.NoteId, request.TagId, ct);
        if (existing is not null)
        {
            return ToDto(existing);
        }

        var entity = new NoteTag { NoteId = request.NoteId, TagId = request.TagId };
        await _repo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(RemoveNoteTagCommand request, CancellationToken ct)
    {
        await EnsureNoteAndTagOwnerAsync(request.NoteId, request.TagId, request.UserId, ct);
        await _repo.DeleteAsync(request.NoteId, request.TagId, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static NoteTagDto ToDto(NoteTag x) => new(x.NoteId, x.TagId);

    private async Task EnsureNoteAndTagOwnerAsync(Guid noteId, Guid? tagId, Guid userId, CancellationToken ct)
    {
        var note = await _uow.Notes.GetByIdAsync(noteId, ct) ?? throw new NotFoundException("Note", noteId);
        if (note.UserId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập note này.");

        if (!tagId.HasValue)
            return;

        var tag = await _tags.GetByIdAsync(tagId.Value, ct) ?? throw new NotFoundException("Tag", tagId.Value);
        if (tag.UserId != userId)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập tag này.");
    }
}

public class WorkspaceMemberHandlers :
    IRequestHandler<GetWorkspaceMembersQuery, IReadOnlyList<WorkspaceMemberDto>>,
    IRequestHandler<AddWorkspaceMemberCommand, WorkspaceMemberDto>,
    IRequestHandler<UpdateWorkspaceMemberCommand, WorkspaceMemberDto>,
    IRequestHandler<RemoveWorkspaceMemberCommand>
{
    private readonly IWorkspaceMemberRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly IGenericRepository<Workspace> _workspaces;

    public WorkspaceMemberHandlers(IWorkspaceMemberRepository repo, IUnitOfWork uow, IGenericRepository<Workspace> workspaces)
    {
        _repo = repo;
        _uow = uow;
        _workspaces = workspaces;
    }

    public async Task<IReadOnlyList<WorkspaceMemberDto>> Handle(GetWorkspaceMembersQuery request, CancellationToken ct)
    {
        await EnsureCanManageWorkspaceAsync(request.WorkspaceId, request.ActorUserId, requireWrite: false, ct);
        return (await _repo.GetByWorkspaceAsync(request.WorkspaceId, ct)).Select(ToDto).ToList();
    }

    public async Task<WorkspaceMemberDto> Handle(AddWorkspaceMemberCommand request, CancellationToken ct)
    {
        await EnsureCanManageWorkspaceAsync(request.WorkspaceId, request.ActorUserId, requireWrite: true, ct);
        var existing = await _repo.GetAsync(request.WorkspaceId, request.UserId, ct);
        if (existing is not null)
        {
            return ToDto(existing);
        }

        var entity = new WorkspaceMember
        {
            WorkspaceId = request.WorkspaceId,
            UserId = request.UserId,
            Role = request.Role
        };
        await _repo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<WorkspaceMemberDto> Handle(UpdateWorkspaceMemberCommand request, CancellationToken ct)
    {
        await EnsureCanManageWorkspaceAsync(request.WorkspaceId, request.ActorUserId, requireWrite: true, ct);
        var entity = await _repo.GetAsync(request.WorkspaceId, request.UserId, ct)
            ?? throw new NotFoundException("WorkspaceMember", $"{request.WorkspaceId}:{request.UserId}");
        entity.Role = request.Role;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task Handle(RemoveWorkspaceMemberCommand request, CancellationToken ct)
    {
        await EnsureCanManageWorkspaceAsync(request.WorkspaceId, request.ActorUserId, requireWrite: true, ct);
        await _repo.DeleteAsync(request.WorkspaceId, request.UserId, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static WorkspaceMemberDto ToDto(WorkspaceMember x) => new(x.WorkspaceId, x.UserId, x.Role, x.JoinedAt);

    private async Task EnsureCanManageWorkspaceAsync(Guid workspaceId, Guid actorUserId, bool requireWrite, CancellationToken ct)
    {
        var workspace = await _workspaces.GetByIdAsync(workspaceId, ct) ?? throw new NotFoundException("Workspace", workspaceId);
        if (workspace.OwnerId == actorUserId)
            return;

        var member = await _repo.GetAsync(workspaceId, actorUserId, ct);
        if (member is null)
            throw new UnauthorizedAccessException("Bạn không có quyền truy cập workspace này.");

        if (!requireWrite)
            return;

        if (member.Role is WorkspaceMemberRole.Owner or WorkspaceMemberRole.Admin)
            return;

        throw new UnauthorizedAccessException("Bạn không có quyền quản lý member của workspace này.");
    }
}

public class AddNoteTagCommandValidator : AbstractValidator<AddNoteTagCommand>
{
    public AddNoteTagCommandValidator()
    {
        RuleFor(x => x.NoteId).NotEmpty();
        RuleFor(x => x.TagId).NotEmpty();
    }
}

public class AddWorkspaceMemberCommandValidator : AbstractValidator<AddWorkspaceMemberCommand>
{
    public AddWorkspaceMemberCommandValidator()
    {
        RuleFor(x => x.WorkspaceId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class UpdateWorkspaceMemberCommandValidator : AbstractValidator<UpdateWorkspaceMemberCommand>
{
    public UpdateWorkspaceMemberCommandValidator()
    {
        RuleFor(x => x.WorkspaceId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}
