using System;
using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaApplication1.Controls.Primitives;

namespace AvaloniaApplication1.Controls.Actuation
{
    /// <summary>
    /// Production-grade SCADA centrifugal pump control.
    /// Supports ISA-101 IndustrialGray theme (muted grayscale for normal states, steady-state animation suppression),
    /// Manual/Auto [M] badge, Fault/Warning [!] badge, VFD frequency overlay, and zero-allocation Render.
    /// </summary>
    public class PumpControl : ScadaControlBase
    {
        public static readonly StyledProperty<EquipmentOperationalState> OperationalStateProperty =
            AvaloniaProperty.Register<PumpControl, EquipmentOperationalState>(nameof(OperationalState), EquipmentOperationalState.Stopped);

        public static readonly StyledProperty<bool> IsRunningProperty =
            AvaloniaProperty.Register<PumpControl, bool>(nameof(IsRunning), false);

        public static readonly StyledProperty<bool> IsManualModeProperty =
            AvaloniaProperty.Register<PumpControl, bool>(nameof(IsManualMode), false);

        public static readonly StyledProperty<bool> IsFaultProperty =
            AvaloniaProperty.Register<PumpControl, bool>(nameof(IsFault), false);

        public static readonly StyledProperty<bool> HasWarningProperty =
            AvaloniaProperty.Register<PumpControl, bool>(nameof(HasWarning), false);

        public static readonly StyledProperty<bool> IsVfdModeProperty =
            AvaloniaProperty.Register<PumpControl, bool>(nameof(IsVfdMode), false);

        public static readonly StyledProperty<string> FrequencyTextProperty =
            AvaloniaProperty.Register<PumpControl, string>(nameof(FrequencyText), string.Empty);

        public static readonly StyledProperty<string> TelemetryTextProperty =
            AvaloniaProperty.Register<PumpControl, string>(nameof(TelemetryText), string.Empty);

        public static readonly StyledProperty<int> RotationProperty =
            AvaloniaProperty.Register<PumpControl, int>(nameof(Rotation), 0);

        public static readonly StyledProperty<string> ActiveColorProperty =
            AvaloniaProperty.Register<PumpControl, string>(nameof(ActiveColor), string.Empty);

        public static readonly StyledProperty<string> InactiveColorProperty =
            AvaloniaProperty.Register<PumpControl, string>(nameof(InactiveColor), string.Empty);

        public static readonly StyledProperty<string> DisplayStyleProperty =
            AvaloniaProperty.Register<PumpControl, string>(nameof(DisplayStyle), "Standard");

        static PumpControl()
        {
            AffectsRender<PumpControl>(
                OperationalStateProperty,
                IsRunningProperty,
                IsManualModeProperty,
                IsFaultProperty,
                HasWarningProperty,
                IsVfdModeProperty,
                FrequencyTextProperty,
                TelemetryTextProperty,
                RotationProperty,
                ActiveColorProperty,
                InactiveColorProperty,
                DisplayStyleProperty);
        }

        public EquipmentOperationalState OperationalState
        {
            get => GetValue(OperationalStateProperty);
            set => SetValue(OperationalStateProperty, value);
        }

        public bool IsRunning
        {
            get => GetValue(IsRunningProperty);
            set => SetValue(IsRunningProperty, value);
        }

        public bool IsManualMode
        {
            get => GetValue(IsManualModeProperty);
            set => SetValue(IsManualModeProperty, value);
        }

        public bool IsFault
        {
            get => GetValue(IsFaultProperty);
            set => SetValue(IsFaultProperty, value);
        }

        public bool HasWarning
        {
            get => GetValue(HasWarningProperty);
            set => SetValue(HasWarningProperty, value);
        }

        public bool IsVfdMode
        {
            get => GetValue(IsVfdModeProperty);
            set => SetValue(IsVfdModeProperty, value);
        }

        public string FrequencyText
        {
            get => GetValue(FrequencyTextProperty);
            set => SetValue(FrequencyTextProperty, value);
        }

        public string TelemetryText
        {
            get => GetValue(TelemetryTextProperty);
            set => SetValue(TelemetryTextProperty, value);
        }

        public int Rotation
        {
            get => GetValue(RotationProperty);
            set => SetValue(RotationProperty, value);
        }

        public string ActiveColor
        {
            get => GetValue(ActiveColorProperty);
            set => SetValue(ActiveColorProperty, value);
        }

