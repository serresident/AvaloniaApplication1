using System.Collections.Concurrent;

namespace AvaloniaApplication1.Services;

public sealed class AlarmNotificationService : IAlarmNotificationService
{
    private readonly ConcurrentDictionary<string, (string Title, string Message)> _active = new();

    public void Raise(string key, string title, string message) =>
        _active.TryAdd(key, (title, message));

    public void Resolve(string key) => _active.TryRemove(key, out _);

    public void Reset() => _active.Clear();

    public AlarmSummary GetSummary(bool simulation, int configured, int drivers, int connected) =>
        new(_active.Count, simulation || (configured > 0 && drivers == configured && connected == drivers));
}
