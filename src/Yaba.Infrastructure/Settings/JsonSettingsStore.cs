using System.Text.Json;
using Microsoft.Extensions.Logging;
using Yaba.Application;
using Yaba.Application.Dtos;
using Yaba.Application.Ports.Outbound;

namespace Yaba.Infrastructure.Settings;

public sealed class JsonSettingsStore(AppPaths paths, ILogger<JsonSettingsStore> logger)
    : ISettingsStore
{
    private readonly AppPaths _paths = paths;
    private readonly ILogger _logger = logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(_paths.SettingsPath))
            {
                _logger.LogWarning(
                    "'{SettingsPath}' not found, returning default values.",
                    _paths.SettingsPath
                );
                return new AppSettings();
            }

            await using FileStream stream = File.OpenRead(_paths.SettingsPath);
            AppSettings? loaded = await JsonSerializer.DeserializeAsync(
                stream,
                JsonSettingsContext.Default.AppSettings,
                cancellationToken
            );
            if (loaded is null)
            {
                _logger.LogWarning("Failed to deserialize {SettingsPath}", _paths.SettingsPath);
                return new AppSettings();
            }
            return loaded;
        }
        catch (JsonException ex)
        {
            string backupSettingsPath = Path.ChangeExtension(
                _paths.SettingsPath,
                $"{Path.GetExtension(_paths.SettingsPath)}.bak"
            );
            _logger.LogError(ex, "Invalid JSON file. {BackupPath}", backupSettingsPath);
            return new AppSettings();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            Directory.CreateDirectory(_paths.RootDirectory);
            string tempSettingsPath = Path.ChangeExtension(
                _paths.SettingsPath,
                $"{Path.GetExtension(_paths.SettingsPath)}.{Guid.NewGuid():N}.tmp"
            );
            await using (FileStream stream = File.Create(tempSettingsPath))
            {
                await JsonSerializer.SerializeAsync(
                    stream,
                    settings,
                    JsonSettingsContext.Default.AppSettings,
                    cancellationToken
                );
                await stream.FlushAsync(cancellationToken);
            }
            try
            {
                File.Move(tempSettingsPath, _paths.SettingsPath, overwrite: true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "failed to move file");
                throw;
            }
        }
        finally
        {
            _gate.Release();
        }
    }
}
