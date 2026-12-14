using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services;

public enum AlarmPriority { High, Normal }

public sealed record AlarmEntry(Guid Id, string Key, string Title, string Message, AlarmPriority Priority,
    Guid? Widget, string? Connection, string? Address, DateTimeOffset Raised, DateTimeOffset? Acknowledged = null,
    DateTimeOffset? Restored = null, bool Archived = false)
{
    public string Time => Raised.ToLocalTime().ToString("dd.MM.yy HH:mm:ss");
    public string PriorityText => Priority == AlarmPriority.High ? "Высокий" : "Обычный";
    public bool IsHigh => Priority == AlarmPriority.High;
    public string Status => Archived ? "Неизвестно" : Restored != null ? "Восстановлено" :
        Acknowledged != null ? "Квитировано" : "Активна";
    public bool CanAcknowledge => !Archived && Acknowledged == null;
    public string Details => $"{Message}\nКвитирование  {Format(Acknowledged)}     Восстановление  {Format(Restored)}";
    private static string Format(DateTimeOffset? time) => time?.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss") ?? "—";
}

public sealed class AlarmNotificationService(AlarmHistoryStore? store = null) : IAlarmNotificationService
{
    private readonly object _gate = new();
    private readonly Dictionary<string, AlarmEntry> _active = new();
    private readonly List<AlarmEntry> _history = new();
    private string? _project;
    private int _generation;
    private volatile int _revision;
    public int Revision => _revision;
    public string? StorageError => store?.Error;

    public void Raise(string key, string title, string message, Guid? widget = null,
        AlarmPriority priority = AlarmPriority.High, string? connection = null, string? address = null)
    {
        lock (_gate)
        {
            if (_active.ContainsKey(key)) return;
            _active.Add(key, new(Guid.NewGuid(), key, title, message, priority, widget, connection, address, DateTimeOffset.UtcNow));
            Changed();
        }
    }

    public void Resolve(string key) => End(key, restored: true);
    public void Detach(string key) => End(key, restored: false);

    private void End(string key, bool restored)
    {
        lock (_gate)
        {
            if (!_active.Remove(key, out var entry)) return;
            _history.Insert(0, restored ? entry with { Restored = DateTimeOffset.UtcNow }
                : entry with { Archived = true });
            if (_history.Count > 1000) _history.RemoveAt(1000);
            Changed();
        }
    }

    public bool Acknowledge(Guid id)
    {
        lock (_gate)
        {
            var item = _active.Values.FirstOrDefault(x => x.Id == id) ?? _history.Find(x => x.Id == id);
            if (item?.CanAcknowledge != true) return false;
            var updated = item with { Acknowledged = DateTimeOffset.UtcNow };
            if (item.Restored == null) _active[item.Key] = updated;
            else _history[_history.IndexOf(item)] = updated;
            Changed();
            return true;
        }
    }

    public AlarmEntry[] Entries()
    {
        lock (_gate) return _active.Values.OrderByDescending(x => x.Raised).Concat(_history).ToArray();
    }

    private void Changed()
    {
        _revision++;
        if (_project != null && store != null) store.Enqueue(_project, Entries());
    }

    public void Reset()
    {
        lock (_gate)
        {
            _generation++;
            _project = null;
            _active.Clear();
            _history.Clear();
            _revision++;
        }
    }

    public async Task OpenProjectAsync(string path)
    {
        int generation;
        lock (_gate) { Reset(); generation = _generation; }
        var rows = store == null ? Array.Empty<AlarmEntry>() : await store.ReadAsync(path);
        lock (_gate)
        {
            if (generation != _generation) return;
            _project = path;
            _history.AddRange(rows.Take(1000).Select(x => x.Restored == null ? x with { Archived = true } : x));
            _revision++;
        }
    }

    public void SaveAs(string path)
    {
        lock (_gate) { _project = path; Changed(); }
    }

    public AlarmSummary GetSummary(bool simulation, int configured, int drivers, int connected)
    {
        lock (_gate) return new(_active.Count, simulation || (configured > 0 && drivers == configured && connected == drivers));
    }
}
