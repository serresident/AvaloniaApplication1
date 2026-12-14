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
    private static void RunTest09(MainViewModel mainVm, IServiceProvider sp)
    {
        var widgetFactory = sp.GetRequiredService<IWidgetFactory>();

        // 9. Test Widget Deletion without view switching (Bugfix validation)
        var testDashboardConfig = new DashboardConfig();
        var testDashboardVm = new DashboardViewModel(testDashboardConfig, new MockDataCoreService(), mainVm.ProjectContext, new HmiConfiguration(), null, widgetFactory);
        
        var testView = new DashboardView { DataContext = testDashboardVm };
        var testWindow = new Window { Content = testView, Width = 800, Height = 600 };
        testWindow.Show();
        Dispatcher.UIThread.RunJobs();

        var testPanel = testView.FindDescendantOfType<DashboardPanel>();
        if (testPanel == null)
            throw new Exception("DashboardPanel was not found in DashboardView visual tree.");

        if (testPanel.Children.Count != 0)
            throw new Exception($"DashboardPanel.Children should be empty initially, but was {testPanel.Children.Count}.");

        // Add 3 widgets
        testDashboardVm.AddQuickWidgetAt("Valve", 2, 2);
        testDashboardVm.AddQuickWidgetAt("Pump", 6, 6);
        testDashboardVm.AddQuickWidgetAt("Tank", 10, 10);
        Dispatcher.UIThread.RunJobs();

        if (testDashboardVm.Widgets.Count != 3)
            throw new Exception("Widgets count should be 3.");
        if (testPanel.Children.Count != 3)
            throw new Exception($"DashboardPanel.Children.Count ({testPanel.Children.Count}) does not match Widgets.Count (3).");

        // Delete the middle widget (index 1: Pump)
        var pumpWidget = testDashboardVm.Widgets[1];
        testDashboardVm.RemoveWidgetCommand.Execute(pumpWidget);
        Dispatcher.UIThread.RunJobs();

        if (testDashboardVm.Widgets.Count != 2)
            throw new Exception("Widgets count should be 2 after removing middle widget.");
        if (testPanel.Children.Count != 2)
            throw new Exception($"DashboardPanel.Children.Count ({testPanel.Children.Count}) did not immediately update to 2!");

        // Delete first widget (index 0: Valve)
        var valveWidget = testDashboardVm.Widgets[0];
        testDashboardVm.RemoveWidgetCommand.Execute(valveWidget);
        Dispatcher.UIThread.RunJobs();

        if (testDashboardVm.Widgets.Count != 1)
            throw new Exception("Widgets count should be 1 after removing first widget.");
        if (testPanel.Children.Count != 1)
            throw new Exception($"DashboardPanel.Children.Count ({testPanel.Children.Count}) did not immediately update to 1!");

        // Delete last remaining widget (Tank)
        var tankWidget = testDashboardVm.Widgets[0];
        testDashboardVm.RemoveWidgetCommand.Execute(tankWidget);
        Dispatcher.UIThread.RunJobs();

        if (testDashboardVm.Widgets.Count != 0)
            throw new Exception("Widgets count should be 0.");
        if (testPanel.Children.Count != 0)
            throw new Exception($"DashboardPanel.Children.Count ({testPanel.Children.Count}) should be 0, phantom widgets detected!");


        testWindow.Close();
        Dispatcher.UIThread.RunJobs();
    }
}
