using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services;

public sealed class AlarmHistoryStore(string directory, IApplicationLogger? logger = null) : IAsyncDisposable
{
    private readonly object _gate = new();
    private Task _pending = Task.CompletedTask;
    private volatile string? _error;
    public string? Error => _error;

    private string FileName(string project)
    {
        var path = Path.GetFullPath(project);
        if (OperatingSystem.IsWindows()) path = path.ToUpperInvariant();
        return Path.Combine(directory, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path))) + ".json");
    }

    public void Enqueue(string project, AlarmEntry[] rows)
    {
        lock (_gate)
        {
            var previous = _pending;
            _pending = Task.Run(async () =>
            {
                await previous;
                try
                {
                    Directory.CreateDirectory(directory);
                    var file = FileName(project);
                    var temporary = file + ".tmp";
                    await using (var stream = File.Create(temporary))
                        await JsonSerializer.SerializeAsync(stream, rows);
                    File.Move(temporary, file, true);
                    _error = null;
                }
                catch (Exception ex)
                {
                    _error = "Не удалось сохранить журнал";
                    logger?.Error(nameof(AlarmHistoryStore), _error, ex);
                }
            });
        }
    }

    public async Task<AlarmEntry[]> ReadAsync(string project)
    {
        await FlushAsync();
        try
        {
            var file = FileName(project);
            _error = null;
            if (!File.Exists(file)) return [];
            await using var stream = File.OpenRead(file);
            return await JsonSerializer.DeserializeAsync<AlarmEntry[]>(stream) ?? [];
        }
        catch (Exception ex)
        {
            _error = "Не удалось прочитать журнал";
            logger?.Error(nameof(AlarmHistoryStore), _error, ex);
            return [];
        }
    }

    private Task FlushAsync() { lock (_gate) return _pending; }
    public ValueTask DisposeAsync() => new(FlushAsync());
}
