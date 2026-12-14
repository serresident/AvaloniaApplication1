using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia.Media;
using AvaloniaApplication1.Controls.Indication;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Common;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class TrendPenViewModel : ObservableObject, ITrendPenRenderData, IDisposable
    {
        private readonly CompositeDisposable _disposables = new();
        private readonly SerialDisposable _subscriptionDisposable = new();
        private readonly RingBuffer<double> _buffer;
        private readonly object _sampleGate = new();
        private double _latestRawValue = double.NaN;
        private DateTime? _lastValid;
        private TagQuality _sampleQuality = TagQuality.Uninitialized;
        [ObservableProperty] private string _sampleInfo = "Нет данных";

        private void Receive(object? value, TagQuality quality, DateTime? timestamp)
        {
            lock (_sampleGate)
            {
                _sampleQuality = quality;
                _latestRawValue = double.NaN;
                if (quality != TagQuality.Good || !TryConvertDouble(value, out var number) || !double.IsFinite(number)) return;
                _latestRawValue = number;
                _lastValid = timestamp ?? DateTime.UtcNow;
            }
        }


        public TrendPenConfig Config { get; private set; }
        public IDataCoreService DataService { get; }

        [ObservableProperty]
        private string _name = "Перо";

        [ObservableProperty]
        private string _colorHex = "#00FFCC";

        [ObservableProperty]
        private IBrush _penBrush = Brushes.Aqua;

        [ObservableProperty]
        private double _thickness = 2.0;

        [ObservableProperty]
        private string _strokeStyle = "Solid";

        [ObservableProperty]
        private string _interpolationMode = "Linear";

        [ObservableProperty]
        private string _yAxisBinding = "Left";

        [ObservableProperty]
        private double _minValue = 0.0;

        [ObservableProperty]
        private double _maxValue = 100.0;

        [ObservableProperty]
        private bool _autoScale = false;

        [ObservableProperty]
        private string _units = string.Empty;

        [ObservableProperty]
        private string _format = "{0:F1}";

        [ObservableProperty]
        private bool _isVisible = true;

        [ObservableProperty]
        private double _latestValue;

        [ObservableProperty]
        private double _statMin;

        [ObservableProperty]
        private double _statMax;

        [ObservableProperty]
        private string _latestFormatted = "---";

        [ObservableProperty]
        private string _minFormatted = "---";

        [ObservableProperty]
        private string _maxFormatted = "---";

        public RingBuffer<double> Buffer => _buffer;
        public IReadOnlyList<double> Values => _buffer;

        public Guid Id => Config.Id;

        public TrendPenViewModel(TrendPenConfig config, IDataCoreService dataService, int bufferCapacity = 120)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            DataService = dataService ?? throw new ArgumentNullException(nameof(dataService));

            _buffer = new RingBuffer<double>(bufferCapacity > 0 ? bufferCapacity : 120);
            _disposables.Add(_subscriptionDisposable);

            ApplyConfig(config);
            InitializeInitialValue();
            SubscribeToDataService();
        }

        private void ApplyConfig(TrendPenConfig config)
        {
            Config = config;
            Name = config.Name;
            ColorHex = config.ColorHex;
            PenBrush = CreateBrush(config.ColorHex);
            Thickness = config.Thickness;
            StrokeStyle = config.StrokeStyle;
            InterpolationMode = config.InterpolationMode;
            YAxisBinding = config.YAxisBinding;
            MinValue = config.MinValue;
            MaxValue = config.MaxValue > config.MinValue ? config.MaxValue : config.MinValue + 1.0;
            AutoScale = config.AutoScale;
            Units = config.Units ?? string.Empty;
            Format = string.IsNullOrWhiteSpace(config.Format) ? "{0:F1}" : config.Format;
            IsVisible = config.IsVisible;
        }

        private static IBrush CreateBrush(string hex)
        {
            try
            {
                return new SolidColorBrush(Color.Parse(hex));
            }
            catch
            {
                return Brushes.Aqua;
            }
        }

        private void InitializeInitialValue()
        {
            var source = Config.Source;
            if (source != null)
            {
                var snapshot = !string.IsNullOrEmpty(source.TagId)
                    ? DataService.GetTagSnapshot(source.TagId)
                    : DataService.GetTagSnapshot(source.ConnId, source.Address);
                Receive(snapshot.Value, snapshot.Quality, snapshot.Timestamp);
            }
            _buffer.PreFill(double.NaN);
            PushSample();

        }

        private void SubscribeToDataService()
        {
            if (Config.Source == null) return;

            string? connId = Config.Source.ConnId;
            string? address = Config.Source.Address;
            string? tagId = Config.Source.TagId;

            if ((string.IsNullOrEmpty(connId) || string.IsNullOrEmpty(address)) && !string.IsNullOrEmpty(tagId) && DataService.TagManager != null)
            {
                var tagDef = DataService.TagManager.GetTagDefinition(tagId);
                if (tagDef != null)
                {
                    connId = tagDef.ConnId;
                    address = tagDef.Address;
                }
            }

            var composite = new CompositeDisposable();

            if (!string.IsNullOrEmpty(connId) && !string.IsNullOrEmpty(address))
            {
                var tagSub = DataService.TagUpdates
                    .Where(t => string.Equals(t.ConnId, connId, StringComparison.OrdinalIgnoreCase) &&
                                string.Equals(t.Address, address, StringComparison.OrdinalIgnoreCase))
                    .Subscribe(tag => Receive(tag.Value, tag.Quality, tag.Timestamp));
                composite.Add(tagSub);
            }

            if (!string.IsNullOrEmpty(tagId))
            {
                var snapSub = DataService.SnapshotUpdates
                    .Where(s => string.Equals(s.TagId, tagId, StringComparison.OrdinalIgnoreCase))
                    .Subscribe(s => Receive(s.Value, s.Quality, s.Timestamp));
                composite.Add(snapSub);
            }

            _subscriptionDisposable.Disposable = composite;
        }

        public void PushSample()
        {
            double val;
            DateTime? last;
            TagQuality quality;
            lock (_sampleGate) { val = _latestRawValue; last = _lastValid; quality = _sampleQuality; }
            SampleInfo = last == null ? "Нет достоверных данных" :
                $"Последняя достоверная выборка {last.Value.ToLocalTime():dd.MM HH:mm:ss} · {quality}";
            _buffer.Push(val);
            LatestValue = val;
            UpdateStatistics(quality);
        }

        public void UpdateStatistics() => UpdateStatistics(_sampleQuality);

        private void UpdateStatistics(TagQuality quality)
        {
            if (_buffer.Count == 0) return;

            double min = double.MaxValue;
            double max = double.MinValue;
            for (int i = 0; i < _buffer.Count; i++)
            {
                double v = _buffer[i];
                if (v < min) min = v;
                if (v > max) max = v;
            }

            StatMin = min > max ? double.NaN : min;
            StatMax = min > max ? double.NaN : max;
            LatestFormatted = double.IsFinite(LatestValue) ? FormatValue(LatestValue) :
                quality switch
                {
                    TagQuality.Stale => "Устарело",
                    TagQuality.Overridden => "Вручную",
                    TagQuality.CommFailure or TagQuality.Timeout => "Нет связи",
                    _ => "—"
                };
            MinFormatted = FormatValue(StatMin);
            MaxFormatted = FormatValue(StatMax);
        }

        public string FormatValue(double value)
        {
            if (!double.IsFinite(value)) return "—";
            try
            {
                return string.Format(CultureInfo.InvariantCulture, Format, value);
            }
            catch
            {
                return value.ToString("F1", CultureInfo.InvariantCulture);
            }
        }

        public void UpdateFromConfig(TrendPenConfig newConfig)
        {
            bool sourceChanged = Config.Source?.ConnId != newConfig.Source?.ConnId ||
                                 Config.Source?.Address != newConfig.Source?.Address;

            ApplyConfig(newConfig);

            if (sourceChanged)
            {
                SubscribeToDataService();
            }
            UpdateStatistics();
        }

        public static bool TryConvertDouble(object? valObj, out double result)
        {
            if (valObj == null) { result = 0; return false; }
            if (valObj is double d) { result = d; return true; }
            if (valObj is float f) { result = f; return true; }
            if (valObj is int i) { result = i; return true; }
            if (valObj is short s) { result = s; return true; }
            if (valObj is ushort us) { result = us; return true; }
            if (valObj is uint ui) { result = ui; return true; }
            if (valObj is long l) { result = l; return true; }
            if (valObj is bool b) { result = b ? 1.0 : 0.0; return true; }
            return double.TryParse(valObj.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }
    }
}
