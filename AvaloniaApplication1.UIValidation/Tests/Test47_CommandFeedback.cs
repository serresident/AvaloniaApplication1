using Avalonia.Threading;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestCommandFeedback()
    {
        using var core = new MockDataCoreService();
        var context = new ProjectContextService { IsDesignMode = false };
        var config = new CommandButtonConfig { ButtonMode = "Latching", Source = new() { ConnId = "sim", Address = "1" } };
        using var vm = new CommandButtonViewModel(config, core, context);
        foreach (var outcome in new[] { WriteOutcome.Rejected, WriteOutcome.Offline, WriteOutcome.Timeout, WriteOutcome.Accepted })
        {
            core.CheckedWrite = (_, _, _) => Task.FromResult(outcome);
            vm.ExecuteCommandCommand.Execute(null);
            if (vm.IsActive || vm.WriteStatus == "") throw new Exception("Optimistic command state");
            if (outcome == WriteOutcome.Accepted && vm.WriteStatus != "Жду подтверждения")
                throw new Exception("Missing sample cancelled feedback");
        }
        vm.ApplySnapshot(new("sim", true, TagQuality.Good, DateTime.UtcNow));
        if (!vm.IsActive || vm.WriteStatus != "Подтверждено") throw new Exception($"Missing feedback {vm.WriteStatus} {vm.IsActive}");
        vm.ApplySnapshot(new("sim", false, TagQuality.CommFailure, DateTime.UtcNow));
        if (vm.WriteStatus != "Нет связи") throw new Exception("Communication failure not displayed");

        config.ButtonMode = "Momentary";
        using var pulse = new CommandButtonViewModel(config, core, context);
        var writes = new List<bool>();
        core.CheckedWrite = (_, _, value) => { writes.Add((bool)value); return Task.FromResult(WriteOutcome.Accepted); };
        pulse.BeginPress();
        if (!writes.SequenceEqual(new[] { true })) throw new Exception("Pulse did not start");
        pulse.EndPress();
        Dispatcher.UIThread.RunJobs();
        if (!writes.SequenceEqual(new[] { true, false })) throw new Exception("Pulse did not reset");
    }
}
