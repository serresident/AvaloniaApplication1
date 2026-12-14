using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Input;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Panels;

namespace AvaloniaApplication1.Views.Canvas;

internal sealed class DrawingGesture(DashboardPanel panel, Action repaint)
{
    private readonly List<Point> _vertices = new();
    private IPointer? _capture;
    private GraphicKind _kind;
    public Point? Cursor { get; private set; }
    public IReadOnlyList<Point> Vertices => _vertices;
    public bool IsPath => _kind is GraphicKind.Polygon or GraphicKind.Polyline or GraphicKind.Line;

    public bool Press(DrawingStudio? studio, PointerPressedEventArgs e)
    {
        if (studio == null || !Enum.TryParse<GraphicKind>(studio.Tool, out var kind)) return false;
        panel.Focus();
        e.Handled = true;
        if (!e.GetCurrentPoint(panel).Properties.IsLeftButtonPressed)
        {
            Cancel();
            studio.Choose("Select");
            return true;
        }
        if (kind != _kind) Cancel();
        _kind = kind;
        var point = e.GetPosition(panel);
        if (kind is GraphicKind.Polygon or GraphicKind.Polyline)
        {
            bool repeat = _vertices.Count > 0 && ((Vector)(_vertices[^1] - point)).Length <= 4;
            if (!repeat) _vertices.Add(point);
            else if (_vertices.Count >= (kind == GraphicKind.Polygon ? 3 : 2)) Finish(studio);
        }
        else
        {
            _vertices.Add(point);
            _capture = e.Pointer;
            e.Pointer.Capture(panel);
        }
        repaint();
        return true;
    }

    public bool Move(Point point)
    {
        if (_vertices.Count == 0) return false;
        Cursor = point;
        if (!IsPath) panel.SelectionBoxRect = new Rect(_vertices[0], point).Normalize();
        repaint();
        return true;
    }

    public bool Release(DrawingStudio? studio, PointerReleasedEventArgs e)
    {
        if (_vertices.Count == 0) return false;
        if (_capture != null)
        {
            _vertices.Add(e.GetPosition(panel));
            if (studio != null && studio.Tool == _kind.ToString()) Finish(studio);
            else Cancel();
        }
        e.Handled = true;
        return true;
    }

    private void Finish(DrawingStudio studio)
    {
        double x = _vertices.Min(p => p.X), y = _vertices.Min(p => p.Y);
        double width = _vertices.Max(p => p.X) - x, height = _vertices.Max(p => p.Y) - y;
        double cw = panel.CellWidth, ch = panel.CellHeight;
        var position = new WidgetPosition
        {
            Col = Math.Max(0, Math.Round(x / cw)), Row = Math.Max(0, Math.Round(y / ch)),
            SizeX = Math.Max(1, (int)Math.Round(width / cw)), SizeY = Math.Max(1, (int)Math.Round(height / ch))
        };
        List<Vertex> points = IsPath ? _vertices.Select(p => new Vertex(
            width < 1 ? .5 : (p.X - x) / width, height < 1 ? .5 : (p.Y - y) / height)).ToList() : [];
        Cancel();
        studio.Draw(_kind, position, points);
    }

    public void CaptureLost()
    {
        // Avalonia also releases implicit capture after each path vertex.
        if (_capture != null) Cancel();
    }

    public void Cancel()
    {
        if (_vertices.Count == 0) return;
        _vertices.Clear();
        Cursor = null;
        panel.SelectionBoxRect = null;
        var pointer = _capture;
        _capture = null;
        if (pointer?.Captured == panel) pointer.Capture(null);
        repaint();
    }
}
