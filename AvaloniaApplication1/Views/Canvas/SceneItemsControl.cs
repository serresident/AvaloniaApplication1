using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Panels;

namespace AvaloniaApplication1.Views.Canvas;

public sealed class SceneItemsControl : ItemsControl
{
    protected override Type StyleKeyOverride => typeof(ItemsControl);
    private const int VirtualizationThreshold = 128;
    private DashboardViewModel? _scene;
    private SceneIndex? _index;
    internal SceneIndex? Index => _scene == null ? null : _index ??= new SceneIndex(_scene);
    private readonly ObservableCollection<WidgetViewModelBase> _visible = new();
    public System.Collections.Generic.IEnumerable<WidgetViewModelBase> Query(Rect region) =>
        Index?.Query(region) ?? Enumerable.Empty<WidgetViewModelBase>();
    private Rect _viewport;
    private Rect _buffer;
    private bool _pending;

    public SceneItemsControl()
    {
        AttachedToVisualTree += (_, _) => Connect(DataContext as DashboardViewModel);
        DetachedFromVisualTree += (_, _) => Connect(null);
        DataContextChanged += (_, _) =>
        {
            if (TopLevel.GetTopLevel(this) != null) Connect(DataContext as DashboardViewModel);
        };
        EffectiveViewportChanged += (_, args) =>
        {
            _viewport = args.EffectiveViewport;
            if (!_buffer.Contains(_viewport)) Schedule();
        };
    }

    private void Connect(DashboardViewModel? next)
    {
        if (_scene == next) return;
        if (_scene != null)
        {
            _scene.SceneChanged -= InvalidateIndex;
            _scene.ProjectContext.PropertyChanged -= ModeChanged;
        }
        _scene = next;
        _index = null;
        _buffer = default;
        _visible.Clear();
        if (next != null)
        {
            next.SceneChanged += InvalidateIndex;
            next.ProjectContext.PropertyChanged += ModeChanged;
        }
        Refresh();
    }

    private void ModeChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "IsDesignMode") Schedule();
    }

    private void InvalidateIndex()
    {
        _index = null;
        if (ItemsSource == _visible || _scene is { Widgets.Count: >= VirtualizationThreshold, ProjectContext.IsDesignMode: false }) Schedule();
    }

    private void Schedule()
    {
        if (_pending) return;
        _pending = true;
        Dispatcher.UIThread.Post(() => { _pending = false; Refresh(); }, DispatcherPriority.Loaded);
    }

    private void Refresh()
    {
        if (_scene == null || _scene.ProjectContext.IsDesignMode || _scene.Widgets.Count < VirtualizationThreshold)
        {
            MinWidth = MinHeight = 0;
            ItemsSource = _scene?.Widgets;
            _visible.Clear();
            return;
        }

        var index = Index!;
        MinWidth = index.Extent.Right + 20;
        MinHeight = index.Extent.Bottom + 20;
        _buffer = _viewport.Inflate(120);
        var wanted = index.Query(_buffer.Inflate(40)).ToList();
        var set = wanted.ToHashSet();
        for (int i = _visible.Count - 1; i >= 0; i--)
            if (!set.Contains(_visible[i])) _visible.RemoveAt(i);
        for (int i = 0; i < wanted.Count; i++)
        {
            if (i < _visible.Count && _visible[i] == wanted[i]) continue;
            int previous = _visible.IndexOf(wanted[i]);
            if (previous >= 0) _visible.Move(previous, i);
            else _visible.Insert(i, wanted[i]);
        }
        ItemsSource = _visible;
    }
}
