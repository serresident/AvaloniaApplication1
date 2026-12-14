using System;
using AvaloniaApplication1.ViewModels.Core;
using System.Threading.Tasks;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class CommandButtonViewModel : WidgetViewModelBase
    {
        private static readonly IBrush BrightWhiteBrush = new SolidColorBrush(Avalonia.Media.Color.Parse("#FFFFFF"));
        private static readonly IBrush DimmedGrayBrush = new SolidColorBrush(Avalonia.Media.Color.Parse("#77777A"));
        private static readonly IBrush DefaultTrackBg = new SolidColorBrush(Avalonia.Media.Color.Parse("#2B2B30"));
        private static readonly IBrush DefaultTrackBorder = new SolidColorBrush(Avalonia.Media.Color.Parse("#505058"));
        private static readonly IBrush ActiveTrackBorder = new SolidColorBrush(Avalonia.Media.Color.Parse("#44FFFFFF"));
        private static readonly IBrush SwitchFaceplateBg = new SolidColorBrush(Avalonia.Media.Color.Parse("#212226"));
        private static readonly IBrush RaisedShoulderBg = new SolidColorBrush(Avalonia.Media.Color.Parse("#383A40"));
        private static readonly IBrush DepressedShoulderBg = new SolidColorBrush(Avalonia.Media.Color.Parse("#202124"));

        public CommandButtonConfig TypedConfig => (CommandButtonConfig)OriginalConfig;

        // ── State (for Latching/ToggleSwitch mode) ──
        [ObservableProperty]
        private bool _isActive;

        // ── Switch Style & Orientation ──
        [ObservableProperty]
        private string _switchStyle = "Pill";

        [ObservableProperty]
        private string _orientation = "Horizontal";

        /// <summary>True when ButtonMode == ToggleSwitch — switches to multi-style vector toggle display.</summary>
        public bool IsToggleSwitchMode => string.Equals(TypedConfig.ButtonMode, "ToggleSwitch", StringComparison.OrdinalIgnoreCase);
        public bool IsRockerStyle => string.Equals(SwitchStyle, "Rocker", StringComparison.OrdinalIgnoreCase);
        public bool IsLeverStyle => string.Equals(SwitchStyle, "Lever", StringComparison.OrdinalIgnoreCase);
        public bool IsPillStyle => !IsRockerStyle && !IsLeverStyle;
        public bool IsVertical => string.Equals(Orientation, "Vertical", StringComparison.OrdinalIgnoreCase);
        public bool IsHorizontal => !IsVertical;

        // ── Displayed label (reacts to IsActive for Latching) ──
        [ObservableProperty]
        private string _currentLabel = string.Empty;

        // ── Displayed background color ──
        [ObservableProperty]
        private IBrush _currentBackground = Brushes.DimGray;

        [ObservableProperty]
        private IBrush _buttonBackground = Brushes.DimGray;

        [ObservableProperty]
        private IBrush _brushOn = new SolidColorBrush(Avalonia.Media.Color.Parse("#00AA44"));

        [ObservableProperty]
        private IBrush _brushOff = new SolidColorBrush(Avalonia.Media.Color.Parse("#AA2200"));

        [ObservableProperty]
        private IBrush _onLabelBrush = BrightWhiteBrush;

        [ObservableProperty]
        private IBrush _offLabelBrush = DimmedGrayBrush;

        [ObservableProperty]
        private IBrush _trackBackground = DefaultTrackBg;

        [ObservableProperty]
        private IBrush _trackBorderBrush = DefaultTrackBorder;

        [ObservableProperty]
        private IBrush _activeShoulderBg = RaisedShoulderBg;

        [ObservableProperty]
        private IBrush _inactiveShoulderBg = DepressedShoulderBg;

        public CommandButtonViewModel(CommandButtonConfig config, IDataCoreService dataService, IProjectContextService projectContext)
            : base(config, dataService, projectContext)
        {
            _switchStyle = string.IsNullOrEmpty(config.SwitchStyle) ? "Pill" : config.SwitchStyle;
            _orientation = string.IsNullOrEmpty(config.Orientation) ? "Horizontal" : config.Orientation;
            SyncVisual();
        }

        partial void OnIsActiveChanged(bool value)
        {
            SyncVisual();
        }

        partial void OnSwitchStyleChanged(string value)
        {
            TypedConfig.SwitchStyle = value;
            OnPropertyChanged(nameof(IsPillStyle));
            OnPropertyChanged(nameof(IsRockerStyle));
            OnPropertyChanged(nameof(IsLeverStyle));
            SyncVisual();
        }

        partial void OnOrientationChanged(string value)
        {
            TypedConfig.Orientation = value;
            OnPropertyChanged(nameof(IsVertical));
            OnPropertyChanged(nameof(IsHorizontal));
            SyncVisual();
        }

        public void SyncVisual()
        {
            var cfg = TypedConfig;
            ParseBrush(cfg.ColorOn, out var bOn);
            BrushOn = bOn;
            ParseBrush(cfg.ColorOff, out var bOff);
            BrushOff = bOff;

            OnLabelBrush = IsActive ? BrightWhiteBrush : DimmedGrayBrush;
            OffLabelBrush = IsActive ? DimmedGrayBrush : BrightWhiteBrush;

            ActiveShoulderBg = IsActive ? RaisedShoulderBg : DepressedShoulderBg;
            InactiveShoulderBg = !IsActive ? RaisedShoulderBg : DepressedShoulderBg;

            if (cfg.ButtonMode == "Latching")
            {
                CurrentLabel = IsActive ? cfg.LabelOn : cfg.LabelOff;
                CurrentBackground = IsActive ? BrushOn : BrushOff;
                ButtonBackground = CurrentBackground;
            }
            else if (cfg.ButtonMode == "ToggleSwitch")
            {
                CurrentLabel = IsActive ? cfg.LabelOn : cfg.LabelOff;
                CurrentBackground = IsActive ? BrushOn : BrushOff;
                ButtonBackground = SwitchFaceplateBg;
                TrackBackground = IsActive ? BrushOn : DefaultTrackBg;
                TrackBorderBrush = IsActive ? ActiveTrackBorder : DefaultTrackBorder;
            }
            else
            {
                CurrentLabel = cfg.Title;
                CurrentBackground = new SolidColorBrush(Avalonia.Media.Color.Parse("#4A4A4D"));
                ButtonBackground = CurrentBackground;
            }
        }

        private static void ParseBrush(string hex, out IBrush brush)
        {
            brush = Brushes.DimGray;
            if (!string.IsNullOrWhiteSpace(hex) && Avalonia.Media.Color.TryParse(hex, out var c))
                brush = new SolidColorBrush(c);
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasWriteStatus))]
        private string _writeStatus = string.Empty;
        public bool HasWriteStatus => WriteStatus.Length > 0;
        private bool? _expected;
        private DateTime _sent;
        private readonly Avalonia.Threading.DispatcherTimer _timeout = new() { Interval = TimeSpan.FromSeconds(5) };
        private bool _disposed;
        private TaskCompletionSource<bool>? _release;
        public bool IsMomentary => TypedConfig.ButtonMode == "Momentary";

        public void BeginPress()
        {
            if (!IsMomentary || _release != null || !ExecuteCommandCommand.CanExecute(null)) return;
            _release = new();
            ExecuteCommandCommand.Execute(null);
        }

        public void EndPress()
        {
            var release = _release;
            _release = null;
            release?.TrySetResult(true);
        }

        private static bool? ReadState(object? value) => value switch
        {
            bool b => b,
            _ when bool.TryParse(value?.ToString(), out var b) => b,
            _ when double.TryParse(value?.ToString(), out var n) && double.IsFinite(n) => n != 0,
            _ => null
        };

        protected override void OnTagValueUpdated(object newValue)
        {
            base.OnTagValueUpdated(newValue);
            if (Quality == TagQuality.Good && !IsOverridden && ReadState(newValue) is bool active)
                IsActive = active;
        }

        protected override void OnTagSnapshotUpdated(TagSnapshot snapshot)
        {
            if (snapshot.Quality == TagQuality.Uninitialized && _expected != null) return;
            if (snapshot.IsOverridden || snapshot.Quality != TagQuality.Good)
            {
                FinishFeedback(snapshot.IsOverridden ? "Ручное значение" : "Нет связи");
                return;
            }
            if (_expected != null && snapshot.Timestamp.ToUniversalTime() >= _sent &&
                ReadState(snapshot.Value) == _expected)
                FinishFeedback("Подтверждено");
            else if (_expected == null && WriteStatus is "Нет связи" or "Ручное значение" or "Подтверждено")
                WriteStatus = "";
        }

        private void FinishFeedback(string status)
        {
            _expected = null;
            _timeout.Stop();
            WriteStatus = status;
        }

        private void TimeoutElapsed(object? sender, EventArgs args) => FinishFeedback("Нет подтверждения");

        private async Task<WriteOutcome> SendAsync(string connection, string address, bool target)
        {
            _timeout.Stop();
            _expected = null;
            _sent = DateTime.UtcNow;
            WriteStatus = "Отправка…";
            var outcome = await DataService.WriteCheckedAsync(connection, address, target);
            if (_disposed) return outcome;
            if (outcome != WriteOutcome.Accepted)
            {
                FinishFeedback(outcome switch
                {
                    WriteOutcome.Offline => "Нет связи",
                    WriteOutcome.Timeout => "Тайм-аут записи",
                    _ => "Отклонено"
                });
                return outcome;
            }
            if (IsOverridden) { FinishFeedback("Ручное значение"); return outcome; }
            _expected = target;
            WriteStatus = "Жду подтверждения";
            _timeout.Tick -= TimeoutElapsed;
            _timeout.Tick += TimeoutElapsed;
            _timeout.Start();
            var feedback = DataService.GetTagSnapshot(connection, address);
            if (feedback.Quality != TagQuality.Uninitialized && feedback.Timestamp != default && feedback.Timestamp.ToUniversalTime() >= _sent) ApplySnapshot(feedback);
            return outcome;
        }

        public override void Dispose()
        {
            _disposed = true;
            EndPress();
            _timeout.Stop();
            _timeout.Tick -= TimeoutElapsed;
            base.Dispose();
        }

        [RelayCommand]
        private async Task ExecuteCommandAsync()
        {
            if (_disposed || ProjectContext?.IsDesignMode == true || Source == null) return;

            var cfg = TypedConfig;
            var connection = Source.ConnId;
            var address = Source.Address;
            var pulse = IsMomentary;
            var release = _release;
            var target = pulse || !(ReadState(DataService.GetCurrentValue(connection, address)) ?? IsActive);
            var manual = IsStale || HasCommError || IsOverridden;
            if (manual && (DialogService == null || !await DialogService.ShowConfirmAsync(
                "Качество связи нарушено", $"Отправить команду вручную на {connection}:{address}?")))
                return;

            // Operator Confirmation safety check (ISA-101 / Concepts Brief)
            if (cfg.RequireConfirmation && DialogService == null) { WriteStatus = "Нет подтверждения"; return; }
            if (cfg.RequireConfirmation && DialogService != null)
            {
                string targetState = target ? (cfg.LabelOn ?? "ВКЛ") : (cfg.LabelOff ?? "ВЫКЛ");
                bool confirmed = await DialogService.ShowConfirmAsync(
                    "Подтверждение переключения",
                    $"Вы уверены, что хотите переключить '{Title}' в состояние '{targetState}' ({Source.ConnId}:{Source.Address})?");
                if (!confirmed)
                {
                    return;
                }
            }

            if (_disposed || ProjectContext?.IsDesignMode == true || Source?.ConnId != connection ||
                Source.Address != address || release?.Task.IsCompleted == true) return;
            if (manual && !pulse)
            {
                var tag = Source.TagId ?? ConfigMigrationService.GenerateTagId(connection, address);
                if (DataService.TagManager.GetTagDefinition(tag) != null)
                    DataService.ForceOverride(tag, target, writeToPlc: false);
                IsOverridden = true;
                Quality = TagQuality.Overridden;
            }
            if (!pulse)
            {
                await SendAsync(connection, address, target);
                return;
            }

            try
            {
                var result = await SendAsync(connection, address, true);
                if (result == WriteOutcome.Accepted && release != null)
                    await release.Task;
            }
            finally
            {
                _release = null;
                var reset = await DataService.WriteCheckedAsync(connection, address, false);
                if (!_disposed)
                    FinishFeedback(reset == WriteOutcome.Accepted ? "Сброс отправлен" : "Сброс не подтверждён");
            }
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is CommandButtonConfig btnConfig)
            {
                TypedConfig.ButtonMode = btnConfig.ButtonMode;
                TypedConfig.LabelOn = btnConfig.LabelOn;
                TypedConfig.LabelOff = btnConfig.LabelOff;
                TypedConfig.ColorOn = btnConfig.ColorOn;
                TypedConfig.ColorOff = btnConfig.ColorOff;
                TypedConfig.ShowIconOnly = btnConfig.ShowIconOnly;
                TypedConfig.Icon = btnConfig.Icon;
                TypedConfig.CornerRadius = btnConfig.CornerRadius;
                OnPropertyChanged(nameof(IsToggleSwitchMode));
                OnPropertyChanged(nameof(TypedConfig));
                SyncVisual();
            }
        }
    }
}
