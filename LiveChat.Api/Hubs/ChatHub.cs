using System.Collections.Concurrent;
using LiveChat.Contracts.Responses;
using LiveChat.Contracts.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace LiveChat.Api.Hubs;

public class ChatHub : Hub
{
    private static readonly ConcurrentDictionary<string, string> Users = new();

    public override async Task OnConnectedAsync() => await base.OnConnectedAsync();

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (Users.TryRemove(Context.ConnectionId, out string? username))
        {
            await Clients.All.SendAsync(HubEvents.SystemMessage, new SystemMessageResponse
            {
                Message = $"{username} left the chat.",
                CreatedAt = DateTime.UtcNow
            });
        }

        await BroadcastOnlineUsers();

        await base.OnDisconnectedAsync(exception);
    }

    public async Task Register(string username)
    {
        Users[Context.ConnectionId] = username;

        await BroadcastOnlineUsers();

        await Clients.Others.SendAsync(HubEvents.SystemMessage, new SystemMessageResponse
        {
            Message = $"{username} joined the chat.",
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task BroadcastOnlineUsers()
    {
        List<OnlineUserResponse> users = Users
            .Select(x => new OnlineUserResponse
            {
                Username = x.Value
            })
            .OrderBy(x => x.Username)
            .ToList();

        await Clients.All.SendAsync("OnlineUsersUpdated", users);
    }
}
