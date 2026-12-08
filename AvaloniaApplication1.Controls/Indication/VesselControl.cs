using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaApplication1.Controls.Indication
{
    /// <summary>
    /// Configurable metallic process vessel: column/exchanger shell, horizontal receiver,
    /// elliptical cap and funnel-bottom tank. Text and rotation are data-driven.
    /// </summary>
    public class VesselControl : Control
    {
        public static readonly StyledProperty<string> VesselStyleProperty =
            AvaloniaProperty.Register<VesselControl, string>(nameof(VesselStyle), "Cylinder");

        public static readonly StyledProperty<string> TextProperty =
            AvaloniaProperty.Register<VesselControl, string>(nameof(Text), string.Empty);

        public static readonly StyledProperty<double> FontSizeProperty =
            AvaloniaProperty.Register<VesselControl, double>(nameof(FontSize), 14.0);

        public static readonly StyledProperty<IBrush> TextBrushProperty =
            AvaloniaProperty.Register<VesselControl, IBrush>(nameof(TextBrush), Brushes.Black);

        public static readonly StyledProperty<double> RotationProperty =
            AvaloniaProperty.Register<VesselControl, double>(nameof(Rotation));

        public static readonly StyledProperty<string> StartFittingProperty =
            AvaloniaProperty.Register<VesselControl, string>(nameof(StartFitting), "None");

        public static readonly StyledProperty<string> EndFittingProperty =
            AvaloniaProperty.Register<VesselControl, string>(nameof(EndFitting), "None");

        private static readonly IBrush HorizontalMetalBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new(Color.Parse("#FF626A72"), 0.0),
                new(Color.Parse("#FFD8DDE1"), 0.20),
                new(Color.Parse("#FFF5F6F7"), 0.43),
                new(Color.Parse("#FFB8BEC4"), 0.70),
                new(Color.Parse("#FF69727B"), 1.0),
            }
        };

        private static readonly IBrush VerticalMetalBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new(Color.Parse("#FF69727B"), 0.0),
                new(Color.Parse("#FFE9ECEF"), 0.28),
                new(Color.Parse("#FFF7F8F9"), 0.48),
                new(Color.Parse("#FFAEB6BD"), 0.76),
                new(Color.Parse("#FF626A72"), 1.0),
            }
        };

        private static readonly Pen OutlinePen = new(new SolidColorBrush(Color.Parse("#FF626970")), 1.2);
        private static readonly Pen SeamPen = new(new SolidColorBrush(Color.Parse("#FF4D555D")), 2.0);
        private FormattedText? _text;

        static VesselControl()
        {
            AffectsRender<VesselControl>(VesselStyleProperty, TextProperty, FontSizeProperty,
                TextBrushProperty, StartFittingProperty, EndFittingProperty);
        }

        public VesselControl()
        {
            RenderTransformOrigin = RelativePoint.Center;
            ClipToBounds = false;
        }

        public string VesselStyle { get => GetValue(VesselStyleProperty); set => SetValue(VesselStyleProperty, value); }
        public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
        public double FontSize { get => GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
        public IBrush TextBrush { get => GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }
        public double Rotation { get => GetValue(RotationProperty); set => SetValue(RotationProperty, value); }
        public string StartFitting { get => GetValue(StartFittingProperty); set => SetValue(StartFittingProperty, value); }
        public string EndFitting { get => GetValue(EndFittingProperty); set => SetValue(EndFittingProperty, value); }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == RotationProperty)
                RenderTransform = new RotateTransform(Rotation);
            if (change.Property == TextProperty || change.Property == FontSizeProperty || change.Property == TextBrushProperty)
                _text = null;
        }

        public override void Render(DrawingContext context)
        {
            double w = Bounds.Width;
            double h = Bounds.Height;
            if (w < 2 || h < 2) return;

            if (string.Equals(VesselStyle, "Funnel", StringComparison.OrdinalIgnoreCase))
                RenderFunnel(context, w, h);
            else if (string.Equals(VesselStyle, "Horizontal", StringComparison.OrdinalIgnoreCase))
                RenderHorizontal(context, w, h);
            else if (string.Equals(VesselStyle, "CapTop", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(VesselStyle, "CapBottom", StringComparison.OrdinalIgnoreCase))
                RenderCap(context, w, h, string.Equals(VesselStyle, "CapTop", StringComparison.OrdinalIgnoreCase));
            else
            {
                RenderCylinder(context, w, h);
                RenderCylinderFittings(context, w, h);
            }

            DrawCenteredText(context, w, h);
        }

        private static void RenderCylinder(DrawingContext context, double w, double h)
        {
            var body = new Rect(1, 0, Math.Max(1, w - 2), h);
            context.DrawRectangle(HorizontalMetalBrush, OutlinePen, body);
            context.DrawLine(SeamPen, new Point(0, 1), new Point(w, 1));
            context.DrawLine(SeamPen, new Point(0, h - 1), new Point(w, h - 1));
        }

        private static void RenderHorizontal(DrawingContext context, double w, double h)
        {
            double radius = Math.Min(h * 0.46, w * 0.25);
            context.DrawRectangle(VerticalMetalBrush, OutlinePen, new Rect(1, 1, w - 2, h - 2), radius, radius);
            context.DrawLine(SeamPen, new Point(radius, 2), new Point(w - radius, 2));
            context.DrawLine(SeamPen, new Point(radius, h - 2), new Point(w - radius, h - 2));
        }

        private static void RenderCap(DrawingContext context, double w, double h, bool top)
        {
            var rect = new Rect(1, 1, Math.Max(1, w - 2), Math.Max(1, h - 2));
            double radius = Math.Min(rect.Width * 0.46, rect.Height * 0.85);
            context.DrawRectangle(HorizontalMetalBrush, OutlinePen, rect, radius, radius);
            double flatY = top ? rect.Center.Y : rect.Y;
            double flatHeight = rect.Height / 2 + 1;
            context.DrawRectangle(HorizontalMetalBrush, null, new Rect(rect.X + 1, flatY, rect.Width - 2, flatHeight));
            double edgeY = top ? rect.Bottom : rect.Y;
            context.DrawLine(OutlinePen, new Point(rect.X, edgeY), new Point(rect.Right, edgeY));
            context.DrawLine(OutlinePen, new Point(rect.X, top ? rect.Center.Y : rect.Y), new Point(rect.X, top ? rect.Bottom : rect.Center.Y));
            context.DrawLine(OutlinePen, new Point(rect.Right, top ? rect.Center.Y : rect.Y), new Point(rect.Right, top ? rect.Bottom : rect.Center.Y));
        }

        private static void RenderFunnel(DrawingContext context, double w, double h)
        {
            double coneHeight = Math.Max(h * 0.20, 12);
            double bodyBottom = h - coneHeight;
            var body = new Rect(1, 3, Math.Max(1, w - 2), Math.Max(1, bodyBottom - 3));
            context.DrawRectangle(HorizontalMetalBrush, OutlinePen, body, 3, 3);

            int slices = Math.Max(1, (int)Math.Ceiling(coneHeight));
            for (int i = 0; i < slices; i++)
            {
                double t0 = i / (double)slices;
                double t1 = (i + 1) / (double)slices;
                double sliceWidth = Math.Max(1, w * (1 - (t0 + t1) / 2));
                double x = (w - sliceWidth) / 2;
                double y = bodyBottom + i * coneHeight / slices;
                context.DrawRectangle(HorizontalMetalBrush, null,
                    new Rect(x, y, sliceWidth, coneHeight / slices + 0.5));
            }
            context.DrawLine(OutlinePen, new Point(1, bodyBottom), new Point(w / 2, h - 1));
            context.DrawLine(OutlinePen, new Point(w - 1, bodyBottom), new Point(w / 2, h - 1));
            context.DrawLine(SeamPen, new Point(0, bodyBottom), new Point(w, bodyBottom));
        }

        private void RenderCylinderFittings(DrawingContext context, double w, double h)
        {
            if (string.Equals(StartFitting, "Flange", StringComparison.OrdinalIgnoreCase))
                context.DrawRectangle(HorizontalMetalBrush, OutlinePen, new Rect(-4, 0, w + 8, 5));
            if (string.Equals(EndFitting, "Flange", StringComparison.OrdinalIgnoreCase))
                context.DrawRectangle(HorizontalMetalBrush, OutlinePen, new Rect(-4, h - 5, w + 8, 5));
        }

        private void DrawCenteredText(DrawingContext context, double w, double h)
        {
            if (string.IsNullOrWhiteSpace(Text)) return;
            _text ??= new FormattedText(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold), FontSize, TextBrush);
            context.DrawText(_text, new Point((w - _text.Width) / 2, (h - _text.Height) / 2));
        }
    }
}
