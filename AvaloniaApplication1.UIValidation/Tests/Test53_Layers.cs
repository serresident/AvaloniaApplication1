using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestLayers(IServiceProvider provider)
    {
        var project = new HmiConfiguration();
        project.Dashboard.Widgets.Add(new ValueDisplayConfig { Title = "Level" });
        var context = new ProjectContextService { IsDesignMode = true };
        var core = provider.GetRequiredService<IDataCoreService>();
        var factory = new WidgetFactory(core, context, new AlarmNotificationService());
        using var vm = new DashboardViewModel(project.Dashboard, core, context, project, null, factory);
        var item = vm.Widgets.Single();
        vm.SelectObjectCommand.Execute(item);
        vm.LayerName = "Tank";
        vm.MoveToLayerCommand.Execute(null);
        if (!item.IsSelected || vm.Layers.Single().Name != "Tank") throw new Exception("Layer assignment failed");
        vm.ObjectSearch = "missing";
        if (vm.Layers.Length != 0) throw new Exception("Layer filter ignored");
        vm.ObjectSearch = "";
        vm.ToggleLayerLockCommand.Execute(vm.Layers.Single());
        vm.SelectObjectCommand.Execute(item);
        if (item.IsSelected || item.CanSelect) throw new Exception("Locked selection");
        vm.ToggleLayerVisibilityCommand.Execute(vm.Layers.Single());
        if (item.LayerVisible) throw new Exception("Layer still visible");
        vm.Undo();
        if (!vm.Widgets.Single().LayerVisible || vm.Widgets.Single().CanSelect) throw new Exception("Layer undo");
    }
}
