using AvaloniaApplication1.Controls.Actuation;
using AvaloniaApplication1.Controls.Indication;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.Views.Canvas.Helpers;
using AvaloniaApplication1.Views.Canvas.Overlays;
using AvaloniaApplication1.Views.Panels;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Services.Piping;

namespace AvaloniaApplication1.Views.Canvas
{
    public class SmartGuideLine
    {
        public Point Start { get; set; }
        public Point End { get; set; }
        public bool IsVertical { get; set; }
    }

    /// <summary>
    /// A lightweight control drawn underneath the widgets to show grid lines and drag highlight.
    /// Added as first child of DashboardPanel when in design mode.
    /// </summary>
    public class DashboardPanel : Panel
    {
        public static readonly StyledProperty<double> CellWidthProperty =
            AvaloniaProperty.Register<DashboardPanel, double>(nameof(CellWidth), 150.0, coerce: CoerceCellSize);

        public static readonly StyledProperty<double> CellHeightProperty =
            AvaloniaProperty.Register<DashboardPanel, double>(nameof(CellHeight), 150.0, coerce: CoerceCellSize);

        public static readonly AttachedProperty<double> ColProperty =
            AvaloniaProperty.RegisterAttached<DashboardPanel, Control, double>("Col", 0.0);

        public static readonly AttachedProperty<double> RowProperty =
            AvaloniaProperty.RegisterAttached<DashboardPanel, Control, double>("Row", 0.0);

        public static readonly AttachedProperty<int> SizeXProperty =
            AvaloniaProperty.RegisterAttached<DashboardPanel, Control, int>("SizeX", 1);

        public static readonly AttachedProperty<int> SizeYProperty =
            AvaloniaProperty.RegisterAttached<DashboardPanel, Control, int>("SizeY", 1);

        public static double GetCol(Control element) => element.GetValue(ColProperty);
        public static void SetCol(Control element, double value) => element.SetValue(ColProperty, value);

        public static double GetRow(Control element) => element.GetValue(RowProperty);
        public static void SetRow(Control element, double value) => element.SetValue(RowProperty, value);

        public static int GetSizeX(Control element) => element.GetValue(SizeXProperty);
        public static void SetSizeX(Control element, int value) => element.SetValue(SizeXProperty, value);

        public static int GetSizeY(Control element) => element.GetValue(SizeYProperty);
        public static void SetSizeY(Control element, int value) => element.SetValue(SizeYProperty, value);

        private static double CoerceCellSize(AvaloniaObject inst, double val) => GridMathHelper.CoerceCellSize(inst, val);

        public double CellWidth
        {
            get => GetValue(CellWidthProperty);
            set => SetValue(CellWidthProperty, value);
        }

        public double CellHeight
        {
            get => GetValue(CellHeightProperty);
            set => SetValue(CellHeightProperty, value);
        }

        public static readonly StyledProperty<bool> IsDesignModeProperty =
            AvaloniaProperty.Register<DashboardPanel, bool>(nameof(IsDesignMode), false);

        public bool IsDesignMode
        {
            get => GetValue(IsDesignModeProperty);
            set => SetValue(IsDesignModeProperty, value);
        }

        // Pointer moves are coalesced to one layout/render update per dispatcher frame.
        private bool _pointerMoveScheduled;
        private bool _hasPendingPointerMove;
        private Point _pendingPointerPoint;
        private KeyModifiers _pendingPointerModifiers;

        // Drag state
        private Control? _dragChild;
        private WidgetViewModelBase? _dragVm;
        private Point _dragStartPoint;
        private double _dragOriginalRow;
        private double _dragOriginalCol;
        private Avalonia.Threading.DispatcherTimer? _nudgeDebounceTimer;
        private readonly DashboardSelectionController _selectionController;
        public WidgetViewModelBase? SelectedVm
        {
            get => _selectionController.SelectedVm;
            set
            {
                if (_selectionController.SelectedVm == value) return;
                if (value == null) ClearAllSelection();
                else SelectWidget(value, addToSelection: false);
            }
        }

        public Rect? SelectionBoxRect { get; set; }
        public bool IsCrossingSelection { get; set; }
        public List<SmartGuideLine> ActiveSmartGuides { get; } = new();
        public (double Col, double Row, Point CursorPos)? DragCurrentBadge { get; set; }

        public List<WidgetViewModelBase> GetSelectedWidgets() => _selectionController.GetSelectedWidgets();
        public void ClearAllSelection() => _selectionController.ClearAllSelection();
        public void SelectWidget(WidgetViewModelBase vm, bool addToSelection = false) =>
            _selectionController.SelectWidget(vm, addToSelection);
        public void DeselectWidget(WidgetViewModelBase vm) => _selectionController.DeselectWidget(vm);

        private void InvalidateSelection()
        {
            InvalidateVisual();
            _selectionOverlay?.InvalidateVisual();
        }

        private bool _isDragging;
        private bool _isResizing;
        private int _dragOriginalSizeX;
        private int _dragOriginalSizeY;

        private bool _isBoxSelecting;
        private Point _boxSelectStartPoint;
        private bool _wasAlreadySelectedOnPressed;
        private readonly DashboardDragState _dragState = new();
        private readonly DragInteractionController _dragInteractionController;

        // Pipe drag state
        private PipeControl? _draggedPipeControl;
        private int _draggedPointIndex = -1;

        // Overlay references (hosted outside Children to keep Children 1:1 with Widgets)
        private GridOverlay? _gridOverlay;
        public GridOverlay? GridOverlay
        {
            get => _gridOverlay;
            set
            {
                if (_gridOverlay != value)
                {
                    _gridOverlay = value;
                    _gridOverlay?.InvalidateVisual();
                }
            }
        }

        private SelectionOverlay? _selectionOverlay;
        public SelectionOverlay? SelectionOverlay
        {
            get => _selectionOverlay;
            set
            {
                if (_selectionOverlay != value)
                {
                    _selectionOverlay = value;
                    _selectionOverlay?.InvalidateVisual();
                }
            }
        }

        private ContextMenu? _activeWidgetMenu;

        public Point? ActiveSnapTarget { get; private set; }
        private bool _isSnappedToEquipmentPort = false;

        public void CloseActiveWidgetMenu()
        {
            if (_activeWidgetMenu != null)
            {
                _activeWidgetMenu.Close();
                _activeWidgetMenu = null;
            }
        }

        private DashboardViewModel? GetDashboardViewModel()
        {
            if (DataContext is DashboardViewModel vm) return vm;
            var view = this.FindAncestorOfType<DashboardView>();
            if (view?.DataContext is DashboardViewModel vm2) return vm2;
            return null;
        }

        static DashboardPanel()
        {
            AffectsMeasure<DashboardPanel>(CellWidthProperty, CellHeightProperty, ColProperty, RowProperty, SizeXProperty, SizeYProperty);
            AffectsArrange<DashboardPanel>(CellWidthProperty, CellHeightProperty, ColProperty, RowProperty, SizeXProperty, SizeYProperty);
            CellWidthProperty.Changed.AddClassHandler<DashboardPanel>((panel, args) =>
            {
                if (panel._gridOverlay != null)
                {
                    panel._gridOverlay.CellWidth = panel.CellWidth;
                    panel._gridOverlay.InvalidateVisual();
                }
                panel._selectionOverlay?.InvalidateVisual();
                panel.InvalidateMeasure();
                panel.InvalidateArrange();
                panel.InvalidateVisual();
            });
            CellHeightProperty.Changed.AddClassHandler<DashboardPanel>((panel, args) =>
            {
                if (panel._gridOverlay != null)
                {
                    panel._gridOverlay.CellHeight = panel.CellHeight;
                    panel._gridOverlay.InvalidateVisual();
                }
                panel._selectionOverlay?.InvalidateVisual();
                panel.InvalidateMeasure();
                panel.InvalidateArrange();
                panel.InvalidateVisual();
            });
            IsDesignModeProperty.Changed.AddClassHandler<DashboardPanel>((panel, args) =>
            {
                panel._gridOverlay?.InvalidateVisual();
                panel._selectionOverlay?.InvalidateVisual();
                panel.InvalidateVisual();
                if (!panel.IsDesignMode)
                {
                    panel.Drawing.Cancel();
                    panel.SelectedVm = null;
                    panel.CloseActiveWidgetMenu();
                }
            });
            ColProperty.Changed.AddClassHandler<Control>((control, args) =>
            {
                if (control.GetVisualParent() is DashboardPanel panel)
                {
                    panel._selectionOverlay?.InvalidateVisual();
                }
            });
            RowProperty.Changed.AddClassHandler<Control>((control, args) =>
            {
                if (control.GetVisualParent() is DashboardPanel panel)
                {
                    panel._selectionOverlay?.InvalidateVisual();
                }
            });
            SizeXProperty.Changed.AddClassHandler<Control>((control, args) =>
            {
                if (control.GetVisualParent() is DashboardPanel panel)
                {
                    panel._selectionOverlay?.InvalidateVisual();
                }
            });
            SizeYProperty.Changed.AddClassHandler<Control>((control, args) =>
            {
                if (control.GetVisualParent() is DashboardPanel panel)
                {
                    panel._selectionOverlay?.InvalidateVisual();
                }
            });
        }

