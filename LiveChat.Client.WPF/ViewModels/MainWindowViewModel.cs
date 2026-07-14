using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChat.Client.WPF.Models;
using LiveChat.Client.WPF.Services;

namespace LiveChat.Client.WPF.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly ChatService _chatService;

    public ObservableCollection<ChatMessage> Messages { get; } = [];
    public ObservableCollection<OnlineUser> OnlineUsers { get; } = [];

    [ObservableProperty]
    private bool isConnected;

    [ObservableProperty]
    private bool isConnecting;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
    private string username = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    private string message = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    private string status = "Disconnected";

    public string OnlineUsersTitle => $"Online Users ({OnlineUsers.Count})";
    public bool CanEditUsername => !IsConnected && !IsConnecting;

    public MainWindowViewModel(ChatService chatService)
    {
        _chatService = chatService;

        _chatService.MessageRecieved += OnMessageReceived;
        _chatService.Connected += () =>
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Status = "Connected";
            });
        };

        _chatService.Reconnecting += () =>
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Status = "Reconnecting...";
            });
        };

        _chatService.Reconnected += () =>
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Status = "Connected";
            });
        };

        _chatService.Disconnected += () =>
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Status = "Disconnected";
            });
        };

        _chatService.OnlineUsersUpdated += users =>
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                OnlineUsers.Clear();

                foreach (OnlineUser user in users)
                {
                    user.IsCurrentUser = user.Username == Username;

                    OnlineUsers.Add(user);
                }
            });
        };

        OnlineUsers.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(OnlineUsersTitle));
        };


    }

    partial void OnIsConnectedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditUsername));

        SendCommand.NotifyCanExecuteChanged();
        ConnectCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsConnectingChanged(bool value)
    {
        OnPropertyChanged(nameof(CanEditUsername));

        SendCommand.NotifyCanExecuteChanged();
        ConnectCommand.NotifyCanExecuteChanged();
    }


    private void OnMessageReceived(ChatMessage message)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            if (Messages.Any(x => x.Id == message.Id))
                return;

            Messages.Add(message);
        });
    }

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private async Task ConnectAsync()
    {
        IsConnecting = true;

        try
        {
            await _chatService.StartAsync(Username);

            List<ChatMessage> messages = await _chatService.GetMessagesAsync();

            Messages.Clear();

            foreach (ChatMessage message in messages)
            {
                Messages.Add(message);
            }

            IsConnected = true;
            Status = "Connected";
        }
        finally
        {
            IsConnecting = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendAsync()
    {
        await _chatService.SendMessageAsync(Username, Message);

        Message = string.Empty;
    }

    private bool CanSend()
        => IsConnected && !string.IsNullOrWhiteSpace(Message);

    private bool CanConnect()
        => !IsConnected && !IsConnecting && !string.IsNullOrWhiteSpace(Username);
}