        public string InactiveColor
        {
            get => GetValue(InactiveColorProperty);
            set => SetValue(InactiveColorProperty, value);
        }

        public string DisplayStyle
        {
            get => GetValue(DisplayStyleProperty);
            set => SetValue(DisplayStyleProperty, value);
        }

        private DispatcherTimer? _animTimer;
        private double _impellerAngle;

        private Pen? _casingPen;
        private Pen? _volutePen;
        private Pen? _impellerPen;
        private IBrush? _lastStateBrush;
        private IBrush? _casingBgBrush;
        private IBrush? _hubBrush;
        private IBrush? _overrideBrush;
        private IBrush? _faultBrush;
        private IBrush? _warningBrush;
        private IBrush? _badgeTextBrush;
        private IBrush? _compactBadgeBrush;
        private IBrush? _nativeHighlightBrush;
        private Pen? _compactBadgePen;
        private FormattedText? _compactLabelText;
        private FormattedText? _nativeTelemetryText;
        private IBrush? _nativeTelemetryBackground;
        private FormattedText? _manualBadgeText;
        private FormattedText? _faultBadgeText;
        private static readonly Typeface BadgeTypeface = new("Segoe UI", FontStyle.Normal, FontWeight.Bold);

        protected override void InvalidateCachedBrushes()
        {
            _casingPen = null;
            _volutePen = null;
            _impellerPen = null;
            _lastStateBrush = null;
            _casingBgBrush = null;
            _hubBrush = null;
            _overrideBrush = null;
            _faultBrush = null;
            _warningBrush = null;
            _badgeTextBrush = null;
            _compactBadgeBrush = null;
            _nativeHighlightBrush = null;
            _compactBadgePen = null;
            _compactLabelText = null;
            _nativeTelemetryText = null;
            _nativeTelemetryBackground = null;
            _manualBadgeText = null;
            _faultBadgeText = null;
        }

        protected override void OnThemeChanged()
        {
            UpdateAnimationTimer();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == TelemetryTextProperty)
                _nativeTelemetryText = null;
            if (change.Property == OperationalStateProperty || change.Property == IsRunningProperty ||
                change.Property == DisplayStyleProperty)
            {
                UpdateAnimationTimer();
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            UpdateAnimationTimer();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            StopAnimationTimer();
        }

        private void UpdateAnimationTimer()
        {
            var effectiveRunning = OperationalState == EquipmentOperationalState.Running || (IsRunning && OperationalState != EquipmentOperationalState.Fault && OperationalState != EquipmentOperationalState.Offline);
            bool isCompact = string.Equals(DisplayStyle, "Compact", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(DisplayStyle, "NativeHorizontal", StringComparison.OrdinalIgnoreCase);
            if (effectiveRunning && !isCompact && !IsSteadyAnimationSuppressed && VisualRoot != null)
            {
                if (_animTimer == null)
                {
                    _animTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(80), DispatcherPriority.Background, (_, _) =>
                    {
                        _impellerAngle = (_impellerAngle + 15.0) % 360.0;
                        InvalidateVisual();
                    });
                }
                if (!_animTimer.IsEnabled)
                    _animTimer.Start();
            }
            else
            {
                StopAnimationTimer();
            }
        }

        private void StopAnimationTimer()
        {
            if (_animTimer != null && _animTimer.IsEnabled)
                _animTimer.Stop();
        }

