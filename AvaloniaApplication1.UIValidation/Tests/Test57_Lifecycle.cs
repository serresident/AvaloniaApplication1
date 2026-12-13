using System.Text.Json;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void RunLifecycleScreen(IServiceProvider provider,HmiConfiguration project)
    {
        var context=new ProjectContextService { IsDesignMode=true };
        var core=provider.GetRequiredService<IDataCoreService>();
        var factory=new WidgetFactory(core,context,new AlarmNotificationService());
        using var vm=new DashboardViewModel(project.Dashboard,core,context,project,null,factory);
        vm.AddWidgetFromConfig(new GraphicConfig { Title="Acceptance",Parts={new GraphicPart { Kind=GraphicKind.Ellipse }} });
        if (ProjectCheck.Run(project).Any(i=>i.Error)) throw new Exception("Preflight rejected template");
        context.IsDesignMode=false;
        if (vm.Widgets.Count!=3 || vm.Widgets.Last().Title!="Acceptance") throw new Exception("Runtime lost object");
    }

    private static async Task FinishLifecycleAsync(HmiConfiguration project)
    {
        var dir=Directory.CreateTempSubdirectory("hmi-acceptance-");
        try
        {
            var file=Path.Combine(dir.FullName,"project.json");
            var store=new ConfigurationService();
            await store.SaveConfigurationAsync(project,file);
            var saved=await store.LoadConfigurationAsync(file);
            if (saved.Dashboard.Widgets.Count!=3) throw new Exception("Save omitted object");
            saved.Project.Name="Recovered";
            var recovery=new ProjectRecovery(dir.FullName);
            await recovery.StoreAsync(file,JsonSerializer.SerializeToUtf8Bytes(saved));
            var draft=await recovery.ReadAsync(file) ?? throw new Exception("Missing draft");
            if ((await store.LoadConfigurationAsync(file)).Project.Name=="Recovered") throw new Exception("Draft replaced original");
            var copy=Path.Combine(dir.FullName,"copy.json");
            await ProjectCatalog.CreateAsync(copy,draft);
            var reopened=await new ConfigurationService().LoadConfigurationAsync(copy);
            if (reopened.Project.Name!="Recovered" || reopened.Dashboard.Widgets.Last() is not GraphicConfig { Parts.Count:1 })
                throw new Exception("Recovery lost graphic");
            Console.WriteLine("[Acceptance] Template, edit, preflight, runtime context, save, recovery, reopen passed.");
        }
        finally { dir.Delete(true); }
    }
}
