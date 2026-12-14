using System.Linq;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    [ObservableProperty] private bool _checkVisible;
    [ObservableProperty] private ProjectIssue[] _issues = [];
    [ObservableProperty] private string _checkTitle = "";

    [RelayCommand]
    private void CheckProject()
    {
        if (_currentConfig == null) return;
        Issues = ProjectCheck.Run(_currentConfig);
        var errors = Issues.Count(i => i.Error);
        CheckTitle = $"Проверка проекта   •   ошибок {errors}   •   предупреждений {Issues.Length-errors}";
        CheckVisible = true;
    }

    [RelayCommand]
    private void HideCheck() => CheckVisible = false;

    public void NavigateIssue(ProjectIssue issue)
    {
        if (issue.Widget is {} id && LocateObject(id) != null) CheckVisible = false;
        else ShowToast("Проверьте источник в настройках проекта или откройте дочерний экран.");
    }
}
