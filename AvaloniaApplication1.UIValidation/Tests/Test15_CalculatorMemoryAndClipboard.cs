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
    private static void RunTest15(MainViewModel mainVm, IServiceProvider sp)
    {
        // 15. Test Calculator Memory, History Journal, Internal HMI Clipboard & Numpad Integration
        Console.WriteLine("[Validation] Running Test 15: Memory, History Journal, HMI Clipboard & Numpad Integration...");
        var clipboard = new HmiClipboardService();
        var calcWithClipVm = new CalculatorViewModel(clipboard);
        
        // 15.1 Test Memory Operations (MC, MR, M+, M-, MS)
        calcWithClipVm.InputDigitCommand.Execute("5");
        calcWithClipVm.InputDigitCommand.Execute("0");
        calcWithClipVm.MemoryStoreCommand.Execute(null); // M = 50
        if (!calcWithClipVm.HasMemory || Math.Abs(calcWithClipVm.MemoryValue - 50.0) > 0.001)
            throw new Exception("Calculator MemoryStore (MS) failed: HasMemory should be true, MemoryValue should be 50.");

        calcWithClipVm.ClearCommand.Execute(null);
        calcWithClipVm.InputDigitCommand.Execute("2");
        calcWithClipVm.InputDigitCommand.Execute("5");
        calcWithClipVm.MemoryAddCommand.Execute(null); // M = 50 + 25 = 75
        if (Math.Abs(calcWithClipVm.MemoryValue - 75.0) > 0.001)
            throw new Exception($"Calculator MemoryAdd (M+) failed: expected 75, got {calcWithClipVm.MemoryValue}.");

        calcWithClipVm.ClearCommand.Execute(null);
        calcWithClipVm.MemoryRecallCommand.Execute(null); // MR -> 75
        if (calcWithClipVm.Display != "75")
            throw new Exception($"Calculator MemoryRecall (MR) failed: expected display '75', got '{calcWithClipVm.Display}'.");

        calcWithClipVm.MemoryClearCommand.Execute(null); // MC -> 0
        if (calcWithClipVm.HasMemory || Math.Abs(calcWithClipVm.MemoryValue) > 0.001)
            throw new Exception("Calculator MemoryClear (MC) failed: HasMemory should be false.");

        // 15.2 Test History Journal & Toggle
        bool historyOpenReported = false;
        calcWithClipVm.OnToggleHistory = isOpen => historyOpenReported = isOpen;
        calcWithClipVm.ToggleHistoryCommand.Execute(null);
        if (!calcWithClipVm.IsHistoryOpen || !historyOpenReported)
            throw new Exception("Calculator ToggleHistory failed to open or trigger callback.");

        // Perform calculation to populate HistoryLog
        calcWithClipVm.ClearCommand.Execute(null);
        calcWithClipVm.InputDigitCommand.Execute("1");
        calcWithClipVm.InputDigitCommand.Execute("0");
        calcWithClipVm.InputDigitCommand.Execute("0");
        calcWithClipVm.SetOperationCommand.Execute("+");
        calcWithClipVm.InputDigitCommand.Execute("2");
        calcWithClipVm.InputDigitCommand.Execute("5");
        calcWithClipVm.CalculateResultCommand.Execute(null); // 100 + 25 = 125

        if (calcWithClipVm.HistoryLog.Count != 1 || calcWithClipVm.HistoryLog[0].Result != "125")
            throw new Exception("Calculator HistoryLog failed to record calculation (expected 1 entry with Result=125).");

        // 15.3 Test Internal HMI Clipboard (no OS clipboard)
        calcWithClipVm.CopyToClipboardCommand.Execute(null);
        if (!clipboard.HasValue || clipboard.CurrentValue != "125")
            throw new Exception($"HMI Clipboard copy failed: HasValue={clipboard.HasValue}, Value='{clipboard.CurrentValue}'.");

        // 15.4 Test NumpadViewModel Clipboard Insertion
        using var numpadVm = new NumpadViewModel(clipboard);
        if (!numpadVm.HasClipboardValue || numpadVm.ClipboardPreview != "125")
            throw new Exception($"NumpadViewModel failed to detect clipboard value: HasClipboardValue={numpadVm.HasClipboardValue}, Preview='{numpadVm.ClipboardPreview}'.");

        numpadVm.PasteFromClipboardCommand.Execute(null);
        if (numpadVm.InputValue != "125")
            throw new Exception($"NumpadViewModel paste failed: expected '125', got '{numpadVm.InputValue}'.");

        // 15.5 Test Live Clipboard Notification
        clipboard.CurrentValue = "42.8";
        Dispatcher.UIThread.RunJobs();
        if (numpadVm.ClipboardPreview != "42.8")
            throw new Exception($"NumpadViewModel did not update preview on clipboard change: expected '42.8', got '{numpadVm.ClipboardPreview}'.");
        numpadVm.PasteFromClipboardCommand.Execute(null);
        if (numpadVm.InputValue != "42.8")
            throw new Exception($"NumpadViewModel paste second value failed: expected '42.8', got '{numpadVm.InputValue}'.");

        // 15.6 Test Tech Calculations & Separate TechHistoryLog
        calcWithClipVm.TechVolume = 20.0;
        calcWithClipVm.TechDensity = 940.0;
        calcWithClipVm.CalculateTechMassCommand.Execute(null);
        var massEntry = calcWithClipVm.TechHistoryLog[0];
        if (calcWithClipVm.TechHistoryLog.Count != 1 || !massEntry.Result.Contains("18800") || (!massEntry.Result.Contains("18.8") && !massEntry.Result.Contains("18,8")))
            throw new Exception($"CalculateTechMassCommand failed to populate TechHistoryLog correctly: count={calcWithClipVm.TechHistoryLog.Count}, Result='{massEntry.Result}'");

        calcWithClipVm.PressureBar = 5.0;
        calcWithClipVm.CalculatePressureCommand.Execute(null);
        var pressEntry = calcWithClipVm.TechHistoryLog[0];
        if (calcWithClipVm.TechHistoryLog.Count != 2 || (!pressEntry.Expression.Contains("5.00") && !pressEntry.Expression.Contains("5,00")))
            throw new Exception($"CalculatePressureCommand failed to add second entry to TechHistoryLog: count={calcWithClipVm.TechHistoryLog.Count}, Expr='{pressEntry.Expression}'");

        // Test Tech History Toggle callback
        bool techHistoryOpenReported = false;
        calcWithClipVm.SelectedTabIndex = 1;
        calcWithClipVm.OnToggleHistory = isOpen => techHistoryOpenReported = isOpen;
        calcWithClipVm.ToggleTechHistoryCommand.Execute(null);
        if (!calcWithClipVm.IsTechHistoryOpen || !techHistoryOpenReported)
            throw new Exception("ToggleTechHistoryCommand failed to open tech history or notify width resize.");

        // Test Tech History Clear
        calcWithClipVm.ClearTechHistoryCommand.Execute(null);
        if (calcWithClipVm.TechHistoryLog.Count != 0)
            throw new Exception("ClearTechHistoryCommand failed: TechHistoryLog should be empty.");

        // 15.7 Test Calculator Session Persistence (MDI open/close keeps history and memory)
        mainVm.OpenCalculator();
        var openCalcWindow = mainVm.ActiveChildWindows.FirstOrDefault(cw => cw.Content is CalculatorViewModel);
        if (openCalcWindow == null)
            throw new Exception("Failed to open Calculator in MainViewModel.");

        var vmFromWindow = (CalculatorViewModel)openCalcWindow.Content;
        vmFromWindow.InputDigitCommand.Execute("9");
        vmFromWindow.InputDigitCommand.Execute("9");
        vmFromWindow.MemoryStoreCommand.Execute(null); // Save 99 in memory
        vmFromWindow.SetOperationCommand.Execute("+");
        vmFromWindow.InputDigitCommand.Execute("1");
        vmFromWindow.CalculateResultCommand.Execute(null); // 99 + 1 = 100

        int historyCountBeforeClose = vmFromWindow.HistoryLog.Count;

        // Simulate closing the calculator window
        openCalcWindow.CloseCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();
        if (mainVm.ActiveChildWindows.Any(cw => cw.Content is CalculatorViewModel))
            throw new Exception("Calculator window failed to close.");

        // Re-open calculator
        mainVm.OpenCalculator();
        Dispatcher.UIThread.RunJobs();
        var reopenedWindow = mainVm.ActiveChildWindows.FirstOrDefault(cw => cw.Content is CalculatorViewModel);
        if (reopenedWindow == null)
            throw new Exception("Failed to re-open Calculator in MainViewModel.");

        var reopenedVm = (CalculatorViewModel)reopenedWindow.Content;
        if (reopenedVm.HistoryLog.Count != historyCountBeforeClose || !reopenedVm.HasMemory || Math.Abs(reopenedVm.MemoryValue - 99.0) > 0.001)
            throw new Exception("Calculator state (history log or memory) was lost after closing and re-opening the window!");

        reopenedWindow.CloseCommand.Execute(null);

    }
}
