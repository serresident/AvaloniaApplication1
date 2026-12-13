using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private byte[]? _baseline;
    private bool _prompting;
    private bool _saving;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(ProjectCaption))]
    private bool _hasChanges;
    public string ProjectCaption => CurrentProjectName + (HasChanges ? " *" : "");
    partial void OnCurrentProjectNameChanged(string value) => OnPropertyChanged(nameof(ProjectCaption));

    private byte[] Snapshot() => JsonSerializer.SerializeToUtf8Bytes(_currentConfig);
    private void MarkSaved(byte[] snapshot)
    {
        _baseline = snapshot;
        CheckChanges();
    }

    public bool CheckChanges()
    {
        if (_currentConfig == null || _baseline == null) return false;
        try { HasChanges = !_baseline.AsSpan().SequenceEqual(Snapshot()); }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            HasChanges = true;
        }
        return HasChanges;
    }

    public async Task<bool> CanLeaveProjectAsync()
    {
        if (_prompting || _saving) return false;
        if (!CheckChanges()) return true;
        _prompting = true;
        try
        {
            return await _dialogService.AskSaveAsync(CurrentProjectName) switch
            {
                SaveDecision.Discard => true,
                SaveDecision.Save => await SaveProjectAsync(false),
                SaveDecision.SaveAs => await SaveProjectAsync(true),
                _ => false
            };
        }
        finally { _prompting = false; }
    }

    private async Task<bool> SaveProjectAsync(bool choosePath)
    {
        if (_currentConfig == null || _saving) return false;
        _saving = true;
        try
        {
            string? path = null;
            if (choosePath)
            {
                path = await _dialogService.ShowSaveProjectAsDialogAsync(Path.GetFileName(_configurationService.CurrentFilePath));
                if (string.IsNullOrWhiteSpace(path)) return false;
            }
            if (_themeService != null)
            {
                _currentConfig.Theme = _themeService.CurrentTheme;
                if (_currentConfig.Project != null) _currentConfig.Project.Theme = _themeService.CurrentTheme;
            }
            var data = Snapshot();
            await _configurationService.SaveConfigurationAsync(_currentConfig, path);
            if (path != null)
            {
                _alarms?.SaveAs(path);
                CurrentProjectName = Path.GetFileName(path);
            }
            MarkSaved(data);
            ShowToast(HasChanges ? "Есть новые несохранённые изменения" : $"Проект сохранён • {CurrentProjectName}");
            return !HasChanges;
        }
        catch (Exception ex)
        {
            ShowToast($"Не удалось сохранить проект. Используйте «Сохранить как…». {ex.Message}");
            return false;
        }
        finally { _saving = false; }
    }
}
