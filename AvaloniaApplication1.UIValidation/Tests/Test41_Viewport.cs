using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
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
    private static void TestViewport(IServiceProvider sp)
    {
        using var core = new MockDataCoreService();
        var context = new ProjectContextService { IsDesignMode = false };
        var factory = new WidgetFactory(core, context, sp.GetRequiredService<IAlarmNotificationService>());
        var config = new HmiConfiguration();
        var scene = config.Dashboard;
        scene.CellSize = 24;
        for (int i = 0; i < 150; i++)
            scene.Widgets.Add(new PumpConfig { Type = "Pump", Position = new WidgetPosition
                { Col = i * 4, Row = 2, SizeX = 3, SizeY = 3 } });
        scene.Widgets.Add(new PipeConfig { Type = "Pipe", PipePoints = "0,0;596,0",
            Position = new WidgetPosition { Row = 7, SizeX = 597, SizeY = 1 } });
        using var vm = new DashboardViewModel(scene, core, context, config, null, factory);
        var window = new Window { Width = 800, Height = 500, Content = new DashboardView { DataContext = vm } };
        void Layout()
        {
            for (int i = 0; i < 3; i++)
            {
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
            }
        }
        try
        {
            window.Show();
            Layout();
            var host = window.GetVisualDescendants().OfType<SceneItemsControl>().Single();
            var scroll = window.GetVisualDescendants().OfType<ScrollViewer>().First(v => v.Name == "DashboardScrollViewer");
            var panel = host.GetVisualDescendants().OfType<DashboardPanel>().Single();
            void CheckViewport(int pump)
            {
                if (host.ItemCount >= 30 || !host.Items.Contains(vm.Widgets[pump]) ||
                    !host.Items.Contains(vm.Widgets.Last()) || vm.Widgets.Count != 151)
                    throw new Exception($"Viewport at {scroll.Offset} realized {host.ItemCount} items, expected pump {pump} and pipe.");
            }
            CheckViewport(0);
            scroll.Offset = new Vector(9600, 0);
            Layout();
            CheckViewport(101);
            Console.WriteLine($"[Viewport] {host.ItemCount}/{vm.Widgets.Count} realized after scrolling.");
            context.IsDesignMode = true;
            Layout();
            if (host.ItemCount != 151) throw new Exception("Design mode omitted widgets.");
            void Compare()
            {
                for (int i = 0; i < 600; i += 13)
                {
                    var box = new Rect(i * 24, 36, 380, 90);
                    var actual = host.Query(box).OfType<PumpWidgetViewModel>();
                    var expected = vm.Widgets.OfType<PumpWidgetViewModel>().Where(x => panel.GetWidgetBounds(x).Intersects(box));
                    if (!actual.SequenceEqual(expected)) throw new Exception($"Index mismatch at {box}.");
                }
            }
            Compare();
            vm.Widgets.First().Col = 30;
            Compare();
            vm.RemoveWidgetCommand.Execute(vm.Widgets[2]);
            Compare();
        }
        finally { window.Close(); }
    }
}
