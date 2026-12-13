using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private readonly ProjectRecovery? _recovery;
    private bool _draftExists;
    private int _seconds;
    private byte[]? _baseline;

    private void CheckDraft()
    {
        if (_recovery == null || _saving || _prompting || _baseline == null) return;
        if (!HasChanges && _draftExists)
            UpdateDraftAsync(_configurationService.CurrentFilePath, null).FireAndForget(_logger, context: "RemoveDraft");
        else if (HasChanges && ++_seconds >= 15)
        {
            _seconds = 0;
            try { UpdateDraftAsync(_configurationService.CurrentFilePath, Snapshot()).FireAndForget(_logger, context: "WriteDraft"); }
            catch (Exception ex) { ShowToast($"Черновик не создан • {ex.Message}"); }
        }
    }

    private async Task UpdateDraftAsync(string path, byte[]? data)
    {
        if (_recovery == null) return;
        _draftExists = data != null;
        try { await _recovery.StoreAsync(path, data); }
        catch (Exception ex) { ShowToast($"Ошибка черновика • {ex.Message}"); }
    }

    private async Task<bool> DiscardDraftAsync()
    {
        await UpdateDraftAsync(_configurationService.CurrentFilePath, null);
        return true;
    }

    private async Task<HmiConfiguration?> OfferRecoveryAsync(string path)
    {
        if (_recovery == null) return null;
        try
        {
            var draft = await _recovery.ReadAsync(path);
            if (draft == null) return null;
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() => { }, Avalonia.Threading.DispatcherPriority.Loaded);
            if (!await _dialogService.ShowConfirmAsync("Восстановление проекта",
                $"Обнаружен черновик {Path.GetFileName(path)}. Открыть его в отдельной копии? Оригинал останется без изменений."))
                return null;
            var copy = await _dialogService.ShowSaveProjectAsDialogAsync(Path.GetFileNameWithoutExtension(path) + "-восстановлен.json");
            if (string.IsNullOrWhiteSpace(copy) || string.Equals(Path.GetFullPath(path), Path.GetFullPath(copy), StringComparison.OrdinalIgnoreCase))
                return null;
            await _configurationService.SaveConfigurationAsync(draft, copy);
            await UpdateDraftAsync(path, null);
            return draft;
        }
        catch (Exception ex) { ShowToast($"Ошибка восстановления • {ex.Message}"); return null; }
    }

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
                SaveDecision.Discard => await DiscardDraftAsync(),
                SaveDecision.Save => await SaveProjectAsync(false),
                SaveDecision.SaveAs => await SaveProjectAsync(true),
                _ => false
            };
        }
        finally { _prompting = false; }
    }

    private async Task<bool> SaveProjectAsync(bool choosePath)
    {
        if (!Permit("Сохранение проекта") || _currentConfig == null || _saving) return false;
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
            var original = _configurationService.CurrentFilePath;
            var data = Snapshot();
            await _configurationService.SaveConfigurationAsync(_currentConfig, path);
            if (path != null)
            {
                _alarms?.SaveAs(path);
                CurrentProjectName = Path.GetFileName(path);
                await RememberProjectAsync();
            }
            _user?.Record("Конфигурация сохранена",Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)));
            MarkSaved(data);
            if (!HasChanges) await UpdateDraftAsync(original, null);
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
