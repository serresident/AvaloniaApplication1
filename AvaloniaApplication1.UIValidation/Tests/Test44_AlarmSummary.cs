using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestAlarmSummary()
    {
        var alarms = new AlarmNotificationService();
        void Check(int expected, bool available, int drivers = 2, int connected = 2, bool simulation = false)
        {
            var summary = alarms.GetSummary(simulation, 2, drivers, connected);
            if (summary != new AlarmSummary(expected, available) || summary.Text.Contains("нет данных") == available)
                throw new InvalidOperationException($"Unexpected alarm summary {summary}");
        }

        Check(0, false, 0, 0);
        Check(0, true);
        alarms.Raise("valve:1", "Valve", "Fault");
        alarms.Raise("valve:1", "Valve", "Fault");
        alarms.Raise("write:2", "Write", "Timeout");
        Check(2, true);
        Check(2, false, 2, 1);
        alarms.Resolve("valve:1");
        Check(1, true);
        alarms.Reset();
        Check(0, false, 1, 1);
        Check(0, true, 0, 0, true);
    }
}
