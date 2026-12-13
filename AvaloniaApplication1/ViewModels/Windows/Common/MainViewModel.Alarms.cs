using System.Linq;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Panels;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    public AlarmJournalViewModel? CreateJournal() => _alarms == null ? null : new(_alarms);

    public WidgetViewModelBase? LocateAlarm(AlarmEntry entry)
    {
        foreach (var screen in new[] { _mainDashboard, _mimicDashboard }
            .Concat(ActiveChildWindows.Select(x => x.Content as DashboardViewModel)))
        {
            if (screen == null) continue;
            var target = screen.Widgets.FirstOrDefault(w => entry.Widget != null
                ? w.Id == entry.Widget
                : entry.Connection != null && entry.Address != null &&
                  w.Source?.ConnId == entry.Connection && w.Source.Address == entry.Address);
            if (target == null) continue;
            if (screen == _mainDashboard) ShowDashboard();
            else if (screen == _mimicDashboard) ShowMimic();
            else ActiveChildWindows.First(x => x.Content == screen).BringToFrontAction?.Invoke();
            screen.ClearSelection();
            target.IsSelected = true;
            screen.UpdateSelectedWidgetsInfo();
            return target;
        }
        return null;
    }
}