        private readonly Dictionary<Control, WidgetViewModelBase> _boundChildVms = new();

        public Size GetWidgetPixelSize(WidgetViewModelBase vm)
        {
            return new Size(
                Math.Max(1, vm.PixelWidth ?? vm.SizeX * CellWidth),
                Math.Max(1, vm.PixelHeight ?? vm.SizeY * CellHeight));
        }

        public Rect GetWidgetBounds(WidgetViewModelBase vm)
        {
            var size = GetWidgetPixelSize(vm);
            return new Rect(vm.Col * CellWidth, vm.Row * CellHeight, size.Width, size.Height);
        }

        public Control? FindChildForVm(WidgetViewModelBase vm)
        {
            foreach (var kvp in _boundChildVms)
            {
                if (kvp.Value == vm)
                    return kvp.Key;
            }
            foreach (var child in Children)
            {
                if (child.DataContext == vm)
                    return child;
            }
            return null;
        }

        private void SubscribeChildVm(Control child)
        {
            UnsubscribeChildVm(child);
            if (child.DataContext is WidgetViewModelBase vm)
            {
                _boundChildVms[child] = vm;
                vm.PropertyChanged += OnWidgetVmPropertyChanged;

                // Sync initial attached properties from VM
                SetCol(child, vm.Col);
                SetRow(child, vm.Row);
                SetSizeX(child, vm.SizeX);
                SetSizeY(child, vm.SizeY);
            }
        }

        private void UnsubscribeChildVm(Control child)
        {
            if (_boundChildVms.TryGetValue(child, out var vm))
            {
                vm.PropertyChanged -= OnWidgetVmPropertyChanged;
                _boundChildVms.Remove(child);
            }
        }

