namespace GeminiGuiApp.Models;

/// <summary>A saved conversation/session that can be restored, exported, or imported.</summary>
public sealed class SessionModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string? ProjectPath { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.Now;
    public DateTimeOffset LastModifiedAt { get; set; } = DateTimeOffset.Now;
    public List<ChatMessage> Messages { get; init; } = new();
}
