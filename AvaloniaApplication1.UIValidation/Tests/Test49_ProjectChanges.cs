using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Windows.Common;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static async Task TestProjectChanges()
    {
        var project = new HmiConfiguration();
        using var core = new MockDataCoreService();
        using var simulation = new MockSimulationService();
        var service = new InMemoryConfigService(project) { CurrentFilePath = "a.json" };
        var dialog = new MockTestDialogService();
        var context = new ProjectContextService();
        using var vm = new MainViewModel(service, core, simulation, context, dialog,
            new WidgetFactory(core, context, new AlarmNotificationService()));
        var original = project.Dashboard.CellSize;
        project.Dashboard.CellSize++;
        if (!vm.CheckChanges() || !vm.ProjectCaption.EndsWith('*')) throw new Exception("No project change marker");
        project.Dashboard.CellSize = original;
        if (vm.CheckChanges()) throw new Exception("Undo left a change marker");
        project.Dashboard.CellSize++;
        async Task Check(SaveDecision decision, bool expected)
        {
            dialog.Decision = decision;
            var task = vm.CanLeaveProjectAsync();
            if (await task != expected)
                throw new Exception($"Unexpected project decision {decision}");
        }
        await Check(SaveDecision.Cancel, false);
        await Check(SaveDecision.SaveAs, false);
        await Check(SaveDecision.Discard, true);
        service.FailWrite = true;
        await Check(SaveDecision.Save, false);
        if (!vm.CheckChanges()) throw new Exception("Lost edits after failed write");
        service.FailWrite = false;
        await Check(SaveDecision.Save, true);
        if (vm.CheckChanges()) throw new Exception("Save marker not reset");
    }
}
