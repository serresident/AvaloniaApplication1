using System;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private readonly ProjectCatalog? _catalog;
    [ObservableProperty] private bool _homeVisible;
    [ObservableProperty] private string _projectDetails = "";
    [ObservableProperty] private string[] _recentPaths = [];
    [ObservableProperty] private string? _recentPath;
    [ObservableProperty] private string _newName = "Новый проект";
    [ObservableProperty] private bool _tankTemplate;

    private async Task RememberProjectAsync()
    {
        if (_catalog == null) return;
        try { await _catalog.RememberAsync(_configurationService.CurrentFilePath); }
        catch (Exception ex) { _logger?.Error("Projects","Недоступен список последних проектов",ex); }
    }

    [RelayCommand]
    private void Home()
    {
        if (_currentConfig is not {} p) return;
        ProjectDetails = $"{p.Project.Name}  {p.Project.Version}  •  формат {p.SchemaVersion}  •  тегов {p.Tags.Count}  •  объектов {p.Dashboard.Widgets.Count+p.Mimic.Widgets.Count}\n{_configurationService.CurrentFilePath}";
        RecentPaths = _catalog?.Recent ?? [_configurationService.CurrentFilePath];
        HomeVisible=true;
    }

    [RelayCommand]
    private void HideHome() => HomeVisible=false;

    [RelayCommand]
    private async Task OpenRecentAsync()
    {
        if (!Permit("OpenRecentAsync",AvaloniaApplication1.Services.UserRole.Administrator)) return;
        var path = RecentPath;
        if (path == null || _catalog?.Exists(path) != true)
            path = await _dialogService.ShowOpenProjectDialogAsync();
        if (string.IsNullOrWhiteSpace(path) || !await CanLeaveProjectAsync()) return;
        try
        {
            if (IsSimulationRunning) await ToggleSimulationAsync();
            await LoadCoreAsync(path);
            HideHome();
        }
        catch (Exception ex) { ShowToast(ex.Message); }
    }

    [RelayCommand]
    private async Task NewFromTemplateAsync()
    {
        if (!Permit("NewFromTemplateAsync",AvaloniaApplication1.Services.UserRole.Administrator)) return;
        if (string.IsNullOrWhiteSpace(NewName) || !await CanLeaveProjectAsync()) return;
        var path = await _dialogService.ShowSaveProjectAsDialogAsync("project.json");
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            await ProjectCatalog.CreateAsync(path,ProjectCatalog.Template(NewName.Trim(),TankTemplate));
            if (IsSimulationRunning) await ToggleSimulationAsync();
            await LoadCoreAsync(path);
            HideHome();
        }
        catch (IOException ex) { ShowToast("Выберите новый доступный файл. "+ex.Message); }
        catch (Exception ex) { ShowToast(ex.Message); }
    }
}
