namespace GeminiGuiApp.Services;

/// <summary>
/// File-system operations for the Project Explorer and File Preview features:
/// listing directories (with ignore rules for .git/node_modules/bin/obj/hidden),
/// reading files, and create/rename/delete. Implemented in Phase 5 (explorer)
/// and Phase 6 (preview).
/// </summary>
public interface IFileService
{
    Task<IReadOnlyList<string>> GetDirectoryEntriesAsync(string path, CancellationToken cancellationToken);
    Task<string> ReadFileAsync(string path, CancellationToken cancellationToken);
    Task CreateFileAsync(string path, CancellationToken cancellationToken);
    Task RenameAsync(string oldPath, string newPath, CancellationToken cancellationToken);
    Task DeleteAsync(string path, CancellationToken cancellationToken);
}

/// <inheritdoc cref="IFileService"/>
public sealed class FileService : IFileService
{
    private static readonly HashSet<string> IgnoredFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", "node_modules", "bin", "obj"
    };

    public Task<IReadOnlyList<string>> GetDirectoryEntriesAsync(string path, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 5 - Project Explorer.");

    public Task<string> ReadFileAsync(string path, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 6 - File Preview.");

    public Task CreateFileAsync(string path, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 5 - Project Explorer.");

    public Task RenameAsync(string oldPath, string newPath, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 5 - Project Explorer.");

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
        => throw new NotImplementedException("Implemented in Phase 5 - Project Explorer.");
}
