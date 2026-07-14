namespace LiveChat.Contracts.Requests;

public class CreateMessageRequest
{
    public string Username { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
