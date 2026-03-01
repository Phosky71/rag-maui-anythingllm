namespace RagMauiApp.Models;

public class ChatMessage
{
    public string Role { get; set; } = string.Empty; // "user" | "assistant"
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public List<SourceChunk>? Sources { get; set; }

    public bool IsUser => Role == "user";
}    