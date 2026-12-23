using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering;

namespace AvaloniaApplication1.Controls.Indication
{
    public class PipeControl : Control, ICustomHitTest
    {
        public static readonly StyledProperty<string> PointsProperty =
            AvaloniaProperty.Register<PipeControl, string>(nameof(Points), string.Empty, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

        public static readonly StyledProperty<IBrush?> PipeColorProperty =
            AvaloniaProperty.Register<PipeControl, IBrush?>(nameof(PipeColor));

        public static readonly StyledProperty<bool> ShowFlangesProperty =
            AvaloniaProperty.Register<PipeControl, bool>(nameof(ShowFlanges), true);

        public static readonly StyledProperty<double> CellSizeProperty =
            AvaloniaProperty.Register<PipeControl, double>(nameof(CellSize), 10.0);

        public static readonly StyledProperty<string> StartFittingProperty =
            AvaloniaProperty.Register<PipeControl, string>(nameof(StartFitting), "None", defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

        public static readonly StyledProperty<string> EndFittingProperty =
            AvaloniaProperty.Register<PipeControl, string>(nameof(EndFitting), "None", defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

        public static readonly StyledProperty<bool> IsDesignModeProperty =
            AvaloniaProperty.Register<PipeControl, bool>(nameof(IsDesignMode), false);

        public static readonly StyledProperty<bool> IsEditingVerticesProperty =
            AvaloniaProperty.Register<PipeControl, bool>(nameof(IsEditingVertices), false);

        public static readonly StyledProperty<Color> ActiveColorProperty =
            AvaloniaProperty.Register<PipeControl, Color>(nameof(ActiveColor), Colors.DodgerBlue);

        public static readonly StyledProperty<Color> InactiveColorProperty =
            AvaloniaProperty.Register<PipeControl, Color>(nameof(InactiveColor), Colors.Gray);

        private bool _isFilled = false;
        public static readonly DirectProperty<PipeControl, bool> IsFilledProperty =
            AvaloniaProperty.RegisterDirect<PipeControl, bool>(
                nameof(IsFilled),
                o => o.IsFilled,
                (o, v) => o.IsFilled = v);

        public static readonly StyledProperty<double> ThicknessProperty =
            AvaloniaProperty.Register<PipeControl, double>(nameof(Thickness), 12.0, coerce: CoerceThickness);

        private static double CoerceThickness(AvaloniaObject inst, double val) => Math.Clamp(val, 2.0, 50.0);

        public string Points
        {
            get => GetValue(PointsProperty);
            set => SetValue(PointsProperty, value);
        }

        public IBrush? PipeColor
        {
            get => GetValue(PipeColorProperty);
            set => SetValue(PipeColorProperty, value);
        }

        public bool ShowFlanges
        {
            get => GetValue(ShowFlangesProperty);
            set => SetValue(ShowFlangesProperty, value);
        }

        public double CellSize
        {
            get => GetValue(CellSizeProperty);
            set => SetValue(CellSizeProperty, value);
        }

        public string StartFitting
        {
            get => GetValue(StartFittingProperty);
            set => SetValue(StartFittingProperty, value);
        }

        public string EndFitting
        {
            get => GetValue(EndFittingProperty);
            set => SetValue(EndFittingProperty, value);
        }

        public bool IsDesignMode
        {
            get => GetValue(IsDesignModeProperty);
            set => SetValue(IsDesignModeProperty, value);
        }

        public bool IsEditingVertices
        {
            get => GetValue(IsEditingVerticesProperty);
            set => SetValue(IsEditingVerticesProperty, value);
        }

        public Color ActiveColor
        {
            get => GetValue(ActiveColorProperty);
            set => SetValue(ActiveColorProperty, value);
        }

        public Color InactiveColor
        {
            get => GetValue(InactiveColorProperty);
            set => SetValue(InactiveColorProperty, value);
        }

        public bool IsFilled
        {
            get => _isFilled;
            set => SetAndRaise(IsFilledProperty, ref _isFilled, value);
        }

        public double Thickness
        {
            get => GetValue(ThicknessProperty);
            set => SetValue(ThicknessProperty, value);
        }

        static PipeControl()
        {
            AffectsRender<PipeControl>(
                PointsProperty, 
                PipeColorProperty, 
                ShowFlangesProperty, 
                CellSizeProperty,
                StartFittingProperty,
                EndFittingProperty,
                IsDesignModeProperty,
                IsEditingVerticesProperty,
                ActiveColorProperty,
                InactiveColorProperty,
                IsFilledProperty,
                ThicknessProperty, BendRadiusProperty);
        }

        public static readonly StyledProperty<double> BendRadiusProperty =
            AvaloniaProperty.Register<PipeControl, double>(nameof(BendRadius));

        public double BendRadius
        {
            get => GetValue(BendRadiusProperty);
            set => SetValue(BendRadiusProperty, value);
        }

        private static readonly IBrush FlangeBrush = new SolidColorBrush(Color.FromRgb(160, 160, 164));
        private static readonly Pen FlangeBorderPenDark = new Pen(new SolidColorBrush(Color.FromRgb(30, 30, 30)), 1);
        private static readonly Pen FlangeBorderPenLight = new Pen(new SolidColorBrush(Color.FromRgb(50, 50, 50)), 1);
        private static readonly IBrush MarkerBrush = Brushes.White;
        private static readonly Pen MarkerPen = new Pen(Brushes.DodgerBlue, 2);

        private RenderModel? _renderModel;
        private string? _renderPoints;
        private double _renderCellSize;
        private double _renderThickness;
        private double _renderBendRadius;
        private Color _renderBaseColor;
        private string? _renderStartFitting;
        private string? _renderEndFitting;
        private bool _renderShowFlanges;

        private readonly struct SegmentRenderData
        {
            public SegmentRenderData(StreamGeometry geometry, IBrush brush)
            {
                Geometry = geometry;
                Brush = brush;
            }

            public StreamGeometry Geometry { get; }
            public IBrush Brush { get; }
        }

        private sealed class RenderModel
        {
            public RenderModel(
                List<Point> pixelPoints,
                List<SegmentRenderData> segments,
                IBrush baseBrush,
                StreamGeometry? startFlange,
                StreamGeometry? endFlange,
                bool hasStartElbow,
                bool hasEndElbow, bool hasRoundedBend = false)
            {
                PixelPoints = pixelPoints;
                Segments = segments;
                BaseBrush = baseBrush;
                StartFlange = startFlange;
                EndFlange = endFlange;
                HasStartElbow = hasStartElbow;
                HasEndElbow = hasEndElbow;
                HasRoundedBend = hasRoundedBend;
            }

            public List<Point> PixelPoints { get; }
            public List<SegmentRenderData> Segments { get; }
            public IBrush BaseBrush { get; }
            public StreamGeometry? StartFlange { get; }
            public StreamGeometry? EndFlange { get; }
            public bool HasStartElbow { get; }
            public bool HasEndElbow { get; }
            public bool HasRoundedBend { get; }
        }

        private static ContextMenu? _activeMenu;

        public static void CloseActiveMenu()
        {
            if (_activeMenu != null)
            {
                _activeMenu.Close();
                _activeMenu = null;
            }
        }

        public PipeControl()
        {
            ClipToBounds = false;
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

            var model = GetRenderModel();
            var pixelPoints = model.PixelPoints;
            if (pixelPoints.Count < 2) return;

            foreach (var segment in model.Segments)
            {
                context.DrawGeometry(segment.Brush, null, segment.Geometry);
            }

            double thickness = Thickness;
            if (model.HasStartElbow)
            {
                context.DrawEllipse(model.BaseBrush, null, pixelPoints[0], thickness / 2, thickness / 2);
            }
            if (model.HasEndElbow)
            {
                context.DrawEllipse(model.BaseBrush, null, pixelPoints[pixelPoints.Count - 1], thickness / 2, thickness / 2);
            }

            bool isLight = Application.Current?.ActualThemeVariant == Avalonia.Styling.ThemeVariant.Light;
            var flangeBorderPen = isLight ? FlangeBorderPenLight : FlangeBorderPenDark;
            for (int i = 0; i < pixelPoints.Count; i++)
            {
                if (i == 0 && model.StartFlange != null)
                {
                    context.DrawGeometry(FlangeBrush, flangeBorderPen, model.StartFlange);
                }
                else if (i == pixelPoints.Count - 1 && model.EndFlange != null)
                {
                    context.DrawGeometry(FlangeBrush, flangeBorderPen, model.EndFlange);
                }
                else if (!model.HasRoundedBend && i > 0 && i < pixelPoints.Count - 1)
                {
                    context.DrawEllipse(model.BaseBrush, null, pixelPoints[i], thickness / 2, thickness / 2);
                }
            }

            if (IsDesignMode && IsEditingVertices)
            {
                for (int i = 0; i < pixelPoints.Count; i++)
                {
                    context.DrawEllipse(MarkerBrush, MarkerPen, pixelPoints[i], 6, 6);
                }
            }
        }

        private RenderModel GetRenderModel()
        {
            string points = Points;
            double cellSize = CellSize;
            double thickness = Thickness;
            string startFitting = StartFitting;
            string endFitting = EndFitting;
            bool showFlanges = ShowFlanges;
            Color baseColor = IsFilled
                ? ActiveColor
                : PipeColor is SolidColorBrush solidBrush ? solidBrush.Color : InactiveColor;

            if (_renderModel != null &&
                _renderPoints == points &&
                _renderCellSize == cellSize &&
                _renderThickness == thickness &&
                _renderBendRadius == BendRadius &&
                _renderBaseColor == baseColor &&
                _renderStartFitting == startFitting &&
                _renderEndFitting == endFitting &&
                _renderShowFlanges == showFlanges)
            {
                return _renderModel;
            }

            _renderPoints = points;
            _renderCellSize = cellSize;
            _renderThickness = thickness;
            _renderBendRadius = BendRadius;
            _renderBaseColor = baseColor;
            _renderStartFitting = startFitting;
            _renderEndFitting = endFitting;
            _renderShowFlanges = showFlanges;
            _renderModel = BuildRenderModel(points, cellSize, thickness, startFitting, endFitting, showFlanges, baseColor, BendRadius);
            return _renderModel;
        }

        private static RenderModel BuildRenderModel(
            string points,
            double cellSize,
            double thickness,
            string startFitting,
            string endFitting,
            bool showFlanges,
            Color baseColor,
            double bendRadius)
        {
            var gridPoints = ParsePoints(points);
            var pixelPoints = new List<Point>(gridPoints.Count);
            foreach (var point in gridPoints)
            {
                pixelPoints.Add(new Point(point.X * cellSize + cellSize / 2, point.Y * cellSize + cellSize / 2));
            }

            var segments = new List<SegmentRenderData>(Math.Max(0, pixelPoints.Count + 1));
            var baseBrush = new SolidColorBrush(baseColor);
            if (pixelPoints.Count < 2)
            {
                return new RenderModel(pixelPoints, segments, baseBrush, null, null, false, false);
            }

            Point startPoint = pixelPoints[0];
            double startAngle = GetSegmentAngle(startPoint, pixelPoints[1]);
            Point endPoint = pixelPoints[pixelPoints.Count - 1];
            double endAngle = GetSegmentAngle(pixelPoints[pixelPoints.Count - 2], endPoint);

            double startElbowDir = 0;
            bool hasStartElbow = true;
            if (startFitting == "Elbow90") startElbowDir = startAngle - Math.PI / 2;
            else if (startFitting == "ElbowMinus90") startElbowDir = startAngle + Math.PI / 2;
            else if (startFitting == "Elbow45") startElbowDir = startAngle - 3 * Math.PI / 4;
            else if (startFitting == "ElbowMinus45") startElbowDir = startAngle + 3 * Math.PI / 4;
            else hasStartElbow = false;

            double endElbowDir = 0;
            bool hasEndElbow = true;
            if (endFitting == "Elbow90") endElbowDir = endAngle + Math.PI / 2;
            else if (endFitting == "ElbowMinus90") endElbowDir = endAngle - Math.PI / 2;
            else if (endFitting == "Elbow45") endElbowDir = endAngle + Math.PI / 4;
            else if (endFitting == "ElbowMinus45") endElbowDir = endAngle - Math.PI / 4;
            else hasEndElbow = false;

            double flangeThickness = Math.Clamp(thickness * 0.4, 2.0, 8.0);
            bool hasStartFlange = startFitting == "Flange" && showFlanges;
            bool hasEndFlange = endFitting == "Flange" && showFlanges;

            Point seg0Start = pixelPoints[0];
            if (hasStartFlange)
            {
                double dx = pixelPoints[1].X - pixelPoints[0].X;
                double dy = pixelPoints[1].Y - pixelPoints[0].Y;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist > flangeThickness)
                {
                    seg0Start = new Point(pixelPoints[0].X + dx / dist * flangeThickness,
                                          pixelPoints[0].Y + dy / dist * flangeThickness);
                }
            }

            int last = pixelPoints.Count - 1;
            Point segLastEnd = pixelPoints[last];
            if (hasEndFlange)
            {
                double dx = pixelPoints[last].X - pixelPoints[last - 1].X;
                double dy = pixelPoints[last].Y - pixelPoints[last - 1].Y;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist > flangeThickness)
                {
                    segLastEnd = new Point(pixelPoints[last].X - dx / dist * flangeThickness,
                                           pixelPoints[last].Y - dy / dist * flangeThickness);
                }
            }

            bool hasRoundedBend = last == 2 && bendRadius > 0 &&
                TryAddRoundedBend(segments, seg0Start, pixelPoints[1], segLastEnd, baseColor, thickness, bendRadius);
            if (!hasRoundedBend)
            {
                for (int i = 0; i < last; i++)
                {
                    Point p1 = i == 0 ? seg0Start : pixelPoints[i];
                    Point p2 = i == last - 1 ? segLastEnd : pixelPoints[i + 1];
                    AddSegment(segments, p1, p2, baseColor, thickness);
                }
            }

            double elbowLength = thickness * 1.2;
            if (hasStartElbow)
            {
                Point elbow = startPoint + new Point(Math.Cos(startElbowDir) * elbowLength, Math.Sin(startElbowDir) * elbowLength);
                AddSegment(segments, startPoint, elbow, baseColor, thickness);
            }
            if (hasEndElbow)
            {
                Point elbow = endPoint + new Point(Math.Cos(endElbowDir) * elbowLength, Math.Sin(endElbowDir) * elbowLength);
                AddSegment(segments, endPoint, elbow, baseColor, thickness);
            }
            if (string.Equals(endFitting, "Arrow", StringComparison.OrdinalIgnoreCase))
                segments.Add(CreateArrowhead(endPoint, endAngle, baseBrush, thickness));

            StreamGeometry? startFlange = null;
            if (hasStartFlange)
            {
                double dx = pixelPoints[1].X - pixelPoints[0].X;
                double dy = pixelPoints[1].Y - pixelPoints[0].Y;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                double ux = dist > 0.001 ? dx / dist : 1.0;
                double uy = dist > 0.001 ? dy / dist : 0.0;
                var center = new Point(startPoint.X + ux * flangeThickness / 2.0,
                                       startPoint.Y + uy * flangeThickness / 2.0);
                startFlange = CreateFlangePlate(center, startAngle, thickness);
            }

            StreamGeometry? endFlange = null;
            if (hasEndFlange)
            {
                double dx = endPoint.X - pixelPoints[last - 1].X;
                double dy = endPoint.Y - pixelPoints[last - 1].Y;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                double ux = dist > 0.001 ? dx / dist : 1.0;
                double uy = dist > 0.001 ? dy / dist : 0.0;
                var center = new Point(endPoint.X - ux * flangeThickness / 2.0,
                                       endPoint.Y - uy * flangeThickness / 2.0);
                endFlange = CreateFlangePlate(center, endAngle, thickness);
            }

            return new RenderModel(pixelPoints, segments, baseBrush, startFlange, endFlange, hasStartElbow, hasEndElbow, hasRoundedBend);
        }

        private static bool TryAddRoundedBend(List<SegmentRenderData> segments, Point start, Point corner,
            Point end, Color color, double thickness, double requestedRadius)
        {
            Vector firstLeg = start - corner;
            Vector lastLeg = end - corner;
            double radius = Math.Min(requestedRadius, Math.Min(firstLeg.Length, lastLeg.Length));
            if (radius <= thickness / 2)
                return false;

            Vector first = firstLeg / firstLeg.Length;
            Vector last = lastLeg / lastLeg.Length;
            if (Math.Abs(first.X * last.X + first.Y * last.Y) > 0.001)
                return false;

            Point arcStart = corner + first * radius;
            Point arcEnd = corner + last * radius;
            Point center = arcStart + last * radius;
            double outer = radius + thickness / 2;
            double inner = radius - thickness / 2;
            var direction = first.X * last.Y - first.Y * last.X < 0
                ? SweepDirection.Clockwise : SweepDirection.CounterClockwise;
            var reverse = direction == SweepDirection.Clockwise
                ? SweepDirection.CounterClockwise : SweepDirection.Clockwise;

            var geometry = new StreamGeometry();
            using (var path = geometry.Open())
            {
                path.BeginFigure(center - last * outer, true);
                path.ArcTo(center - first * outer, new Size(outer, outer), 0, false, direction);
                path.LineTo(center - first * inner);
                path.ArcTo(center - last * inner, new Size(inner, inner), 0, false, reverse);
                path.EndFigure(true);
            }

            var origin = new RelativePoint(center.X, center.Y, RelativeUnit.Absolute);
            var brush = new RadialGradientBrush
            {
                Center = origin,
                GradientOrigin = origin,
                RadiusX = new RelativeScalar(outer, RelativeUnit.Absolute),
                RadiusY = new RelativeScalar(outer, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new(DarkenColor(color, 0.35), inner / outer),
                    new(color, (inner + thickness * 0.45) / outer),
                    new(LightenColor(color, 0.75), (inner + thickness * 0.75) / outer),
                    new(DarkenColor(color, 0.65), 1)
                }
            };
            AddSegment(segments, start, arcStart, color, thickness);
            segments.Add(new SegmentRenderData(geometry, brush));
            AddSegment(segments, arcEnd, end, color, thickness);
            return true;
        }

        private static void AddSegment(List<SegmentRenderData> segments, Point p1, Point p2, Color baseColor, double thickness)
        {
            var segment = Create3DSegment(p1, p2, baseColor, thickness);
            if (segment.HasValue) segments.Add(segment.Value);
        }

        private static SegmentRenderData? Create3DSegment(Point p1, Point p2, Color baseColor, double thickness)
        {
            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            if (dist < 0.1) return null;

            double nx = -dy / dist;
            double ny = dx / dist;
            var a1 = new Point(p1.X + nx * thickness / 2, p1.Y + ny * thickness / 2);
            var a2 = new Point(p2.X + nx * thickness / 2, p2.Y + ny * thickness / 2);
            var b2 = new Point(p2.X - nx * thickness / 2, p2.Y - ny * thickness / 2);
            var b1 = new Point(p1.X - nx * thickness / 2, p1.Y - ny * thickness / 2);

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(a1, true);
                ctx.LineTo(a2);
                ctx.LineTo(b2);
                ctx.LineTo(b1);
                ctx.EndFigure(true);
            }

            var brush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(a1.X, a1.Y, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(b1.X, b1.Y, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(DarkenColor(baseColor, 0.65), 0.0),
                    new GradientStop(LightenColor(baseColor, 0.75), 0.25),
                    new GradientStop(baseColor, 0.55),
                    new GradientStop(DarkenColor(baseColor, 0.35), 1.0)
                }
            };
            return new SegmentRenderData(geometry, brush);
        }

