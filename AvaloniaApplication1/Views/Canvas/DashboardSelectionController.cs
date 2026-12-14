using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.Views.Canvas
{
    /// <summary>
    /// Owns selection state and box-selection hit testing for the dashboard editor.
    /// </summary>
    internal sealed class DashboardSelectionController
    {
        private readonly Func<IEnumerable<Control>> _getChildren;
        private readonly Action _invalidate;

        public DashboardSelectionController(Func<IEnumerable<Control>> getChildren, Action invalidate)
        {
            _getChildren = getChildren;
            _invalidate = invalidate;
        }

        public WidgetViewModelBase? SelectedVm { get; set; }

        public List<WidgetViewModelBase> GetSelectedWidgets()
        {
            var result = new List<WidgetViewModelBase>();
            foreach (var child in _getChildren())
            {
                if (child.DataContext is WidgetViewModelBase vm && vm.IsSelected && !result.Contains(vm))
                {
                    result.Add(vm);
                }
            }
            return result;
        }

        public void ClearAllSelection()
        {
            foreach (var child in _getChildren())
            {
                if (child.DataContext is WidgetViewModelBase vm)
                {
                    vm.IsSelected = false;
                    StopPipeVertexEditing(vm);
                }
            }
            SelectedVm = null;
            _invalidate();
        }

        public void SelectWidget(WidgetViewModelBase vm, bool addToSelection)
        {
            if (!addToSelection)
            {
                foreach (var child in _getChildren())
                {
                    if (child.DataContext is WidgetViewModelBase other && other != vm)
                    {
                        other.IsSelected = false;
                        StopPipeVertexEditing(other);
                    }
                }
            }

            vm.IsSelected = true;
            SelectedVm = vm;
            _invalidate();
        }

        public void DeselectWidget(WidgetViewModelBase vm)
        {
            vm.IsSelected = false;
            StopPipeVertexEditing(vm);
            if (SelectedVm == vm) SelectedVm = GetLastSelectedWidget();
            _invalidate();
        }

        public void NotifySelectionChanged(WidgetViewModelBase vm)
        {
            if (vm.IsSelected) SelectedVm = vm;
            else if (SelectedVm == vm) SelectedVm = GetLastSelectedWidget();
            _invalidate();
        }

        public void ApplyBoxSelection(
            Rect boxRect,
            bool isCrossing,
            bool preserveExistingSelection,
            double cellWidth,
            double cellHeight,
            SceneIndex? index = null)
        {
            var candidates = index == null ? null : new HashSet<WidgetViewModelBase>(index.Query(boxRect.Inflate(1)));
            foreach (var child in _getChildren())
            {
                if (child.DataContext is not WidgetViewModelBase vm) continue;

                if (candidates != null && !candidates.Contains(vm))
                {
                    if (!preserveExistingSelection && vm.IsSelected) vm.IsSelected = false;
                    continue;
                }

                bool isSelected = vm is PipeWidgetViewModel pipeVm
                    ? IsPipeSelected(pipeVm, boxRect, isCrossing, cellWidth, cellHeight)
                    : IsWidgetSelected(vm, boxRect, isCrossing, cellWidth, cellHeight);

                if (isSelected) vm.IsSelected = true;
                else if (!preserveExistingSelection) vm.IsSelected = false;
            }
        }

        private WidgetViewModelBase? GetLastSelectedWidget()
        {
            var selected = GetSelectedWidgets();
            return selected.Count > 0 ? selected[selected.Count - 1] : null;
        }

        private static void StopPipeVertexEditing(WidgetViewModelBase vm)
        {
            if (vm is PipeWidgetViewModel pipeVm) pipeVm.IsEditingVertices = false;
        }

        private static bool IsWidgetSelected(
            WidgetViewModelBase vm,
            Rect boxRect,
            bool isCrossing,
            double cellWidth,
            double cellHeight)
        {
            var widgetRect = new Rect(
                vm.Col * cellWidth,
                vm.Row * cellHeight,
                Math.Max(1, vm.PixelWidth ?? vm.SizeX * cellWidth),
                Math.Max(1, vm.PixelHeight ?? vm.SizeY * cellHeight));
            return isCrossing ? boxRect.Intersects(widgetRect) : boxRect.Contains(widgetRect);
        }

        private static bool IsPipeSelected(
            PipeWidgetViewModel pipeVm,
            Rect boxRect,
            bool isCrossing,
            double cellWidth,
            double cellHeight)
        {
            var points = pipeVm.GetAbsoluteGridPoints();
            if (points.Count < 2) return false;

            if (!isCrossing)
            {
                foreach (var point in points)
                {
                    if (!boxRect.Contains(ToPixels(point, cellWidth, cellHeight))) return false;
                }
                return true;
            }

            foreach (var point in points)
            {
                if (boxRect.Contains(ToPixels(point, cellWidth, cellHeight))) return true;
            }

            for (int i = 0; i < points.Count - 1; i++)
            {
                if (LineIntersectsRect(
                    ToPixels(points[i], cellWidth, cellHeight),
                    ToPixels(points[i + 1], cellWidth, cellHeight),
                    boxRect))
                {
                    return true;
                }
            }
            return false;
        }

        private static Point ToPixels(Point point, double cellWidth, double cellHeight) =>
            new(point.X * cellWidth, point.Y * cellHeight);

        private static bool LineIntersectsRect(Point p1, Point p2, Rect rect)
        {
            if (rect.Contains(p1) || rect.Contains(p2)) return true;

            var topLeft = new Point(rect.Left, rect.Top);
            var topRight = new Point(rect.Right, rect.Top);
            var bottomLeft = new Point(rect.Left, rect.Bottom);
            var bottomRight = new Point(rect.Right, rect.Bottom);

            return LineSegmentsIntersect(p1, p2, topLeft, topRight) ||
                   LineSegmentsIntersect(p1, p2, topRight, bottomRight) ||
                   LineSegmentsIntersect(p1, p2, bottomRight, bottomLeft) ||
                   LineSegmentsIntersect(p1, p2, bottomLeft, topLeft);
        }

        private static bool LineSegmentsIntersect(Point p1, Point p2, Point p3, Point p4)
        {
            double denominator = (p2.X - p1.X) * (p4.Y - p3.Y) - (p4.X - p3.X) * (p2.Y - p1.Y);
            if (Math.Abs(denominator) < 1e-9) return false;

            double u = ((p3.X - p1.X) * (p4.Y - p3.Y) - (p4.X - p3.X) * (p3.Y - p1.Y)) / denominator;
            double v = ((p3.X - p1.X) * (p2.Y - p1.Y) - (p2.X - p1.X) * (p3.Y - p1.Y)) / denominator;
            return u >= 0 && u <= 1 && v >= 0 && v <= 1;
        }
    }
}
