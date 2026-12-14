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
    private static void RunTest08(MainViewModel mainVm, IServiceProvider sp)
    {
        // 8. Test ContainerButtonConfig and Container synchronization
        var containerWithGrid = new ContainerButtonConfig
        {
            Type = "ContainerButton",
            Title = "Nested Window",
            CellSize = 20,
            ZoomScale = 1.5,
            Children = new List<WidgetConfig>()
        };
        var childWindowService = sp.GetRequiredService<IChildWindowService>();
        var containerBtnVm = new ContainerButtonViewModel(containerWithGrid, new MockDataCoreService(), mainVm.ProjectContext)
        {
            ChildWindowService = childWindowService
        };
        containerBtnVm.OpenContainerCommand.Execute(null);
        if (mainVm.ActiveChildWindows.Count == 0)
            throw new Exception("Failed to open child window for ContainerButtonViewModel.");

        var openWindow = mainVm.ActiveChildWindows.Last();
        if (openWindow.Content is DashboardViewModel nestedDashboardVm)
        {
            if (nestedDashboardVm.CellWidth != 20 || Math.Abs(nestedDashboardVm.ZoomScale - 1.5) > 0.001)
                throw new Exception("Nested DashboardViewModel did not inherit CellSize/ZoomScale from ContainerButtonConfig.");

            nestedDashboardVm.UpdateGridAndScale(10, 0.75);
            if (containerWithGrid.CellSize != 10 || Math.Abs(containerWithGrid.ZoomScale - 0.75) > 0.001)
                throw new Exception("ContainerButtonConfig was not synchronized when nested DashboardViewModel grid/scale changed.");
        }
        else
        {
            throw new Exception("Child window content is not DashboardViewModel.");
        }
        openWindow.CloseCommand.Execute(null);

    }
}
