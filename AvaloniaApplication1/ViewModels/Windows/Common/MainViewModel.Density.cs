using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    [ObservableProperty]
    private string _density = "Comfortable";
    [ObservableProperty]
    private double _targetHeight = 30;
    [ObservableProperty]
    private string _densityCaption = "Обычная";

    [RelayCommand]
    private void SetDensity(string value)
    {
        (Density, TargetHeight, DensityCaption) = value switch
        {
            "Touch" => ("Touch", 46, "Сенсорная"),
            "Compact" => ("Compact", 26, "Компактная"),
            _ => ("Comfortable", 30, "Обычная")
        };
        if (_currentConfig?.Project is { } project)
        {
            project.InterfaceDensity = Density;
            project.IsCompactMode = Density == "Compact";
        }
    }
}
