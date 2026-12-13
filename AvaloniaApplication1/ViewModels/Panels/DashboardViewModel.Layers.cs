using AvaloniaApplication1.ViewModels.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;

namespace AvaloniaApplication1.ViewModels.Panels;

public sealed record SceneLayer(string Name, WidgetViewModelBase[] Members)
{
    public bool Locked => Members.Any(m => m.OriginalConfig.LayerLocked);
    public bool Hidden => Members.Any(m => m.OriginalConfig.LayerHidden);
    public string VisibilityCaption => Hidden ? "Показать" : "Скрыть";
    public string LockCaption => Locked ? "Разрешить" : "Блокировать";
}

public partial class DashboardViewModel
{
    [ObservableProperty] private bool _treeOpen;
    [ObservableProperty] private string _layerName = "";
    [ObservableProperty] private string? _objectSearch;
    public event Action<WidgetViewModelBase>? LocateRequested;
    public SceneLayer[] Layers => Widgets.Where(Matches).GroupBy(w => w.OriginalConfig.EditorLayer)
        .Select(g => new SceneLayer(g.Key, g.ToArray())).ToArray();

    private bool Matches(WidgetViewModelBase w) =>
        (w.Title + " " + w.Type + " " + w.OriginalConfig.EditorLayer).Contains(ObjectSearch ?? "", StringComparison.OrdinalIgnoreCase);
    partial void OnObjectSearchChanged(string? value) => OnPropertyChanged(nameof(Layers));
    partial void OnTreeOpenChanged(bool value) { if (value) OnPropertyChanged(nameof(Layers)); }
    [RelayCommand] private void ToggleTree() => TreeOpen = !TreeOpen;

    [RelayCommand]
    private void SelectObject(WidgetViewModelBase? widget)
    {
        if (!ProjectContext.IsDesignMode || widget?.CanSelect != true || !Widgets.Contains(widget)) return;
        ClearSelection();
        widget.IsSelected = true;
        UpdateSelectedWidgetsInfo();
        if (Studio.IsOpen) Studio.Inspect();
        LocateRequested?.Invoke(widget);
    }

    [RelayCommand]
    private void MoveToLayer()
    {
        var name = LayerName.Trim();
        if (!ProjectContext.IsDesignMode || name.Length == 0) return;
        if (Widgets.Any(w => w.OriginalConfig.EditorLayer == name && !w.CanSelect)) return;
        var selected = Widgets.Where(w => w.IsSelected && w.CanSelect).ToArray();
        if (selected.Any(w => !string.IsNullOrEmpty(w.GroupId) &&
            Widgets.Any(other => other.GroupId == w.GroupId && !other.IsSelected))) return;
        if (selected.Length == 0) return;
        foreach (var w in selected) w.OriginalConfig.EditorLayer = name;
        LayerName = "";
        ObjectSearch = "";
        OnPropertyChanged(nameof(Layers));
        RecordStep("Перенос на слой " + name, "Move");
    }

    [RelayCommand] private void ToggleLayerLock(SceneLayer layer) => ChangeLayer(layer, true);
    [RelayCommand] private void ToggleLayerVisibility(SceneLayer layer) => ChangeLayer(layer, false);

    private void ChangeLayer(SceneLayer layer, bool locking)
    {
        if (!ProjectContext.IsDesignMode) return;
        bool value = !(locking ? layer.Locked : layer.Hidden);
        foreach (var w in Widgets.Where(w => w.OriginalConfig.EditorLayer == layer.Name))
        {
            if (locking) w.OriginalConfig.LayerLocked = value;
            else w.OriginalConfig.LayerHidden = value;
            w.RefreshLayer();
        }
        UpdateSelectedWidgetsInfo();
        OnPropertyChanged(nameof(Layers));
        RecordStep((locking ? "Блокировка слоя " : "Видимость слоя ") + layer.Name, "Settings");
    }
}
