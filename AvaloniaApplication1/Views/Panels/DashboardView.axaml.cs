using AvaloniaApplication1.Views.Canvas;
using AvaloniaApplication1.Views.Canvas.Overlays;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.Controls.Actuation;
using AvaloniaApplication1.Controls.Indication;
using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AvaloniaApplication1.Views.Panels
{
    public partial class DashboardView : UserControl
    {
        private bool _isSpacePressed;
        private bool _isPanning;
        private Avalonia.Point _lastPointerPosition;

        private Avalonia.Threading.DispatcherTimer? _panTimer;
        private Avalonia.Vector _targetOffset;
        private Avalonia.Vector _currentOffset;
        private Avalonia.Vector _velocity;
        private DateTime _lastMoveTime;

        public DashboardView()
        {
            InitializeComponent();
            DataContextChanged += (_, _) => BindLayerNavigation(DataContext as DashboardViewModel);
            PointerMoved += (_, e) =>
            {
                if (DataContext is not DashboardViewModel { ProjectContext.IsDesignMode: true } vm ||
                    this.FindControl<Control>("DashboardGridOverlay") is not { } overlay) return;
                var pos = e.GetPosition(overlay);
                vm.PointerCoordinates = new Avalonia.Rect(overlay.Bounds.Size).Contains(pos)
                    ? $"X {pos.X:0}    Y {pos.Y:0}" : "X —    Y —";
            };
            PointerExited += (_, _) =>
            {
                if (DataContext is DashboardViewModel vm) vm.PointerCoordinates = "X —    Y —";
            };
            Focusable = true;
            AddHandler(PointerWheelChangedEvent, OnPointerWheelChanged, RoutingStrategies.Tunnel);
            AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
            AddHandler(KeyUpEvent, OnKeyUp, RoutingStrategies.Tunnel);
            AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
            PointerCaptureLost += (_, _) => CancelTool();
            AddHandler(PointerPressedEvent, OnBubblePointerPressed, RoutingStrategies.Bubble);
            AddHandler(PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel);
            AddHandler(PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Tunnel);
            AddHandler(PointerCaptureLostEvent, OnPointerCaptureLost, RoutingStrategies.Tunnel);
            
            LostFocus += (s, e) => {
                var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(this);
                var newFocus = topLevel?.FocusManager?.GetFocusedElement() as Avalonia.Visual;
                var current = newFocus;
                while (current != null)
                {
                    if (current == this) return;
                    current = current.GetVisualParent();
                }
                _isSpacePressed = false;
                _isPanning = false;
                _panTimer?.Stop();
                UpdateCursor();
            };

            _panTimer = new Avalonia.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            _panTimer.Tick += OnPanTimerTick;
        }

        private void UpdateCursor()
        {
            if (_isPanning)
            {
                Cursor = new Cursor(StandardCursorType.SizeAll);
            }
            else if (_isSpacePressed)
            {
                Cursor = new Cursor(StandardCursorType.Hand);
            }
            else
            {
                Cursor = null;
            }
        }

        private bool IsDesignModeActive()
        {
            return DataContext is DashboardViewModel viewModel && viewModel.ProjectContext.IsDesignMode;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Source is Avalonia.Visual source && source.FindAncestorOfType<DrawingStudioView>() != null) return;
            if (e.Key == Key.Space && IsDesignModeActive())
            {
                _isSpacePressed = true;
                UpdateCursor();
                e.Handled = true;
            }
        }

        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                _isSpacePressed = false;
                _isPanning = false;
                UpdateCursor();
                e.Handled = true;
            }
        }

        private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (BeginTool(e)) return;
            PipeControl.CloseActiveMenu();

            if (IsDesignModeActive() && _isSpacePressed && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                _isPanning = true;
                _lastPointerPosition = e.GetPosition(this);

                var scrollViewer = this.FindControl<ScrollViewer>("DashboardScrollViewer");
                if (scrollViewer != null)
                {
                    _targetOffset = scrollViewer.Offset;
                    _currentOffset = scrollViewer.Offset;
                }

                _velocity = new Avalonia.Vector(0, 0);
                _lastMoveTime = DateTime.UtcNow;

                e.Pointer.Capture(this);
                UpdateCursor();

                _panTimer?.Start();
                e.Handled = true;
            }
        }

        private void OnBubblePointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (e.Handled) return;

            if (IsDesignModeActive() && e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
            {
                var panel = this.FindDescendantOfType<DashboardPanel>();
                if (panel != null)
                {
                    var posInPanel = e.GetPosition(panel);
                    panel.ShowCanvasContextMenu(posInPanel);
                    e.Handled = true;
                }
            }
        }

        private void OnPointerMoved(object? sender, PointerEventArgs e)
        {
            if (MoveTool(e)) return;
            if (_isPanning)
            {
                var pointerPoint = e.GetCurrentPoint(this);
                if (!pointerPoint.Properties.IsLeftButtonPressed)
                {
                    _isPanning = false;
                    _velocity = new Avalonia.Vector(0, 0);
                    _panTimer?.Stop();
                    if (e.Pointer.Captured == this)
                    {
                        e.Pointer.Capture(null);
                    }
                    UpdateCursor();
                    return;
                }

                var currentPos = e.GetPosition(this);
                var delta = currentPos - _lastPointerPosition;

                _targetOffset = new Avalonia.Vector(_targetOffset.X - delta.X, _targetOffset.Y - delta.Y);

                // Calculate velocity (pixels per second)
                var now = DateTime.UtcNow;
                double dt = (now - _lastMoveTime).TotalSeconds;
                if (dt > 0.001)
                {
                    _velocity = new Avalonia.Vector(-delta.X / dt, -delta.Y / dt);
                    // Limit max velocity to prevent huge jumps from errors
                    double maxVel = 3000.0;
                    if (_velocity.Length > maxVel)
                    {
                        _velocity = _velocity / _velocity.Length * maxVel;
                    }
                }
                _lastMoveTime = now;

                _lastPointerPosition = currentPos;
                e.Handled = true;
            }
        }

        private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (EndTool(e)) return;
            if (_isPanning)
            {
                _isPanning = false;

                // Stop inertia if user paused before releasing mouse
                if ((DateTime.UtcNow - _lastMoveTime).TotalMilliseconds > 100)
                {
                    _velocity = new Avalonia.Vector(0, 0);
                }

                e.Pointer.Capture(null);
                UpdateCursor();
                e.Handled = true;
            }
        }

        private static void PulsePressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is not Border { DataContext: CommandButtonViewModel vm } border ||
                !e.GetCurrentPoint(border).Properties.IsLeftButtonPressed) return;
            e.Pointer.Capture(border);
            vm.BeginPress();
            e.Handled = true;
        }

        private static void PulseReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (sender is Border { DataContext: CommandButtonViewModel vm }) vm.EndPress();
            e.Pointer.Capture(null);
        }

        private static void PulseLost(object? sender, PointerCaptureLostEventArgs e)
        {
            if (sender is Border { DataContext: CommandButtonViewModel vm }) vm.EndPress();
        }

        private void OnPanTimerTick(object? sender, EventArgs e)
        {
            var scrollViewer = this.FindControl<ScrollViewer>("DashboardScrollViewer");
            if (scrollViewer == null)
            {
                _panTimer?.Stop();
                return;
            }

            double dt = 0.016; // 60 FPS
            bool isDragging = _isPanning;

            if (!isDragging)
            {
                // Decelerate and scroll with inertia
                if (_velocity.Length > 5.0)
                {
                    _targetOffset += _velocity * dt;
                    _velocity *= Math.Pow(0.90, dt * 60.0); // decay by 10% per 16.6ms
                }
                else
                {
                    _velocity = new Avalonia.Vector(0, 0);
                }
            }

            // Lerp current offset toward target offset
            var diff = _targetOffset - _currentOffset;
            if (diff.Length > 0.1 || _velocity.Length > 0.1)
            {
                double lerpFactor = isDragging ? 0.3 : 0.15;
                _currentOffset += diff * lerpFactor;

                // Clamp to ScrollViewer bounds
                double maxCol = scrollViewer.Extent.Width - scrollViewer.Viewport.Width;
                double maxRow = scrollViewer.Extent.Height - scrollViewer.Viewport.Height;

                double clampX = Math.Clamp(_currentOffset.X, 0, Math.Max(0, maxCol));
                double clampY = Math.Clamp(_currentOffset.Y, 0, Math.Max(0, maxRow));
                _currentOffset = new Avalonia.Vector(clampX, clampY);

                _targetOffset = new Avalonia.Vector(
                    Math.Clamp(_targetOffset.X, 0, Math.Max(0, maxCol)),
                    Math.Clamp(_targetOffset.Y, 0, Math.Max(0, maxRow))
                );

                scrollViewer.Offset = _currentOffset;
            }
            else
            {
                if (!isDragging)
                {
                    scrollViewer.Offset = _targetOffset;
                    _panTimer?.Stop();
                }
            }
        }
        private DashboardViewModel? _layerScreen;
        private void BindLayerNavigation(DashboardViewModel? vm)
        {
            if (_layerScreen != null) _layerScreen.LocateRequested -= Locate;
            _layerScreen = vm;
            if (vm != null) vm.LocateRequested += Locate;
        }

        private void Locate(AvaloniaApplication1.ViewModels.Core.WidgetViewModelBase target)
        {
            if (_layerScreen is not { } vm || this.FindControl<ScrollViewer>("DashboardScrollViewer") is not { } viewer) return;
            viewer.Offset = new Avalonia.Vector(
                (target.Col + target.SizeX / 2.0) * vm.CellWidth * vm.ZoomScale - viewer.Viewport.Width / 2,
                (target.Row + target.SizeY / 2.0) * vm.CellHeight * vm.ZoomScale - viewer.Viewport.Height / 2);
        }

        protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            BindLayerNavigation(DataContext as DashboardViewModel);
            var window = Avalonia.Controls.TopLevel.GetTopLevel(this) as Window;
            if (window != null)
            {
                window.Deactivated += Window_Deactivated;
            }
            LinkOverlays();
            if (this.FindControl<ScrollViewer>("DashboardScrollViewer") is { } viewer)
                viewer.ScrollChanged += ViewportChanged;
        }

        public void LinkOverlays()
        {
            var panel = this.FindDescendantOfType<DashboardPanel>();
            var gridOverlay = this.FindControl<GridOverlay>("DashboardGridOverlay");
            var selectionOverlay = this.FindControl<SelectionOverlay>("DashboardSelectionOverlay");
            if (panel != null)
            {
                if (gridOverlay != null)
                {
                    panel.GridOverlay = gridOverlay;
                    gridOverlay.Panel = panel;
                }
                if (selectionOverlay != null)
                {
                    panel.SelectionOverlay = selectionOverlay;
                    selectionOverlay.Panel = panel;
                }
            }
        }

        protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            if (this.FindControl<ScrollViewer>("DashboardScrollViewer") is { } viewer)
                viewer.ScrollChanged -= ViewportChanged;
            BindLayerNavigation(null);
            base.OnDetachedFromVisualTree(e);
            var window = Avalonia.Controls.TopLevel.GetTopLevel(this) as Window;
            if (window != null)
            {
                window.Deactivated -= Window_Deactivated;
            }
        }

        private void Window_Deactivated(object? sender, EventArgs e)
        {
            _isSpacePressed = false;
            _isPanning = false;
            _panTimer?.Stop();
            UpdateCursor();
        }

        private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
        {
            if (_isPanning)
            {
                _isPanning = false;
                _velocity = new Avalonia.Vector(0, 0);
                _panTimer?.Stop();
                UpdateCursor();
            }
        }

        private void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
        {
            if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.KeyModifiers.HasFlag(KeyModifiers.Shift))
            {
                if (DataContext is DashboardViewModel viewModel && viewModel.ProjectContext.IsDesignMode)
                {
                    double delta = e.Delta.Y > 0 ? 0.1 : -0.1;
                    var scroll = this.FindControl<ScrollViewer>("DashboardScrollViewer")!;
                    var cursor = e.GetPosition(scroll);
                    var old = viewModel.ZoomScale;
                    var offset = scroll.Offset;
                    viewModel.AdjustZoom(delta);
                    scroll.UpdateLayout();
                    scroll.Offset = ZoomAt(cursor, offset, old, viewModel.ZoomScale);
                    RefreshMap();
                    e.Handled = true;
                }
            }
        }

        private void ContextMenu_Opened(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            // Debugging code removed to prevent crashes on invalid hardcoded paths.
        }
    }
}