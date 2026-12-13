namespace AvaloniaApplication1.Services;

public readonly record struct AlarmSummary(int Count, bool Available)
{
    public string Text => Available ? $"Аварии · {Count}"
        : Count > 0 ? $"Аварии · {Count} · нет данных" : "Аварии · нет данных";
}

public interface IAlarmNotificationService
{
    void Raise(string key, string title, string message);
    void Resolve(string key);
    void Reset();
    AlarmSummary GetSummary(bool simulation, int configured, int drivers, int connected);
}
