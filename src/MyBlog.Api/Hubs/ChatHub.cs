using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MyBlog.Api.Data;
using MyBlog.Shared.DTOs;
using MyBlog.Shared.Models;
using System.Security.Claims;

namespace MyBlog.Api.Hubs;

[Authorize] // Locks down the socket. Unauthenticated sockets are dropped instantly.
public class ChatHub : Hub
{
    private readonly AppDbContext _db;

    public ChatHub(AppDbContext db) => _db = db;

    // Triggered when a user clicks on a channel in the UI sidebar
    public async Task JoinChannel(int channelId)
    {
        // Place the socket connection string into an isolated SignalR messaging room
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Channel_{channelId}");
    }

    public async Task LeaveChannel(int channelId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Channel_{channelId}");
    }

    // Triggered when a user submits a message to a channel
    public async Task SendMessage(int channelId, string content)
    {
        var rawUserId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

        if (string.IsNullOrWhiteSpace(rawUserId) || string.IsNullOrWhiteSpace(content)) return;

        var message = new ChannelMessageModel
        {
            ChannelId = channelId,
            UserId = int.Parse(rawUserId),
            Content = content,
            Timestamp = DateTime.UtcNow
        };

        _db.ChannelMessages.Add(message);
        await _db.SaveChangesAsync();

        // Broadcast the mapped DTO to every active socket currently listening in that specific room
        var broadcastPayload = new MessageReceiveDto(message.Id, channelId, content, username, message.Timestamp);
        await Clients.Group($"Channel_{channelId}").SendAsync("ReceiveMessage", broadcastPayload);
    }
}