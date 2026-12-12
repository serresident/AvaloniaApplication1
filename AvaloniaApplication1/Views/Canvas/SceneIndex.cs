using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.Views.Canvas;

internal sealed class SceneIndex
{
    private readonly record struct Entry(Rect Bounds, int Order, WidgetViewModelBase Widget);

    private sealed class Node(Rect area, int depth)
    {
        private readonly List<Entry> _entries = new();
        private Node[]? _children;

        public void Insert(Entry item)
        {
            if (_children == null && _entries.Count >= 12 && depth < 10)
            {
                double w = area.Width / 2, h = area.Height / 2;
                _children = Enumerable.Range(0, 4).Select(i => new Node(
                    new Rect(area.X + i % 2 * w, area.Y + i / 2 * h, w, h), depth + 1)).ToArray();
                var previous = _entries.ToArray();
                _entries.Clear();
                foreach (var entry in previous) Insert(entry);
            }
            if (_children != null)
                foreach (var child in _children)
                    if (child.Contains(item.Bounds))
                    {
                        child.Insert(item);
                        return;
                    }
            _entries.Add(item);
        }

        private bool Contains(Rect bounds) => area.Contains(bounds);

        public void Query(Rect region, List<Entry> result)
        {
            if (!area.Intersects(region)) return;
            foreach (var entry in _entries)
                if (entry.Bounds.Intersects(region)) result.Add(entry);
            if (_children != null)
                foreach (var child in _children) child.Query(region, result);
        }
    }

    private readonly Node _root;
    public Rect Extent { get; }

    public SceneIndex(DashboardViewModel vm)
    {
        var entries = new List<Entry>(vm.Widgets.Count);
        var extent = new Rect(0, 0, 1, 1);
        foreach (var widget in vm.Widgets)
        {
            var bounds = new Rect(widget.Col * vm.CellWidth, widget.Row * vm.CellHeight,
                Math.Max(1, widget.PixelWidth ?? widget.SizeX * vm.CellWidth),
                Math.Max(1, widget.PixelHeight ?? widget.SizeY * vm.CellHeight));
            if (widget is PipeWidgetViewModel pipe)
            {
                foreach (var pt in pipe.GetAbsoluteGridPoints())
                    bounds = bounds.Union(new Rect((pt.X + .5) * vm.CellWidth, (pt.Y + .5) * vm.CellHeight, 1, 1));
                bounds = bounds.Inflate(pipe.Thickness / 2 + 8);
            }
            if (widget.OriginalConfig is GraphicConfig graphic)
            {
                double padding = 0;
                foreach (var layer in graphic.Parts)
                {
                    if (layer.Action is GraphicAction.MoveX or GraphicAction.MoveY)
                        padding = Math.Max(padding, Math.Abs(layer.Amplitude));
                    if (layer.Angle != 0 || layer.Action == GraphicAction.Rotation)
                        padding = Math.Max(padding, Math.Max(bounds.Width, bounds.Height));
                }
                bounds = bounds.Inflate(padding);
            }
            extent = extent.Union(bounds);
            entries.Add(new Entry(bounds, entries.Count, widget));
        }
        Extent = extent;
        _root = new Node(extent, 0);
        foreach (var item in entries) _root.Insert(item);
    }

    public IEnumerable<WidgetViewModelBase> Query(Rect region)
    {
        var hits = new List<Entry>();
        _root.Query(region, hits);
        hits.Sort((a,b) => a.Order.CompareTo(b.Order));
        return hits.Select(e => e.Widget);
    }
}
