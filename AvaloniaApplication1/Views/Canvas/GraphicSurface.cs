using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.Views.Canvas;

public sealed class GraphicSurface : Panel
{
    public static readonly StyledProperty<IReadOnlyList<GraphicLayer>?> LayersProperty =
        AvaloniaProperty.Register<GraphicSurface, IReadOnlyList<GraphicLayer>?>(nameof(Layers));
    public IReadOnlyList<GraphicLayer>? Layers
    {
        get => GetValue(LayersProperty);
        set => SetValue(LayersProperty, value);
    }

    private readonly Dictionary<GraphicLayer, Control> _visuals = new();
    private bool _attached;

    public GraphicSurface()
    {
        Background = Brushes.Transparent;
        AttachedToVisualTree += (_, _) => { _attached = true; Rebuild(); };
        DetachedFromVisualTree += (_, _) => { _attached = false; Rebuild(); };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LayersProperty) Rebuild();
    }

    private static IBrush Brush(string value) =>
        Color.TryParse(value, out var color) ? new SolidColorBrush(color) : Brushes.Transparent;

    private void Rebuild()
    {
        foreach (var layer in _visuals.Keys) layer.PropertyChanged -= LayerChanged;
        _visuals.Clear();
        Children.Clear();
        if (!_attached || Layers == null) return;
        foreach (var layer in Layers)
        {
            var part = layer.Part;
            Control visual = part.Kind switch
            {
                GraphicKind.Ellipse => new Ellipse(),
                GraphicKind.Text => new Viewbox { Child = new TextBlock { FontSize = 24 } },
                GraphicKind.Polygon => new Polygon(),
                GraphicKind.Line or GraphicKind.Polyline => new Polyline(),
                _ => new Rectangle()
            };
            if (visual is Shape shape)
            {
                shape.StrokeThickness = part.Thickness;
                shape.Stroke = Brush(part.Stroke);
                shape.Fill = shape is Polyline ? null : Brush(part.Fill);
            }
            _visuals.Add(layer, visual);
            Children.Add(visual);
            layer.PropertyChanged += LayerChanged;
            Apply(layer, visual);
        }
    }

    private void LayerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is GraphicLayer layer && _visuals.TryGetValue(layer, out var visual)) Apply(layer, visual);
    }

    private static void Apply(GraphicLayer layer, Control visual)
    {
        var p = layer.Part;
        double fraction = layer.Fraction;
        bool active = fraction >= .5;
        var action = layer.Value.HasValue ? p.Action : GraphicAction.None;
        visual.Opacity = action switch
        {
            GraphicAction.Visibility => active ? 1 : 0,
            GraphicAction.Opacity => fraction,
            _ => p.Action != GraphicAction.None && layer.Value == null ? .6 : 1
        };
        visual.RenderTransform = action switch
        {
            GraphicAction.Rotation => new RotateTransform(p.Angle + fraction * p.Amplitude),
            GraphicAction.MoveX => new TranslateTransform(fraction * p.Amplitude, 0),
            GraphicAction.MoveY => new TranslateTransform(0, fraction * p.Amplitude),
            GraphicAction.Scale => new ScaleTransform(fraction, fraction),
            _ => p.Angle == 0 ? null : new RotateTransform(p.Angle)
        };
        if (p.Angle != 0 && action is GraphicAction.MoveX or GraphicAction.MoveY or GraphicAction.Scale)
        {
            var transforms = new TransformGroup();
            transforms.Children.Add(new RotateTransform(p.Angle));
            transforms.Children.Add((Transform)visual.RenderTransform!);
            visual.RenderTransform = transforms;
        }
        string color = action == GraphicAction.Color && active ? p.ActiveFill : p.Fill;
        if (visual is Viewbox { Child: TextBlock label })
        {
            label.Foreground = Brush(color);
            label.Text = action == GraphicAction.Text ? $"{p.Text} {layer.Value:0.##}" : p.Text;
        }
        if (p.Action == GraphicAction.Color && visual is Shape shape)
        {
            if (shape is Polyline) shape.Stroke = Brush(active ? p.ActiveFill : p.Stroke);
            else shape.Fill = Brush(color);
        }
    }

    private static Rect Area(GraphicPart p, Size size) =>
        new(p.X * size.Width, p.Y * size.Height, p.Width * size.Width, p.Height * size.Height);

    protected override Size MeasureOverride(Size availableSize)
    {
        if (double.IsInfinity(availableSize.Width) || double.IsInfinity(availableSize.Height))
            availableSize = new Size(100, 100);
        foreach (var (layer, child) in _visuals)
        {
            var size = Area(layer.Part, availableSize).Size;
            if (child is Polygon or Polyline)
            {
                var points = layer.Part.Points.Select(v => new Point(v.X * size.Width, v.Y * size.Height)).ToList();
                if (child is Polygon polygon) polygon.Points = points;
                if (child is Polyline line) line.Points = points;
            }
            child.Measure(size);
        }
        return availableSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var (layer, child) in _visuals) child.Arrange(Area(layer.Part, finalSize));
        return finalSize;
    }
}
