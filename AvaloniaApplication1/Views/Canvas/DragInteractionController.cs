using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using AvaloniaApplication1.Services.Piping;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.Views.Canvas
{
    internal struct ConnectedPipePoint
    {
        public PipeWidgetViewModel PipeVm;
        public int PointIndex;
        public bool IsPort1;
    }

    internal sealed class DashboardDragState
    {
        public Dictionary<WidgetViewModelBase, (double Col, double Row)> OriginalPositions { get; } = new();
        public Dictionary<PipeWidgetViewModel, List<Point>> OriginalPipePoints { get; } = new();
        public List<ConnectedPipePoint> ConnectedPipePoints { get; } = new();
        public Dictionary<PipeWidgetViewModel, List<Point>> OriginalConnectedPipes { get; } = new();

        public void Clear()
        {
            OriginalPositions.Clear();
            OriginalPipePoints.Clear();
            ConnectedPipePoints.Clear();
            OriginalConnectedPipes.Clear();
        }
    }

    /// <summary>
    /// Applies group movement and connected-pipe rubber-banding independently of pointer events.
    /// </summary>
    internal sealed class DragInteractionController
    {
        private readonly Func<WidgetViewModelBase, Control?> _findChild;

        public DragInteractionController(Func<WidgetViewModelBase, Control?> findChild)
        {
            _findChild = findChild;
        }

        public void ApplyGroupMovement(
            DashboardDragState state,
            double deltaCol,
            double deltaRow,
            bool isRubberBandingActive,
            bool commit)
        {
            ClampToGrid(state.OriginalPositions, ref deltaCol, ref deltaRow);

            if (state.ConnectedPipePoints.Count > 0)
            {
                if (isRubberBandingActive) ApplyRubberBanding(state, deltaCol, deltaRow);
                else RestoreConnectedPipes(state);
            }

            foreach (var kvp in state.OriginalPipePoints)
            {
                if (state.OriginalPositions.TryGetValue(kvp.Key, out var origPos))
                {
                    double pipeCol = origPos.Col + deltaCol;
                    double pipeRow = origPos.Row + deltaRow;
                    kvp.Key.PipePoints = PipePointsSerializer.Format(
                        kvp.Value, deltaCol - pipeCol, deltaRow - pipeRow);
                }
            }

            foreach (var kvp in state.OriginalPositions)
            {
                var vm = kvp.Key;
                double targetCol = kvp.Value.Col + deltaCol;
                double targetRow = kvp.Value.Row + deltaRow;
                vm.Col = targetCol;
                vm.Row = targetRow;

                if (commit)
                {
                    vm.OriginalConfig.Position.Col = targetCol;
                    vm.OriginalConfig.Position.Row = targetRow;
                }

                var child = _findChild(vm);
                if (child == null) continue;
                DashboardPanel.SetCol(child, targetCol);
                DashboardPanel.SetRow(child, targetRow);
                child.InvalidateMeasure();
                child.InvalidateArrange();
                child.InvalidateVisual();
            }
        }

        private static void ClampToGrid(
            Dictionary<WidgetViewModelBase, (double Col, double Row)> originalPositions,
            ref double deltaCol,
            ref double deltaRow)
        {
            if (originalPositions.Count == 0) return;

            double minOrigCol = double.MaxValue;
            double minOrigRow = double.MaxValue;
            foreach (var position in originalPositions.Values)
            {
                minOrigCol = Math.Min(minOrigCol, position.Col);
                minOrigRow = Math.Min(minOrigRow, position.Row);
            }
            if (minOrigCol + deltaCol < 0) deltaCol = -minOrigCol;
            if (minOrigRow + deltaRow < 0) deltaRow = -minOrigRow;
        }

        private void ApplyRubberBanding(DashboardDragState state, double deltaCol, double deltaRow)
        {
            foreach (var connection in state.ConnectedPipePoints)
            {
                if (!state.OriginalConnectedPipes.TryGetValue(connection.PipeVm, out var originalPoints) ||
                    connection.PointIndex < 0 || connection.PointIndex >= originalPoints.Count)
                {
                    continue;
                }

                var pipePoints = new List<Point>(originalPoints);
                var originalPoint = originalPoints[connection.PointIndex];
                pipePoints[connection.PointIndex] = new Point(
                    originalPoint.X + deltaCol, originalPoint.Y + deltaRow);
                string newPoints = PipePointsSerializer.Format(
                    pipePoints, -connection.PipeVm.Col, -connection.PipeVm.Row);
                if (connection.PipeVm.PipePoints != newPoints) connection.PipeVm.PipePoints = newPoints;
                SynchronizePipeChild(connection.PipeVm);
            }
        }

        private void RestoreConnectedPipes(DashboardDragState state)
        {
            foreach (var kvp in state.OriginalConnectedPipes)
            {
                string originalPoints = PipePointsSerializer.Format(kvp.Value, -kvp.Key.Col, -kvp.Key.Row);
                if (kvp.Key.PipePoints != originalPoints) kvp.Key.PipePoints = originalPoints;
                SynchronizePipeChild(kvp.Key);
            }
        }

        private void SynchronizePipeChild(PipeWidgetViewModel pipeVm)
        {
            var pipeChild = _findChild(pipeVm);
            if (pipeChild == null) return;

            DashboardPanel.SetCol(pipeChild, pipeVm.Col);
            DashboardPanel.SetRow(pipeChild, pipeVm.Row);
            DashboardPanel.SetSizeX(pipeChild, pipeVm.SizeX);
            DashboardPanel.SetSizeY(pipeChild, pipeVm.SizeY);
            pipeChild.InvalidateMeasure();
            pipeChild.InvalidateArrange();
            pipeChild.InvalidateVisual();
        }
    }
}
