namespace LiveChat.Client.WPF.Models;

public class ChatMessage
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsSystemMessage { get; set; }
}
