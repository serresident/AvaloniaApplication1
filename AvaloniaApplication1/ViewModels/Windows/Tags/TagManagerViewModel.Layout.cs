using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Tags;

public partial class TagManagerViewModel
{
    [ObservableProperty] private bool _onlyOverrides;
    [ObservableProperty] private bool _groupConnections;
    [ObservableProperty] private int _columnIndex;
    partial void OnOnlyOverridesChanged(bool value) => ApplyFilter();
    partial void OnGroupConnectionsChanged(bool value) => ApplyFilter();

    public string[] ColumnNames { get; } = ["Тег", "Название", "Драйвер", "Адрес", "Тип", "Единицы", "Формула", "Апертура", "Значение", "Качество", "Время", "Действия"];
    private static readonly int[] Defaults = [154,205,98,160,94,70,100,82,122,137,100,145];
    public int[] Order => _config.Project.TagColumnOrder is { Count: 12 } order &&
        order.Order().SequenceEqual(Enumerable.Range(0,12)) ? order.ToArray() : Enumerable.Range(0,12).ToArray();
    public int[] Widths => _config.Project.TagColumnWidths is { Count: 12 } widths
        ? widths.Select(n => Math.Clamp(n,64,640)).ToArray() : Defaults.ToArray();
    public event Action? ColumnsChanged;

    [RelayCommand]
    private void AdjustColumn(string action)
    {
        if (ColumnIndex is < 0 or > 11) return;
        var order = Order;
        var widths = Widths;
        if (action == "Reset")
        {
            _config.Project.TagColumnOrder.Clear();
            _config.Project.TagColumnWidths.Clear();
        }
        else if (action is "Left" or "Right")
        {
            int i = Array.IndexOf(order,ColumnIndex), j = Math.Clamp(i + (action == "Left" ? -1 : 1),0,11);
            (order[i],order[j]) = (order[j],order[i]);
            _config.Project.TagColumnOrder = order.ToList();
        }
        else
        {
            widths[ColumnIndex] = Math.Clamp(widths[ColumnIndex] + (action == "Plus" ? 20 : -20),64,640);
            _config.Project.TagColumnWidths = widths.ToList();
        }
        ColumnsChanged?.Invoke();
    }
}
