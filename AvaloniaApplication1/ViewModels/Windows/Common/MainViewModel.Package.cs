using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private HmiConfiguration? _pendingPackage;
    [ObservableProperty] private bool _packageVisible;
    [ObservableProperty] private string _comparison = "";

    [RelayCommand]
    private void Package() { _pendingPackage=null; Comparison=""; PackageVisible=true; }

    [RelayCommand]
    private void HidePackage() { _pendingPackage=null; PackageVisible=false; }

    [RelayCommand]
    private async Task ExportPackageAsync()
    {
        if (!Permit("ExportPackageAsync",AvaloniaApplication1.Services.UserRole.Administrator)) return;
        if (_currentConfig == null) return;
        var path = await _dialogService.ShowSaveProjectAsDialogAsync("project.zip");
        if (string.IsNullOrWhiteSpace(path)) return;
        try { await ProjectPackage.ExportAsync(path,_currentConfig); ShowToast("Пакет сохранён"); }
        catch (Exception ex) { ShowToast(ex.Message); }
    }

    [RelayCommand]
    private async Task ComparePackageAsync()
    {
        if (!Permit("ComparePackageAsync",AvaloniaApplication1.Services.UserRole.Administrator)) return;
        _pendingPackage=null;
        Comparison="";
        var path = await _dialogService.ShowOpenProjectDialogAsync();
        if (_currentConfig==null || string.IsNullOrWhiteSpace(path)) return;
        try
        {
            var loaded=await ProjectPackage.ReadAsync(path);
            Comparison=ProjectPackage.Compare(_currentConfig,loaded);
            _pendingPackage=loaded;
        }
        catch (Exception ex) { Comparison="Пакет отклонён. "+ex.Message; }
    }

    [RelayCommand]
    private async Task ImportPackageAsync()
    {
        if (!Permit("ImportPackageAsync",AvaloniaApplication1.Services.UserRole.Administrator)) return;
        if (_pendingPackage is not {} package) { ShowToast("Сначала выберите пакет"); return; }
        if (!await CanLeaveProjectAsync()) return;
        var path=await _dialogService.ShowSaveProjectAsDialogAsync("import.json");
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            await ProjectCatalog.CreateAsync(path,package);
            if (IsSimulationRunning) await ToggleSimulationAsync();
            await LoadCoreAsync(path);
            HidePackage();
        }
        catch (Exception ex) { ShowToast(ex.Message); }
    }
}
