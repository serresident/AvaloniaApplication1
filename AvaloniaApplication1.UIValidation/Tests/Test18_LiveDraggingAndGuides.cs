using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Reactive.Subjects;
using Avalonia;
using Avalonia.Styling;
using Avalonia.Headless;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Threading;
using Avalonia.Media;
using AvaloniaApplication1;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Views.Canvas;
using AvaloniaApplication1.Views.Panels;
using AvaloniaApplication1.Views.Popups;
using AvaloniaApplication1.Views.Windows.Common;
using AvaloniaApplication1.Views.Windows.Connections;
using AvaloniaApplication1.Views.Windows.Tags;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Services.Piping;
using System.Linq;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Models.History;
using AvaloniaApplication1.Services.History;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Popups;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.ViewModels.Windows.Connections;
using AvaloniaApplication1.ViewModels.Windows.Tags;
using AvaloniaApplication1.Controls.Primitives;
using AvaloniaApplication1.Controls.Indication;
using AvaloniaApplication1.Controls.Actuation;
using AvaloniaApplication1.Controls.Common;
using AvaloniaApplication1.Views.Canvas.Helpers;
using AvaloniaApplication1.Views.Canvas.Overlays;
using Microsoft.Extensions.DependencyInjection;


namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void RunTest18(MainViewModel mainVm, IServiceProvider sp)
    {
            // 18. Test Live Dragging, Smart Alignment Guides, Coordinate Badge and Rubber-banding (Test 18)
            Console.WriteLine("[UIValidation] Testing Live Dragging, Smart Alignment Guides & Coordinate Badge (Test 18)...");
            {
                var livePanel = new DashboardPanel
                {
                    CellWidth = 20,
                    CellHeight = 20,
                    IsDesignMode = true
                };

                var v1Config = new ValveConfig
                {
                    Type = "Valve",
                    Title = "Valve 1",
                    Position = new WidgetPosition { Col = 10, Row = 10, SizeX = 4, SizeY = 4 }
                };
                var v1Vm = new ValveWidgetViewModel(v1Config, new MockDataCoreService(), mainVm.ProjectContext);
                var v1Control = new ContentControl { DataContext = v1Vm };
                DashboardPanel.SetCol(v1Control, 10);
                DashboardPanel.SetRow(v1Control, 10);
                DashboardPanel.SetSizeX(v1Control, 4);
                DashboardPanel.SetSizeY(v1Control, 4);
                livePanel.Children.Add(v1Control);

                var v2Config = new PumpConfig
                {
                    Type = "Pump",
                    Title = "Pump 1",
                    Position = new WidgetPosition { Col = 25, Row = 10, SizeX = 4, SizeY = 4 }
                };
                var v2Vm = new PumpWidgetViewModel(v2Config, new MockDataCoreService(), mainVm.ProjectContext);
                var v2Control = new ContentControl { DataContext = v2Vm };
                DashboardPanel.SetCol(v2Control, 25);
                DashboardPanel.SetRow(v2Control, 10);
                DashboardPanel.SetSizeX(v2Control, 4);
                DashboardPanel.SetSizeY(v2Control, 4);
                livePanel.Children.Add(v2Control);

                // 18.1 Test Smart Alignment Guides: Vertical Alignment
                // Dragging a widget at Col=10 (same Col as v1)
                livePanel.UpdateSmartGuidesAndPosition(10, 30, 4, 4);
                if (livePanel.ActiveSmartGuides.Count == 0)
                    throw new Exception("Smart Guides failed to detect vertical alignment at Col=10.");
                var vGuide = livePanel.ActiveSmartGuides.FirstOrDefault(g => g.IsVertical);
                if (vGuide == null || Math.Abs(vGuide.Start.X - 10 * 20) > 1.0)
                    throw new Exception($"Smart Guide vertical line X ({vGuide?.Start.X}) does not match expected {10 * 20}.");

                // 18.2 Test Smart Alignment Guides: Horizontal Alignment
                // Dragging a widget at Row=10 (same Row as v1 and v2)
                livePanel.UpdateSmartGuidesAndPosition(40, 10, 4, 4);
                if (livePanel.ActiveSmartGuides.Count == 0)
                    throw new Exception("Smart Guides failed to detect horizontal alignment at Row=10.");
                var hGuide = livePanel.ActiveSmartGuides.FirstOrDefault(g => !g.IsVertical);
                if (hGuide == null || Math.Abs(hGuide.Start.Y - 10 * 20) > 1.0)
                    throw new Exception($"Smart Guide horizontal line Y ({hGuide?.Start.Y}) does not match expected {10 * 20}.");

                // 18.3 Test Coordinate Badge
                livePanel.DragCurrentBadge = (12, 18, new Point(240, 360));
                if (!livePanel.DragCurrentBadge.HasValue ||
                    livePanel.DragCurrentBadge.Value.Col != 12 ||
                    livePanel.DragCurrentBadge.Value.Row != 18 ||
                    livePanel.DragCurrentBadge.Value.CursorPos.X != 240)
                {
                    throw new Exception("DragCurrentBadge property failed to store coordinate badge state.");
                }

                // 18.4 Test SelectionOverlay rendering with Smart Guides & Coordinate Badge
                var overlay = new SelectionOverlay(livePanel);
                v1Vm.IsSelected = true;
                // Render via Dispatcher / Layout
                livePanel.Children.Add(overlay);
                livePanel.Measure(new Size(1000, 1000));
                livePanel.Arrange(new Rect(0, 0, 1000, 1000));
                overlay.InvalidateVisual();
                Dispatcher.UIThread.RunJobs();

                // Clear drag state
                livePanel.ActiveSmartGuides.Clear();
                livePanel.DragCurrentBadge = null;
                if (livePanel.ActiveSmartGuides.Count != 0 || livePanel.DragCurrentBadge.HasValue)
                    throw new Exception("ActiveSmartGuides or DragCurrentBadge failed to clear.");

                // 18.5 PointerMoved coalescing: only the newest point is applied on the render pass.
                const System.Reflection.BindingFlags privateInstance =
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                var panelType = typeof(DashboardPanel);
                void SetPanelField(string name, object value) =>
                    panelType.GetField(name, privateInstance)!.SetValue(livePanel, value);

                SetPanelField("_dragChild", v1Control);
                SetPanelField("_dragVm", v1Vm);
                SetPanelField("_dragStartPoint", new Point(200, 200));
                SetPanelField("_dragOriginalCol", 10.0);
                SetPanelField("_dragOriginalRow", 10.0);
                SetPanelField("_isDragging", true);
                var dragState = panelType.GetField("_dragState", privateInstance)!.GetValue(livePanel)!;
                var originalPositions = (Dictionary<WidgetViewModelBase, (double Col, double Row)>)
                    dragState.GetType().GetProperty("OriginalPositions")!.GetValue(dragState)!;
                originalPositions.Clear();
                originalPositions.Add(v1Vm, (10, 10));

                var queuePointerMove = panelType.GetMethod("QueuePointerMove", privateInstance)!;
                queuePointerMove.Invoke(livePanel, new object[] { new Point(240, 200), KeyModifiers.None });
                queuePointerMove.Invoke(livePanel, new object[] { new Point(300, 260), KeyModifiers.None });
                if (livePanel.DragCurrentBadge.HasValue)
                    throw new Exception("Pointer moves were not coalesced before the render pass.");

                Dispatcher.UIThread.RunJobs();
                if (v1Vm.Col != 15 || v1Vm.Row != 13 ||
                    !livePanel.DragCurrentBadge.HasValue || livePanel.DragCurrentBadge.Value.CursorPos != new Point(300, 260))
                {
                    throw new Exception($"Coalesced pointer move did not apply the latest position: Col={v1Vm.Col}, Row={v1Vm.Row}.");
                }

                // The release path flushes pending input synchronously instead of losing the final point.
                queuePointerMove.Invoke(livePanel, new object[] { new Point(320, 280), KeyModifiers.None });
                panelType.GetMethod("FlushPendingPointerMove", privateInstance)!.Invoke(livePanel, null);
                if (v1Vm.Col != 16 || v1Vm.Row != 14)
                    throw new Exception("Pointer release flush did not synchronously apply the final position.");

                // 18.6 Box selection is delegated without changing window-selection semantics.
                SetPanelField("_isDragging", false);
                SetPanelField("_isBoxSelecting", true);
                SetPanelField("_boxSelectStartPoint", new Point(0, 0));
                panelType.GetMethod("ProcessPointerMoved", privateInstance)!
                    .Invoke(livePanel, new object[] { new Point(700, 700), KeyModifiers.None });
                if (!v1Vm.IsSelected || !v2Vm.IsSelected || livePanel.GetSelectedWidgets().Count != 2)
                    throw new Exception("SelectionController failed to select all widgets inside the window rectangle.");

                // 18.7 Pipe vertex controller updates the dragged endpoint without premature normalization.
                var vertexPipeVm = new PipeWidgetViewModel(new PipeConfig
                {
                    Type = "Pipe",
                    Title = "Vertex pipe",
                    Position = new WidgetPosition { Col = 2, Row = 2, SizeX = 5, SizeY = 1 },
                    PipePoints = "0,0;5,0"
                }, new MockDataCoreService(), mainVm.ProjectContext)
                {
                    IsSuppressingNormalization = true
                };
                var vertexPipeControl = new PipeControl { DataContext = vertexPipeVm };
                DashboardPanel.SetCol(vertexPipeControl, 2);
                DashboardPanel.SetRow(vertexPipeControl, 2);
                DashboardPanel.SetSizeX(vertexPipeControl, 5);
                DashboardPanel.SetSizeY(vertexPipeControl, 1);
                livePanel.Children.Add(vertexPipeControl);

                SetPanelField("_isBoxSelecting", false);
                SetPanelField("_draggedPipeControl", vertexPipeControl);
                SetPanelField("_draggedPointIndex", 1);
                panelType.GetMethod("ProcessPointerMoved", privateInstance)!
                    .Invoke(livePanel, new object[] { new Point(150, 110), KeyModifiers.None });
                var draggedPoints = vertexPipeVm.GetAbsoluteGridPoints();
                if (draggedPoints[1] != new Point(7, 5) || vertexPipeVm.PipePoints != "0,0;5,3")
                    throw new Exception($"PipeVertexEditController produced unexpected points: {vertexPipeVm.PipePoints}.");
            }
    }
}
