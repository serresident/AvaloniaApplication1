using System;
using Avalonia;
using Avalonia.Input;
using AvaloniaApplication1.Controls.Indication;
using AvaloniaApplication1.Services.Piping;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.Views.Canvas.Helpers;

namespace AvaloniaApplication1.Views.Canvas
{
    internal readonly record struct PipeVertexDragResult(Point? SnapTarget, bool IsSnappedToEquipmentPort);

    /// <summary>
    /// Implements pipe vertex dragging and endpoint fitting without owning panel state.
    /// </summary>
    internal static class PipeVertexEditController
    {
        private const double SnapRadiusPixels = 25.0;

        public static PipeVertexDragResult? MoveVertex(
            DashboardPanel panel,
            PipeControl draggedPipeControl,
            int draggedPointIndex,
            Point pointer,
            KeyModifiers modifiers,
            double cellSize)
        {
            if (draggedPipeControl.DataContext is not PipeWidgetViewModel pipeVm) return null;

            var gridPoints = pipeVm.GetAbsoluteGridPoints();
            if (draggedPointIndex < 0 || draggedPointIndex >= gridPoints.Count) return null;

            double cursorGridX = (pointer.X - cellSize / 2) / cellSize;
            double cursorGridY = (pointer.Y - cellSize / 2) / cellSize;
            double dragAbsX = cursorGridX;
            double dragAbsY = cursorGridY;

            if (modifiers.HasFlag(KeyModifiers.Shift))
            {
                Point? referencePoint = null;
                if (draggedPointIndex > 0) referencePoint = gridPoints[draggedPointIndex - 1];
                else if (gridPoints.Count > 1) referencePoint = gridPoints[1];

                if (referencePoint.HasValue)
                {
                    double dx = cursorGridX - referencePoint.Value.X;
                    double dy = cursorGridY - referencePoint.Value.Y;
                    double distance = Math.Max(1.0, Math.Round(Math.Sqrt(dx * dx + dy * dy)));
                    double angle = Math.Atan2(dy, dx);
                    double angleStep = 15.0 * Math.PI / 180.0;
                    double snappedAngle = Math.Round(angle / angleStep) * angleStep;
                    dragAbsX = Math.Round(referencePoint.Value.X + distance * Math.Cos(snappedAngle), 2);
                    dragAbsY = Math.Round(referencePoint.Value.Y + distance * Math.Sin(snappedAngle), 2);
                }
            }
            else
            {
                dragAbsX = Math.Round(cursorGridX);
                dragAbsY = Math.Round(cursorGridY);
            }

            bool snapped = false;
            var siblingPipes = VisualPortHelper.FindAllSiblingPipesFor(panel, draggedPipeControl);
            foreach (var sibling in siblingPipes)
            {
                if (sibling.DataContext is not PipeWidgetViewModel otherVm) continue;
                var otherPoints = otherVm.GetAbsoluteGridPoints();
                if (otherPoints.Count < 2) continue;

                if (TrySnapToPort(ref dragAbsX, ref dragAbsY, otherPoints[0], cellSize) ||
                    TrySnapToPort(ref dragAbsX, ref dragAbsY, otherPoints[otherPoints.Count - 1], cellSize))
                {
                    snapped = true;
                    break;
                }
            }

            bool snappedToEquipment = false;
            if (!snapped)
            {
                foreach (var child in panel.Children)
                {
                    if (child.DataContext is not WidgetViewModelBase widgetVm || !IsEquipment(widgetVm)) continue;
                    var (port1, port2) = VisualPortHelper.GetVisualPortsInGrid(child, widgetVm, panel);
                    if (TrySnapToPort(ref dragAbsX, ref dragAbsY, port1, cellSize) ||
                        TrySnapToPort(ref dragAbsX, ref dragAbsY, port2, cellSize))
                    {
                        snapped = true;
                        snappedToEquipment = true;
                        break;
                    }
                }
            }

            gridPoints[draggedPointIndex] = new Point(dragAbsX, dragAbsY);
            string newPoints = PipePointsSerializer.Format(gridPoints, -pipeVm.Col, -pipeVm.Row);
            if (pipeVm.PipePoints != newPoints) pipeVm.PipePoints = newPoints;

            Point? snapTarget = snapped
                ? new Point(dragAbsX * cellSize + cellSize / 2, dragAbsY * cellSize + cellSize / 2)
                : null;
            return new PipeVertexDragResult(snapTarget, snappedToEquipment);
        }

        public static PipeWidgetViewModel? CompleteVertexEdit(
            PipeControl draggedPipeControl,
            int draggedPointIndex,
            bool isSnappedToEquipmentPort)
        {
            if (draggedPipeControl.DataContext is not PipeWidgetViewModel pipeVm) return null;

            if (isSnappedToEquipmentPort)
            {
                var gridPoints = pipeVm.GetAbsoluteGridPoints();
                if (draggedPointIndex == 0) pipeVm.StartFitting = "Flange";
                else if (draggedPointIndex == gridPoints.Count - 1) pipeVm.EndFitting = "Flange";
            }

            pipeVm.IsSuppressingNormalization = false;
            pipeVm.NormalizePointsAndSize();
            return pipeVm;
        }

        public static void CancelVertexEdit(PipeControl draggedPipeControl)
        {
            if (draggedPipeControl.DataContext is not PipeWidgetViewModel pipeVm) return;
            pipeVm.IsSuppressingNormalization = false;
            pipeVm.NormalizePointsAndSize();
        }

        private static bool IsEquipment(WidgetViewModelBase vm) =>
            string.Equals(vm.Type, "Valve", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(vm.Type, "Pump", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(vm.Type, "HeatExchanger", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(vm.Type, "Reactor", StringComparison.OrdinalIgnoreCase);

        private static bool TrySnapToPort(
            ref double dragAbsX,
            ref double dragAbsY,
            Point port,
            double cellSize)
        {
            double dx = (dragAbsX - port.X) * cellSize;
            double dy = (dragAbsY - port.Y) * cellSize;
            if (Math.Sqrt(dx * dx + dy * dy) > SnapRadiusPixels) return false;

            dragAbsX = port.X;
            dragAbsY = port.Y;
            return true;
        }
    }
}
