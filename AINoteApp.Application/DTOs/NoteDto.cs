namespace AINoteApp.Application.DTOs;

public record NoteDto(
    Guid Id, string Title, string Content,
    bool IsPinned, Guid UserId, Guid? FolderId,
    DateTime CreatedAt, DateTime? UpdatedAt);
