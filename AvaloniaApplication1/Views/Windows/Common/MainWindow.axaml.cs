using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.Views.Panels;
using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Canvas = Avalonia.Controls.Canvas;

namespace AvaloniaApplication1.Views.Windows.Common
{
    public partial class MainWindow : Window
    {
        private void OnIssueTapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            if (sender is ListBox { SelectedItem: AvaloniaApplication1.Services.ProjectIssue issue } &&
                DataContext is MainViewModel vm) vm.NavigateIssue(issue);
        }

        private async void OpenAlarmJournal(object? sender, RoutedEventArgs args)
        {
            if (DataContext is not MainViewModel main || main.CreateJournal() is not { } vm) return;
            var window = new AlarmJournalWindow { DataContext = vm };
            window.Navigate = entry =>
            {
                var target = main.LocateAlarm(entry);
                if (target == null) return false;
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    foreach (var view in this.GetVisualDescendants().OfType<DashboardView>())
                    {
                        if (view.DataContext is not DashboardViewModel screen || !screen.Widgets.Contains(target)
                            || view.FindControl<ScrollViewer>("DashboardScrollViewer") is not { } scroll) continue;
                        scroll.Offset = new Vector(
                            (target.Col + target.SizeX / 2.0) * screen.CellWidth * screen.ZoomScale - scroll.Viewport.Width / 2,
                            (target.Row + target.SizeY / 2.0) * screen.CellHeight * screen.ZoomScale - scroll.Viewport.Height / 2);
                    }
                }, Avalonia.Threading.DispatcherPriority.Loaded);
                return true;
            };
            await window.ShowDialog(this);
        }

        private bool _isDragging;
        private Point _dragStartPointerPos;
        private double _dragStartWindowX;
        private double _dragStartWindowY;
        private ChildWindowViewModel? _draggedWindowVm;
        private Control? _draggedTitleBar;

        private bool _isResizing;
        private Point _resizeStartPointerPos;
        private double _resizeStartWidth;
        private double _resizeStartHeight;
        private ChildWindowViewModel? _resizedWindowVm;
        private Control? _resizeHandle;

        private void ApplyDensity()
        {
            if (DataContext is MainViewModel vm && Application.Current is { } app)
            {
                app.Resources["UiTargetHeight"] = vm.TargetHeight;
                app.Resources["UiTargetWidth"] = vm.Density == "Touch" ? 46d : 0d;
            }
        }

        private void DensityChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.TargetHeight)) ApplyDensity();
        }

        private WindowState _previousState;
        private void FullscreenClick(object? sender, RoutedEventArgs args)
        {
            if (WindowState == WindowState.FullScreen) WindowState = _previousState;
            else if (DataContext is MainViewModel { ProjectContext.IsDesignMode: false })
            {
                _previousState = WindowState;
                WindowState = WindowState.FullScreen;
            }
        }

        private void ShellKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.P && (e.KeyModifiers == KeyModifiers.Control ||
                e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) && DataContext is MainViewModel main)
            {
                main.PaletteCommand.Execute(null);
                this.FindControl<TextBox>("CommandSearch")?.Focus();
                e.Handled=true;
                return;
            }
            if (e.Key == Key.F11 || (e.Key == Key.Escape && WindowState == WindowState.FullScreen))
            {
                FullscreenClick(sender, e);
                e.Handled = true;
            }
        }

        private bool _closeApproved;
        public async System.Threading.Tasks.Task<bool> ApproveCloseAsync()
        {
            if (_closeApproved || DataContext is not MainViewModel vm) return true;
            _closeApproved = await vm.CanLeaveProjectAsync();
            return _closeApproved;
        }

        protected override async void OnClosing(WindowClosingEventArgs e)
        {
            base.OnClosing(e);
            if (e.Cancel || _closeApproved || DataContext is not MainViewModel vm || !vm.CheckChanges()) return;
            e.Cancel = true;
            if (!await ApproveCloseAsync()) return;
            Avalonia.Threading.Dispatcher.UIThread.Post(Close);
        }

        public MainWindow()
        {
            InitializeComponent();
            _shortcuts=KeyBindings.ToArray();
            _defaults=_shortcuts.Select(k => k.Gesture!).ToArray();
            Opened += (_,_) => RestoreWorkspace(-1);
            Closed += (_,_) => SaveWorkspace(-1);
            AddHandler(KeyDownEvent, ShellKeyDown, RoutingStrategies.Tunnel);
            var editorKeys = KeyBindings.Where(b => b.Gesture?.Key is not (Key.F10 or Key.F1 or Key.E or Key.O)).ToArray();
            void UpdateKeys()
            {
                if (DataContext is not MainViewModel main) return;
                WindowDecorations = main.ProjectContext.IsDesignMode
                    ? Avalonia.Controls.WindowDecorations.Full
                    : Avalonia.Controls.WindowDecorations.BorderOnly;
                foreach (var key in editorKeys)
                {
                    if (!main.ProjectContext.IsDesignMode) KeyBindings.Remove(key);
                    else if (!KeyBindings.Contains(key)) KeyBindings.Add(key);
                }
            }
            void ModeChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
            {
                if (DataContext is MainViewModel { ProjectContext.IsDesignMode: true } && WindowState == WindowState.FullScreen)
                    WindowState = _previousState;
                UpdateKeys();
            }

            MainViewModel? attached = null;
            void Attach(MainViewModel? vm)
            {
                if (attached != null)
                {
                    attached.PropertyChanged -= DensityChanged;
                    attached.ProjectContext.PropertyChanged -= ModeChanged;
                }
                attached = vm;
                if (attached != null)
                {
                    attached.PropertyChanged += DensityChanged;
                    attached.ProjectContext.PropertyChanged += ModeChanged;
                    UpdateKeys();
                }
                ApplyDensity();
            }
            DataContextChanged += (_, _) => Attach(DataContext as MainViewModel);
            Closed += (_, _) => Attach(null);

            // Tunneling handler to bring clicked child window to front
            AddHandler(PointerPressedEvent, (s, e) =>
            {
                var visual = e.Source as Visual;
                while (visual != null)
                {
                    if (visual is Border border && border.DataContext is ChildWindowViewModel vm)
                    {
                        BringToFront(vm);
                        break;
                    }
                    visual = visual.GetVisualParent();
                }
            }, RoutingStrategies.Tunnel);
        }

        private void BringToFront(ChildWindowViewModel vm)
        {
            if (DataContext is MainViewModel mainVm)
            {
                int maxZ = 0;
                foreach (var w in mainVm.ActiveChildWindows)
                {
                    if (w != vm && w.ZIndex > maxZ)
                    {
                        maxZ = w.ZIndex;
                    }
                }
                vm.ZIndex = maxZ + 1;
            }
        }

        // ===== Dragging =====

        private void OnTitleBarPointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (sender is Control control && control.DataContext is ChildWindowViewModel vm)
            {
                _isDragging = true;
                _draggedWindowVm = vm;
                _draggedTitleBar = control;

                _dragStartPointerPos = e.GetPosition(this);
                _dragStartWindowX = vm.X;
                _dragStartWindowY = vm.Y;

                e.Pointer.Capture(control);
                e.Handled = true;
            }
        }

        private void OnTitleBarPointerMoved(object sender, PointerEventArgs e)
        {
            if (_isDragging && _draggedWindowVm != null && _draggedTitleBar != null)
            {
                var currentPointerPos = e.GetPosition(this);
                double deltaX = currentPointerPos.X - _dragStartPointerPos.X;
                double deltaY = currentPointerPos.Y - _dragStartPointerPos.Y;

                var canvas = _draggedTitleBar.FindAncestorOfType<Avalonia.Controls.Canvas>();
                double maxBoundsX = canvas?.Bounds.Width ?? 0;
                double maxBoundsY = canvas?.Bounds.Height ?? 0;

                _draggedWindowVm.Move(deltaX, deltaY, _dragStartWindowX, _dragStartWindowY, maxBoundsX, maxBoundsY);

                e.Handled = true;
            }
        }

        private void OnTitleBarPointerReleased(object sender, PointerReleasedEventArgs e)
        {
            if (_isDragging && _draggedTitleBar != null)
            {
                e.Pointer.Capture(null);
                _isDragging = false;
                _draggedWindowVm = null;
                _draggedTitleBar = null;
                e.Handled = true;
            }
        }

        // ===== Resizing =====

        private void OnResizeHandlePointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (sender is Control control && control.DataContext is ChildWindowViewModel vm)
            {
                _isResizing = true;
                _resizedWindowVm = vm;
                _resizeHandle = control;

                _resizeStartPointerPos = e.GetPosition(this);
                _resizeStartWidth = vm.Width;
                _resizeStartHeight = vm.Height;

                e.Pointer.Capture(control);
                e.Handled = true;
            }
        }

        private void OnResizeHandlePointerMoved(object sender, PointerEventArgs e)
        {
            if (_isResizing && _resizedWindowVm != null && _resizeHandle != null)
            {
                var currentPointerPos = e.GetPosition(this);
                double deltaX = currentPointerPos.X - _resizeStartPointerPos.X;
                double deltaY = currentPointerPos.Y - _resizeStartPointerPos.Y;

                var canvas = _resizeHandle.FindAncestorOfType<Avalonia.Controls.Canvas>();
                double maxBoundsX = canvas?.Bounds.Width ?? 0;
                double maxBoundsY = canvas?.Bounds.Height ?? 0;

                _resizedWindowVm.Resize(deltaX, deltaY, _resizeStartWidth, _resizeStartHeight, maxBoundsX, maxBoundsY);

                e.Handled = true;
            }
        }

        private void OnResizeHandlePointerReleased(object sender, PointerReleasedEventArgs e)
        {
            if (_isResizing && _resizeHandle != null)
            {
                e.Pointer.Capture(null);
                _isResizing = false;
                _resizedWindowVm = null;
                _resizeHandle = null;
                e.Handled = true;
            }
        }
    }
}