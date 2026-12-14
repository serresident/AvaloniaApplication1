using System;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services;

public readonly record struct AlarmSummary(int Count, bool Available)
{
    public string Text => Available ? $"Аварии · {Count}"
        : Count > 0 ? $"Аварии · {Count} · нет данных" : "Аварии · нет данных";
}

public interface IAlarmNotificationService
{
    void Raise(string key, string title, string message, Guid? widget = null,
        AlarmPriority priority = AlarmPriority.High, string? connection = null, string? address = null);
    Task OpenProjectAsync(string path);
    void SaveAs(string path);
    AlarmEntry[] Entries();
    bool Acknowledge(Guid id);
    int Revision { get; }
    string? StorageError { get; }
    void Resolve(string key);
    void Detach(string key);
    void Reset();
    AlarmSummary GetSummary(bool simulation, int configured, int drivers, int connected);
}
