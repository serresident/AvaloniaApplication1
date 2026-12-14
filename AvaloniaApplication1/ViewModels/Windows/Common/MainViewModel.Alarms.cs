using System.Linq;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Panels;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    public AlarmJournalViewModel? CreateJournal() => _alarms == null ? null : new(_alarms);

    public WidgetViewModelBase? LocateAlarm(AlarmEntry entry) =>
        LocateObject(entry.Widget,entry.Connection,entry.Address);

    public WidgetViewModelBase? LocateObject(System.Guid? widget, string? connection = null, string? address = null)
    {
        foreach (var screen in new[] { _mainDashboard, _mimicDashboard }
            .Concat(ActiveChildWindows.Select(x => x.Content as DashboardViewModel)))
        {
            if (screen == null) continue;
            var target = screen.Widgets.FirstOrDefault(w => widget != null
                ? w.Id == widget
                : connection != null && address != null &&
                  w.Source?.ConnId == connection && w.Source.Address == address);
            if (target == null) continue;
            if (screen == _mainDashboard) ShowDashboard();
            else if (screen == _mimicDashboard) { if (_user?.Rights.Mimic==false) return null; ShowMimic(); }
            else ActiveChildWindows.First(x => x.Content == screen).BringToFrontAction?.Invoke();
            screen.ClearSelection();
            target.IsSelected = true;
            screen.UpdateSelectedWidgetsInfo();
            return target;
        }
        return null;
    }
}
