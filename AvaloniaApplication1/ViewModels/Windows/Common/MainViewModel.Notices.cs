using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private readonly NotificationCenter _fallbackNotices=new();
    private NotificationCenter Center => (_logger as FileApplicationLogger)?.Notices ?? _fallbackNotices;
    [ObservableProperty] private bool _noticesVisible;
    [ObservableProperty] private string[] _events=[];
    [ObservableProperty] private string _connectionsSummary="";

    [RelayCommand] private void Notices() { NoticesVisible=true; RefreshRuntime(); }
    [RelayCommand] private void HideNotices() => NoticesVisible=false;
    private void RefreshNotifications()
    {
        var states=_dataCoreService.GetDriverConnectionStates();
        foreach (var pair in states) Center.Connection(pair.Key,pair.Value);
        if (!NoticesVisible) return;
        ConnectionsSummary=states.Count==0 ? "Нет активных драйверов" :
            string.Join("    ",states.Select(p => NotificationCenter.Clean(p.Key)+(p.Value ? " • онлайн" : " • нет связи")));
        var rows=Center.Snapshot().DefaultIfEmpty("Событий нет").ToArray();
        if (!Events.SequenceEqual(rows)) Events=rows;
    }
}
