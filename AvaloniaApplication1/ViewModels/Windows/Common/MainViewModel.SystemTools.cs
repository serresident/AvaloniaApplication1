using System;
using System.Threading.Tasks;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private readonly SystemTools _systemTools = new();
    [ObservableProperty] private bool _systemToolsVisible;
    [ObservableProperty] private string _systemToolsStatus = "";
    public string SystemToolsPlatform => _systemTools.Platform;

    [RelayCommand]
    private void ShowSystemTools() => SystemToolsVisible = Permit("Системные инструменты", UserRole.Administrator);

    [RelayCommand]
    private void HideSystemTools() => SystemToolsVisible = false;

    [RelayCommand]
    private Task OpenSystemBrowserAsync() => RunSystemToolAsync(() =>
    {
        _systemTools.OpenBrowser();
        return Task.CompletedTask;
    });

    [RelayCommand]
    private Task OpenSystemMonitorAsync() => RunSystemToolAsync(() =>
    {
        _systemTools.OpenMonitor();
        return Task.CompletedTask;
    });

    [RelayCommand]
    private Task CloseSystemBrowserAsync() => RunSystemToolAsync(_systemTools.CloseBrowserAsync);

    [RelayCommand]
    private Task CloseSystemMonitorAsync() => RunSystemToolAsync(_systemTools.CloseMonitorAsync);

    [RelayCommand]
    private async Task RebootSystemAsync()
    {
        if (!SystemToolsVisible || !Permit("Перезагрузка ПК", UserRole.Administrator)) return;
        if (!await _dialogService.ShowConfirmAsync("Перезагрузить компьютер?",
            "Приложение завершит работу, а связь с оборудованием прервётся. Перезагрузить этот компьютер?")) return;
        if (!await CanLeaveProjectAsync()) return;
        await RunSystemToolAsync(_systemTools.RebootAsync);
    }

    private async Task RunSystemToolAsync(Func<Task> action)
    {
        if (!SystemToolsVisible || !Permit("Системная команда", UserRole.Administrator)) return;
        try
        {
            await action();
            SystemToolsStatus = "Команда выполнена.";
        }
        catch (Exception ex) { SystemToolsStatus = ex.Message; }
    }
}
