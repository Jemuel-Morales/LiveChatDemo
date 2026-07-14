namespace LiveChat.Contracts.Responses;

public class SystemMessageResponse
{
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