        private static SegmentRenderData CreateArrowhead(Point tip, double angle, IBrush brush, double thickness)
        {
            double length = Math.Clamp(thickness * 4.0, 7.0, 12.0);
            double width = Math.Clamp(thickness * 4.0, 7.0, 12.0);
            double ux = Math.Cos(angle);
            double uy = Math.Sin(angle);
            double px = -uy;
            double py = ux;
            var baseCenter = new Point(tip.X - ux * length, tip.Y - uy * length);
            var left = new Point(baseCenter.X + px * width / 2, baseCenter.Y + py * width / 2);
            var right = new Point(baseCenter.X - px * width / 2, baseCenter.Y - py * width / 2);
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(tip, true);
                ctx.LineTo(left);
                ctx.LineTo(right);
                ctx.EndFigure(true);
            }
            return new SegmentRenderData(geometry, brush);
        }

        private static StreamGeometry CreateFlangePlate(Point center, double segmentAngleRad, double thickness)
        {
            double w = Math.Clamp(thickness * 0.4, 2.0, 8.0);
            double h = thickness * 2.2;
            double cos = Math.Cos(segmentAngleRad);
            double sin = Math.Sin(segmentAngleRad);
            double ux = cos;
            double uy = sin;
            double px = -sin;
            double py = cos;

            var p1 = new Point(center.X - w / 2 * ux - h / 2 * px, center.Y - w / 2 * uy - h / 2 * py);
            var p2 = new Point(center.X + w / 2 * ux - h / 2 * px, center.Y + w / 2 * uy - h / 2 * py);
            var p3 = new Point(center.X + w / 2 * ux + h / 2 * px, center.Y + w / 2 * uy + h / 2 * py);
            var p4 = new Point(center.X - w / 2 * ux + h / 2 * px, center.Y - w / 2 * uy + h / 2 * py);

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(p1, true);
                ctx.LineTo(p2);
                ctx.LineTo(p3);
                ctx.LineTo(p4);
                ctx.EndFigure(true);
            }
            return geometry;
        }

        private static double GetSegmentAngle(Point p1, Point p2)
        {
            return Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
        }

        private static Color LightenColor(Color color, double factor)
        {
            return Color.FromRgb(
                (byte)Math.Min(255, color.R + (255 - color.R) * factor),
                (byte)Math.Min(255, color.G + (255 - color.G) * factor),
                (byte)Math.Min(255, color.B + (255 - color.B) * factor)
            );
        }

        private static Color DarkenColor(Color color, double factor)
        {
            return Color.FromRgb(
                (byte)(color.R * (1 - factor)),
                (byte)(color.G * (1 - factor)),
                (byte)(color.B * (1 - factor))
            );
        }

        public bool HitTest(Point point)
        {
            var model = GetRenderModel();
            if (model.HasRoundedBend && !IsEditingVertices)
                return model.Segments.Any(segment => segment.Geometry.FillContains(point));

            var pixelPoints = model.PixelPoints;
            double tolerance = IsDesignMode ? 10.0 : Thickness / 2.0 + 2.0;

            for (int i = 0; i < pixelPoints.Count; i++)
            {
                var p = pixelPoints[i];
                double dx = point.X - p.X;
                double dy = point.Y - p.Y;
                if (Math.Sqrt(dx * dx + dy * dy) <= tolerance) return true;
            }

            for (int i = 0; i < pixelPoints.Count - 1; i++)
            {
                if (IsPointNearSegment(point, pixelPoints[i], pixelPoints[i + 1], tolerance)) return true;
            }
            return false;
        }

        private static bool IsPointNearSegment(Point p, Point s1, Point s2, double maxDistance)
        {
            double l2 = Math.Pow(s1.X - s2.X, 2) + Math.Pow(s1.Y - s2.Y, 2);
            if (l2 == 0) return Math.Sqrt(Math.Pow(p.X - s1.X, 2) + Math.Pow(p.Y - s1.Y, 2)) <= maxDistance;

            double t = ((p.X - s1.X) * (s2.X - s1.X) + (p.Y - s1.Y) * (s2.Y - s1.Y)) / l2;
            t = Math.Clamp(t, 0.0, 1.0);

            var projection = new Point(s1.X + t * (s2.X - s1.X), s1.Y + t * (s2.Y - s1.Y));
            double dist = Math.Sqrt(Math.Pow(p.X - projection.X, 2) + Math.Pow(p.Y - projection.Y, 2));

            return dist <= maxDistance;
        }

        private void NotifyPointsChanged()
        {
            InvalidateMeasure();
            InvalidateVisual();
            (Parent as Control)?.InvalidateMeasure();
            (Parent as Visual)?.InvalidateVisual();
        }

        public void ShowVertexContextMenu(int pointIndex, Point screenPos)
        {
            CloseActiveMenu();

            var menu = new ContextMenu();
            _activeMenu = menu;
            menu.Closed += (s, ev) => {
                if (_activeMenu == menu)
                {
                    _activeMenu = null;
                }
            };

            var deleteItem = new MenuItem { Header = "Удалить точку" };
            deleteItem.Click += (s, ev) => RemovePointAt(pointIndex);
            var gridPoints = ParsePoints(Points);
            deleteItem.IsEnabled = gridPoints.Count > 2;
            menu.Items.Add(deleteItem);

            if (pointIndex == 0)
            {
                var addStartItem = new MenuItem { Header = "Добавить точку перед стартом" };
                addStartItem.Click += (s, ev) => AddPointAtStart();
                menu.Items.Add(addStartItem);

                var fittingsMenu = new MenuItem { Header = "Установить фитинг на старте" };
                
                var noneItem = new MenuItem { Header = "Нет", IsChecked = StartFitting == "None" };
                noneItem.Click += (s, ev) => StartFitting = "None";
                fittingsMenu.Items.Add(noneItem);

                var flangeItem = new MenuItem { Header = "Фланец", IsChecked = StartFitting == "Flange" };
                flangeItem.Click += (s, ev) => StartFitting = "Flange";
                fittingsMenu.Items.Add(flangeItem);

                var elbow90Item = new MenuItem { Header = "Отвод 90°", IsChecked = StartFitting == "Elbow90" };
                elbow90Item.Click += (s, ev) => StartFitting = "Elbow90";
                fittingsMenu.Items.Add(elbow90Item);

                var elbowM90Item = new MenuItem { Header = "Отвод -90°", IsChecked = StartFitting == "ElbowMinus90" };
                elbowM90Item.Click += (s, ev) => StartFitting = "ElbowMinus90";
                fittingsMenu.Items.Add(elbowM90Item);

                var elbow45Item = new MenuItem { Header = "Отвод 45°", IsChecked = StartFitting == "Elbow45" };
                elbow45Item.Click += (s, ev) => StartFitting = "Elbow45";
                fittingsMenu.Items.Add(elbow45Item);

                var elbowM45Item = new MenuItem { Header = "Отвод -45°", IsChecked = StartFitting == "ElbowMinus45" };
                elbowM45Item.Click += (s, ev) => StartFitting = "ElbowMinus45";
                fittingsMenu.Items.Add(elbowM45Item);

                menu.Items.Add(fittingsMenu);
            }
            else if (pointIndex == gridPoints.Count - 1)
            {
                var addEndItem = new MenuItem { Header = "Добавить точку после конца" };
                addEndItem.Click += (s, ev) => AddPointAtEnd();
                menu.Items.Add(addEndItem);

                var fittingsMenu = new MenuItem { Header = "Установить фитинг на конце" };
                
                var noneItem = new MenuItem { Header = "Нет", IsChecked = EndFitting == "None" };
                noneItem.Click += (s, ev) => EndFitting = "None";
                fittingsMenu.Items.Add(noneItem);

                var flangeItem = new MenuItem { Header = "Фланец", IsChecked = EndFitting == "Flange" };
                flangeItem.Click += (s, ev) => EndFitting = "Flange";
                fittingsMenu.Items.Add(flangeItem);

                var elbow90Item = new MenuItem { Header = "Отвод 90°", IsChecked = EndFitting == "Elbow90" };
                elbow90Item.Click += (s, ev) => EndFitting = "Elbow90";
                fittingsMenu.Items.Add(elbow90Item);

                var elbowM90Item = new MenuItem { Header = "Отвод -90°", IsChecked = EndFitting == "ElbowMinus90" };
                elbowM90Item.Click += (s, ev) => EndFitting = "ElbowMinus90";
                fittingsMenu.Items.Add(elbowM90Item);

                var elbow45Item = new MenuItem { Header = "Отвод 45°", IsChecked = EndFitting == "Elbow45" };
                elbow45Item.Click += (s, ev) => EndFitting = "Elbow45";
                fittingsMenu.Items.Add(elbow45Item);

                var elbowM45Item = new MenuItem { Header = "Отвод -45°", IsChecked = EndFitting == "ElbowMinus45" };
                elbowM45Item.Click += (s, ev) => EndFitting = "ElbowMinus45";
                fittingsMenu.Items.Add(elbowM45Item);

                menu.Items.Add(fittingsMenu);
            }

            menu.Open(this);
        }

        public void ShowSegmentContextMenu(int segmentIndex, Point screenPos)
        {
            CloseActiveMenu();

            var menu = new ContextMenu();
            _activeMenu = menu;
            menu.Closed += (s, ev) => {
                if (_activeMenu == menu)
                {
                    _activeMenu = null;
                }
            };

            var addItem = new MenuItem { Header = "Добавить точку перегиба" };
            addItem.Click += (s, ev) => AddPointOnSegment(segmentIndex, screenPos);
            menu.Items.Add(addItem);

            menu.Open(this);
        }

        private void AddPointOnSegment(int segmentIndex, Point clickPos)
        {
            double cellSize = CellSize;
            double gridX = Math.Round((clickPos.X - cellSize / 2) / cellSize);
            double gridY = Math.Round((clickPos.Y - cellSize / 2) / cellSize);

            var gridPoints = ParsePoints(Points);
            if (segmentIndex >= 0 && segmentIndex < gridPoints.Count - 1)
            {
                gridPoints.Insert(segmentIndex + 1, new Point(gridX, gridY));
                Points = string.Join(";", gridPoints.Select(p => string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", p.X, p.Y)));
                NotifyPointsChanged();
            }
        }

        private void AddPointAtStart()
        {
            var gridPoints = ParsePoints(Points);
            if (gridPoints.Count > 0)
            {
                var first = gridPoints[0];
                var dir = gridPoints.Count > 1 ? (first - gridPoints[1]) : new Point(-2, 0);
                double len = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
                if (len > 0)
                {
                    dir = new Point(Math.Round(dir.X / len * 2), Math.Round(dir.Y / len * 2));
                }
                if (dir.X == 0 && dir.Y == 0) dir = new Point(-2, 0);

                var newPoint = new Point(first.X + dir.X, first.Y + dir.Y);
                gridPoints.Insert(0, newPoint);
                Points = string.Join(";", gridPoints.Select(p => string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", p.X, p.Y)));
                NotifyPointsChanged();
            }
        }

        private void AddPointAtEnd()
        {
            var gridPoints = ParsePoints(Points);
            if (gridPoints.Count > 0)
            {
                var last = gridPoints[gridPoints.Count - 1];
                var dir = gridPoints.Count > 1 ? (last - gridPoints[gridPoints.Count - 2]) : new Point(2, 0);
                double len = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
                if (len > 0)
                {
                    dir = new Point(Math.Round(dir.X / len * 2), Math.Round(dir.Y / len * 2));
                }
                if (dir.X == 0 && dir.Y == 0) dir = new Point(2, 0);

                var newPoint = new Point(last.X + dir.X, last.Y + dir.Y);
                gridPoints.Add(newPoint);
                Points = string.Join(";", gridPoints.Select(p => string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", p.X, p.Y)));
                NotifyPointsChanged();
            }
        }

        private void RemovePointAt(int index)
        {
            var gridPoints = ParsePoints(Points);
            if (gridPoints.Count > 2 && index >= 0 && index < gridPoints.Count)
            {
                gridPoints.RemoveAt(index);
                Points = string.Join(";", gridPoints.Select(p => string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", p.X, p.Y)));
                NotifyPointsChanged();
            }
        }

        private static List<Point> ParsePoints(string pointsStr)
        {
            var list = new List<Point>();
            var segments = pointsStr.Split(new[] { ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var seg in segments)
            {
                var parts = seg.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2 && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double y))
                {
                    list.Add(new Point(x, y));
                }
            }
            return list;
        }
    }
}
