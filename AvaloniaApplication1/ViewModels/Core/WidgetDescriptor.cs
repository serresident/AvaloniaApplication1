using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Media;
using AvaloniaApplication1.Models.Config;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Core;

public sealed class ColorInspectorField(string label, string initial, Action<string> write)
    : InspectorField(label, initial, write) { }

public partial class InspectorField(string label, string initial, Action<string> write) : ObservableObject
{
    public string Label { get; } = label;
    [ObservableProperty] private string _value = initial;
    public string Placeholder { get; init; } = "";
    public string Initial { get; } = initial;
    public string Hint => Label switch
    {
        "Ширина" or "Высота" => "Размер в ячейках сетки, от 1 до 10 000",
        "X" or "Y" => "Координата на сетке от начала экрана",
        "Поворот °" => "Поворот по часовой стрелке",
        _ when this is ColorInspectorField => "Выберите цвет или введите #RRGGBB",
        _ => $"{Label} · исходное значение {Initial}"
    };
    [ObservableProperty] private string? _error;
    [ObservableProperty] private bool _matches = true;
    public bool Changed => Value != Initial;
    public Action? PreviewChanged { get; set; }
    partial void OnValueChanged(string value)
    {
        OnPropertyChanged(nameof(Changed));
        try { Commit(); }
        catch (FormatException ex) { Error = ex.Message; return; }
        PreviewChanged?.Invoke();
    }
    [RelayCommand] private void Reset() => Value = Initial;
    public void Commit()
    {
        write(Value?.Trim() ?? "");
        Error = null;
    }
}

public sealed record WidgetDescriptor(Type ConfigType, string Key,
    Func<WidgetConfig> Create, Func<WidgetConfig, WidgetViewModelBase> Build)
{
    private static double Number(string raw, double min, double max)
    {
        if (!double.TryParse(raw.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var n)
            || !double.IsFinite(n) || n < min || n > max)
            throw new FormatException($"Нужно число от {min} до {max}");
        return n;
    }

    private static int Cells(string raw) =>
        int.TryParse(raw, out var n) && n is >= 1 and <= 10000 ? n : throw new FormatException("Размер от 1 до 10000 клеток");

    private static string ColorValue(string raw) =>
        Color.TryParse(raw, out _) ? raw : throw new FormatException("Введите цвет #RRGGBB");

    private static ColorInspectorField OptionalColor(string label, string value, Action<string> set) =>
        new(label, value, raw => set(raw.Length == 0 ? "" : ColorValue(raw)));

    private static InspectorField Angle(int value, Action<int> set) =>
        new("Поворот °", value.ToString(), raw =>
        {
            if (!int.TryParse(raw, out int angle) || angle is not (0 or 90 or 180 or 270))
                throw new FormatException("Допустимые углы 0, 90, 180, 270");
            set(angle);
        });

    public IEnumerable<InspectorField> Fields(WidgetConfig draft)
    {
        yield return new("Название", draft.Title, s => draft.Title = s);
        yield return new("Шрифт", draft.FontSize.ToString(), s => draft.FontSize = Number(s, 0, 300));
        if (draft is ValueDisplayConfig value)
            yield return OptionalColor("Цвет текста", value.ValueColor, s => value.ValueColor = s);
        var pos = draft.Position;
        if (draft is PipeConfig) yield break;
        yield return new("X", pos.Col.ToString(), s => pos.Col = Number(s, 0, 100000));
        yield return new("Y", pos.Row.ToString(), s => pos.Row = Number(s, 0, 100000));
        yield return new("Ширина", pos.SizeX.ToString(), s =>
        {
            int n = Cells(s);
            if (n != pos.SizeX) pos.PixelWidth = null;
            pos.SizeX = n;
        });
        yield return new("Высота", pos.SizeY.ToString(), s =>
        {
            int n = Cells(s);
            if (n != pos.SizeY) pos.PixelHeight = null;
            pos.SizeY = n;
        });
        switch (draft)
        {
            case ValveConfig v:
                yield return Angle(v.Rotation, n => v.Rotation = n);
                yield return OptionalColor("Открыт", v.ActiveColor, color => v.ActiveColor = color);
                yield return OptionalColor("Закрыт", v.InactiveColor, color => v.InactiveColor = color);
                break;
            case PumpConfig p:
                yield return Angle(p.Rotation, n => p.Rotation = n);
                yield return OptionalColor("Работает", p.ActiveColor, color => p.ActiveColor = color);
                yield return OptionalColor("Остановлен", p.InactiveColor, color => p.InactiveColor = color);
                break;
            case TankConfig t:
                yield return OptionalColor("Жидкость", t.FillColor, color => t.FillColor = color);
                break;
        }
    }

    public static IEnumerable<InspectorField> LayerFields(GraphicPart part, bool composite)
    {
        yield return Angle(part.Angle, value => part.Angle = value);
        if (composite)
        {
            yield return new("X слоя, %", (part.X * 100).ToString(), s => part.X = Number(s, 0, 100) / 100);
            yield return new("Y слоя, %", (part.Y * 100).ToString(), s => part.Y = Number(s, 0, 100) / 100);
            yield return new("Ширина, %", (part.Width * 100).ToString(), s => part.Width = Number(s, .001, 100) / 100);
            yield return new("Высота, %", (part.Height * 100).ToString(), s => part.Height = Number(s, .001, 100) / 100);
        }
        if (part.Kind == GraphicKind.Text)
            yield return new("Текст", part.Text, s => part.Text = s);
        if (part.Kind is not (GraphicKind.Line or GraphicKind.Polyline))
            yield return new ColorInspectorField("Заливка", part.Fill, s => part.Fill = ColorValue(s));
        if (part.Kind != GraphicKind.Text)
        {
            yield return new ColorInspectorField("Контур", part.Stroke, s => part.Stroke = ColorValue(s));
            yield return new("Толщина", part.Thickness.ToString(), s => part.Thickness = Number(s, 0, 40));
        }
        if (part.Points.Count > 0)
        {
            string Format(Vertex v) => FormattableString.Invariant($"{v.X:0.####},{v.Y:0.####}");
            yield return new("Узлы 0…1", string.Join("; ", part.Points.Select(Format)), s =>
            {
                var list = new List<Vertex>();
                foreach (var pair in s.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    var xy = pair.Split(',');
                    if (xy.Length != 2) throw new FormatException("Формат узлов 0,0; 1,1");
                    list.Add(new Vertex(Number(xy[0],0,1), Number(xy[1],0,1)));
                }
                if (list.Count < (part.Kind == GraphicKind.Polygon ? 3 : 2))
                    throw new FormatException("Недостаточно узлов");
                part.Points = list;
            });
        }
        yield return new("От", part.Minimum.ToString(), s => part.Minimum = Number(s,-1e12,1e12));
        yield return new("До", part.Maximum.ToString(), s => part.Maximum = Number(s,-1e12,1e12));
        yield return new("Ход / угол", part.Amplitude.ToString(), s => part.Amplitude = Number(s,-3600,3600));
        yield return new ColorInspectorField("Цвет ВКЛ", part.ActiveFill, s => part.ActiveFill = ColorValue(s));
    }
}