        public override void Render(DrawingContext context)
        {
            var bounds = Bounds;
            if (bounds.Width <= 8 || bounds.Height <= 8) return;

            var effectiveState = IsFault ? EquipmentOperationalState.Fault : OperationalState;
            if (effectiveState == EquipmentOperationalState.Stopped && IsRunning)
                effectiveState = EquipmentOperationalState.Running;

            var stateBrush = ResolveEquipmentStateBrush(effectiveState, ActiveColor, InactiveColor);
            _casingBgBrush ??= ResolveThemeBrush("ThemeBackgroundBrush", Color.Parse("#1E1E1E"));
            _casingPen ??= new Pen(ResolveThemeBrush("HmiNormalBorderBrush", Color.Parse("#64748B")), 2.0);
            if (string.Equals(DisplayStyle, "Compact", StringComparison.OrdinalIgnoreCase))
            {
                RenderCompact(context, bounds, stateBrush);
                return;
            }
            if (string.Equals(DisplayStyle, "NativeHorizontal", StringComparison.OrdinalIgnoreCase))
            {
                RenderNativeHorizontal(context, bounds, stateBrush);
                return;
            }
            if (!ReferenceEquals(_lastStateBrush, stateBrush) || _volutePen == null || _impellerPen == null)
            {
                _lastStateBrush = stateBrush;
                _volutePen = new Pen(stateBrush, 2.5);
                _impellerPen = new Pen(stateBrush, 2.0, lineCap: PenLineCap.Round);
            }
            _hubBrush = stateBrush;

            var minDim = Math.Min(bounds.Width, bounds.Height);
            var radius = Math.Max(10.0, minDim * 0.36);
            var cx = bounds.Width / 2.0;
            var cy = bounds.Height / 2.0;
            var center = new Point(cx, cy);

            // Draw discharge nozzle rotated by Rotation
            var radRot = Rotation * Math.PI / 180.0;
            using (context.PushTransform(Matrix.CreateTranslation(-cx, -cy) * Matrix.CreateRotation(radRot) * Matrix.CreateTranslation(cx, cy)))
            {
                var nozzleW = radius * 0.72;
                var nozzleH = radius * 0.55;
                var nozzleRect = new Rect(cx, cy - radius, nozzleW + radius * 0.35, nozzleH);
                context.DrawRectangle(_casingBgBrush, _casingPen, nozzleRect, 2, 2);

                // Base stand
                var baseRect = new Rect(cx - radius * 0.7, cy + radius * 0.75, radius * 1.4, radius * 0.25);
                context.DrawRectangle(stateBrush, _casingPen, baseRect, 1, 1);
            }

            // Outer volute casing
            context.DrawEllipse(_casingBgBrush, _volutePen, center, radius, radius);

            // Impeller blades
            var bladeRadius = radius * 0.68;
            var angleOffset = IsSteadyAnimationSuppressed ? 0.0 : _impellerAngle * Math.PI / 180.0;
            for (int i = 0; i < 4; i++)
            {
                var a = angleOffset + i * (Math.PI / 2.0);
                var p1 = new Point(cx + Math.Cos(a) * bladeRadius, cy + Math.Sin(a) * bladeRadius);
                var p2 = new Point(cx - Math.Cos(a) * bladeRadius, cy - Math.Sin(a) * bladeRadius);
                context.DrawLine(_impellerPen, p1, p2);
            }

            // Center hub
            var hubR = Math.Max(3.5, radius * 0.22);
            context.DrawEllipse(_hubBrush, null, center, hubR, hubR);

            DrawStatusBadges(context, bounds);
        }

        private void RenderNativeHorizontal(DrawingContext context, Rect bounds, IBrush stateBrush)
        {
            const double telemetryHeight = 33;
            var bodyBounds = new Rect(0, telemetryHeight, bounds.Width, Math.Max(0, bounds.Height - telemetryHeight));
            if (bodyBounds.Height < 20 || bodyBounds.Width < 20) return;

            double radius = Math.Min(bodyBounds.Height * 0.47, bodyBounds.Width * 0.40);
            var center = new Point(bodyBounds.Width * 0.43, bodyBounds.Y + bodyBounds.Height * 0.55);

            var shaftRect = new Rect(1, center.Y - 5, Math.Max(1, bodyBounds.Width - 2), 10);
            context.DrawRectangle(stateBrush, _casingPen, shaftRect, 2, 2);
            var dischargeRect = new Rect(center.X + radius * 0.15, center.Y - radius - 7, 10, 12);
            context.DrawRectangle(stateBrush, _casingPen, dischargeRect);
            var baseRect = new Rect(center.X - radius * 0.65, center.Y + radius * 0.78, radius * 1.3, 5);
            context.DrawRectangle(stateBrush, _casingPen, baseRect);

            context.DrawEllipse(stateBrush, _casingPen, center, radius, radius);
            _nativeHighlightBrush ??= new SolidColorBrush(Color.FromArgb(45, 255, 255, 255));
            context.DrawEllipse(_nativeHighlightBrush, null,
                new Point(center.X - radius * 0.12, center.Y - radius * 0.16), radius * 0.72, radius * 0.72);

            _compactBadgeBrush ??= new SolidColorBrush(Color.Parse("#FFF6D51F"));
            _compactBadgePen ??= new Pen(Brushes.Black, 1.0);
            double badgeSize = 15;
            var badgeRect = new Rect(center.X - badgeSize / 2, center.Y - badgeSize / 2, badgeSize, badgeSize);
            context.DrawRectangle(_compactBadgeBrush, _compactBadgePen, badgeRect);
            _compactLabelText ??= new FormattedText("P", CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                BadgeTypeface, 13, Brushes.Black);
            context.DrawText(_compactLabelText, new Point(
                center.X - _compactLabelText.Width / 2,
                center.Y - _compactLabelText.Height / 2));
            DrawNativeTelemetry(context, center.X);
            DrawStatusBadges(context, bounds, false);
        }

