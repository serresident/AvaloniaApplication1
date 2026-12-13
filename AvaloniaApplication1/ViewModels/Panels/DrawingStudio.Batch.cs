using System;
using System.Linq;
using System.Text.Json;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Core;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Panels;

public sealed partial class DrawingStudio
{
    private sealed record Change(WidgetViewModelBase Widget, string Before, WidgetConfig Draft, InspectorField[] Properties);
    private Change[] _batch = [];
    private WidgetConfig? _style;

    private Change Stage(WidgetViewModelBase widget)
    {
        var before = JsonSerializer.Serialize(widget.OriginalConfig);
        var copy = JsonSerializer.Deserialize<WidgetConfig>(before)!;
        var descriptor = _factory.Descriptors.Single(x => x.ConfigType == copy.GetType());
        return new(widget, before, copy, descriptor.Fields(copy).ToArray());
    }

    private void InspectGroup(WidgetViewModelBase[] selected)
    {
        _target = null;
        _draft = null;
        _batch = selected.Select(Stage).ToArray();
        Layers = [];
        PartFields = [];
        Fields = _batch[0].Properties.Where(f => _batch.All(c => c.Properties.Any(x => x.Label == f.Label)))
            .Select(f =>
            {
                var members = _batch.Select(c => c.Properties.Single(x => x.Label == f.Label)).ToArray();
                bool mixed = members.Any(m => m.Value != f.Value);
                return new InspectorField(f.Label, mixed ? "" : f.Value, raw =>
                {
                    foreach (var member in members) { member.Value = raw; member.Commit(); }
                }) { Placeholder = mixed ? "Разные" : "" };
            }).ToArray();
        BindFields();
        OnPropertyChanged(nameof(HasDraft));
        OnPropertyChanged(nameof(HasLayers));
        Status = $"Объектов в группе · {selected.Length}";
    }

    private void ApplyGroup()
    {
        if (!_dashboard.ProjectContext.IsDesignMode) return;
        var edits = Fields.Where(f => f.Changed).ToArray();
        if (edits.Length == 0) { Status = "Нет изменений"; return; }
        if (_batch.Any(c => !c.Widget.IsSelected || !c.Widget.CanSelect || !_dashboard.Widgets.Contains(c.Widget) ||
            c.Before != JsonSerializer.Serialize(c.Widget.OriginalConfig)))
        {
            Inspect();
            Status = "Выбор изменился. Проверьте значения";
            return;
        }
        var fresh = _batch.Select(x => Stage(x.Widget)).ToArray();
        try
        {
            foreach (var change in fresh)
                foreach (var field in edits)
                {
                    var property = change.Properties.Single(x => x.Label == field.Label);
                    property.Value = field.Value;
                    property.Commit();
                }
        }
        catch (FormatException error) { Status = error.Message; return; }
        CommitGroup(fresh, "Групповая правка");
    }

    private void CommitGroup(Change[] changes, string label)
    {
        if (changes.Length == 0) return;
        foreach (var change in changes) change.Widget.UpdateFromConfig(change.Draft);
        _dashboard.RecordStep(label, "Settings");
        Inspect();
        Status = $"{label} · {changes.Length}";
    }

    [RelayCommand]
    private void CopyStyle()
    {
        var selected = _dashboard.Widgets.Where(w => w.IsSelected).ToArray();
        if (selected.Length != 1) { Status = "Выберите один образец"; return; }
        _style = Stage(selected[0]).Draft;
        Status = "Оформление скопировано";
    }

    [RelayCommand]
    private void PasteStyle()
    {
        if (!_dashboard.ProjectContext.IsDesignMode || _style == null) { Status = "Сначала скопируйте оформление"; return; }
        var changes = _dashboard.Widgets.Where(w => w.IsSelected && w.CanSelect).Select(Stage).ToArray();
        foreach (var change in changes)
        {
            var target = change.Draft;
            target.FontSize = _style.FontSize;
            target.AutoScaleText = _style.AutoScaleText;
            target.ShowBorder = _style.ShowBorder;
            target.ShowTitle = _style.ShowTitle;
            target.LabelPosition = _style.LabelPosition;
            target.CompactMode = _style.CompactMode;
            switch (_style, target)
            {
                case (ValueDisplayConfig a, ValueDisplayConfig b):
                    b.ValueColor = a.ValueColor; b.ValueFontSize = a.ValueFontSize; break;
                case (PumpConfig a, PumpConfig b):
                    b.ActiveColor = a.ActiveColor; b.InactiveColor = a.InactiveColor; break;
                case (ValveConfig a, ValveConfig b):
                    b.ActiveColor = a.ActiveColor; b.InactiveColor = a.InactiveColor; break;
                case (TankConfig a, TankConfig b):
                    b.FillColor = a.FillColor; break;
                case (GraphicConfig a, GraphicConfig b) when a.Parts.Count > 0:
                    for (int i = 0; i < b.Parts.Count; i++)
                    {
                        var part = a.Parts[Math.Min(i, a.Parts.Count - 1)];
                        b.Parts[i].Fill = part.Fill;
                        b.Parts[i].ActiveFill = part.ActiveFill;
                        b.Parts[i].Stroke = part.Stroke;
                        b.Parts[i].Thickness = part.Thickness;
                    }
                    break;
            }
        }
        CommitGroup(changes, "Перенос оформления");
    }
}
