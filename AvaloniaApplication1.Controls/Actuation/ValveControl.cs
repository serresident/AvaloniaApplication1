using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaApplication1.Controls.Actuation
{
    /// <summary>
    /// Custom SCADA-style valve control.
    /// Renders a bowtie valve body, optional flanges, and multiple actuator types (Solenoid, Diaphragm, Manual, None).
    /// Supports vertical and horizontal orientation, rotation, mismatch alarms, and bottom progress bars.
    /// </summary>
    public class ValveControl : Control
    {
        // --- Dependency Properties ---

        public static readonly StyledProperty<string> ValveTypeProperty =
            AvaloniaProperty.Register<ValveControl, string>(nameof(ValveType), "CutOff");

        public static readonly StyledProperty<bool> IsOpenProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(IsOpen), false);

        private double _setpoint = 0.0;
        public static readonly DirectProperty<ValveControl, double> SetpointProperty =
            AvaloniaProperty.RegisterDirect<ValveControl, double>(
                nameof(Setpoint),
                o => o.Setpoint,
                (o, v) => o.Setpoint = v);

        private double _feedback = 0.0;
        public static readonly DirectProperty<ValveControl, double> FeedbackProperty =
            AvaloniaProperty.RegisterDirect<ValveControl, double>(
                nameof(Feedback),
                o => o.Feedback,
                (o, v) => o.Feedback = v);

        public static readonly StyledProperty<bool> HasFeedbackSourceProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(HasFeedbackSource), false);

        public static readonly StyledProperty<bool> IsVerticalProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(IsVertical), false);

        public static readonly StyledProperty<string> ActuatorTypeProperty =
            AvaloniaProperty.Register<ValveControl, string>(nameof(ActuatorType), "Solenoid");

        public static readonly StyledProperty<string> ActiveColorProperty =
            AvaloniaProperty.Register<ValveControl, string>(nameof(ActiveColor), "#00FF00");

        public static readonly StyledProperty<string> InactiveColorProperty =
            AvaloniaProperty.Register<ValveControl, string>(nameof(InactiveColor), "#FF0000");

        public static readonly StyledProperty<bool> ShowFlangesProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(ShowFlanges), false);

        public static readonly StyledProperty<bool> ShowFeedbackBarProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(ShowFeedbackBar), false);

        public static readonly StyledProperty<int> RotationProperty =
            AvaloniaProperty.Register<ValveControl, int>(nameof(Rotation), 0);

        public static readonly StyledProperty<bool> IsAlarmFlashingProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(IsAlarmFlashing), false);

        public static readonly StyledProperty<bool> IsAlarmFlashStateProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(IsAlarmFlashState), false);

        public static readonly StyledProperty<bool> ShowStaticAlarmIconProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(ShowStaticAlarmIcon), false);

        public static readonly StyledProperty<bool> IsMovingProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(IsMoving), false);

        public static readonly StyledProperty<bool> IsSensorFaultProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(IsSensorFault), false);

        public static readonly StyledProperty<double> ThicknessProperty =
            AvaloniaProperty.Register<ValveControl, double>(nameof(Thickness), 12.0, coerce: CoerceThickness);

        private static double CoerceThickness(AvaloniaObject inst, double val) => Math.Clamp(val, 2.0, 50.0);

        // --- Properties wrappers ---

        public static readonly StyledProperty<bool> UseNativeLayoutProperty =
            AvaloniaProperty.Register<ValveControl, bool>(nameof(UseNativeLayout));

        public bool UseNativeLayout
        {
            get => GetValue(UseNativeLayoutProperty);
            set => SetValue(UseNativeLayoutProperty, value);
        }

        public string ValveType
        {
            get => GetValue(ValveTypeProperty);
            set => SetValue(ValveTypeProperty, value);
        }

        public bool IsOpen
        {
            get => GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public bool IsMoving
        {
            get => GetValue(IsMovingProperty);
            set => SetValue(IsMovingProperty, value);
        }

        public bool IsSensorFault
        {
            get => GetValue(IsSensorFaultProperty);
            set => SetValue(IsSensorFaultProperty, value);
        }

        public double Setpoint
        {
            get => _setpoint;
            set
            {
                var coerced = Math.Clamp(value, 0.0, 100.0);
                SetAndRaise(SetpointProperty, ref _setpoint, coerced);
            }
        }

        public double Feedback
        {
            get => _feedback;
            set
            {
                var coerced = Math.Clamp(value, 0.0, 100.0);
                SetAndRaise(FeedbackProperty, ref _feedback, coerced);
            }
        }

        public bool HasFeedbackSource
        {
            get => GetValue(HasFeedbackSourceProperty);
            set => SetValue(HasFeedbackSourceProperty, value);
        }

        public bool IsVertical
        {
            get => GetValue(IsVerticalProperty);
            set => SetValue(IsVerticalProperty, value);
        }

        public string ActuatorType
        {
            get => GetValue(ActuatorTypeProperty);
            set => SetValue(ActuatorTypeProperty, value);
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

        public bool ShowFlanges
        {
            get => GetValue(ShowFlangesProperty);
            set => SetValue(ShowFlangesProperty, value);
        }

        public bool ShowFeedbackBar
        {
            get => GetValue(ShowFeedbackBarProperty);
            set => SetValue(ShowFeedbackBarProperty, value);
        }

        public int Rotation
        {
            get => GetValue(RotationProperty);
            set => SetValue(RotationProperty, value);
        }

        public bool IsAlarmFlashing
        {
            get => GetValue(IsAlarmFlashingProperty);
            set => SetValue(IsAlarmFlashingProperty, value);
        }

        public bool IsAlarmFlashState
        {
            get => GetValue(IsAlarmFlashStateProperty);
            set => SetValue(IsAlarmFlashStateProperty, value);
        }

        public bool ShowStaticAlarmIcon
        {
            get => GetValue(ShowStaticAlarmIconProperty);
            set => SetValue(ShowStaticAlarmIconProperty, value);
        }

        public double Thickness
        {
            get => GetValue(ThicknessProperty);
            set => SetValue(ThicknessProperty, value);
        }

        static ValveControl()
        {
            AffectsRender<ValveControl>(
                ValveTypeProperty,
                IsOpenProperty,
                IsMovingProperty,
                IsSensorFaultProperty,
                SetpointProperty,
                FeedbackProperty,
                HasFeedbackSourceProperty,
                IsVerticalProperty,
                ActuatorTypeProperty,
                ActiveColorProperty,
                InactiveColorProperty,
                ShowFlangesProperty,
                ShowFeedbackBarProperty,
                RotationProperty,
                IsAlarmFlashingProperty,
                IsAlarmFlashStateProperty,
                ShowStaticAlarmIconProperty,
                ThicknessProperty,
                UseNativeLayoutProperty);
        }

        private static readonly Color StandardGreyColor = Color.FromRgb(112, 112, 112);
        private static readonly Pen ValveBorderPen = new Pen(new SolidColorBrush(Color.FromRgb(40, 40, 40)), 1.2);
        private static readonly Pen BoxOutlinePen = new Pen(new SolidColorBrush(Color.FromRgb(40, 40, 40)), 1.0);
        private static readonly Pen CenterTrianglePen = new Pen(new SolidColorBrush(Color.FromRgb(40, 40, 40)), 1.0);
        private static readonly Pen RedAlarmBorderPen = new Pen(Brushes.Red, 2.5);
        private static readonly Pen BlackAlarmPen = new Pen(Brushes.Black, 0.8);
        private static readonly SolidColorBrush FlangeBrush = new SolidColorBrush(Color.FromRgb(160, 160, 164));
        private static readonly Pen FlangePen = new Pen(new SolidColorBrush(Color.FromRgb(40, 40, 40)), 0.6);
        private static readonly SolidColorBrush FeedbackBarBgBrushDark = new SolidColorBrush(Color.FromRgb(30, 30, 30));
        private static readonly SolidColorBrush FeedbackBarBgBrushLight = new SolidColorBrush(Color.FromRgb(220, 222, 226));
        private static readonly Pen FeedbackBarBgPenDark = new Pen(new SolidColorBrush(Color.FromRgb(80, 80, 80)), 1);
        private static readonly Pen FeedbackBarBgPenLight = new Pen(new SolidColorBrush(Color.FromRgb(160, 160, 160)), 1);
        private static readonly SolidColorBrush ActuatorLineBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60));
        private static readonly Typeface LabelTypeface = new Typeface("Inter", FontStyle.Normal, FontWeight.Bold);

        public ValveControl()
        {
            ClipToBounds = false;
        }

        private SolidColorBrush? _cachedBodyBrush;
        private Color _cachedBodyColor;
        private IBrush GetBodyBrush(Color color)
        {
            if (_cachedBodyBrush == null || _cachedBodyColor != color)
            {
                _cachedBodyColor = color;
                _cachedBodyBrush = new SolidColorBrush(color);
            }
            return _cachedBodyBrush;
        }

        private SolidColorBrush? _cachedActuatorBrush;
        private Color _cachedActuatorColor;
        private IBrush GetActuatorBrush(Color color)
        {
            if (_cachedActuatorBrush == null || _cachedActuatorColor != color)
            {
                _cachedActuatorColor = color;
                _cachedActuatorBrush = new SolidColorBrush(color);
            }
            return _cachedActuatorBrush;
        }

        private LinearGradientBrush? _nativeActuatorBrush;
        private Color _nativeActuatorColor;

        private IBrush GetNativeActuatorBrush(Color color)
        {
            if (_nativeActuatorBrush == null || _nativeActuatorColor != color)
            {
                _nativeActuatorColor = color;
                _nativeActuatorBrush = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
                    GradientStops = new GradientStops
                    {
                        new(InterpolateColor(color, Colors.White, 0.65), 0),
                        new(color, 0.45),
                        new(InterpolateColor(color, Colors.Black, 0.25), 1)
                    }
                };
            }
            return _nativeActuatorBrush;
        }

        private StreamGeometry? _leftBodyGeometry;
        private StreamGeometry? _rightBodyGeometry;
        private StreamGeometry? _centerTriangleGeometry;
        private StreamGeometry? _domeGeometry;
        private double _geometryWidth;
        private double _geometryHeight;
        private double _geometryFlowSize;
        private double _geometryCrossSize;
        private double _geometryCenterY;
        private bool _geometryNativeLayout;

        private Pen? _stemPen;
        private double _stemPenThickness;
        private Pen? _platePen;
        private double _platePenThickness;
        private Pen? _wheelPen;
        private double _wheelPenThickness;
        private Color _wheelPenColor;

        private FormattedText? _actuatorText;
        private string? _actuatorTextValue;
        private double _actuatorTextSize;
        private FormattedText? _feedbackText;
        private double _feedbackTextValue;
        private double _feedbackTextSize;

        private SolidColorBrush? _feedbackFillBrush;
        private Color _feedbackFillColor;

        private string? _activeColorSource;
        private Color _parsedActiveColor;
        private string? _inactiveColorSource;
        private Color _parsedInactiveColor;

        private void EnsureGeometry(double width, double height, double flowSize, double crossSize, double cy, bool nativeLayout)
        {
            if (_leftBodyGeometry != null &&
                _geometryWidth == width &&
                _geometryHeight == height &&
                _geometryFlowSize == flowSize &&
                _geometryCrossSize == crossSize &&
                _geometryCenterY == cy &&
                _geometryNativeLayout == nativeLayout)
            {
                return;
            }

            _geometryWidth = width;
            _geometryHeight = height;
            _geometryFlowSize = flowSize;
            _geometryCrossSize = crossSize;

            double cx = width / 2;
            _geometryCenterY = cy;
            _geometryNativeLayout = nativeLayout;
            double left = cx - flowSize / 2;
            double right = cx + flowSize / 2;
            double top = cy - crossSize / 2;
            double bottom = cy + crossSize / 2;

            _leftBodyGeometry = new StreamGeometry();
            using (var ctx = _leftBodyGeometry.Open())
            {
                ctx.BeginFigure(new Point(left, top), true);
                ctx.LineTo(new Point(cx, cy));
                ctx.LineTo(new Point(left, bottom));
                ctx.EndFigure(true);
            }

            _rightBodyGeometry = new StreamGeometry();
            using (var ctx = _rightBodyGeometry.Open())
            {
                ctx.BeginFigure(new Point(right, top), true);
                ctx.LineTo(new Point(cx, cy));
                ctx.LineTo(new Point(right, bottom));
                ctx.EndFigure(true);
            }

            double triSize = Math.Max(6.0, flowSize * 0.2);
            _centerTriangleGeometry = new StreamGeometry();
            using (var ctx = _centerTriangleGeometry.Open())
            {
                ctx.BeginFigure(new Point(cx - triSize / 2, cy - triSize / 3), true);
                ctx.LineTo(new Point(cx + triSize / 2, cy - triSize / 3));
                ctx.LineTo(new Point(cx, cy + triSize * 2 / 3));
                ctx.EndFigure(true);
            }

            double stemTop = cy - flowSize * 0.5;
            double headSize = Math.Max(10, flowSize * 0.35);
            double domeW = nativeLayout ? flowSize * 0.8 : headSize * 1.3;
            double domeH = nativeLayout ? flowSize * 0.55 : headSize * 0.6;
            _domeGeometry = new StreamGeometry();
            using (var ctx = _domeGeometry.Open())
            {
                ctx.BeginFigure(new Point(cx - domeW / 2, stemTop), true);
                ctx.ArcTo(new Point(cx + domeW / 2, stemTop), new Size(domeW / 2, domeH), 0, false, SweepDirection.Clockwise, true);
                ctx.EndFigure(true);
            }
        }

        private static Pen GetActuatorLinePen(ref Pen? cachedPen, ref double cachedThickness, double thickness)
        {
            if (cachedPen == null || cachedThickness != thickness)
            {
                cachedPen = new Pen(ActuatorLineBrush, thickness);
                cachedThickness = thickness;
            }
            return cachedPen;
        }

        private Pen GetWheelPen(Color color, double thickness)
        {
            if (_wheelPen == null || _wheelPenColor != color || _wheelPenThickness != thickness)
            {
                _wheelPen = new Pen(GetActuatorBrush(color), thickness);
                _wheelPenColor = color;
                _wheelPenThickness = thickness;
            }
            return _wheelPen;
        }

        private FormattedText GetActuatorText(string letter, double headSize)
        {
            double fontSize = headSize * 0.75;
            if (_actuatorText == null || _actuatorTextValue != letter || _actuatorTextSize != fontSize)
            {
                _actuatorText = new FormattedText(
                    letter,
                    System.Globalization.CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    LabelTypeface,
                    fontSize,
                    Brushes.Black);
                _actuatorTextValue = letter;
                _actuatorTextSize = fontSize;
            }
            return _actuatorText;
        }

        private FormattedText GetFeedbackText(double feedback, double barHeight)
        {
            double fontSize = barHeight * 0.8;
            if (_feedbackText == null || !_feedbackTextValue.Equals(feedback) || _feedbackTextSize != fontSize)
            {
                _feedbackText = new FormattedText(
                    $"{feedback:F0}%",
                    System.Globalization.CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    LabelTypeface,
                    fontSize,
                    Brushes.White);
                _feedbackTextValue = feedback;
                _feedbackTextSize = fontSize;
            }
            return _feedbackText;
        }

        private IBrush GetFeedbackFillBrush(Color color)
        {
            if (_feedbackFillBrush == null || _feedbackFillColor != color)
            {
                _feedbackFillBrush = new SolidColorBrush(color);
                _feedbackFillColor = color;
            }
            return _feedbackFillBrush;
        }

        private Color GetActiveColor()
        {
            string source = ActiveColor;
            if (_activeColorSource != source)
            {
                _parsedActiveColor = ParseHexColor(source);
                _activeColorSource = source;
            }
            return _parsedActiveColor;
        }

        private Color GetInactiveColor()
        {
            string source = InactiveColor;
            if (_inactiveColorSource != source)
            {
                _parsedInactiveColor = ParseHexColor(source);
                _inactiveColorSource = source;
            }
            return _parsedInactiveColor;
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            ActualThemeVariantChanged += OnActualThemeVariantChanged;
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            ActualThemeVariantChanged -= OnActualThemeVariantChanged;
        }

        private void OnActualThemeVariantChanged(object? sender, EventArgs e)
        {
            InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            double w = Bounds.Width;
            double h = Bounds.Height;
            if (w < 6 || h < 6) return;

            bool willShowFeedback = string.Equals(ValveType, "Regulating", StringComparison.OrdinalIgnoreCase) && HasFeedbackSource && ShowFeedbackBar;

            // Center of the valve portion is always strictly centered in the widget bounds
            var center = new Point(w / 2, h / 2);

            // Compute angle from Rotation (0, 90, 180, 270)
            int finalRotation = Rotation;
            if (finalRotation == 0 && IsVertical)
            {
                finalRotation = 90;
            }
            double angle = finalRotation * Math.PI / 180.0;

            var rotationMatrix = Matrix.CreateTranslation(-center.X, -center.Y) 
                                 * Matrix.CreateRotation(angle) 
                                 * Matrix.CreateTranslation(center.X, center.Y);
            var rotationTransform = context.PushTransform(rotationMatrix);

            // Inside rotated coordinate space, we draw as if it's horizontal.
            bool isFlowVertical = (finalRotation == 90 || finalRotation == 270);
            double flowSize = isFlowVertical ? h : w;
            bool nativeLayout = UseNativeLayout && finalRotation == 0;
            double crossSize = nativeLayout ? flowSize * 0.46 : Thickness * 2.0;

            double cx = w / 2;
            double cy = nativeLayout ? h * (45.0 / 54.0) : h / 2;

            EnsureGeometry(w, h, flowSize, crossSize, cy, nativeLayout);

            // Parse configured colors only when their source strings change.
            Color activeCol = GetActiveColor();
            Color inactiveCol = GetInactiveColor();
            
            // Standard HMI dark/light grey for butterflies
            Color greyCol = StandardGreyColor; 

            Color bodyColor;
            Color actuatorColor;

            // Determine body and actuator colors based on type and feedback/setpoint
            if (string.Equals(ValveType, "Regulating", StringComparison.OrdinalIgnoreCase))
            {
                // Butterflies (body) depend on Feedback: Grey -> Active Color
                double fbRatio = Math.Clamp(Feedback, 0, 100) / 100.0;
                bodyColor = InterpolateColor(greyCol, activeCol, fbRatio);

                // Actuator (mushroom top) depends on Setpoint: Inactive -> Active Color
                double spRatio = Math.Clamp(Setpoint, 0, 100) / 100.0;
                actuatorColor = InterpolateColor(inactiveCol, activeCol, spRatio);
                if (nativeLayout)
                {
                    bodyColor = actuatorColor = Feedback >= 1 ? activeCol : inactiveCol;
                }
            }
            else // CutOff / onoff
            {
                if (IsSensorFault)
                {
                    bodyColor = Color.FromRgb(255, 23, 68); // #FF1744 Fault Red
                }
                else if (IsMoving)
                {
                    bodyColor = Color.FromRgb(255, 179, 0); // #FFB300 Transit Yellow
                }
                else
                {
                    // Butterflies depend on feedback (IsOpen): Open = Active, Closed = Grey
                    bodyColor = IsOpen ? activeCol : greyCol;
                }

                // Actuator rectangle depends on Setpoint (command): Open (Setpoint > 0) = Active, Closed = Inactive
                actuatorColor = (Setpoint > 0) ? activeCol : inactiveCol;
            }

            // If alarm is flashing and we are in the "on" state, override actuator with red
            if (IsAlarmFlashing && IsAlarmFlashState)
            {
                actuatorColor = Color.FromRgb(255, 30, 30);
            }

            // 2. Draw Actuator (stem + head)
            DrawActuator(context, cx, cy, flowSize, actuatorColor, nativeLayout);

            // 3. Draw Valve Body (bowtie)
            DrawValveBody(context, cx, cy, flowSize, bodyColor, nativeLayout);

            // 4. Draw Flanges
            if (ShowFlanges)
            {
                DrawFlanges(context, cx, cy, flowSize, crossSize);
            }

            // 5. Draw Red Triangle in center if cutoff valve is CLOSED (and not moving, not in sensor fault)
            if (!string.Equals(ValveType, "Regulating", StringComparison.OrdinalIgnoreCase) && !IsOpen && !IsMoving && !IsSensorFault)
            {
                context.DrawGeometry(Brushes.Red, CenterTrianglePen, _centerTriangleGeometry!);
            }

            // Pop rotation
            rotationTransform.Dispose();

            // 6. Draw Feedback Bar outside of the rotation (at the bottom) if enabled
            if (willShowFeedback)
            {
                double feedback = Math.Clamp(Feedback, 0, 100);
                double barH = 14;
                double barY = Math.Max(cy + crossSize / 2 + 2, h - barH - 2);
                if (barY + barH <= h)
                    DrawFeedbackBar(context, w, barY, barH, feedback, activeCol, greyCol);
            }

            // 7. Draw Flashing Alarm Border around final bounds (not rotated)
            if (IsAlarmFlashing && IsAlarmFlashState)
            {
                var borderPen = RedAlarmBorderPen;
                context.DrawRectangle(null, borderPen, new Rect(1, 1, w - 2, h - 2), 4, 4);
            }

            // 8. Draw Static Alarm Icon (🔴) in top-right corner if disabled alarm notifications is check and mismatch is present
            if (ShowStaticAlarmIcon)
            {
                var alarmPen = BlackAlarmPen;
                context.DrawEllipse(Brushes.Red, alarmPen, new Point(w - 8, 8), 5, 5);
            }
        }

        private void DrawValveBody(DrawingContext context, double cx, double cy, double w, Color bodyColor, bool nativeLayout)
        {
            var fillBrush = GetBodyBrush(bodyColor);
            var outline = nativeLayout ? FlangePen : ValveBorderPen;
            context.DrawGeometry(fillBrush, outline, _leftBodyGeometry!);
            context.DrawGeometry(fillBrush, outline, _rightBodyGeometry!);

            if (nativeLayout) return;

            // Center joint circle
            double jointRadius = Math.Max(2.5, w * 0.08);
            context.DrawEllipse(Brushes.LightGray, ValveBorderPen, new Point(cx, cy), jointRadius, jointRadius);
        }

        private void DrawActuator(DrawingContext context, double cx, double cy, double flowSize, Color actuatorColor, bool nativeLayout)
        {
            if (string.Equals(ActuatorType, "None", StringComparison.OrdinalIgnoreCase))
                return;

            double stemThickness = Math.Max(1.5, flowSize * 0.05);
            var stemPen = GetActuatorLinePen(ref _stemPen, ref _stemPenThickness, stemThickness);

            // Stem goes up (towards top border)
            double stemTop = cy - flowSize * 0.5; // end of stem
            
            // Draw stem line
            context.DrawLine(stemPen, new Point(cx, cy), new Point(cx, stemTop));

            // Draw actuator head at stemTop
            double headSize = flowSize * 0.35;
            if (headSize < 10) headSize = 10;

            if (string.Equals(ActuatorType, "Solenoid", StringComparison.OrdinalIgnoreCase))
            {
                // Box (Solenoid/Electric)
                double rectW = headSize;
                double rectH = headSize;
                var rect = new Rect(cx - rectW / 2, stemTop - rectH, rectW, rectH);
                
                var boxBrush = GetActuatorBrush(actuatorColor); 
                var boxPen = BoxOutlinePen;
                context.DrawRectangle(boxBrush, boxPen, rect, 1, 1);

                // Draw letter inside (P for Regulating, S for CutOff)
                string letter = string.Equals(ValveType, "Regulating", StringComparison.OrdinalIgnoreCase) ? "P" : "S";
                var text = GetActuatorText(letter, headSize);

                double textCx = cx;
                double textCy = stemTop - rectH / 2;

                int finalRotation = Rotation;
                if (finalRotation == 0 && IsVertical)
                {
                    finalRotation = 90;
                }
                double angle = finalRotation * Math.PI / 180.0;

                var textMatrix = Matrix.CreateTranslation(-textCx, -textCy)
                                 * Matrix.CreateRotation(-angle)
                                 * Matrix.CreateTranslation(textCx, textCy);

                using (context.PushTransform(textMatrix))
                {
                    context.DrawText(text, new Point(textCx - text.Width / 2, textCy - text.Height / 2));
                }
            }
            else if (string.Equals(ActuatorType, "Diaphragm", StringComparison.OrdinalIgnoreCase))
            {
                // Dome / Semicircle (Pneumatic diaphragm)
                if (nativeLayout)
                {
                    context.DrawGeometry(GetNativeActuatorBrush(actuatorColor), FlangePen, _domeGeometry!);
                    return;
                }

                double domeW = headSize * 1.3;
                double plateThickness = Math.Max(1.5, flowSize * 0.04);

                // Draw flat horizontal plate at stemTop
                var platePen = GetActuatorLinePen(ref _platePen, ref _platePenThickness, plateThickness);
                context.DrawLine(platePen, new Point(cx - domeW / 2, stemTop), new Point(cx + domeW / 2, stemTop));

                context.DrawGeometry(GetActuatorBrush(actuatorColor), BoxOutlinePen, _domeGeometry!);
            }
            else if (string.Equals(ActuatorType, "Manual", StringComparison.OrdinalIgnoreCase))
            {
                // Manual T-bar / Handwheel
                double wheelW = headSize * 1.1;
                double plateThickness = Math.Max(2.0, flowSize * 0.05);

                var wheelPen = GetWheelPen(actuatorColor, plateThickness);
                context.DrawLine(wheelPen, new Point(cx - wheelW / 2, stemTop), new Point(cx + wheelW / 2, stemTop));
                context.DrawLine(wheelPen, new Point(cx - wheelW / 2, stemTop - 2), new Point(cx - wheelW / 2, stemTop + 2));
                context.DrawLine(wheelPen, new Point(cx + wheelW / 2, stemTop - 2), new Point(cx + wheelW / 2, stemTop + 2));
            }
        }

        private void DrawFlanges(DrawingContext context, double cx, double cy, double flowSize, double crossSize)
        {
            double left = cx - flowSize / 2;
            double right = cx + flowSize / 2;
            double flangeW = Math.Clamp(Thickness * 0.4, 2.0, 8.0);
            double flangeH = Thickness * 2.2;

            var flangeBrush = FlangeBrush;
            var flangePen = FlangePen;

            // Left Flange
            context.DrawRectangle(flangeBrush, flangePen, new Rect(left - flangeW / 2, cy - flangeH / 2, flangeW, flangeH), 0.5, 0.5);

            // Right Flange
            context.DrawRectangle(flangeBrush, flangePen, new Rect(right - flangeW / 2, cy - flangeH / 2, flangeW, flangeH), 0.5, 0.5);
        }

        private void DrawFeedbackBar(DrawingContext context, double totalW, double barY, double barH, double feedback, Color activeCol, Color inactiveCol)
        {
            double barMargin = totalW * 0.08;
            double barW = totalW - barMargin * 2;
            double barX = barMargin;

            // Background
            bool isLight = Application.Current?.ActualThemeVariant == Avalonia.Styling.ThemeVariant.Light;
            var barBg = isLight ? FeedbackBarBgBrushLight : FeedbackBarBgBrushDark;
            var barPen = isLight ? FeedbackBarBgPenLight : FeedbackBarBgPenDark;

            var bgRect = new Rect(barX, barY, barW, barH);
            context.DrawRectangle(
                barBg,
                barPen,
                bgRect, 2, 2);

            // Fill
            double fillW = barW * (feedback / 100.0);
            if (fillW > 0.5)
            {
                Color fillColor = InterpolateColor(inactiveCol, activeCol, feedback / 100.0);
                var fillBrush = GetFeedbackFillBrush(fillColor);
                var fillRect = new Rect(barX + 1, barY + 1, fillW - 2, barH - 2);
                context.DrawRectangle(fillBrush, null, fillRect, 1, 1);
            }

            // Text label
            var formattedText = GetFeedbackText(feedback, barH);

            double textX = barX + (barW - formattedText.Width) / 2;
            double textY = barY + (barH - formattedText.Height) / 2;
            context.DrawText(formattedText, new Point(textX, textY));
        }

        // --- Color Helper Utilities ---

        private static Color ParseHexColor(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Color.FromRgb(128, 128, 128);
            try
            {
                hex = hex.Trim().TrimStart('#');
                if (hex.Length == 6)
                {
                    return Color.FromRgb(
                        Convert.ToByte(hex.Substring(0, 2), 16),
                        Convert.ToByte(hex.Substring(2, 2), 16),
                        Convert.ToByte(hex.Substring(4, 2), 16));
                }
                if (hex.Length == 8)
                {
                    return Color.FromArgb(
                        Convert.ToByte(hex.Substring(0, 2), 16),
                        Convert.ToByte(hex.Substring(2, 2), 16),
                        Convert.ToByte(hex.Substring(4, 2), 16),
                        Convert.ToByte(hex.Substring(6, 2), 16));
                }
            }
            catch
            {
                // Fallback
            }
            return Color.FromRgb(128, 128, 128);
        }

        private static Color InterpolateColor(Color from, Color to, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return Color.FromRgb(
                (byte)(from.R + (to.R - from.R) * t),
                (byte)(from.G + (to.G - from.G) * t),
                (byte)(from.B + (to.B - from.B) * t));
        }
    }
}
