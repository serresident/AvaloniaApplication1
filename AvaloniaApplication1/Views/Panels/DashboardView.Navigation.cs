using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.Views.Canvas;
using System;
using System.Linq;

namespace AvaloniaApplication1.Views.Panels;

public partial class DashboardView
{
    private Point? _start;
    private (GraphicViewModel VM, GraphicConfig Draft, int Part, int Index, Visual Space)? _vertex;
    private double _mapScale = 1;
    private ScrollViewer Viewer => this.FindControl<ScrollViewer>("DashboardScrollViewer")!;
    private Avalonia.Controls.Canvas Guides => this.FindControl<Avalonia.Controls.Canvas>("GuideSurface")!;

    public static Vector ZoomAt(Point cursor, Vector offset, double previous, double current) =>
        ((Vector)cursor + offset) * (current / previous) - (Vector)cursor;

    private void FitView(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not DashboardViewModel vm) return;
        var viewer = Viewer;
        var content = SceneSize(vm);
        var scale = Math.Min((viewer.Viewport.Width - 24) / content.Width, (viewer.Viewport.Height - 76) / content.Height);
        vm.AdjustZoom(Math.Min(3, scale) - vm.ZoomScale);
        viewer.Offset = default;
        RefreshMap();
    }

    private static Size SceneSize(DashboardViewModel vm)
    {
        double w = 1, h = 1;
        foreach (var widget in vm.Widgets)
        {
            if (!widget.LayerVisible) continue;
            w = Math.Max(w, widget.Col * vm.CellWidth + (widget.PixelWidth ?? widget.SizeX * vm.CellWidth));
            h = Math.Max(h, widget.Row * vm.CellHeight + (widget.PixelHeight ?? widget.SizeY * vm.CellHeight));
        }
        return new Size(w + 20, h + 20);
    }

    private void ViewportChanged(object? sender, ScrollChangedEventArgs args)
    {
        RefreshMap();
        DrawGuides(null);
    }

    private void ToggleMap(object? sender, RoutedEventArgs e)
    {
        if (this.FindControl<Border>("MapFrame") is not { } frame) return;
        frame.IsVisible = MapButton.IsChecked == true;
        RefreshMap();
    }

    private void RefreshMap()
    {
        if (DataContext is not DashboardViewModel vm) return;
        MapFrame.IsVisible = vm.ProjectContext.IsDesignMode && MapButton.IsChecked == true;
        if (!MapFrame.IsVisible) return;
        var size = SceneSize(vm);
        _mapScale = Math.Min(164 / size.Width, 100 / size.Height);
        MiniMap.Children.Clear();
        foreach (var item in vm.Widgets.Where(w => w.LayerVisible))
            Box(item.Col * vm.CellWidth + 10, item.Row * vm.CellHeight + 10,
                item.PixelWidth ?? item.SizeX * vm.CellWidth, item.PixelHeight ?? item.SizeY * vm.CellHeight, false);
        var zoom = vm.ZoomScale;
        Box(Viewer.Offset.X / zoom, Viewer.Offset.Y / zoom, Viewer.Viewport.Width / zoom, Viewer.Viewport.Height / zoom, true);
        void Box(double x, double y, double w, double h, bool viewport)
        {
            if (viewport)
            {
                w = Math.Min(w, size.Width - x);
                h = Math.Min(h, size.Height - y);
            }
            var box = new Rectangle { Width = Math.Max(1,w * _mapScale), Height = Math.Max(1,h * _mapScale),
                Stroke = viewport ? Brushes.Orange : Brushes.SteelBlue, StrokeThickness = viewport ? 2 : 1 };
            Avalonia.Controls.Canvas.SetLeft(box, x * _mapScale);
            Avalonia.Controls.Canvas.SetTop(box, y * _mapScale);
            MiniMap.Children.Add(box);
        }
    }

    private void MapPressed(object? sender, PointerPressedEventArgs args)
    {
        if (DataContext is not DashboardViewModel vm) return;
        var p = args.GetPosition(MiniMap);
        Viewer.Offset = new Vector(p.X * vm.ZoomScale / _mapScale - Viewer.Viewport.Width / 2,
            p.Y * vm.ZoomScale / _mapScale - Viewer.Viewport.Height / 2);
        args.Handled = true;
    }

    private void ToggleRulers(object? sender, RoutedEventArgs args) => DrawGuides(null);

    private void DrawGuides(Point? pointer)
    {
        if (DataContext is not DashboardViewModel vm || this.FindControl<Avalonia.Controls.Canvas>("GuideSurface") is not { } surface) return;
        if (surface.Children.Count > 0) surface.Children.Clear();
        if (RulerButton.IsChecked == true)
        {
            var z = vm.ZoomScale;
            var step = Math.Max(1,Math.Ceiling(75 / (vm.CellWidth * z))) * vm.CellWidth;
            for (double x = 10*z - Viewer.Offset.X; x < surface.Bounds.Width; x += step*z)
                if (x >= 0) Label(x,0,$"{(x + Viewer.Offset.X)/z - 10:0}");
            for (double y = 10*z - Viewer.Offset.Y; y < surface.Bounds.Height; y += step*z)
                if (y > 14) Label(0,y,$"{(y + Viewer.Offset.Y)/z - 10:0}");
            if (pointer is Point p)
            {
                Segment(new Point(0,p.Y), new Point(surface.Bounds.Width,p.Y));
                Segment(new Point(p.X,0), new Point(p.X,surface.Bounds.Height));
            }
        }
        if (_start is Point start && pointer is Point end)
        {
            Segment(start,end);
            Label((end.X+start.X)/2,(end.Y+start.Y)/2,$"{((Vector)(end-start)).Length/vm.ZoomScale:F1} DIP");
        }
        void Segment(Point from, Point to) => surface.Children.Add(new Line
            { StartPoint = from, EndPoint = to, Stroke = Brushes.DodgerBlue, StrokeThickness = 1 });
        void Label(double x, double y, string text)
        {
            var label = new TextBlock { Text = text, FontSize = 11, Background = Brushes.SlateGray, Foreground = Brushes.White };
            Avalonia.Controls.Canvas.SetLeft(label,x); Avalonia.Controls.Canvas.SetTop(label,y);
            surface.Children.Add(label);
        }
    }

    private bool BeginTool(PointerPressedEventArgs e)
    {
        if (!IsDesignModeActive() || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed ||
            e.Source is not Visual v || !v.GetVisualAncestors().Contains(Viewer)) return false;
        if (VertexButton.IsChecked == true)
        {
            double best = 14;
            foreach (var visual in Viewer.GetVisualDescendants().OfType<GraphicSurface>())
            {
                if (visual.DataContext is not GraphicViewModel { IsSelected: true, CanSelect: true } item) continue;
                for (int i = 0; i < item.Layers.Count; i++)
                {
                    var part = item.Layers[i].Part;
                    if (i >= visual.Children.Count) continue;
                    var space = visual.Children[i];
                    for (int j = 0; j < part.Points.Count; j++)
                    {
                        var point = part.Points[j];
                        var screen = space.TranslatePoint(new Point(point.X * space.Bounds.Width, point.Y * space.Bounds.Height), this);
                        if (screen == null || ((Vector)(screen.Value - e.GetPosition(this))).Length >= best) continue;
                        best = ((Vector)(screen.Value - e.GetPosition(this))).Length;
                        var copy = System.Text.Json.JsonSerializer.Deserialize<GraphicConfig>(
                            System.Text.Json.JsonSerializer.Serialize((GraphicConfig)item.OriginalConfig))!;
                        _vertex = (item,copy,i,j,space);
                    }
                }
            }
        }
        if (_vertex == null && MeasureButton.IsChecked != true) return false;
        _start = e.GetPosition(Guides);
        e.Pointer.Capture(this);
        e.Handled = true;
        return true;
    }

    private bool MoveTool(PointerEventArgs e)
    {
        if (!IsDesignModeActive() || (_start == null && RulerButton.IsChecked != true)) return false;
        DrawGuides(e.GetPosition(Guides));
        if (_start == null) return false;
        e.Handled = true;
        return true;
    }

    private bool EndTool(PointerReleasedEventArgs e)
    {
        if (_start == null || DataContext is not DashboardViewModel vm) return false;
        var end = e.GetPosition(Guides);
        DrawGuides(end);
        if (_vertex is { } edit && edit.VM.CanSelect && IsDesignModeActive())
        {
            var local = e.GetPosition(edit.Space);
            var size = edit.Space.Bounds.Size;
            if (size.Width > 0 && size.Height > 0)
            {
                edit.Draft.Parts[edit.Part].Points[edit.Index] = new Vertex(
                    Math.Clamp(local.X / size.Width,0,1), Math.Clamp(local.Y / size.Height,0,1));
                edit.VM.UpdateFromConfig(edit.Draft);
                vm.RecordStep("Перемещение вершины", "Move");
                if (vm.Studio.IsOpen) vm.Studio.Inspect();
            }
        }
        _start = null;
        _vertex = null;
        e.Pointer.Capture(null);
        e.Handled = true;
        return true;
    }

    private void CancelTool()
    {
        if (_start == null) return;
        _start = null;
        _vertex = null;
        DrawGuides(null);
    }
}
