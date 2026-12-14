using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Views.Windows.Common;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Windows.Common;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestAlarmWindow(MainViewModel main)
    {
        var target = main.Dashboard!.Widgets.First();
        var alarms = new AlarmNotificationService();
        alarms.Raise("ui", "Valve", "Test", target.Id);
        var journal = new AlarmJournalViewModel(alarms);
        var window = new AlarmJournalWindow { DataContext = journal, Navigate = e => main.LocateAlarm(e) == target };
        void Click(string label)
        {
            var button = window.GetVisualDescendants().OfType<Button>().Single(x => x.Content as string == label);
            var point = button.TranslatePoint(new Point(10, 10), window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
        }
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            Click("Квитировать");
            if (journal.Selected?.Acknowledged == null) throw new Exception("Alarm button did not acknowledge");
            Click("К объекту");
            if (window.IsVisible || !target.IsSelected) throw new Exception("Alarm navigation failed");
        }
        finally { if (window.IsVisible) window.Close(); }
    }

    private static async Task TestAlarmHistoryAsync()
    {
        var directory = Directory.CreateTempSubdirectory("alarm-test-");
        try
        {
            await using var store = new AlarmHistoryStore(directory.FullName);
            var service = new AlarmNotificationService(store);
            await service.OpenProjectAsync("a.json");
            service.Raise("a", "Valve", "P-1", priority: AlarmPriority.Normal);
            var vm = new AlarmJournalViewModel(service);
            vm.AcknowledgeCommand.Execute(null);
            if (vm.Selected?.Acknowledged == null || service.GetSummary(true, 0, 0, 0).Count != 1)
                throw new Exception("Acknowledgement cleared an active alarm");
            service.Resolve("a");
            service.Raise("b", "Write", "Failure");
            vm.Refresh();
            vm.Priority = 2;
            if (vm.Rows.Single().Restored == null) throw new Exception("Priority filter failed");
            vm.Priority = 0;
            vm.Search = "p-1";
            if (vm.Rows.Single().Key != "a") throw new Exception("Search failed");
            vm.Search = "";
            vm.State = 1;
            if (vm.Rows.Single().Key != "b") throw new Exception("Active filter failed");
            service.Raise("c", "Valve", "Detached");
            service.Detach("c");
            if (service.Entries().Single(x => x.Key == "c") is not { Archived: true, Restored: null })
                throw new Exception("Detaching a screen incorrectly restored an alarm");
            await service.OpenProjectAsync("b.json");
            if (service.Entries().Length != 0) throw new Exception("Project history leaked");
            var restarted = new AlarmNotificationService(store);
            await restarted.OpenProjectAsync("a.json");
            var rows = restarted.Entries();
            if (rows.Length != 3 || !rows[0].Archived || rows[0].Restored != null ||
                rows[2].Acknowledged == null || rows[2].Restored == null)
                throw new Exception("Alarm history did not survive restart");
        }
        finally { directory.Delete(true); }
    }
}
