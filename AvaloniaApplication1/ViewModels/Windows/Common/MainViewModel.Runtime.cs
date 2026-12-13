using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    [ObservableProperty] private string _alarmBanner = "Аварии · нет данных";
    [ObservableProperty] private string _sourceDetails = "Проверка связи";
    [ObservableProperty] private string _operatorName = "Гость";
    private int _alarmRevision = -1;
    private string? _lastAlarm;

    private void RefreshRuntime()
    {
        RefreshNotifications();
        if (_alarms != null && _alarmRevision != _alarms.Revision)
        {
            _alarmRevision = _alarms.Revision;
            var current = _alarms.Entries().FirstOrDefault(a => !a.Archived && a.Restored == null);
            _lastAlarm = current == null ? null : $"{current.Time}   {current.Title}   ·   {current.Status}";
        }
        AlarmBanner = _lastAlarm ?? ActiveAlarmsText;
        var sources = _dataCoreService.GetDriverConnectionStates();
        SourceDetails = IsSimulationRunning ? "Симуляция" : sources.Count == 0 ? "Нет подключений" :
            string.Join("    ", sources.Select(s => s.Key + (s.Value ? " · онлайн" : " · офлайн")));
    }
}
