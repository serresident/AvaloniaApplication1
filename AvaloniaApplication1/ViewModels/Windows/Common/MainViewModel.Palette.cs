using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    [ObservableProperty] private bool _paletteVisible;
    [ObservableProperty] private string _query = "";
    [ObservableProperty] private string _keyHint = "";
    [ObservableProperty] private string _keyText = "";
    [ObservableProperty] private string? _chosenCommand;
    [ObservableProperty] private int _slot;
    public bool HasLocalStorage => _catalog != null;
    public string[] ProfileNames { get; } = ["Основной","Наладка","Обзор"];
    public string[] CommandNames { get; } = ["Калькулятор","Справка","Сменить режим","Открыть проект","Сохранить","Сохранить как",
        "Дерево объектов","Инспектор","История","Сброс масштаба","Теги","Настройки","Отмена","Повтор","Повтор (доп.)"];
    public string[] Matches => CommandNames.Where((name,i) => (ProjectContext.IsDesignMode || i<4) &&
        name.Contains(Query,System.StringComparison.OrdinalIgnoreCase)).ToArray();
    partial void OnQueryChanged(string value) => OnPropertyChanged(nameof(Matches));

    [RelayCommand]
    private void Palette()
    {
        Query="";
        OnPropertyChanged(nameof(Matches));
        PaletteVisible=true;
    }
    [RelayCommand] private void HidePalette() => PaletteVisible=false;
}
