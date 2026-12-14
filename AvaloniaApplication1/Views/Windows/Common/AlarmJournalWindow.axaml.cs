using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Windows.Common;

namespace AvaloniaApplication1.Views.Windows.Common;

public partial class AlarmJournalWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    public Func<AlarmEntry, bool>? Navigate { get; set; }

    public AlarmJournalWindow()
    {
        InitializeComponent();
        _timer.Tick += Refresh;
        Opened += (_, _) => _timer.Start();
        Closed += (_, _) => { _timer.Stop(); _timer.Tick -= Refresh; };
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
    }

    private void Refresh(object? sender, EventArgs args) => (DataContext as AlarmJournalViewModel)?.Refresh();

    private void Locate(object? sender, RoutedEventArgs args)
    {
        if (DataContext is not AlarmJournalViewModel { Selected: { } entry } vm) return;
        if (Navigate?.Invoke(entry) == true) Close();
        else vm.Notice = "На открытых экранах объект не найден";
    }

    private void CloseJournal(object? sender, RoutedEventArgs args) => Close();
}
