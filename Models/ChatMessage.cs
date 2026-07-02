namespace GeminiGuiApp.Models;

/// <summary>Who authored a chat message.</summary>
public enum ChatRole
{
    User,
    Assistant,
    System
}

/// <summary>A single message within a conversation.</summary>
public sealed class ChatMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required ChatRole Role { get; init; }
    public required string Content { get; set; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public bool IsStreaming { get; set; }
}
