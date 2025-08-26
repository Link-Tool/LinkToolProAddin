namespace LinkToolAddin.message;

public enum MessageType
{
    TOOL_MESSAGE,
    CHAT_MESSAGE,
    REASON_MESSAGE,
    END_TAG,
    WARNING,
    ERROR,
    END_ALL
}

public interface MessageListItem
{
    string id { get; set; }
    string role { get; set; }
    string content { get; set; }
    MessageType type { get; set; }
    long accumulateTokens { get; set; }
}