        private void OnWidgetVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is WidgetViewModelBase vm)
            {
                Control? targetChild = FindChildForVm(vm);

                if (e.PropertyName == nameof(WidgetViewModelBase.Col) ||
                    e.PropertyName == nameof(WidgetViewModelBase.Row) ||
                    e.PropertyName == nameof(WidgetViewModelBase.SizeX) ||
                    e.PropertyName == nameof(WidgetViewModelBase.SizeY) ||
                    e.PropertyName == nameof(WidgetViewModelBase.PixelWidth) ||
                    e.PropertyName == nameof(WidgetViewModelBase.PixelHeight))
                {
                    if (targetChild != null)
                    {
                        SetCol(targetChild, vm.Col);
                        SetRow(targetChild, vm.Row);
                        SetSizeX(targetChild, vm.SizeX);
                        SetSizeY(targetChild, vm.SizeY);
                        targetChild.InvalidateMeasure();
                        targetChild.InvalidateArrange();
                        targetChild.InvalidateVisual();
                    }

                    InvalidateMeasure();
                    InvalidateArrange();
                    InvalidateVisual();
                    _selectionOverlay?.InvalidateVisual();
                }
                else if (e.PropertyName == nameof(PipeWidgetViewModel.PipePoints))
                {
                    if (targetChild != null)
                    {
                        targetChild.InvalidateMeasure();
                        targetChild.InvalidateArrange();
                        targetChild.InvalidateVisual();
                    }

                    InvalidateMeasure();
                    InvalidateArrange();
                    InvalidateVisual();
                    _selectionOverlay?.InvalidateVisual();
                }
                else if (e.PropertyName == nameof(WidgetViewModelBase.IsSelected))
                {
                    _selectionController.NotifySelectionChanged(vm);
                }
            }
        }

        internal DrawingGesture Drawing { get; }
        public DashboardPanel()
        {
            Drawing = new DrawingGesture(this, () => _selectionOverlay?.InvalidateVisual());
            _selectionController = new DashboardSelectionController(() => Children, InvalidateSelection);
            _dragInteractionController = new DragInteractionController(FindChildForVm);
            Focusable = true;
            AddHandler(PointerPressedEvent, OnPreviewPointerPressed, RoutingStrategies.Tunnel);
            foreach (var child in Children)
            {
                child.DataContextChanged += Child_DataContextChanged;
                SubscribeChildVm(child);
            }

            Children.CollectionChanged += (s, e) =>
            {
                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
                {
                    foreach (var old in _boundChildVms.Keys.ToArray())
                    {
                        old.DataContextChanged -= Child_DataContextChanged;
                        UnsubscribeChildVm(old);
                    }
                    foreach (var current in Children)
                    {
                        current.DataContextChanged -= Child_DataContextChanged;
                        current.DataContextChanged += Child_DataContextChanged;
                        SubscribeChildVm(current);
                    }
                }
                if (e.OldItems != null)
                {
                    foreach (Control child in e.OldItems)
                    {
                        child.DataContextChanged -= Child_DataContextChanged;
                        UnsubscribeChildVm(child);
                    }
                }
                if (e.NewItems != null)
                {
                    foreach (Control child in e.NewItems)
                    {
                        child.DataContextChanged += Child_DataContextChanged;
                        SubscribeChildVm(child);
                        var vm = child.DataContext as WidgetViewModelBase;
                        if (vm != null && vm.IsSelected)
                        {
                            _selectionController.SelectedVm = vm;
                        }
                        child.InvalidateMeasure();
                        child.InvalidateVisual();
                    }
                }

                // Clean orphaned selection reference
                if (SelectedVm != null)
                {
                    bool found = false;
                    foreach (var child in Children)
                    {
                        if (child.DataContext == SelectedVm)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        SelectedVm = null;
                    }
                }
                InvalidateMeasure();
                InvalidateArrange();
                InvalidateVisual();
                _selectionOverlay?.InvalidateVisual();
            };
        }

        private void Child_DataContextChanged(object? sender, EventArgs e)
        {
            if (sender is Control child)
            {
                SubscribeChildVm(child);

                var vm = child.DataContext as WidgetViewModelBase;
                if (vm != null && vm.IsSelected)
                {
                    _selectionController.SelectedVm = vm;
                }

                // Clean orphaned selection reference
                if (SelectedVm != null)
                {
                    bool found = false;
                    foreach (var c in Children)
                    {
                        if (c.DataContext == SelectedVm)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        SelectedVm = null;
                    }
                }

                child.InvalidateMeasure();
                child.InvalidateVisual();
                InvalidateMeasure();
                InvalidateArrange();
                InvalidateVisual();
                _selectionOverlay?.InvalidateVisual();
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            ActualThemeVariantChanged += OnActualThemeVariantChanged;
            ResolveOverlays();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            Drawing.Cancel();
            base.OnDetachedFromVisualTree(e);
            ActualThemeVariantChanged -= OnActualThemeVariantChanged;
        }

        private void OnActualThemeVariantChanged(object? sender, EventArgs e)
        {
            InvalidateVisual();
            _gridOverlay?.InvalidateVisual();
            _selectionOverlay?.InvalidateVisual();
        }

        public void ResolveOverlays()
        {
            var view = this.FindAncestorOfType<DashboardView>();
            if (view != null)
            {
                if (_gridOverlay == null)
                {
                    var gridOverlay = view.FindControl<GridOverlay>("DashboardGridOverlay");
                    if (gridOverlay != null)
                    {
                        _gridOverlay = gridOverlay;
                        gridOverlay.Panel = this;
                        _gridOverlay.InvalidateVisual();
                    }
                }
                if (_selectionOverlay == null)
                {
                    var selectionOverlay = view.FindControl<SelectionOverlay>("DashboardSelectionOverlay");
                    if (selectionOverlay != null)
                    {
                        _selectionOverlay = selectionOverlay;
                        selectionOverlay.Panel = this;
                        _selectionOverlay.InvalidateVisual();
                    }
                }
            }
        }

        private void OnPreviewPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (!IsDesignMode) return;
            HandleDesignPointerPressed(e);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (e.Handled || !IsDesignMode) return;
            HandleDesignPointerPressed(e);
        }

        private void HandleDesignPointerPressed(PointerPressedEventArgs e)
        {
            var studio = GetDashboardViewModel()?.Studio;
            if (studio == null || studio.Tool == "Select") Drawing.Cancel();
            if (Drawing.Press(studio, e)) return;
            PipeControl.CloseActiveMenu();
            CloseActiveWidgetMenu();

            Focus();

            var point = e.GetPosition(this);
            bool clickedWidget = false;

            // 1. Check if we clicked on a vertex of any Pipe widget
            foreach (var child in Children)
            {
                if (child.DataContext is PipeWidgetViewModel pipeVm)
                {
                    if (!pipeVm.IsEditingVertices) continue;

                    var pipeControl = VisualPortHelper.FindPipeControlRecursive(child);
                    if (pipeControl != null)
                    {
                        var gridPoints = pipeVm.GetAbsoluteGridPoints();
                        double cellSize = CellWidth;
                        for (int i = 0; i < gridPoints.Count; i++)
                        {
                            var pxPoint = new Point(
                                gridPoints[i].X * cellSize + cellSize / 2, 
                                gridPoints[i].Y * cellSize + cellSize / 2);
                            
                            double dist = Math.Sqrt(Math.Pow(point.X - pxPoint.X, 2) + Math.Pow(point.Y - pxPoint.Y, 2));
                            if (dist <= 12.0)
                            {
                                if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                                {
                                    _draggedPipeControl = pipeControl;
                                    _draggedPointIndex = i;
                                    pipeVm.IsSuppressingNormalization = true;
                                    e.Pointer.Capture(this);
                                    e.Handled = true;
                                    return;
                                }
                                else if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
                                {
                                    var posInPipe = e.GetPosition(pipeControl);
                                    pipeControl.ShowVertexContextMenu(i, posInPipe);
                                    e.Handled = true;
                                    return;
                                }
                            }
                        }
                    }
                }
            }

            // 2. Check if we right-clicked on a segment of any Pipe widget
            if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
            {
                foreach (var child in Children)
                {
                    if (child.DataContext is PipeWidgetViewModel pipeVm)
                    {
                        if (!pipeVm.IsEditingVertices) continue;

                        var pipeControl = VisualPortHelper.FindPipeControlRecursive(child);
                        if (pipeControl != null)
                        {
                            var gridPoints = pipeVm.GetAbsoluteGridPoints();
                            double cellSize = CellWidth;
                            double thickness = pipeControl.Thickness;
                            for (int i = 0; i < gridPoints.Count - 1; i++)
                            {
                                var p1 = new Point(gridPoints[i].X * cellSize + cellSize / 2, gridPoints[i].Y * cellSize + cellSize / 2);
                                var p2 = new Point(gridPoints[i + 1].X * cellSize + cellSize / 2, gridPoints[i + 1].Y * cellSize + cellSize / 2);

                                if (IsPointNearSegment(point, p1, p2, thickness / 2 + 6))
                                {
                                    var posInPipe = e.GetPosition(pipeControl);
                                    pipeControl.ShowSegmentContextMenu(i, posInPipe);
                                    e.Handled = true;
                                    return;
                                }
                            }
                        }
                    }
                }
            }

            // Find which child was clicked
            Control? clickedChild = null;
            WidgetViewModelBase? clickedVm = null;

            // 1. Try to find the clicked child via Avalonia's visual tree from e.Source
            if (e.Source is Visual sourceVisual)
            {
                var curr = sourceVisual;
                while (curr != null && curr != this)
                {
                    if (curr.GetVisualParent() == this && curr is Control c)
                    {
                        if (c.DataContext is WidgetViewModelBase vm)
                        {
                            // If the source visual is a Pipe, only accept if the click actually hit the pipe line
                            if (vm is PipeWidgetViewModel pipeVm)
                            {
                                var pipeControl = VisualPortHelper.FindPipeControlRecursive(c);
                                double thickness = pipeControl != null ? pipeControl.Thickness : pipeVm.Thickness;
                                var gridPoints = pipeVm.GetAbsoluteGridPoints();
                                double cellSize = CellWidth;
                                bool nearSegment = false;
                                for (int segIdx = 0; segIdx < gridPoints.Count - 1; segIdx++)
                                {
                                    var p1 = new Point(gridPoints[segIdx].X * cellSize + cellSize / 2, gridPoints[segIdx].Y * cellSize + cellSize / 2);
                                    var p2 = new Point(gridPoints[segIdx + 1].X * cellSize + cellSize / 2, gridPoints[segIdx + 1].Y * cellSize + cellSize / 2);

                                    if (IsPointNearSegment(point, p1, p2, thickness / 2 + 8))
                                    {
                                        nearSegment = true;
                                        break;
                                    }
                                }

                                if (nearSegment)
                                {
                                    clickedChild = c;
                                    clickedVm = vm;
                                    break;
                                }
                            }
                            else
                            {
                                clickedChild = c;
                                clickedVm = vm;
                                break;
                            }
                        }
                    }
                    curr = curr.GetVisualParent();
                }
            }

            // 2. Fallback: Search Children in REVERSE Z-order (top-most elements first)
            if (clickedChild == null)
            {
                for (int i = Children.Count - 1; i >= 0; i--)
                {
                    var child = Children[i];

                    if (child.DataContext is WidgetViewModelBase vm)
                    {
                        if (vm is PipeWidgetViewModel pipeVm)
                        {
                            var pipeControl = VisualPortHelper.FindPipeControlRecursive(child);
                            double thickness = pipeControl != null ? pipeControl.Thickness : pipeVm.Thickness;
                            var gridPoints = pipeVm.GetAbsoluteGridPoints();
                            double cellSize = CellWidth;
                            for (int segIdx = 0; segIdx < gridPoints.Count - 1; segIdx++)
                            {
                                var p1 = new Point(gridPoints[segIdx].X * cellSize + cellSize / 2, gridPoints[segIdx].Y * cellSize + cellSize / 2);
                                var p2 = new Point(gridPoints[segIdx + 1].X * cellSize + cellSize / 2, gridPoints[segIdx + 1].Y * cellSize + cellSize / 2);

                                if (IsPointNearSegment(point, p1, p2, thickness / 2 + 8))
                                {
                                    clickedChild = child;
                                    clickedVm = vm;
                                    break;
                                }
                            }
                            if (clickedChild != null) break;
                        }
                        else
                        {
                            var childBounds = GetWidgetBounds(vm);

                            if (childBounds.Contains(point))
                            {
                                clickedChild = child;
                                clickedVm = vm;
                                break;
                            }
                        }
                    }
                }
            }

            if (clickedVm is { CanSelect: false }) { e.Handled = true; return; }
            if (clickedChild != null && clickedVm != null)
            {
                var dashboardVm = GetDashboardViewModel();
                bool isMultiSelectModifier = e.KeyModifiers.HasFlag(KeyModifiers.Control) || 
                                             e.KeyModifiers.HasFlag(KeyModifiers.Shift) || 
                                             (dashboardVm != null && dashboardVm.IsMultiSelectMode);

                bool wasSelected = clickedVm.IsSelected;
                _wasAlreadySelectedOnPressed = wasSelected;

                if (!string.IsNullOrEmpty(clickedVm.GroupId))
                {
                    var groupMembers = Children
                        .Select(c => c.DataContext as WidgetViewModelBase)
                        .Where(w => w != null && w.GroupId == clickedVm.GroupId)
                        .ToList();

                    if (!isMultiSelectModifier && !wasSelected)
                    {
                        ClearAllSelection();
                    }

                    foreach (var member in groupMembers)
                    {
                        if (member != null) member.IsSelected = true;
                    }
                    _selectionController.SelectedVm = clickedVm;
                }
                else if (isMultiSelectModifier)
                {
                    if (!wasSelected)
                    {
                        SelectWidget(clickedVm, addToSelection: true);
                    }
                    else
                    {
                        _selectionController.SelectedVm = clickedVm;
                    }
                }
                else
                {
                    // Single select mode: if clicked item was not selected, select it exclusively
                    if (!wasSelected)
                    {
                        SelectWidget(clickedVm, addToSelection: false);
                    }
                    else
                    {
                        // Already selected: retain group selection during drag
                        _selectionController.SelectedVm = clickedVm;
                    }
                }

                clickedWidget = true;

                double col = clickedVm.Col;
                double row = clickedVm.Row;
                int sizeX = clickedVm.SizeX;
                int sizeY = clickedVm.SizeY;
                var childBounds = GetWidgetBounds(clickedVm);

                // Правый клик (ПКМ) — открываем надежное контекстное меню точно для выбранного виджета
                if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
                {
                    ShowWidgetContextMenu(clickedVm);
                    e.Handled = true;
                    return;
                }

                // Check if click was in the bottom-right corner for resize (20x20 pixels)
                // ONLY allow resize if ONLY this single widget is selected and not in pipe vertex edit mode!
                var allSelectedNow = GetSelectedWidgets();
                bool isEditingPipe = clickedVm is PipeWidgetViewModel pvm && pvm.IsEditingVertices;
                var resizeRect = new Rect(childBounds.Right - 20, childBounds.Bottom - 20, 20, 20);
                if (allSelectedNow.Count == 1 && wasSelected && !isEditingPipe && resizeRect.Contains(point))
                {
                    _dragChild = clickedChild;
                    _dragVm = clickedVm;
                    _dragStartPoint = point;
                    _dragOriginalSizeX = sizeX;
                    _dragOriginalSizeY = sizeY;
                    _isDragging = false;
                    _isResizing = true;
                    
                    e.Pointer.Capture(this);
                    e.Handled = true;
                    return;
                }
                else
                {
                    _dragChild = clickedChild;
                    _dragVm = clickedVm;
                    _dragStartPoint = point;
                    _dragOriginalRow = row;
                    _dragOriginalCol = col;
                    _isDragging = false;
                    _isResizing = false;
                    
                    // Group drag setup
                    _dragState.OriginalPositions.Clear();
                    _dragState.OriginalPipePoints.Clear();

                    if (!allSelectedNow.Contains(clickedVm))
                    {
                        allSelectedNow.Add(clickedVm);
                    }

                    foreach (var sel in allSelectedNow)
                    {
                        _dragState.OriginalPositions[sel] = (sel.Col, sel.Row);
                        if (sel is PipeWidgetViewModel pipeVm)
                        {
                            _dragState.OriginalPipePoints[pipeVm] = pipeVm.GetAbsoluteGridPoints().ToList();
                        }
                    }

                    // Collect connected pipes for rubber-banding (only for pipes NOT moving with group)
                    _dragState.ConnectedPipePoints.Clear();
                    foreach (var movingVm in allSelectedNow)
                    {
                        bool isValve = string.Equals(movingVm.Type, "Valve", StringComparison.OrdinalIgnoreCase);
                        bool isPump = string.Equals(movingVm.Type, "Pump", StringComparison.OrdinalIgnoreCase);
                        bool isExchanger = string.Equals(movingVm.Type, "HeatExchanger", StringComparison.OrdinalIgnoreCase);
                        bool isReactor = string.Equals(movingVm.Type, "Reactor", StringComparison.OrdinalIgnoreCase);
                        if (isValve || isPump || isExchanger || isReactor)
                        {
                            var movingChild = FindChildForVm(movingVm);
                            if (movingChild != null)
                            {
                                var (p1, p2) = VisualPortHelper.GetVisualPortsInGrid(movingChild, movingVm, this);

                                foreach (var otherChild in Children)
                                {
                                    if (otherChild.DataContext is PipeWidgetViewModel pipeVm && !_dragState.OriginalPositions.ContainsKey(pipeVm))
                                    {
                                        var points = pipeVm.GetAbsoluteGridPoints();
                                        for (int i = 0; i < points.Count; i++)
                                        {
                                            var pt = points[i];
                                            if (Math.Abs(pt.X - p1.X) < 0.01 && Math.Abs(pt.Y - p1.Y) < 0.01)
                                            {
                                                _dragState.ConnectedPipePoints.Add(new ConnectedPipePoint
                                                {
                                                    PipeVm = pipeVm,
                                                    PointIndex = i,
                                                    IsPort1 = true
                                                });
                                            }
                                            else if (Math.Abs(pt.X - p2.X) < 0.01 && Math.Abs(pt.Y - p2.Y) < 0.01)
                                            {
                                                _dragState.ConnectedPipePoints.Add(new ConnectedPipePoint
                                                {
                                                    PipeVm = pipeVm,
                                                    PointIndex = i,
                                                    IsPort1 = false
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    _dragState.OriginalConnectedPipes.Clear();
                    foreach (var cp in _dragState.ConnectedPipePoints)
                    {
                        if (!_dragState.OriginalConnectedPipes.ContainsKey(cp.PipeVm))
                        {
                            _dragState.OriginalConnectedPipes[cp.PipeVm] = cp.PipeVm.GetAbsoluteGridPoints().ToList();
                        }
                    }

                    e.Pointer.Capture(this);
                    e.Handled = true;
                    return;
                }
            }

            if (!clickedWidget)
            {
                if (IsDesignMode && e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
                {
                    ShowCanvasContextMenu(point);
                    e.Handled = true;
                    return;
                }

                if (IsDesignMode && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                {
                    var dashboardVm = GetDashboardViewModel();
                    bool isMultiSelectModifier = e.KeyModifiers.HasFlag(KeyModifiers.Control) || 
                                                 e.KeyModifiers.HasFlag(KeyModifiers.Shift) || 
                                                 (dashboardVm != null && dashboardVm.IsMultiSelectMode);

                    if (!isMultiSelectModifier)
                    {
                        ClearAllSelection();
                    }

                    _isBoxSelecting = true;
                    _boxSelectStartPoint = point;
                    SelectionBoxRect = new Rect(point.X, point.Y, 0, 0);
                    _selectionOverlay?.InvalidateVisual();

                    e.Pointer.Capture(this);
                    e.Handled = true;
                    return;
                }
                else
                {
                    ClearAllSelection();
                }
            }
        }

        public void ShowCanvasContextMenu(Point clickPoint)
        {
            var dashboardVm = GetDashboardViewModel();
            if (dashboardVm == null) return;

            double col = Math.Max(0, Math.Floor(clickPoint.X / CellWidth));
            double row = Math.Max(0, Math.Floor(clickPoint.Y / CellHeight));
            OpenContextMenu(DashboardContextMenuBuilder.BuildCanvasMenu(dashboardVm, col, row));
        }

        private void ShowWidgetContextMenu(WidgetViewModelBase targetVm)
        {
            var dashboardVm = GetDashboardViewModel();
            if (dashboardVm == null) return;

            var menu = DashboardContextMenuBuilder.BuildWidgetMenu(dashboardVm, targetVm, () =>
            {
                dashboardVm.RemoveWidgetCommand.Execute(targetVm);
                SelectedVm = null;
                InvalidateVisual();
                _selectionOverlay?.InvalidateVisual();
            });
            OpenContextMenu(menu);
        }

        private void OpenContextMenu(ContextMenu menu)
        {
            CloseActiveWidgetMenu();
            _activeWidgetMenu = menu;
            menu.Closed += (_, _) =>
            {
                if (_activeWidgetMenu == menu) _activeWidgetMenu = null;
            };
            menu.Placement = PlacementMode.Pointer;
            menu.Open(this);
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (Drawing.Vertices.Count > 0 && GetDashboardViewModel()?.Studio.Tool == "Select") Drawing.Cancel();
            if (Drawing.Move(e.GetPosition(this))) { e.Handled = true; return; }
            QueuePointerMove(e.GetPosition(this), e.KeyModifiers);
            e.Handled = (_draggedPipeControl != null && _draggedPointIndex != -1) || _isBoxSelecting;
        }

        private void QueuePointerMove(Point point, KeyModifiers modifiers)
        {
            _pendingPointerPoint = point;
            _pendingPointerModifiers = modifiers;
            _hasPendingPointerMove = true;
            if (_pointerMoveScheduled) return;

            _pointerMoveScheduled = true;
            Dispatcher.UIThread.Post(FlushPendingPointerMove, DispatcherPriority.Render);
        }

        private void FlushPendingPointerMove()
        {
            _pointerMoveScheduled = false;
            if (!_hasPendingPointerMove) return;

            _hasPendingPointerMove = false;
            ProcessPointerMoved(_pendingPointerPoint, _pendingPointerModifiers);
        }

        private void ProcessPointerMoved(Point point, KeyModifiers modifiers)
        {
            if (_draggedPipeControl != null && _draggedPointIndex != -1)
            {
                var result = PipeVertexEditController.MoveVertex(
                    this, _draggedPipeControl, _draggedPointIndex, point, modifiers, CellWidth);
                if (result.HasValue)
                {
                    _isSnappedToEquipmentPort = result.Value.IsSnappedToEquipmentPort;
                    if (ActiveSnapTarget != result.Value.SnapTarget)
                    {
                        ActiveSnapTarget = result.Value.SnapTarget;
                        _selectionOverlay?.InvalidateVisual();
                    }
                    _selectionOverlay?.InvalidateVisual();
                }
                return;
            }

            if (_isBoxSelecting)
            {
                double minX = Math.Min(_boxSelectStartPoint.X, point.X);
                double minY = Math.Min(_boxSelectStartPoint.Y, point.Y);
                double maxX = Math.Max(_boxSelectStartPoint.X, point.X);
                double maxY = Math.Max(_boxSelectStartPoint.Y, point.Y);

                var boxRect = new Rect(minX, minY, Math.Max(1, maxX - minX), Math.Max(1, maxY - minY));
                SelectionBoxRect = boxRect;

                bool isCrossing = point.X < _boxSelectStartPoint.X;
                IsCrossingSelection = isCrossing;

                var dashboardVm = GetDashboardViewModel();
                bool isMultiSelectModifier = modifiers.HasFlag(KeyModifiers.Control) ||
                                             modifiers.HasFlag(KeyModifiers.Shift) ||
                                             (dashboardVm != null && dashboardVm.IsMultiSelectMode);

                _selectionController.ApplyBoxSelection(
                    boxRect, isCrossing, isMultiSelectModifier, CellWidth, CellHeight,
                    this.FindAncestorOfType<SceneItemsControl>()?.Index);

                _selectionOverlay?.InvalidateVisual();
                return;
            }

            if (_dragChild == null || _dragVm == null)
            {
                // Hover cursor support for resize handle
                if (IsDesignMode)
                {
                    bool overResize = false;
                    if (SelectedVm != null && GetSelectedWidgets().Count == 1)
                    {
                        var childBounds = GetWidgetBounds(SelectedVm);

                        var resizeRect = new Rect(childBounds.Right - 20, childBounds.Bottom - 20, 20, 20);
                        if (resizeRect.Contains(point))
                        {
                            overResize = true;
                        }
                    }

                    Cursor = overResize ? new Cursor(StandardCursorType.BottomRightCorner) : null;
                }
                else
                {
                    Cursor = null;
                }
                return;
            }

            var delta = point - _dragStartPoint;

            if (_isResizing)
            {
                // Resizing logic
                double newWidth = _dragOriginalSizeX * CellWidth + delta.X;
                double newHeight = _dragOriginalSizeY * CellHeight + delta.Y;

                int newSizeX = (int)Math.Max(1, Math.Round(newWidth / CellWidth));
                int newSizeY = (int)Math.Max(1, Math.Round(newHeight / CellHeight));

                if (string.Equals(_dragVm.Type, "Valve", StringComparison.OrdinalIgnoreCase))
                {
                    // Пропорциональный ресайз 1:1 по доминирующему смещению курсора,
                    // обеспечивающий плавное масштабирование как на увеличение, так и на уменьшение
                    double dominantDelta = Math.Abs(delta.X) >= Math.Abs(delta.Y) ? delta.X : delta.Y;
                    int targetSize = (int)Math.Max(1, Math.Round((_dragOriginalSizeX * CellWidth + dominantDelta) / CellWidth));
                    newSizeX = targetSize;
                    newSizeY = targetSize;
                }

                if (_gridOverlay != null)
                {
                    _gridOverlay.ShowHighlight = true;
                    _gridOverlay.HighlightCol = (int)Math.Round(GetCol(_dragChild));
                    _gridOverlay.HighlightRow = (int)Math.Round(GetRow(_dragChild));
                    _gridOverlay.HighlightSizeX = newSizeX;
                    _gridOverlay.HighlightSizeY = newSizeY;
                    _gridOverlay.InvalidateVisual();
                }
            }
            else
            {
                // Require minimum movement to start drag (avoid accidental drags when clicking overlay buttons)
                if (!_isDragging)
                {
                    if (Math.Abs(delta.X) > 4 || Math.Abs(delta.Y) > 4)
                    {
                        _isDragging = true;
                        Cursor = new Cursor(StandardCursorType.SizeAll);
                    }
                    else
                    {
                        return;
                    }
                }

                GetSnappedPosition(_dragChild, point, out double newCol, out double newRow);

                double deltaCol = newCol - _dragOriginalCol;
                double deltaRow = newRow - _dragOriginalRow;

                bool isAltPressed = modifiers.HasFlag(KeyModifiers.Alt);
                var dashboardVm = GetDashboardViewModel();
                bool isRubberBandingActive = (dashboardVm?.IsRubberBandingEnabled ?? true) ^ isAltPressed;
                _dragInteractionController.ApplyGroupMovement(
                    _dragState, deltaCol, deltaRow, isRubberBandingActive, commit: false);

                // 4. Update Smart Guides and Drag Coordinate Badge
                UpdateSmartGuidesAndPosition(_dragVm.Col, _dragVm.Row, _dragVm.SizeX, _dragVm.SizeY);
                DragCurrentBadge = (_dragVm.Col, _dragVm.Row, point);

                if (_dragVm is ValveWidgetViewModel valveVm && _dragState.OriginalPositions.Count == 1)
                {
                    var candidatePipes = Children.Select(c => c.DataContext).OfType<PipeWidgetViewModel>()
                        .Where(p => !_dragState.ConnectedPipePoints.Any(cp => cp.PipeVm == p));
                    var splitCandidate = PipeAutoSplitter.FindSplitCandidate(
                        candidatePipes,
                        valveVm,
                        new Point(_dragVm.Col + (_dragVm.SizeX - 1) / 2.0, _dragVm.Row + (_dragVm.SizeY - 1) / 2.0));

                    if (splitCandidate != null)
                    {
                        Point snapPt = new Point(
                            splitCandidate.ValveCenterOnAxis.X * CellWidth + CellWidth / 2.0,
                            splitCandidate.ValveCenterOnAxis.Y * CellHeight + CellHeight / 2.0);
                        if (ActiveSnapTarget != snapPt)
                        {
                            ActiveSnapTarget = snapPt;
                            _selectionOverlay?.InvalidateVisual();
                        }
                    }
                    else if (ActiveSnapTarget != null)
                    {
                        ActiveSnapTarget = null;
                        _selectionOverlay?.InvalidateVisual();
                    }
                }

                if (_gridOverlay != null)
                {
                    _gridOverlay.ShowHighlight = false;
                    _gridOverlay.InvalidateVisual();
                }

                InvalidateArrange();
                _selectionOverlay?.InvalidateVisual();
            }
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            if (Drawing.Release(GetDashboardViewModel()?.Studio, e)) return;
            // A release can arrive before the render callback: commit the newest coordinates first.
            FlushPendingPointerMove();

            if (_isBoxSelecting)
            {
                _isBoxSelecting = false;
                SelectionBoxRect = null;
                _selectionOverlay?.InvalidateVisual();
                var selectedWidgets = GetSelectedWidgets();
                _selectionController.SelectedVm = selectedWidgets.LastOrDefault();
                if (e.Pointer.Captured == this)
                {
                    e.Pointer.Capture(null);
                }
                e.Handled = true;
                return;
            }

            if (_draggedPipeControl != null)
            {
                var pipeVm = PipeVertexEditController.CompleteVertexEdit(
                    _draggedPipeControl, _draggedPointIndex, _isSnappedToEquipmentPort);
                if (pipeVm != null)
                {
                    var child = FindChildForVm(pipeVm);
                    if (child != null)
                    {
                        SetCol(child, pipeVm.Col);
                        SetRow(child, pipeVm.Row);
                        SetSizeX(child, pipeVm.SizeX);
                        SetSizeY(child, pipeVm.SizeY);
                        child.InvalidateMeasure();
                        child.InvalidateArrange();
                        child.InvalidateVisual();
                    }

                    InvalidateMeasure();
                    InvalidateArrange();
                    InvalidateVisual();
                    _selectionOverlay?.InvalidateVisual();

                    var dVm = GetDashboardViewModel();
                    dVm?.RecordStep($"Трассировка трубы: {pipeVm.Title}", "Pipe");
                }
                _isSnappedToEquipmentPort = false;
                if (ActiveSnapTarget != null)
                {
                    ActiveSnapTarget = null;
                    _selectionOverlay?.InvalidateVisual();
                }
                _draggedPipeControl = null;
                _draggedPointIndex = -1;
                e.Pointer.Capture(null);
                e.Handled = true;
                return;
            }

            if (_isResizing && _dragVm != null)
            {
                var point = e.GetPosition(this);
                var delta = point - _dragStartPoint;

                double newWidth = _dragOriginalSizeX * CellWidth + delta.X;
                double newHeight = _dragOriginalSizeY * CellHeight + delta.Y;

                int newSizeX = (int)Math.Max(1, Math.Round(newWidth / CellWidth));
                int newSizeY = (int)Math.Max(1, Math.Round(newHeight / CellHeight));

                if (string.Equals(_dragVm.Type, "Valve", StringComparison.OrdinalIgnoreCase))
                {
                    double dominantDelta = Math.Abs(delta.X) >= Math.Abs(delta.Y) ? delta.X : delta.Y;
                    int targetSize = (int)Math.Max(1, Math.Round((_dragOriginalSizeX * CellWidth + dominantDelta) / CellWidth));
                    newSizeX = targetSize;
                    newSizeY = targetSize;
                }

                _dragVm.SizeX = newSizeX;
                _dragVm.SizeY = newSizeY;
                if (_dragVm.PixelWidth.HasValue)
                    _dragVm.PixelWidth = newSizeX * CellWidth;
                if (_dragVm.PixelHeight.HasValue)
                    _dragVm.PixelHeight = newSizeY * CellHeight;

                if (_dragChild != null)
                {
                    SetSizeX(_dragChild, newSizeX);
                    SetSizeY(_dragChild, newSizeY);
                }

                _dragVm.OriginalConfig.Position.SizeX = newSizeX;
                _dragVm.OriginalConfig.Position.SizeY = newSizeY;
                _dragVm.OriginalConfig.Position.PixelWidth = _dragVm.PixelWidth;
                _dragVm.OriginalConfig.Position.PixelHeight = _dragVm.PixelHeight;

                InvalidateMeasure();
                InvalidateArrange();

                if (newSizeX != _dragOriginalSizeX || newSizeY != _dragOriginalSizeY)
                {
                    var dVm = GetDashboardViewModel();
                    dVm?.RecordStep($"Изменение размера: {_dragVm.Title}", "Resize");
                }
            }
            else if (_isDragging && _dragVm != null && _dragChild != null)
            {
                var point = e.GetPosition(this);

                GetSnappedPosition(_dragChild, point, out double newCol, out double newRow, out var snappedPipeConn);

                if (snappedPipeConn.HasValue)
                {
                    if (snappedPipeConn.Value.isStart)
                    {
                        snappedPipeConn.Value.pipeVm.StartFitting = "Flange";
                    }
                    else
                    {
                        snappedPipeConn.Value.pipeVm.EndFitting = "Flange";
                    }
                }

                if (ActiveSnapTarget != null)
                {
                    ActiveSnapTarget = null;
                    _selectionOverlay?.InvalidateVisual();
                }

                double deltaCol = newCol - _dragOriginalCol;
                double deltaRow = newRow - _dragOriginalRow;

                bool isAltPressed = e.KeyModifiers.HasFlag(KeyModifiers.Alt);
                var dashboardVm = GetDashboardViewModel();
                bool isRubberBandingActive = (dashboardVm?.IsRubberBandingEnabled ?? true) ^ isAltPressed;
                _dragInteractionController.ApplyGroupMovement(
                    _dragState, deltaCol, deltaRow, isRubberBandingActive, commit: true);

                // 4. Check for Inline Drop & Auto-Split on valve drop
                bool wasPipeSplit = false;
                if (_dragVm is ValveWidgetViewModel valveVm && _dragState.OriginalPositions.Count == 1)
                {
                    var candidatePipes = Children.Select(c => c.DataContext).OfType<PipeWidgetViewModel>()
                        .Where(p => !_dragState.ConnectedPipePoints.Any(cp => cp.PipeVm == p));
                    var splitResult = PipeAutoSplitter.TryFindAndSplitPipe(
                        candidatePipes,
                        valveVm,
                        new Point(valveVm.Col + (valveVm.SizeX - 1) / 2.0, valveVm.Row + (valveVm.SizeY - 1) / 2.0));

                    if (splitResult != null && splitResult.Success)
                    {
                        wasPipeSplit = true;
                        dashboardVm?.ReplacePipeWithSplit(splitResult.OriginalPipeVm, splitResult.PipeA, splitResult.PipeB, recordHistoryStep: false);
                        int valveSize = Math.Max(1, Math.Max(valveVm.SizeX, valveVm.SizeY));
                        valveVm.SizeX = valveSize;
                        valveVm.SizeY = valveSize;
                        if (valveVm.PixelWidth.HasValue)
                            valveVm.PixelWidth = valveSize * CellWidth;
                        if (valveVm.PixelHeight.HasValue)
                            valveVm.PixelHeight = valveSize * CellHeight;
                        valveVm.Col = splitResult.ValveSnappedColRow.X;
                        valveVm.Row = splitResult.ValveSnappedColRow.Y;
                        valveVm.Rotation = splitResult.ValveRotation;
                        valveVm.IsVertical = splitResult.ValveIsVertical;
                        valveVm.OriginalConfig.Position.SizeX = valveSize;
                        valveVm.OriginalConfig.Position.SizeY = valveSize;
                        valveVm.OriginalConfig.Position.PixelWidth = valveVm.PixelWidth;
                        valveVm.OriginalConfig.Position.PixelHeight = valveVm.PixelHeight;
                        valveVm.OriginalConfig.Position.Col = valveVm.Col;
                        valveVm.OriginalConfig.Position.Row = valveVm.Row;
                        valveVm.TypedConfig.Rotation = valveVm.Rotation;
                        valveVm.TypedConfig.IsVertical = valveVm.IsVertical;

                        SetSizeX(_dragChild, valveSize);
                        SetSizeY(_dragChild, valveSize);
                        SetCol(_dragChild, valveVm.Col);
                        SetRow(_dragChild, valveVm.Row);
                        _dragChild.InvalidateMeasure();
                        _dragChild.InvalidateArrange();
                    }
                }

                dashboardVm?.ResolvePipeConnections();

                if (_dragVm != null && wasPipeSplit)
                {
                    dashboardVm?.RecordStep($"Врезка в трубопровод: {_dragVm.Title}", "Pipe");
                }
                else if (Math.Abs(deltaCol) > 0.001 || Math.Abs(deltaRow) > 0.001)
                {
                    string dragTitle = _dragVm != null ? _dragVm.Title : "Элемент";
                    string title = _dragState.OriginalPositions.Count > 1
                        ? $"Перемещение элементов ({_dragState.OriginalPositions.Count})"
                        : $"Перемещение: {dragTitle}";
                    dashboardVm?.RecordStep(title, "Move");
                }

                ActiveSmartGuides.Clear();
                DragCurrentBadge = null;
                Cursor = null;

                InvalidateMeasure();
                InvalidateArrange();
                _selectionOverlay?.InvalidateVisual();
            }
            else if (!_isDragging && _dragVm != null)
            {
                // Simple click without dragging
                var dashboardVm = GetDashboardViewModel();
                bool isMultiSelectModifier = e.KeyModifiers.HasFlag(KeyModifiers.Control) || 
                                             e.KeyModifiers.HasFlag(KeyModifiers.Shift) || 
                                             (dashboardVm != null && dashboardVm.IsMultiSelectMode);

                if (!isMultiSelectModifier)
                {
                    // Regular click on a selected item when multiple were selected: collapse selection to this single item
                    SelectWidget(_dragVm, addToSelection: false);
                }
                else if (_wasAlreadySelectedOnPressed)
                {
                    // Click with modifier on already selected item: toggle selection off
                    DeselectWidget(_dragVm);
                }
            }

            // Clear drag state FIRST so OnPointerCaptureLost doesn't revert anything
            ClearDragState();

            // Release pointer capture
            if (e.Pointer.Captured == this)
            {
                e.Pointer.Capture(null);
            }
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            Drawing.CaptureLost();
            // Capture loss cancels an interaction; do not apply its queued coordinates.
            _hasPendingPointerMove = false;

            if (_isBoxSelecting)
            {
                _isBoxSelecting = false;
                SelectionBoxRect = null;
                _selectionOverlay?.InvalidateVisual();
            }

            if (_draggedPipeControl != null)
            {
                PipeVertexEditController.CancelVertexEdit(_draggedPipeControl);
                _draggedPipeControl = null;
                _draggedPointIndex = -1;
            }

            // Cancel drag/resize — revert to original values
            if (_isResizing && _dragVm != null)
            {
                InvalidateMeasure();
                InvalidateArrange();
            }
            else if (_isDragging && _dragState.OriginalPositions.Count > 0)
            {
                foreach (var kvp in _dragState.OriginalPositions)
                {
                    kvp.Key.Row = kvp.Value.Row;
                    kvp.Key.Col = kvp.Value.Col;
                    var child = FindChildForVm(kvp.Key);
                    if (child != null)
                    {
                        SetCol(child, kvp.Value.Col);
                        SetRow(child, kvp.Value.Row);
                    }
                }

                foreach (var kvp in _dragState.OriginalPipePoints)
                {
                    var pvm = kvp.Key;
                    if (_dragState.OriginalPositions.TryGetValue(pvm, out var origPos))
                    {
                        pvm.PipePoints = PipePointsSerializer.Format(kvp.Value, -origPos.Col, -origPos.Row);
                    }
                }

                foreach (var kvp in _dragState.OriginalConnectedPipes)
                {
                    var origPts = kvp.Value;
                    double pipeCol = kvp.Key.Col;
                    double pipeRow = kvp.Key.Row;
                    kvp.Key.PipePoints = PipePointsSerializer.Format(origPts, -pipeCol, -pipeRow);
                }

                ActiveSmartGuides.Clear();
                DragCurrentBadge = null;
                Cursor = null;

                InvalidateMeasure();
                InvalidateArrange();
                _selectionOverlay?.InvalidateVisual();
            }

            ClearDragState();
        }

        private void ClearDragState()
        {
            _hasPendingPointerMove = false;
            _dragChild = null;
            _dragVm = null;
            _isDragging = false;
            _isResizing = false;
            _dragState.Clear();
            _isSnappedToEquipmentPort = false;
            _wasAlreadySelectedOnPressed = false;
            ActiveSmartGuides.Clear();
            DragCurrentBadge = null;
            Cursor = null;

            if (ActiveSnapTarget != null)
            {
                ActiveSnapTarget = null;
                _selectionOverlay?.InvalidateVisual();
            }

            if (_gridOverlay != null)
            {
                _gridOverlay.ShowHighlight = false;
                _gridOverlay.InvalidateVisual();
            }
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double maxWidth = 0;
            double maxHeight = 0;

            // Always reserve a comfortable grid in design mode for drop targets and canvas interactions
            if (IsDesignMode)
            {
                maxWidth = Math.Max(maxWidth, 50 * CellWidth);
                maxHeight = Math.Max(maxHeight, 40 * CellHeight);
            }

            foreach (var child in Children)
            {
                var vm = child.DataContext as WidgetViewModelBase;
                double col = vm != null ? vm.Col : GetCol(child);
                double row = vm != null ? vm.Row : GetRow(child);
                int sizeX = vm != null ? vm.SizeX : GetSizeX(child);
                int sizeY = vm != null ? vm.SizeY : GetSizeY(child);

                var pixelSize = vm != null
                    ? GetWidgetPixelSize(vm)
                    : new Size(sizeX * CellWidth, sizeY * CellHeight);
                child.Measure(pixelSize);

                maxWidth = Math.Max(maxWidth, col * CellWidth + pixelSize.Width);
                maxHeight = Math.Max(maxHeight, row * CellHeight + pixelSize.Height);
            }

            return new Size(maxWidth, maxHeight);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach (var child in Children)
            {
                var vm = child.DataContext as WidgetViewModelBase;
                double col = vm != null ? vm.Col : GetCol(child);
                double row = vm != null ? vm.Row : GetRow(child);
                int sizeX = vm != null ? vm.SizeX : GetSizeX(child);
                int sizeY = vm != null ? vm.SizeY : GetSizeY(child);

                double x = col * CellWidth;
                double y = row * CellHeight;
                var pixelSize = vm != null
                    ? GetWidgetPixelSize(vm)
                    : new Size(sizeX * CellWidth, sizeY * CellHeight);
                
                child.Arrange(new Rect(x, y, pixelSize.Width, pixelSize.Height));
            }

            return finalSize;
        }

        protected override void OnKeyDown(Avalonia.Input.KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape && IsDesignMode)
            {
                Drawing.Cancel();
                GetDashboardViewModel()?.Studio.Choose("Select");
                e.Handled = true;
                return;
            }

            if (!IsDesignMode) return;

            var dashboardVm = GetDashboardViewModel();

            if (e.KeyModifiers.HasFlag(Avalonia.Input.KeyModifiers.Control))
            {
                if (dashboardVm != null)
                {
                    if (e.Key == Avalonia.Input.Key.Z)
                    {
                        _nudgeDebounceTimer?.Stop();
                        _nudgeDebounceTimer = null;
                        if (e.KeyModifiers.HasFlag(Avalonia.Input.KeyModifiers.Shift))
                        {
                            dashboardVm.RedoCommand.Execute(null);
                        }
                        else
                        {
                            dashboardVm.UndoCommand.Execute(null);
                        }
                        e.Handled = true;
                        return;
                    }
                    if (e.Key == Avalonia.Input.Key.Y)
                    {
                        _nudgeDebounceTimer?.Stop();
                        _nudgeDebounceTimer = null;
                        dashboardVm.RedoCommand.Execute(null);
                        e.Handled = true;
                        return;
                    }
                    if (e.Key == Avalonia.Input.Key.C && SelectedVm != null)
                    {
                        dashboardVm.CopyWidgetCommand.Execute(SelectedVm);
                        e.Handled = true;
                        return;
                    }
                    if (e.Key == Avalonia.Input.Key.V && WidgetClipboard.HasWidget)
                    {
                        dashboardVm.PasteWidgetCommand.Execute(null);
                        e.Handled = true;
                        return;
                    }
                    if (e.Key == Avalonia.Input.Key.D)
                    {
                        dashboardVm.DuplicateSelectedWidgetsCommand.Execute(null);
                        e.Handled = true;
                        return;
                    }
                }
            }

            var selectedWidgets = GetSelectedWidgets();
            if (selectedWidgets.Count == 0 && SelectedVm != null)
            {
                selectedWidgets = new List<WidgetViewModelBase> { SelectedVm };
            }

            if (selectedWidgets.Count == 0) return;

            if (e.Key == Avalonia.Input.Key.Delete)
            {
                if (dashboardVm != null)
                {
                    if (selectedWidgets.Count > 1)
                    {
                        dashboardVm.RemoveSelectedWidgetsCommand.Execute(null);
                        ClearAllSelection();
                        e.Handled = true;
                        return;
                    }
                    else if (selectedWidgets.Count == 1)
                    {
                        dashboardVm.RemoveWidgetCommand.Execute(selectedWidgets[0]);
                        ClearAllSelection();
                        e.Handled = true;
                        return;
                    }
                }
            }

            // Keyboard Nudge: 1 cell without Shift, 5 cells with Shift
            bool isShiftPressed = e.KeyModifiers.HasFlag(Avalonia.Input.KeyModifiers.Shift);
            double step = isShiftPressed ? 5.0 : 1.0;
            double deltaCol = 0;
            double deltaRow = 0;

            if (e.Key == Avalonia.Input.Key.Left) deltaCol = -step;
            else if (e.Key == Avalonia.Input.Key.Right) deltaCol = step;
            else if (e.Key == Avalonia.Input.Key.Up) deltaRow = -step;
            else if (e.Key == Avalonia.Input.Key.Down) deltaRow = step;

            if (deltaCol != 0 || deltaRow != 0)
            {
                if (deltaCol < 0)
                {
                    double minCol = selectedWidgets.Min(w => w.Col);
                    if (minCol + deltaCol < 0) deltaCol = -minCol;
                }
                if (deltaRow < 0)
                {
                    double minRow = selectedWidgets.Min(w => w.Row);
                    if (minRow + deltaRow < 0) deltaRow = -minRow;
                }

                if (deltaCol != 0 || deltaRow != 0)
                {
                    foreach (var w in selectedWidgets)
                    {
                        w.Col = Math.Max(0, w.Col + deltaCol);
                        w.Row = Math.Max(0, w.Row + deltaRow);
                        w.OriginalConfig.Position.Col = w.Col;
                        w.OriginalConfig.Position.Row = w.Row;

                        var child = FindChildForVm(w);
                        if (child != null)
                        {
                            SetCol(child, w.Col);
                            SetRow(child, w.Row);
                        }
                    }

                    e.Handled = true;
                    InvalidateMeasure();
                    InvalidateArrange();
                    _selectionOverlay?.InvalidateVisual();

                    // Debounce nudge commit to history (400ms)
                    _nudgeDebounceTimer?.Stop();
                    var nudgedWidgets = selectedWidgets.ToList();
                    _nudgeDebounceTimer = new Avalonia.Threading.DispatcherTimer(
                        TimeSpan.FromMilliseconds(400),
                        Avalonia.Threading.DispatcherPriority.Normal,
                        (s, ev) =>
                        {
                            _nudgeDebounceTimer?.Stop();
                            _nudgeDebounceTimer = null;
                            string title = nudgedWidgets.Count > 1 
                                ? $"Смещение стрелками ({nudgedWidgets.Count})" 
                                : $"Смещение стрелками: {nudgedWidgets[0].Title}";
                            dashboardVm?.RecordStep(title, "Move");
                        });
                    _nudgeDebounceTimer.Start();
                    return;
                }
            }
        }

        public void UpdateSmartGuidesAndPosition(double targetCol, double targetRow, int sizeX, int sizeY)
        {
            ActiveSmartGuides.Clear();
            double myLeft = targetCol * CellWidth;
            double myCenter = (targetCol + sizeX / 2.0) * CellWidth;
            double myRight = (targetCol + sizeX) * CellWidth;

            double myTop = targetRow * CellHeight;
            double myMiddle = (targetRow + sizeY / 2.0) * CellHeight;
            double myBottom = (targetRow + sizeY) * CellHeight;

            bool xGuideAdded = false;
            bool yGuideAdded = false;

            foreach (var child in Children)
            {
                if (child.DataContext is WidgetViewModelBase otherVm && 
                    !_dragState.OriginalPositions.ContainsKey(otherVm) &&
                    !(otherVm is PipeWidgetViewModel))
                {
                    double otherLeft = otherVm.Col * CellWidth;
                    double otherCenter = (otherVm.Col + otherVm.SizeX / 2.0) * CellWidth;
                    double otherRight = (otherVm.Col + otherVm.SizeX) * CellWidth;

                    double otherTop = otherVm.Row * CellHeight;
                    double otherMiddle = (otherVm.Row + otherVm.SizeY / 2.0) * CellHeight;
                    double otherBottom = (otherVm.Row + otherVm.SizeY) * CellHeight;

                    // Check X alignments (Left, Center, Right)
                    if (!xGuideAdded)
                    {
                        double? matchX = null;
                        if (Math.Abs(myLeft - otherLeft) < 1.0 || Math.Abs(myLeft - otherRight) < 1.0) matchX = myLeft;
                        else if (Math.Abs(myRight - otherRight) < 1.0 || Math.Abs(myRight - otherLeft) < 1.0) matchX = myRight;
                        else if (Math.Abs(myCenter - otherCenter) < 1.0) matchX = myCenter;

                        if (matchX.HasValue)
                        {
                            double minY = Math.Min(myTop, otherTop) - 20;
                            double maxY = Math.Max(myBottom, otherBottom) + 20;
                            ActiveSmartGuides.Add(new SmartGuideLine
                            {
                                Start = new Point(matchX.Value, Math.Max(0, minY)),
                                End = new Point(matchX.Value, maxY),
                                IsVertical = true
                            });
                            xGuideAdded = true;
                        }
                    }

                    // Check Y alignments (Top, Middle, Bottom)
                    if (!yGuideAdded)
                    {
                        double? matchY = null;
                        if (Math.Abs(myTop - otherTop) < 1.0 || Math.Abs(myTop - otherBottom) < 1.0) matchY = myTop;
                        else if (Math.Abs(myBottom - otherBottom) < 1.0 || Math.Abs(myBottom - otherTop) < 1.0) matchY = myBottom;
                        else if (Math.Abs(myMiddle - otherMiddle) < 1.0) matchY = myMiddle;

                        if (matchY.HasValue)
                        {
                            double minX = Math.Min(myLeft, otherLeft) - 20;
                            double maxX = Math.Max(myRight, otherRight) + 20;
                            ActiveSmartGuides.Add(new SmartGuideLine
                            {
                                Start = new Point(Math.Max(0, minX), matchY.Value),
                                End = new Point(maxX, matchY.Value),
                                IsVertical = false
                            });
                            yGuideAdded = true;
                        }
                    }

                    if (xGuideAdded && yGuideAdded) break;
                }
            }
        }

        private bool IsPointNearSegment(Point p, Point s1, Point s2, double maxDistance)
        {
            return GridMathHelper.IsPointNearSegment(p, s1, s2, maxDistance);
        }

        private void GetSnappedPosition(Control child, Point pointer, out double snappedCol, out double snappedRow, out (PipeWidgetViewModel pipeVm, bool isStart)? connectedPipe)
        {
            connectedPipe = null;
            double deltaX = pointer.X - _dragStartPoint.X;
            double deltaY = pointer.Y - _dragStartPoint.Y;

            double tentativeCol = Math.Max(0, _dragOriginalCol + deltaX / CellWidth);
            double tentativeRow = Math.Max(0, _dragOriginalRow + deltaY / CellHeight);

            var vm = child.DataContext as WidgetViewModelBase;
            bool isSnapCandidate = vm != null && (
                string.Equals(vm.Type, "Valve", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(vm.Type, "Pump", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(vm.Type, "HeatExchanger", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(vm.Type, "Reactor", StringComparison.OrdinalIgnoreCase));

            if (isSnapCandidate && vm != null)
            {
                var (p1Grid, p2Grid) = VisualPortHelper.GetVisualPortsInGrid(child, vm, this);
                double relX1 = p1Grid.X - vm.Col;
                double relY1 = p1Grid.Y - vm.Row;
                double relX2 = p2Grid.X - vm.Col;
                double relY2 = p2Grid.Y - vm.Row;

                var candidatePort1 = new Point(tentativeCol + relX1, tentativeRow + relY1);
                var candidatePort2 = new Point(tentativeCol + relX2, tentativeRow + relY2);

                double bestDist = 25.0; // 25px snap capture radius
                double bestCol = Math.Round(tentativeCol);
                double bestRow = Math.Round(tentativeRow);
                Point? bestSnapTarget = null;
                PipeWidgetViewModel? bestPipe = null;
                bool bestIsStart = false;

                foreach (var otherChild in Children)
                {
                    if (otherChild.DataContext is PipeWidgetViewModel pipeVm)
                    {
                        // Skip pipes that are already connected and moving with this widget
                        if (_dragState.ConnectedPipePoints.Any(c => c.PipeVm == pipeVm)) continue;

                        var pts = pipeVm.GetAbsoluteGridPoints();
                        if (pts.Count < 2) continue;

                        var pipeEndpoints = new[] { (pts[0], true), (pts[pts.Count - 1], false) };
                        foreach (var (pipePt, isStart) in pipeEndpoints)
                        {
                            // Check distance to candidatePort1
                            double dx1 = (candidatePort1.X - pipePt.X) * CellWidth;
                            double dy1 = (candidatePort1.Y - pipePt.Y) * CellHeight;
                            double dist1 = Math.Sqrt(dx1 * dx1 + dy1 * dy1);
                            if (dist1 <= bestDist)
                            {
                                bestDist = dist1;
                                bestCol = pipePt.X - relX1;
                                bestRow = pipePt.Y - relY1;
                                bestSnapTarget = new Point(pipePt.X * CellWidth + CellWidth / 2.0, pipePt.Y * CellHeight + CellHeight / 2.0);
                                bestPipe = pipeVm;
                                bestIsStart = isStart;
                            }

                            // Check distance to candidatePort2
                            double dx2 = (candidatePort2.X - pipePt.X) * CellWidth;
                            double dy2 = (candidatePort2.Y - pipePt.Y) * CellHeight;
                            double dist2 = Math.Sqrt(dx2 * dx2 + dy2 * dy2);
                            if (dist2 <= bestDist)
                            {
                                bestDist = dist2;
                                bestCol = pipePt.X - relX2;
                                bestRow = pipePt.Y - relY2;
                                bestSnapTarget = new Point(pipePt.X * CellWidth + CellWidth / 2.0, pipePt.Y * CellHeight + CellHeight / 2.0);
                                bestPipe = pipeVm;
                                bestIsStart = isStart;
                            }
                        }
                    }
                }

                if (bestSnapTarget.HasValue)
                {
                    snappedCol = bestCol;
                    snappedRow = bestRow;
                    ActiveSnapTarget = bestSnapTarget;
                    _selectionOverlay?.InvalidateVisual();
                    if (bestPipe != null)
                    {
                        connectedPipe = (bestPipe, bestIsStart);
                    }
                    return;
                }
            }

            if (ActiveSnapTarget != null)
            {
                ActiveSnapTarget = null;
                _selectionOverlay?.InvalidateVisual();
            }

            snappedCol = Math.Max(0, Math.Round(tentativeCol));
            snappedRow = Math.Max(0, Math.Round(tentativeRow));
        }

        private void GetSnappedPosition(Control child, Point pointer, out double snappedCol, out double snappedRow)
        {
            GetSnappedPosition(child, pointer, out snappedCol, out snappedRow, out _);
        }
    }
}