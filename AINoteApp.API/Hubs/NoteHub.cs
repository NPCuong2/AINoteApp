using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AINoteApp.API.Hubs;

[Authorize]
public class NoteHub : Hub
{
    // Client join vào room của note
    public async Task JoinNote(string noteId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, noteId);
        await Clients.OthersInGroup(noteId).SendAsync("UserJoined", new
        {
            userId = Context.UserIdentifier,
            connectionId = Context.ConnectionId
        });
    }

    // Client rời room
    public async Task LeaveNote(string noteId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, noteId);
        await Clients.OthersInGroup(noteId).SendAsync("UserLeft", new
        {
            userId = Context.UserIdentifier
        });
    }

    // Broadcast thay đổi nội dung
    public async Task ContentUpdate(string noteId, string delta, int cursorPosition)
    {
        await Clients.OthersInGroup(noteId).SendAsync("ContentSynced", new
        {
            delta,
            cursorPosition,
            fromUserId = Context.UserIdentifier,
            timestamp = DateTime.UtcNow
        });
    }

    // Broadcast vị trí con trỏ
    public async Task CursorMove(string noteId, int position)
    {
        await Clients.OthersInGroup(noteId).SendAsync("CursorUpdated", new
        {
            userId = Context.UserIdentifier,
            position
        });
    }

    // Typing indicator
    public async Task TypingIndicator(string noteId, bool isTyping)
    {
        await Clients.OthersInGroup(noteId).SendAsync("TypingIndicator", new
        {
            userId = Context.UserIdentifier,
            isTyping
        });
    }

    // Thêm comment
    public async Task AddComment(string noteId, string text, string selectionRange)
    {
        await Clients.Group(noteId).SendAsync("NewComment", new
        {
            text,
            userId = Context.UserIdentifier,
            selectionRange,
            timestamp = DateTime.UtcNow
        });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Broadcast user left to all groups (simplified)
        await base.OnDisconnectedAsync(exception);
    }
}