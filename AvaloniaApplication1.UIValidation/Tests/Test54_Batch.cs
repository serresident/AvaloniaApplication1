using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestBatch(IServiceProvider provider)
    {
        var project = new HmiConfiguration();
        project.Dashboard.Widgets.Add(new ValueDisplayConfig { Title = "Level" });
        project.Dashboard.Widgets.Add(new ValueDisplayConfig { Title = "Second", FontSize = 12, Source = new() { Address = "23" } });
        var context = new ProjectContextService { IsDesignMode = true };
        var core = provider.GetRequiredService<IDataCoreService>();
        var factory = new WidgetFactory(core, context, new AlarmNotificationService());
        using var vm = new DashboardViewModel(project.Dashboard, core, context, project, null, factory);
        var studio = vm.Studio;
        vm.Widgets[1].IsSelected = true;
        studio.CopyStyleCommand.Execute(null);
        vm.Widgets[0].IsSelected = true;
        studio.Inspect();
        var font = studio.Fields.Single(f => f.Label == "Шрифт");
        if (font.Placeholder != "Разные") throw new Exception("Expected mixed values");
        font.Value = "21";
        studio.Apply();
        if (vm.Widgets.Any(w => w.OriginalConfig.FontSize != 21)) throw new Exception("Batch font not applied");
        vm.Undo();
        if (vm.Widgets[0].OriginalConfig.FontSize != 0 || vm.Widgets[1].OriginalConfig.FontSize != 12)
            throw new Exception("Group undo failed");
        vm.Widgets[0].IsSelected = true;
        vm.Widgets[1].IsSelected = true;
        studio.PasteStyleCommand.Execute(null);
        if (vm.Widgets[0].OriginalConfig.FontSize != 12 || vm.Widgets[1].Source?.Address != "23" ||
            vm.Widgets[0].Title != "Level") throw new Exception("Style changed source or title");
        var proposal = GraphicProposal.Prepare(vm.CreateSnapshot(),[vm.Widgets[0].Id],
            """{"moves":[{"index":0,"col":7,"row":4}],"parts":[{"kind":"Rectangle","x":0,"y":0,"width":1,"height":1,"fill":"#223344"}]}""");
        if (vm.Widgets.Count!=2 || vm.Widgets[0].Col!=0) throw new Exception("Preview mutated project");
        vm.RestoreSnapshot(proposal.Draft);
        vm.RecordStep("AI","Add");
        if (vm.Widgets.Count!=3 || vm.Widgets[0].Col!=7) throw new Exception("Apply proposal");
        vm.Undo();
        if (vm.Widgets.Count!=2 || vm.Widgets[0].Col!=0) throw new Exception("Undo proposal");
        try
        {
            GraphicProposal.Prepare(vm.CreateSnapshot(),[], """{"moves":[],"parts":[],"write":1}""");
            throw new Exception("Accepted unknown operation");
        }
        catch (System.Text.Json.JsonException) { }
        try
        {
            GraphicProposal.Prepare(vm.CreateSnapshot(),[vm.Widgets[0].Id], """{"moves":[{"index":0}],"parts":[]}""");
            throw new Exception("Accepted incomplete movement");
        }
        catch (System.Text.Json.JsonException) { }
    }
}
