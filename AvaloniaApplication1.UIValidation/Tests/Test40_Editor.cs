using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.Views.Canvas;
using AvaloniaApplication1.Views.Panels;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static HmiConfiguration TestDashboardGestures(IServiceProvider sp)
    {
        using var core = new MockDataCoreService();
        var context = new ProjectContextService { IsDesignMode = true };
        var factory = new WidgetFactory(core, context, sp.GetRequiredService<IAlarmNotificationService>());
        var config = new HmiConfiguration { SchemaVersion = 2 };
        var scene = config.Dashboard;
        scene.CellSize = 24;
        scene.Widgets.Add(new PumpConfig { Type = "Pump", Title = "P-01",
            Position = new WidgetPosition { Col = 4, Row = 4, SizeX = 4, SizeY = 4 } });
        using var vm = new DashboardViewModel(scene, core, context, config, null, factory);
        var window = new Window { Width = 900, Height = 600, Content = new DashboardView { DataContext = vm } };
        void Layout()
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
            Dispatcher.UIThread.RunJobs();
        }
        void Gesture(bool resize, int dx, int dy)
        {
            var child = window.GetVisualDescendants().OfType<DashboardPanel>().Single().Children.Single();
            var start = child.TranslatePoint(resize ? new Point(child.Bounds.Width - 3, child.Bounds.Height - 3)
                : new Point(36, 36), window)!.Value;
            var end = start + new Vector(dx * 24, dy * 24);
            window.MouseMove(start);
            window.MouseDown(start, MouseButton.Left);
            window.MouseMove(end);
            Layout();
            window.MouseUp(end, MouseButton.Left);
            Layout();
        }
        void Check(int col, int row, int width, int height)
        {
            Layout();
            var w = vm.Widgets.Single();
            if ((w.Col, w.Row, w.SizeX, w.SizeY) != (col, row, width, height))
                throw new Exception($"Gesture expected {col},{row} {width}x{height}, got {w.Col},{w.Row} {w.SizeX}x{w.SizeY}");
        }
        try
        {
            window.Show();
            Check(4,4,4,4);
            Gesture(false, 3, 2);
            Check(7,6,4,4);
            Gesture(true, 2, 1);
            Check(7,6,6,5);
            vm.UndoCommand.Execute(null);
            Check(7,6,4,4);
            vm.UndoCommand.Execute(null);
            Check(4,4,4,4);
            vm.RedoCommand.Execute(null);
            Check(7,6,4,4);
            vm.RedoCommand.Execute(null);
            Check(7,6,6,5);
            return config;
        }
        finally { window.Close(); }
    }

    private static async Task VerifySavedSceneAsync(HmiConfiguration scene)
    {
        var file = Path.Combine(Path.GetTempPath(), $"hmi-scene-{Guid.NewGuid():N}.json");
        try
        {
            await new ConfigurationService().SaveConfigurationAsync(scene, file);
            var loaded = await new ConfigurationService().LoadConfigurationAsync(file);
            if (loaded.Symbols.Single().Parts.Count != 2 || loaded.Mimic.Widgets.OfType<GraphicConfig>().Count() != 7 ||
                loaded.Symbols[0].Parts[0].TagId != "level")
                throw new Exception("Graphic library or tag bindings not preserved.");
            var item = loaded.Dashboard.Widgets.Single();
            if (item is not PumpConfig || item.Id != scene.Dashboard.Widgets.Single().Id ||
                item.Position is not { Col: 7, Row: 6, SizeX: 6, SizeY: 5 })
                throw new Exception("Reopening the scene lost the edited geometry.");
        }
        finally { File.Delete(file); }
    }
}
