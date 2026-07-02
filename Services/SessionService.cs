using GeminiGuiApp.Models;

namespace GeminiGuiApp.Services;

/// <summary>
/// Persists and retrieves chat sessions (save/restore/export/import/search).
/// Implemented in Phase 9 - Session Manager.
/// </summary>
public interface ISessionService
{
    Task SaveAsync(SessionModel session, CancellationToken cancellationToken);
    Task<SessionModel?> LoadAsync(Guid sessionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<SessionModel>> ListAsync(CancellationToken cancellationToken);
    Task ExportAsync(Guid sessionId, string destinationPath, CancellationToken cancellationToken);
    Task<SessionModel> ImportAsync(string sourcePath, CancellationToken cancellationToken);
}

/// <inheritdoc cref="ISessionService"/>
public sealed class SessionService : ISessionService
{
    public Task SaveAsync(SessionModel session, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 9 - Session Manager.");

    public Task<SessionModel?> LoadAsync(Guid sessionId, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 9 - Session Manager.");

    public Task<IReadOnlyList<SessionModel>> ListAsync(CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 9 - Session Manager.");

    public Task ExportAsync(Guid sessionId, string destinationPath, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 9 - Session Manager.");

    public Task<SessionModel> ImportAsync(string sourcePath, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 9 - Session Manager.");
}
