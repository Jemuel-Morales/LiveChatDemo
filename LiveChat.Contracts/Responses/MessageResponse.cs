namespace LiveChat.Contracts.Responses;

public class MessageResponse
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
}
