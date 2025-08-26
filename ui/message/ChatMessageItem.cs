namespace LinkToolAddin.message;

public class ChatMessageItem : MessageListItem
{
    public string id { get; set; }
    public string role { get; set; }
    public string content { get; set; }
    public MessageType type { get; set; }
    
    public long accumulateTokens { get; set; }
}