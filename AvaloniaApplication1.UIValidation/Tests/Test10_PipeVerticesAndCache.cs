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
    private static void RunTest10(MainViewModel mainVm, IServiceProvider sp)
    {
        var testDashboardVm = new DashboardViewModel(
            new DashboardConfig(),
            new MockDataCoreService(),
            mainVm.ProjectContext,
            new HmiConfiguration(),
            null,
            sp.GetRequiredService<IWidgetFactory>());
        var testView = new DashboardView { DataContext = testDashboardVm };
        var testWindow = new Window { Content = testView, Width = 800, Height = 600 };
        testWindow.Show();
        Dispatcher.UIThread.RunJobs();
        var testPanel = testView.FindDescendantOfType<DashboardPanel>()
            ?? throw new Exception("DashboardPanel was not found in DashboardView visual tree.");

        // 10. Test Pipe Vertex Modification & Dynamic Frame/Container Synchronization
        Console.WriteLine("[Validation] Running Test 10: Pipe Vertex Modification & Container Synchronization...");
        var pipeConfig = new PipeConfig
        {
            Type = "Pipe",
            Title = "Test Pipe",
            Position = new WidgetPosition { Col = 10, Row = 10, SizeX = 10, SizeY = 1 },
            PipePoints = "0,0; 10,0"
        };
        var pipeVm = new PipeWidgetViewModel(pipeConfig, new MockDataCoreService(), mainVm.ProjectContext);
        testDashboardVm.Widgets.Add(pipeVm);
        Dispatcher.UIThread.RunJobs();

        var pipeChild = testPanel.FindChildForVm(pipeVm);
        if (pipeChild == null)
            throw new Exception("Test pipe child container was not found in DashboardPanel.");

        if (DashboardPanel.GetCol(pipeChild) != 10 || DashboardPanel.GetRow(pipeChild) != 10)
            throw new Exception($"Initial pipe attached properties Col={DashboardPanel.GetCol(pipeChild)}, Row={DashboardPanel.GetRow(pipeChild)} did not match VM 10, 10.");

        // Simulate adding a vertex above and to the left (relative -3, -2) which triggers normalization
        // This shifts newCol to 10 - 3 = 7, and newRow to 10 - 2 = 8
        pipeVm.PipePoints = "-3,-2; 0,0; 10,0";
        Dispatcher.UIThread.RunJobs();

        // Check that VM normalized coordinates: newCol = 7, newRow = 8
        if (pipeVm.Col != 7 || pipeVm.Row != 8)
            throw new Exception($"PipeViewModel Col={pipeVm.Col}, Row={pipeVm.Row} should have normalized to 7, 8.");

        // Check that DashboardPanel child container immediately synchronized without switching views!
        if (DashboardPanel.GetCol(pipeChild) != 7 || DashboardPanel.GetRow(pipeChild) != 8)
            throw new Exception($"DashboardPanel child container Col={DashboardPanel.GetCol(pipeChild)}, Row={DashboardPanel.GetRow(pipeChild)} was not synchronized to 7, 8!");

        // Check that relative points inside PipePoints start from 0
        var absPoints = pipeVm.GetAbsoluteGridPoints();
        if (absPoints[0].X != 7 || absPoints[0].Y != 8)
            throw new Exception($"Absolute points after normalization do not match: {absPoints[0]} vs (7, 8)");
        if (absPoints[1].X != 10 || absPoints[1].Y != 10)
            throw new Exception($"Original point (10,10) shifted: now at {absPoints[1]}");

        // Cached points must be isolated from caller mutations and invalidated by position changes.
        absPoints[0] = new Point(-100, -100);
        var cachedPoints = pipeVm.GetAbsoluteGridPoints();
        if (ReferenceEquals(absPoints, cachedPoints) || cachedPoints[0].X != 7 || cachedPoints[0].Y != 8)
            throw new Exception("Pipe point cache must return an independent, stable snapshot.");
        pipeVm.Col = 8;
        pipeVm.Row = 9;
        var movedCachedPoints = pipeVm.GetAbsoluteGridPoints();
        if (movedCachedPoints[0].X != 8 || movedCachedPoints[0].Y != 9)
            throw new Exception("Pipe point cache was not invalidated after Col/Row changed.");
        pipeVm.Col = 7;
        pipeVm.Row = 8;

        var parsedPipePoints = PipePointsSerializer.Parse("1.25,-2; 3,4 5.5,6");
        string formattedPipePoints = PipePointsSerializer.Format(parsedPipePoints, -1, -2);
        if (parsedPipePoints.Count != 3 || formattedPipePoints != "0.25,-4;2,2;4.5,4")
            throw new Exception($"PipePointsSerializer round-trip failed: {formattedPipePoints}");

        // Clean up
        testDashboardVm.Widgets.Remove(pipeVm);
        testWindow.Close();
        Dispatcher.UIThread.RunJobs();

    }
}
