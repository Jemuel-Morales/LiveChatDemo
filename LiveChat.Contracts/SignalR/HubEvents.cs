namespace LiveChat.Contracts.SignalR;

public static class HubEvents
{
    public const string ReceiveMessage = nameof(ReceiveMessage);
    public const string OnlineUsersUpdated = nameof(OnlineUsersUpdated);
    public const string SystemMessage = nameof(SystemMessage);
}
