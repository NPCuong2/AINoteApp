using AINoteApp.Domain.Enums;

namespace AINoteApp.Application.DTOs;

public record FolderDto(
    Guid Id,
    string Name,
    string? Color,
    Guid? ParentId,
    Guid UserId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record TagDto(
    Guid Id,
    string Name,
    string? Color,
    Guid UserId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CommentDto(
    Guid Id,
    Guid NoteId,
    Guid UserId,
    string Content,
    Guid? ParentId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record AttachmentDto(
    Guid Id,
    Guid NoteId,
    string FileUrl,
    string FileType,
    long FileSize,
    string? OcrText,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record MindmapDto(
    Guid Id,
    Guid NoteId,
    Guid UserId,
    string MermaidCode,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record WorkspaceDto(
    Guid Id,
    Guid OwnerId,
    string Name,
    string? Description,
    PlanType PlanType,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record SubscriptionDto(
    Guid Id,
    Guid UserId,
    PlanType PlanType,
    DateTime StartDate,
    DateTime EndDate,
    SubscriptionStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record NotificationDto(
    Guid Id,
    Guid UserId,
    string Type,
    string Title,
    string Content,
    bool IsRead,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record AiLogDto(
    Guid Id,
    Guid UserId,
    Guid? NoteId,
    string ActionType,
    int TokensUsed,
    DateTime CreatedAt);

public record AuditLogDto(
    Guid Id,
    Guid UserId,
    string Action,
    string TargetType,
    Guid? TargetId,
    string? IpAddress,
    string? UserAgent,
    DateTime CreatedAt);

public record WorkspaceMemberDto(
    Guid WorkspaceId,
    Guid UserId,
    WorkspaceMemberRole Role,
    DateTime JoinedAt);

public record NoteTagDto(
    Guid NoteId,
    Guid TagId);
