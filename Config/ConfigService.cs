using Newtonsoft.Json;
using Serilog;

namespace GeminiGuiApp.Config;

/// <summary>
/// Loads and persists <see cref="AppConfig"/> as JSON under the user's
/// AppData folder. <see cref="Current"/> is cached in memory after
/// <see cref="LoadAsync"/> so services can read it synchronously.
/// </summary>
public interface IConfigService
{
    /// <summary>The currently loaded configuration. Defaults until <see cref="LoadAsync"/> runs.</summary>
    AppConfig Current { get; }

    Task LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(CancellationToken cancellationToken = default);
}

/// <inheritdoc cref="IConfigService"/>
public sealed class ConfigService : IConfigService
{
    private static readonly string ConfigDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GeminiGuiApp");

    private static readonly string ConfigFilePath = Path.Combine(ConfigDirectory, "config.json");

    public AppConfig Current { get; private set; } = new();

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(ConfigFilePath))
            {
                Log.Information("No config file found at {Path}; using defaults.", ConfigFilePath);
                return;
            }

            string json = await File.ReadAllTextAsync(ConfigFilePath, cancellationToken).ConfigureAwait(false);
            var loaded = JsonConvert.DeserializeObject<AppConfig>(json);

            if (loaded is not null)
            {
                Current = loaded;
                Log.Information("Loaded config from {Path}.", ConfigFilePath);
            }
        }
        catch (Exception ex)
        {
            // Never let a corrupt/unreadable config file crash startup -
            // fall back to defaults and let the user fix it via Settings (Phase 10).
            Log.Warning(ex, "Failed to load config from {Path}; falling back to defaults.", ConfigFilePath);
            Current = new AppConfig();
        }
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            Directory.CreateDirectory(ConfigDirectory);
            string json = JsonConvert.SerializeObject(Current, Formatting.Indented);
            await File.WriteAllTextAsync(ConfigFilePath, json, cancellationToken).ConfigureAwait(false);
            Log.Information("Saved config to {Path}.", ConfigFilePath);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to save config to {Path}.", ConfigFilePath);
            throw;
        }
    }
}
