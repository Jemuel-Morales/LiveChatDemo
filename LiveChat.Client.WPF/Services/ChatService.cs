using System.Net.Http;
using System.Net.Http.Json;
using LiveChat.Client.WPF.Models;
using LiveChat.Contracts.Requests;
using LiveChat.Contracts.Responses;
using LiveChat.Contracts.SignalR;
using Microsoft.AspNetCore.SignalR.Client;

namespace LiveChat.Client.WPF.Services;

public class ChatService(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient();

    private HubConnection? _connection;

    private const string ApiBaseUrl = "https://localhost:7006"; // Replace with your API base URL

    public event Action<ChatMessage>? MessageRecieved;

    public event Action? Connected;
    public event Action? Reconnecting;
    public event Action? Reconnected;
    public event Action? Disconnected;

    public event Action<List<OnlineUser>>? OnlineUsersUpdated;

    public async Task StartAsync(string username)
    {
        _connection = new HubConnectionBuilder()
            .WithUrl($"{ApiBaseUrl}/chatHub")
            .WithAutomaticReconnect()
            .Build();

        _connection.Reconnecting += error =>
        {
            Reconnecting?.Invoke();
            return Task.CompletedTask;
        };

        _connection.Reconnected += error =>
        {
            Reconnected?.Invoke();
            return Task.CompletedTask;
        };

        _connection.Closed += error =>
        {
            Disconnected?.Invoke();
            return Task.CompletedTask;
        };

        _connection.On<long, string, string, DateTime>("RecieveMessage", (id, username, content, sentAt) =>
        {
            MessageRecieved?.Invoke(new ChatMessage
            {
                Id = id,
                Username = username,
                Content = content,
                SentAt = sentAt
            });
        });

        _connection.On<List<OnlineUserResponse>>("OnlineUsersUpdated", users =>
        {
            List<OnlineUser> list = users
                .Select(x => new OnlineUser
                {
                    Username = x.Username,
                })
                .ToList();

            OnlineUsersUpdated?.Invoke(list);
        });

        _connection.On<SystemMessageResponse>(HubEvents.SystemMessage, response =>
        {
            MessageRecieved?.Invoke(new ChatMessage
            {
                Content = response.Message,
                SentAt = response.CreatedAt,
                IsSystemMessage = true
            });
        });

        await _connection.StartAsync();

        await _connection.InvokeAsync("Register", username);

        Connected?.Invoke();
    }

    public async Task SendMessageAsync(string username, string message)
    {
        CreateMessageRequest request = new()
        {
            Username = username,
            Content = message
        };

        await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/api/messages", request);
    }

    public async Task<List<ChatMessage>> GetMessagesAsync()
    {
        List<ChatMessage>? messages = await _httpClient.GetFromJsonAsync<List<ChatMessage>>($"{ApiBaseUrl}/api/messages");

        if (messages is null)
            return [];

        return messages.Select(x => new ChatMessage
        {
            Id = x.Id,
            Username = x.Username,
            Content = x.Content,
            SentAt = x.SentAt,
        }).ToList();
    }
}
