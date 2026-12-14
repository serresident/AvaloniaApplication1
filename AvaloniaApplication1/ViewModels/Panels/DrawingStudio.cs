using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Panels;

public sealed partial class DrawingStudio : ObservableObject
{
    private readonly DashboardViewModel _dashboard;
    private readonly HmiConfiguration _project;
    private readonly IWidgetFactory _factory;
    private string? _original;
    private GraphicPart? _previewSource;
    private GraphicPart? _staged;
    private WidgetConfig? _draft;
    private WidgetViewModelBase? _target;

    public DrawingStudio(DashboardViewModel dashboard, HmiConfiguration project, IWidgetFactory factory)
    {
        _dashboard = dashboard;
        _project = project;
        _factory = factory;
    }

    [ObservableProperty] private bool _isOpen;
    [ObservableProperty] private string? _propertySearch;
    [ObservableProperty] private bool _objectExpanded = true;
    [ObservableProperty] private bool _partExpanded = true;
    [ObservableProperty] private string _pendingSummary = "";

    partial void OnPropertySearchChanged(string? value)
    {
        foreach (var f in Fields.Concat(PartFields))
            f.Matches = f.Label.Contains(value?.Trim() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    private void BindFields()
    {
        foreach (var f in Fields.Concat(PartFields)) f.PreviewChanged = DraftChanged;
        OnPropertySearchChanged(PropertySearch);
        PendingSummary = "";
    }

    private void DraftChanged()
    {
        PendingSummary = string.Join(" · ", Fields.Concat(PartFields).Where(f => f.Changed)
            .Select(f => $"{f.Label} {f.Initial} → {f.Value}"));
        _previewSource = null;
        UpdatePreview();
    }

    internal void SyncSelection()
    {
        if (!IsOpen || Tool != "Select") return;
        var selected = _dashboard.Widgets.Where(w => w.IsSelected).ToArray();
        if (selected.Length > 1) { InspectGroup(selected); return; }
        _batch = [];
        if (selected.Length == 1)
        {
            if (selected[0] != _target) Open(selected[0]);
            return;
        }
        _target = null;
        _draft = null;
        Fields = [];
        PartFields = [];
        Layers = [];
        PendingSummary = "";
        OnPropertyChanged(nameof(HasDraft));
        OnPropertyChanged(nameof(HasLayers));
        Status = selected.Length == 0 ? "Выберите объект" : "Выбрано несколько объектов";
    }
    [ObservableProperty] private string _tool = "Select";
    [ObservableProperty] private string _status = "Выберите фигуру и протяните мышью по холсту";
    [ObservableProperty] private InspectorField[] _fields = [];
    [ObservableProperty] private InspectorField[] _partFields = [];
    [ObservableProperty] private string[] _layers = [];
    [ObservableProperty] private int _layerIndex = -1;
    [ObservableProperty] private string _tag = "";
    [ObservableProperty] private GraphicAction _action;
    [ObservableProperty] private string _symbolName = "";
    [ObservableProperty] private string? _selectedSymbol;
    [ObservableProperty] private double _previewPercent;
    [ObservableProperty] private GraphicLayer[] _preview = [];
    public string[] Symbols => _project.Symbols.Select(s => s.Title).ToArray();
    public string[] Tags => _project.Tags.Select(t => t.TagId).ToArray();
    public string[] Actions { get; } = ["Без действия", "Цвет", "Видимость", "Вращение", "Прозрачность", "Сдвиг по X", "Сдвиг по Y", "Масштаб", "Значение в тексте"];
    public int ActionIndex
    {
        get => (int)Action;
        set { if (value >= 0 && value < Actions.Length) Action = (GraphicAction)value; }
    }
    public static string Label(GraphicKind kind) => kind switch
    {
        GraphicKind.Rectangle => "Прямоугольник",
        GraphicKind.Ellipse => "Эллипс",
        GraphicKind.Text => "Текст",
        GraphicKind.Polygon => "Многоугольник",
        GraphicKind.Polyline => "Ломаная",
        _ => "Линия"
    };
    public double PreviewWidth => Math.Max(1, _target?.SizeX ?? 1) * _dashboard.CellWidth;
    public double PreviewHeight => Math.Max(1, _target?.SizeY ?? 1) * _dashboard.CellHeight;
    public bool HasDraft => _draft != null || _batch.Length > 1;
    public bool HasLayers => Layers.Length != 0;
    private GraphicPart? Part => (_draft as GraphicConfig)?.Parts.ElementAtOrDefault(LayerIndex);

    [RelayCommand]
    public void Choose(string tool)
    {
        Tool = tool;
        Status = tool switch
        {
            "Select" => "Выделите объект и нажмите «Свойства»",
            "Polygon" or "Polyline" => "Щелчки добавляют узлы. Двойной щелчок завершает",
            _ => "Протяните мышью по холсту. Esc отменяет"
        };
    }

    partial void OnIsOpenChanged(bool value)
    {
        if (!value) Choose("Select");
        else SyncSelection();
    }

    public void Draw(GraphicKind kind, WidgetPosition position, List<Vertex> points)
    {
        if (!_dashboard.ProjectContext.IsDesignMode) return;
        var item = new GraphicConfig { Title = Label(kind), Position = position,
            Parts = [new GraphicPart { Kind = kind, Points = points }] };
        _dashboard.AddWidgetFromConfig(item);
        Choose("Select");
        Inspect();
    }

    [RelayCommand]
    public void Inspect()
    {
        Choose("Select");
        var selected = _dashboard.Widgets.Where(w => w.IsSelected).ToArray();
        if (selected.Length > 1) { InspectGroup(selected); return; }
        if (selected.Length != 1) { Status = "Выберите один объект"; return; }
        Open(selected[0]);
    }

    internal void Open(WidgetViewModelBase widget)
    {
        _batch = [];
        _target = widget;
        _original = JsonSerializer.Serialize(widget.OriginalConfig);
        _draft = JsonSerializer.Deserialize<WidgetConfig>(_original)!;
        var descriptor = _factory.Descriptors.Single(d => d.ConfigType == _draft.GetType());
        Fields = descriptor.Fields(_draft).ToArray();
        LayerIndex = -1;
        Layers = _draft is GraphicConfig graphic
            ? graphic.Parts.Select((p,i) => $"{i+1} · {Label(p.Kind)}").ToArray() : [];
        if (HasLayers) LayerIndex = 0;
        OnPropertyChanged(nameof(PreviewWidth));
        OnPropertyChanged(nameof(PreviewHeight));
        OnPropertyChanged(nameof(HasDraft));
        OnPropertyChanged(nameof(HasLayers));
        OnPropertyChanged(nameof(Tags));
        BindFields();
        Status = widget.Title;
    }

    partial void OnLayerIndexChanged(int value)
    {
        if (Part is not { } part) { PartFields = []; Preview = []; return; }
        // Keep invalid or uncommitted inputs isolated from the other layers.
        var staged = JsonSerializer.Deserialize<GraphicPart>(JsonSerializer.Serialize(part))!;
        PartFields = WidgetDescriptor.LayerFields(staged, Layers.Length > 1).ToArray();
        _staged = staged;
        BindFields();
        Tag = part.TagId;
        Action = part.Action;
        UpdatePreview();
    }

    partial void OnPreviewPercentChanged(double value) => UpdatePreview();
    partial void OnActionChanged(GraphicAction value)
    {
        OnPropertyChanged(nameof(ActionIndex));
        UpdatePreview();
    }

    private void UpdatePreview()
    {
        if (_draft is not GraphicConfig graphic || Part == null) return;
        if (Preview.Length == graphic.Parts.Count &&
            Preview[LayerIndex].Part.Action == Action && ReferenceEquals(_previewSource, Part))
        {
            foreach (var layer in Preview)
                layer.Value = layer.Part.Minimum + (layer.Part.Maximum - layer.Part.Minimum) * PreviewPercent / 100;
            return;
        }
        _previewSource = Part;
        var preview = Clone(graphic);
        if (_staged != null)
            preview.Parts[LayerIndex] = JsonSerializer.Deserialize<GraphicPart>(JsonSerializer.Serialize(_staged))!;
        preview.Parts[LayerIndex].Action = Action;
        Preview = preview.Parts.Select(p => new GraphicLayer(p)
        {
            Value = p.Minimum + (p.Maximum - p.Minimum) * PreviewPercent / 100
        }).ToArray();
    }

    [RelayCommand]
    public void Apply()
    {
        if (_batch.Length > 1) { ApplyGroup(); return; }
        if (!_dashboard.ProjectContext.IsDesignMode || _target == null || _draft == null ||
            !_dashboard.Widgets.Contains(_target) || !_target.IsSelected)
        {
            Status = "Обновите выбор кнопкой «Свойства»";
            return;
        }
        if (_original != JsonSerializer.Serialize(_target.OriginalConfig))
        {
            Open(_target);
            Status = "Объект изменён на холсте. Свойства обновлены";
            return;
        }
        try
        {
            foreach (var field in Fields.Concat(PartFields)) field.Commit();
            if (Part != null && _draft is GraphicConfig graphic && _staged is { } part)
            {
                if (part.X + part.Width > 1.000001 || part.Y + part.Height > 1.000001)
                    throw new FormatException("Слой выходит за границы символа");
                if (part.Maximum <= part.Minimum) throw new FormatException("Верхняя граница должна быть больше нижней");
                if (Action == GraphicAction.Text && part.Kind != GraphicKind.Text)
                    throw new FormatException("Для значения нужен текстовый слой");
                if (Action != GraphicAction.None && string.IsNullOrWhiteSpace(Tag))
                    throw new FormatException("Укажите тег");
                part.TagId = Tag?.Trim() ?? "";
                part.Action = Action;
                graphic.Parts[LayerIndex] = part;
            }
            var index = LayerIndex;
            if (_original == JsonSerializer.Serialize(_draft)) { Status = "Нет изменений"; return; }
            _target.UpdateFromConfig(_draft);
            _dashboard.RecordStep("Свойства объекта", "Settings");
            Open(_target);
            LayerIndex = index;
            Status = "Свойства применены";
        }
        catch (FormatException e) { Status = e.Message; }
    }

    [RelayCommand]
    public void StoreSymbol()
    {
        if (!_dashboard.ProjectContext.IsDesignMode) return;
        string name = SymbolName.Trim();
        if (name.Length == 0 || Symbols.Contains(name, StringComparer.OrdinalIgnoreCase))
        { Status = "Введите уникальное имя символа"; return; }
        var items = _dashboard.Widgets.Where(w => w.IsSelected).ToArray();
        if (items.Length == 0 || items.Any(x => x is not GraphicViewModel))
        { Status = "Выберите одну или несколько нарисованных фигур"; return; }
        double left = items.Min(w => w.Col), top = items.Min(w => w.Row);
        double width = items.Max(w => w.Col + w.SizeX) - left;
        double height = items.Max(w => w.Row + w.SizeY) - top;
        var symbol = new GraphicConfig { Title = name, Position = new WidgetPosition
            { SizeX = (int)Math.Ceiling(width), SizeY = (int)Math.Ceiling(height) } };
        foreach (var w in items)
        {
            foreach (var part in Clone((GraphicConfig)w.OriginalConfig).Parts)
            {
                part.X = (w.Col - left + part.X * w.SizeX) / width;
                part.Y = (w.Row - top + part.Y * w.SizeY) / height;
                part.Width *= w.SizeX / width;
                part.Height *= w.SizeY / height;
                symbol.Parts.Add(part);
            }
        }
        _project.Symbols.Add(symbol);
        OnPropertyChanged(nameof(Symbols));
        OnPropertyChanged(nameof(SymbolCards));
        SelectedSymbol = name;
        Status = "Символ добавлен в проект. Сохраните проект";
    }

    private static GraphicConfig Clone(GraphicConfig source) =>
        JsonSerializer.Deserialize<GraphicConfig>(JsonSerializer.Serialize(source))!;

    [RelayCommand]
    public void InsertSymbol()
    {
        if (!_dashboard.ProjectContext.IsDesignMode) return;
        var template = _project.Symbols.FirstOrDefault(s => s.Title == SelectedSymbol);
        if (template == null) { Status = "Выберите символ из библиотеки"; return; }
        var copy = Clone(template);
        copy.Id = Guid.NewGuid();
        var anchor = _dashboard.Widgets.FirstOrDefault(w => w.IsSelected);
        copy.Position.Col = anchor == null ? 1 : anchor.Col + anchor.SizeX + 1;
        copy.Position.Row = anchor?.Row ?? 1;
        _dashboard.AddWidgetFromConfig(copy);
        Inspect();
    }
}
