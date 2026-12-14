using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Platform;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly IApplicationLogger? _logger;
        private string _configFilePath = "config.json";

        private readonly ProjectRecovery? _recovery;
        public ConfigurationService(IApplicationLogger? logger = null, ProjectRecovery? recovery = null)
        {
            _logger = logger;
            _recovery = recovery;
        }
        public string CurrentFilePath
        {
            get => _configFilePath;
            set => _configFilePath = string.IsNullOrWhiteSpace(value) ? "config.json" : value;
        }

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private readonly System.Threading.SemaphoreSlim _io = new(1, 1);

        public async Task<HmiConfiguration> LoadConfigurationAsync(string? filePath = null)
        {
            await _io.WaitAsync();
            var path = string.IsNullOrWhiteSpace(filePath) ? CurrentFilePath : filePath;
            try
            {
                HmiConfiguration config;
                try
                {
                    await using var input = File.OpenRead(path);
                    config = await JsonSerializer.DeserializeAsync<HmiConfiguration>(input, _jsonOptions)
                        ?? throw new JsonException("Empty project.");
                }
                catch (FileNotFoundException) when (string.IsNullOrWhiteSpace(filePath))
                {
                    config = await GetDefaultConfigurationAsync();
                    await WriteProjectAsync(config, path, createOnly: true);
                    return config;
                }

                if (config.SchemaVersion is < 1 or > ConfigMigrationService.CurrentSchemaVersion)
                    throw new InvalidDataException("Неподдерживаемая версия формата проекта");
                if (ConfigMigrationService.NeedsMigration(config))
                {
                    config = ConfigMigrationService.Migrate(config, path, _logger);
                    await WriteProjectAsync(config, path);
                }
                CurrentFilePath = path;
                return config;
            }
            catch (Exception ex)
            {
                _logger?.Error("ConfigurationService", $"Failed to load {path}.", ex);
                throw;
            }
            finally
            {
                _io.Release();
            }
        }

        public async Task SaveConfigurationAsync(HmiConfiguration config, string? filePath = null)
        {
            await _io.WaitAsync();
            var path = string.IsNullOrWhiteSpace(filePath) ? CurrentFilePath : filePath;
            try
            {
                await WriteProjectAsync(config, path);
                CurrentFilePath = path;
            }
            catch (Exception ex)
            {
                _logger?.Error("ConfigurationService", $"Failed to save {path}.", ex);
                throw;
            }
            finally
            {
                _io.Release();
            }
        }

        private async Task WriteProjectAsync(HmiConfiguration config, string path, bool createOnly = false)
        {
            ArgumentNullException.ThrowIfNull(config);
            var target = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(target) ?? throw new IOException("Invalid project path.");
            Directory.CreateDirectory(directory);
            var temp = Path.Combine(directory, $".hmi-{Guid.NewGuid():N}.tmp");
            bool pending = false;
            try
            {
                await using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write,
                    FileShare.None, 65536, FileOptions.Asynchronous))
                {
                    pending = true;
                    await JsonSerializer.SerializeAsync(output, config, _jsonOptions);
                    await output.FlushAsync();
                }
                if (!createOnly && File.Exists(target))
                {
                    if (_recovery != null) await _recovery.BackupAsync(target);
                    File.Replace(temp, target, null);
                }
                else
                    File.Move(temp, target);
                pending = false;
            }
            finally
            {
                if (pending)
                {
                    try { File.Delete(temp); }
                    catch (Exception ex) { _logger?.Warning("ConfigurationService", $"Cannot clean up {temp}.", ex); }
                }
            }
        }

        private async Task<HmiConfiguration> GetDefaultConfigurationAsync()
        {
            try
            {
                var uri = new Uri("avares://AvaloniaApplication1/Assets/default_config.json");
                using var stream = AssetLoader.Open(uri);
                var config = await JsonSerializer.DeserializeAsync<HmiConfiguration>(stream, _jsonOptions);
                if (config != null && ConfigMigrationService.NeedsMigration(config))
                {
                    config = ConfigMigrationService.Migrate(config, null, _logger);
                }
                return config ?? new HmiConfiguration { SchemaVersion = ConfigMigrationService.CurrentSchemaVersion };
            }
            catch (Exception ex)
            {
                _logger?.Error("ConfigurationService", "Failed to load default configuration from assets.", ex);
                return new HmiConfiguration();
            }
        }
    }
}