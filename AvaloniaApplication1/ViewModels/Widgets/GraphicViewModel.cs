using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia.Threading;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication1.ViewModels.Widgets;

public sealed partial class GraphicLayer(GraphicPart part) : ObservableObject
{
    public GraphicPart Part { get; } = part;
    [ObservableProperty] private double? _value;
    public double Fraction => Value is double v && Part.Maximum > Part.Minimum
        ? Math.Clamp((v - Part.Minimum) / (Part.Maximum - Part.Minimum), 0, 1) : 0;
}

public sealed class GraphicViewModel : WidgetViewModelBase
{
    private readonly SerialDisposable _subscriptions = new();
    public IReadOnlyList<GraphicLayer> Layers { get; private set; } = Array.Empty<GraphicLayer>();

    public GraphicViewModel(GraphicConfig config, IDataCoreService core, IProjectContextService context)
        : base(config, core, context)
    {
        Disposables.Add(_subscriptions);
        Bind(config);
    }

    public override void UpdateFromConfig(WidgetConfig config)
    {
        base.UpdateFromConfig(config);
        if (config is GraphicConfig graphic) Bind(graphic);
    }

    private void Bind(GraphicConfig config)
    {
        ((GraphicConfig)OriginalConfig).Parts = config.Parts;
        var subscriptions = new CompositeDisposable();
        _subscriptions.Disposable = subscriptions;
        Layers = config.Parts.Select(p => new GraphicLayer(p)).ToArray();
        foreach (var group in Layers.Where(l => l.Part.Action != GraphicAction.None &&
                     !string.IsNullOrWhiteSpace(l.Part.TagId)).GroupBy(l => l.Part.TagId, StringComparer.OrdinalIgnoreCase))
        {
            void Apply(TagSnapshot sample)
            {
                if (subscriptions.IsDisposed) return;
                double? value = null;
                if (sample.Quality is TagQuality.Good or TagQuality.Overridden && sample.Value != null)
                {
                    if (sample.Value is bool flag)
                    {
                        foreach (var layer in group) layer.Value = flag ? layer.Part.Maximum : layer.Part.Minimum;
                        return;
                    }
                    else if (double.TryParse(sample.Value.ToString(), out var n) && double.IsFinite(n)) value = n;
                }
                foreach (var layer in group) layer.Value = value;
            }
            DataService.SnapshotUpdates.Where(s => string.Equals(s.TagId, group.Key, StringComparison.OrdinalIgnoreCase))
                .Sample(TimeSpan.FromMilliseconds(60))
                .Subscribe(s => Dispatcher.UIThread.Post(() => Apply(s))).DisposeWith(subscriptions);
            Apply(DataService.GetTagSnapshot(group.Key));
        }
        OnPropertyChanged(nameof(Layers));
    }
}
