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
    private static void RunTest07(MainViewModel mainVm, IServiceProvider sp)
    {
        var dConfig = new DashboardConfig();
        var dVm = new DashboardViewModel(
            dConfig,
            new MockDataCoreService(),
            mainVm.ProjectContext,
            new HmiConfiguration(),
            null,
            sp.GetRequiredService<IWidgetFactory>());

        // 7. Test DashboardViewModel.UpdateGridAndScale & AddQuickWidgetAt
        double reportedCellSize = 0;
        double reportedZoom = 0;
        dVm.OnGridOrScaleChanged += (cs, zs) =>
        {
            reportedCellSize = cs;
            reportedZoom = zs;
        };
        dVm.UpdateGridAndScale(80, 1.25);
        if (dVm.CellWidth != 80 || dVm.CellHeight != 80 || Math.Abs(dVm.ZoomScale - 1.25) > 0.001 ||
            dConfig.CellSize != 80 || Math.Abs(dConfig.ZoomScale - 1.25) > 0.001 ||
            reportedCellSize != 80 || Math.Abs(reportedZoom - 1.25) > 0.001)
        {
            throw new Exception("DashboardViewModel.UpdateGridAndScale failed to update properties or fire event.");
        }

        dVm.AddQuickWidgetAt("Valve", 12, 18);
        var addedValve = dVm.Widgets.LastOrDefault();
        if (addedValve == null || addedValve.Col != 12 || addedValve.Row != 18 || addedValve.Type != "Valve")
            throw new Exception("DashboardViewModel.AddQuickWidgetAt failed to create Valve at (12, 18).");

        dVm.AddQuickWidgetAt("Pump", 25, 30);
        var addedPump = dVm.Widgets.LastOrDefault();
        if (addedPump == null || addedPump.Col != 25 || addedPump.Row != 30 || addedPump.Type != "Pump")
            throw new Exception("DashboardViewModel.AddQuickWidgetAt failed to create Pump at (25, 30).");

    }
}