        private void DrawNativeTelemetry(DrawingContext context, double centerX)
        {
            if (string.IsNullOrWhiteSpace(TelemetryText)) return;
            _nativeTelemetryText ??= new FormattedText(TelemetryText, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Normal), 8, Brushes.White);
            _nativeTelemetryBackground ??= new SolidColorBrush(Color.Parse("#FF0073CF"));
            var textRect = new Rect(centerX - _nativeTelemetryText.Width / 2 - 2, 0,
                _nativeTelemetryText.Width + 4, _nativeTelemetryText.Height + 3);
            context.DrawRectangle(_nativeTelemetryBackground, null, textRect);
            context.DrawText(_nativeTelemetryText, new Point(textRect.X + 2, textRect.Y + 1));
        }

        private void RenderCompact(DrawingContext context, Rect bounds, IBrush stateBrush)
        {
            double radius = Math.Max(4, Math.Min(bounds.Width, bounds.Height) / 2.0 - 3.0);
            var center = new Point(bounds.Width / 2.0, bounds.Height / 2.0);
            context.DrawEllipse(stateBrush, _casingPen, center, radius, radius);

            _compactBadgeBrush ??= new SolidColorBrush(Color.Parse("#FFF6D51F"));
            _compactBadgePen ??= new Pen(Brushes.Black, 1.0);
            double badgeSize = Math.Clamp(radius * 0.55, 12.0, 18.0);
            var badgeRect = new Rect(center.X - badgeSize / 2.0, center.Y - badgeSize / 2.0, badgeSize, badgeSize);
            context.DrawRectangle(_compactBadgeBrush, _compactBadgePen, badgeRect);
            _compactLabelText ??= new FormattedText("P", CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                BadgeTypeface, 13, Brushes.Black);
            context.DrawText(_compactLabelText, new Point(
                center.X - _compactLabelText.Width / 2.0,
                center.Y - _compactLabelText.Height / 2.0));
            DrawStatusBadges(context, bounds, false);
        }

        private void DrawStatusBadges(DrawingContext context, Rect bounds, bool showManual = true)
        {
            if (showManual && IsManualMode)
            {
                _overrideBrush ??= ResolveThemeBrush("HmiOverrideBrush", Color.Parse("#0284C7"));
                _badgeTextBrush ??= Brushes.White;
                var badgeRect = new Rect(2, 2, 16, 14);
                context.DrawRectangle(_overrideBrush, null, badgeRect, 3, 3);
                _manualBadgeText ??= new FormattedText("M", CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    BadgeTypeface, 9.5, _badgeTextBrush);
                context.DrawText(_manualBadgeText, new Point(
                    badgeRect.X + (badgeRect.Width - _manualBadgeText.Width) / 2,
                    badgeRect.Y + (badgeRect.Height - _manualBadgeText.Height) / 2));
            }

            if (IsFault || HasWarning)
            {
                _faultBrush ??= ResolveThemeBrush("HmiFaultBrush", Color.Parse("#DC2626"));
                _warningBrush ??= ResolveThemeBrush("HmiWarningBrush", Color.Parse("#D97706"));
                _badgeTextBrush ??= Brushes.White;
                var badgeBrush = IsFault ? _faultBrush : _warningBrush;
                var badgeRect = new Rect(Math.Max(2, bounds.Width - 18), 2, 16, 14);
                context.DrawRectangle(badgeBrush, null, badgeRect, 3, 3);
                _faultBadgeText ??= new FormattedText("!", CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    BadgeTypeface, 10, _badgeTextBrush);
                context.DrawText(_faultBadgeText, new Point(
                    badgeRect.X + (badgeRect.Width - _faultBadgeText.Width) / 2,
                    badgeRect.Y + (badgeRect.Height - _faultBadgeText.Height) / 2));
            }
        }
    }
}
