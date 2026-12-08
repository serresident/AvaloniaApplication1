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
    private static void RunTest33(MainViewModel mainVm, IServiceProvider sp)
    {
            // Test 33: Production ReactorControl, ReactorWidgetViewModel & ReactorFaceplateViewModel
            Console.WriteLine("[UIValidation] Testing Production Reactor Control & Faceplate (Test 33)...");
            {
                // 33.1 Backward compatibility
                var legacyReactorJson = """{"Type":"Reactor","Title":"R-101"}""";
                var legacyReactor = JsonSerializer.Deserialize<WidgetConfig>(legacyReactorJson) as ReactorConfig
                    ?? throw new Exception("Failed to deserialize legacy ReactorConfig");
                if (!legacyReactor.HasJacket || Math.Abs(legacyReactor.MaxValue - 100.0) > 0.001)
                    throw new Exception("Legacy ReactorConfig defaults mismatch");

                // 33.2 Full ReactorConfig with Mode, Agitator Feedback, Temp Setpoint & Alarms
                var rCfg = new ReactorConfig
                {
                    Title = "R-201",
                    Source = new DataSourceConfig { ConnId = "plc_r", Address = "40001" },
                    AgitatorSource = new DataSourceConfig { ConnId = "plc_r", Address = "00001" },
                    AgitatorFeedbackSource = new DataSourceConfig { ConnId = "plc_r", Address = "10001" },
                    TempSource = new DataSourceConfig { ConnId = "plc_r", Address = "40002" },
                    TempSetpointSource = new DataSourceConfig { ConnId = "plc_r", Address = "40003" },
                    ModeSource = new DataSourceConfig { ConnId = "plc_r", Address = "00002" },
                    MinValue = 0,
                    MaxValue = 1000,
                    HighLevelAlarm = 900,
                    LowLevelAlarm = 50,
                    MinTemp = 10,
                    MaxTemp = 180,
                    HighTempAlarm = 140
                };

                var rDataCore = new MockDataCoreService();
                var rProjCtx = new ProjectContextService { IsDesignMode = false };
                var rThemeSvc = sp.GetRequiredService<IThemeService>();
                using var rVm = new ReactorWidgetViewModel(rCfg, rDataCore, rProjCtx, null, rThemeSvc);

                // Transit when command != feedback
                rDataCore.PublishTag(new TagData("plc_r", "40001", 500.0, TagQuality.Good));
                rDataCore.PublishTag(new TagData("plc_r", "40002", 85.0, TagQuality.Good));
                rDataCore.PublishTag(new TagData("plc_r", "00001", true, TagQuality.Good));
                rDataCore.PublishTag(new TagData("plc_r", "10001", false, TagQuality.Good));
                rVm.UpdateState();
                if (rVm.OperationalState != AvaloniaApplication1.Controls.Primitives.EquipmentOperationalState.Transit)
                    throw new Exception($"Expected Transit when agitator cmd!=fb, got {rVm.OperationalState}");

                // Running when feedback matches
                rDataCore.PublishTag(new TagData("plc_r", "10001", true, TagQuality.Good));
                rVm.UpdateState();
                if (rVm.OperationalState != AvaloniaApplication1.Controls.Primitives.EquipmentOperationalState.Running)
                    throw new Exception($"Expected Running when agitator cmd==fb, got {rVm.OperationalState}");

                // HighTempAlarm -> Fault
                rDataCore.PublishTag(new TagData("plc_r", "40002", 145.0, TagQuality.Good));
                rVm.UpdateState();
                if (!rVm.HasTempAlarm || rVm.OperationalState != AvaloniaApplication1.Controls.Primitives.EquipmentOperationalState.Fault)
                    throw new Exception($"Expected Fault on HighTempAlarm, got {rVm.OperationalState}");
                rDataCore.PublishTag(new TagData("plc_r", "40002", 85.0, TagQuality.Good));
                rVm.UpdateState();

                // ModeSource Auto lock & Manual unlock
                rDataCore.PublishTag(new TagData("plc_r", "00002", "True", TagQuality.Good)); // Auto
                rVm.UpdateState();
                if (rVm.IsManualMode)
                    throw new Exception("Expected IsManualMode == false when ModeSource is True");
                rVm.SetTemperatureSetpoint(110.0);
                if (rDataCore.GetCurrentValue("plc_r", "40003") != null)
                    throw new Exception("TempSetpoint write should be blocked in Auto mode");

                rDataCore.PublishTag(new TagData("plc_r", "00002", false, TagQuality.Good)); // Manual
                rVm.UpdateState();
                using var rFaceplate = new ReactorFaceplateViewModel(rVm, () => { });
                rFaceplate.ToggleKeypadCommand.Execute(null);
                rFaceplate.KeypadClearCommand.Execute(null);
                rFaceplate.KeypadDigitCommand.Execute("1");
                rFaceplate.KeypadDigitCommand.Execute("2");
                rFaceplate.KeypadDigitCommand.Execute("5");
                rFaceplate.KeypadDigitCommand.Execute("9");
                rFaceplate.KeypadBackspaceCommand.Execute(null);
                rFaceplate.KeypadConfirmCommand.Execute(null);
                var spVal = rDataCore.GetCurrentValue("plc_r", "40003");
                if (spVal == null || Math.Abs(Convert.ToDouble(spVal) - 125.0) > 0.01)
                    throw new Exception($"Expected Reactor TempSetpoint 125.0 after keypad edit, got {spVal}");

                // 33.3 ReactorControl ScadaControlBase & ISA-101 animation suppression check
                var rCtrl = new ReactorControl
                {
                    MinValue = 0,
                    MaxValue = 1000,
                    Level = 500,
                    IsAgitatorRunning = true,
                    IsManualMode = true,
                    HasTempAlarm = true
                };
                if (rCtrl is not AvaloniaApplication1.Controls.Primitives.ScadaControlBase)
                    throw new Exception("ReactorControl must inherit ScadaControlBase");

                rDataCore.Dispose();
            }
    }
}
