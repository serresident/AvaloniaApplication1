using System;
using System.Linq;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class AlarmJournalViewModel : ObservableObject
{
    private readonly IAlarmNotificationService _service;
    private int _revision = -1;
    [ObservableProperty] private string? _search;
    [ObservableProperty] private int _state;
    [ObservableProperty] private int _priority;
    [ObservableProperty] private AlarmEntry[] _rows = [];
    [ObservableProperty] private string _summary = "";
    [ObservableProperty] private string? _error;
    [ObservableProperty] private string? _notice;
    [ObservableProperty] private AlarmEntry? _selected;

    public AlarmJournalViewModel(IAlarmNotificationService service)
    {
        _service = service;
        Refresh();
    }

    partial void OnSearchChanged(string? value) => Refresh(true);
    partial void OnPriorityChanged(int value) => Refresh(true);
    partial void OnStateChanged(int value) => Refresh(true);
    partial void OnSelectedChanged(AlarmEntry? value) => Notice = null;

    public void Refresh(bool force = false)
    {
        Error = _service.StorageError;
        var revision = _service.Revision;
        if (!force && revision == _revision) return;
        _revision = revision;
        var selected = Selected?.Id;
        var all = _service.Entries();
        var query = Search?.Trim() ?? "";
        Rows = all.Where(x => (Priority == 0 || (int)x.Priority == Priority - 1)
            && (State switch
            {
                1 => !x.Archived && x.Restored == null,
                2 => x.CanAcknowledge,
                3 => x.Restored != null,
                4 => x.Archived,
                _ => true
            })
            && (x.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || x.Message.Contains(query, StringComparison.OrdinalIgnoreCase))).ToArray();
        Selected = Rows.FirstOrDefault(x => x.Id == selected) ?? Rows.FirstOrDefault();
        Summary = $"Показано {Rows.Length} из {all.Length}    •    Активных {all.Count(x => !x.Archived && x.Restored == null)}";
    }

    [RelayCommand]
    private void Acknowledge()
    {
        if (Selected is not { CanAcknowledge: true } item) return;
        _service.Acknowledge(item.Id);
        Refresh();
    }
}
