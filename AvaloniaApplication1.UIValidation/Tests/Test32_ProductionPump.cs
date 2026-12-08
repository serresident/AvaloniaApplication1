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
    private static void RunTest32(MainViewModel mainVm, IServiceProvider sp)
    {
            // Test 32: Production Pump Vertical Slice (Backward Compat, Feedback Transit, VFD Interlocks & StatusWord)
            Console.WriteLine("[UIValidation] Testing Production Pump Vertical Slice (Test 32)...");
            {
                // 32.1 Backward compatibility: legacy PumpConfig JSON without ControlMode
                var legacyJson = """{"Type":"Pump","Title":"LegacyPump","ActiveColor":"#00FF00","InactiveColor":"#FF0000"}""";
                var legacyCfg = JsonSerializer.Deserialize<PumpConfig>(legacyJson)
                    ?? throw new Exception("Failed to deserialize legacy PumpConfig");
                if (legacyCfg.ControlMode != PumpControlMode.Discrete)
                    throw new Exception($"Expected legacy PumpConfig to default to Discrete, got {legacyCfg.ControlMode}");

                // 32.2 DiscreteWithFeedback transit detection
                using var mockCore = new MockDataCoreService();
                var projCtx = new ProjectContextService();
                var fbPumpCfg = new PumpConfig
                {
                    Title = "P-101",
                    ControlMode = PumpControlMode.DiscreteWithFeedback,
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "CMD_101", DataType = "Bool" },
                    FeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "FB_101", DataType = "Bool" }
                };
                using var fbPumpVm = new PumpWidgetViewModel(fbPumpCfg, mockCore, projCtx);
                mockCore.WriteCommand("plc1", "CMD_101", true);
                mockCore.WriteCommand("plc1", "FB_101", false);
                Dispatcher.UIThread.RunJobs();
                if (fbPumpVm.OperationalState != EquipmentOperationalState.Transit || fbPumpVm.DisplayValue != "STARTING")
                    throw new Exception($"Expected Transit/STARTING when CMD=true FB=false, got {fbPumpVm.OperationalState}/{fbPumpVm.DisplayValue}");

                mockCore.WriteCommand("plc1", "FB_101", true);
                Dispatcher.UIThread.RunJobs();
                if (fbPumpVm.OperationalState != EquipmentOperationalState.Running || !fbPumpVm.IsRunning)
                    throw new Exception($"Expected Running when CMD=true FB=true, got {fbPumpVm.OperationalState}");

                // 32.3 CombinedVfd Mode Interlocks, Setpoint Clamping & StatusWord Bitmask Decoding
                var vfdCfg = new PumpConfig
                {
                    Title = "P-201 VFD",
                    ControlMode = PumpControlMode.CombinedVfd,
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "VFD_CMD", DataType = "Bool" },
                    ModeSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_MODE", DataType = "Bool" },
                    SetpointSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_SP", DataType = "Float" },
                    FrequencyFeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_FQ", DataType = "Float" },
                    CurrentFeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_CUR", DataType = "Float" },
                    StatusWordSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_SW", DataType = "UInt16" },
                    FrequencyUnit = "Hz",
                    MinFrequency = 10.0,
                    MaxFrequency = 50.0,
                    StatusWordMap = new List<StatusBitMapping>
                    {
                        new() { BitIndex = 0, Text = "Готов", Severity = StatusSeverity.Normal },
                        new() { BitIndex = 2, Text = "Авария ПЧ", Severity = StatusSeverity.Fault },
                        new() { BitIndex = 5, Text = "Перегрев", Severity = StatusSeverity.Warning }
                    }
                };
                using var vfdVm = new PumpWidgetViewModel(vfdCfg, mockCore, projCtx);

                // Set Auto mode via string "True" -> Manual commands & setpoint writes must be blocked
                mockCore.PublishTag(new TagData("plc1", "VFD_MODE", "True"));
                Dispatcher.UIThread.RunJobs();
                if (vfdVm.IsManualMode) throw new Exception("Expected Auto mode when VFD_MODE=\"True\"");
                if (vfdVm.SendStartCommand()) throw new Exception("Start command should be blocked in Auto mode");
                if (vfdVm.WriteSetpoint(35.0)) throw new Exception("Setpoint write should be blocked in Auto mode");

                // Switch to Manual mode (false) -> commands allowed & setpoint clamped
                mockCore.PublishTag(new TagData("plc1", "VFD_MODE", false));
                Dispatcher.UIThread.RunJobs();
                if (!vfdVm.IsManualMode) throw new Exception("Expected Manual mode when VFD_MODE=false");
                if (!vfdVm.SendStartCommand()) throw new Exception("Start command should succeed in Manual mode");
                if (!vfdVm.WriteSetpoint(80.0)) throw new Exception("Setpoint write should succeed in Manual mode");
                var writtenSp = Convert.ToDouble(mockCore.GetCurrentValue("plc1", "VFD_SP"));
                if (Math.Abs(writtenSp - 50.0) > 0.01) throw new Exception($"Expected clamped setpoint 50.0, got {writtenSp}");

                // Publish VFD telemetry & StatusWord (bits 0 and 2 and 5 -> 1 + 4 + 32 = 37)
                mockCore.PublishTag(new TagData("plc1", "VFD_FQ", 42.5));
                mockCore.PublishTag(new TagData("plc1", "VFD_CUR", 12.8));
                mockCore.PublishTag(new TagData("plc1", "VFD_SW", (ushort)37));
                Dispatcher.UIThread.RunJobs();

                if (!vfdVm.IsFault || !vfdVm.HasWarning || vfdVm.OperationalState != EquipmentOperationalState.Fault)
                    throw new Exception($"Expected Fault+Warning from StatusWord=37, got Fault={vfdVm.IsFault} Warn={vfdVm.HasWarning} State={vfdVm.OperationalState}");
                if (vfdVm.ActiveStatusBits.Count != 3 || vfdVm.ActiveStatusBits[1].Text != "Авария ПЧ")
                    throw new Exception($"Expected 3 decoded status bits, got {vfdVm.ActiveStatusBits.Count}");

                // 32.4 PumpFaceplateViewModel + View + Keypad operations
                using var faceplateVm = new PumpFaceplateViewModel(vfdVm, () => { });
                var faceplateView = new PumpFaceplateView { DataContext = faceplateVm };
                if (faceplateVm.StatusWordHex != "0x0025")
                    throw new Exception($"Expected StatusWordHex=0x0025, got {faceplateVm.StatusWordHex}");

                faceplateVm.ToggleKeypadCommand.Execute(null);
                if (!faceplateVm.IsKeypadVisible) throw new Exception("Expected IsKeypadVisible=true");
                faceplateVm.KeypadClearCommand.Execute(null);
                faceplateVm.KeypadDigitCommand.Execute("3");
                faceplateVm.KeypadDigitCommand.Execute("7");
                faceplateVm.KeypadDigitCommand.Execute("5");
                faceplateVm.KeypadBackspaceCommand.Execute(null);
                if (faceplateVm.SetpointInputText != "37")
                    throw new Exception($"Expected SetpointInputText=37 after backspace, got {faceplateVm.SetpointInputText}");
                faceplateVm.KeypadConfirmCommand.Execute(null);
                if (faceplateVm.IsKeypadVisible) throw new Exception("Expected IsKeypadVisible=false after confirm");
                var keypadSp = Convert.ToDouble(mockCore.GetCurrentValue("plc1", "VFD_SP"));
                if (Math.Abs(keypadSp - 37.0) > 0.01) throw new Exception($"Expected VFD_SP=37.0 after keypad confirm, got {keypadSp}");

                // 32.5 DataCoreService.ExtractAllTags scans all PumpConfig secondary sources
                var extractHmiCfg = new HmiConfiguration
                {
                    Connections = new List<ConnectionConfig>
                    {
                        new() { Id = "plc_pump", Type = "ModbusTCP", Host = "127.0.0.1", Port = 502 }
                    },
                    Mimic = new DashboardConfig
                    {
                        Widgets = new List<WidgetConfig>
                        {
                            new PumpConfig
                            {
                                Title = "ExtractTestPump",
                                ControlMode = PumpControlMode.CombinedVfd,
                                Source = new DataSourceConfig { ConnId = "plc_pump", Address = "00001", DataType = "Bool" },
                                ModeSource = new DataSourceConfig { ConnId = "plc_pump", Address = "00002", DataType = "Bool" },
                                FeedbackSource = new DataSourceConfig { ConnId = "plc_pump", Address = "10001", DataType = "Bool" },
                                SetpointSource = new DataSourceConfig { ConnId = "plc_pump", Address = "40001", DataType = "Float" },
                                FrequencyFeedbackSource = new DataSourceConfig { ConnId = "plc_pump", Address = "30001", DataType = "Float" },
                                CurrentFeedbackSource = new DataSourceConfig { ConnId = "plc_pump", Address = "30003", DataType = "Float" },
                                StatusWordSource = new DataSourceConfig { ConnId = "plc_pump", Address = "30005", DataType = "UInt16" }
                            }
                        }
                    }
                };
                var capturingFactory = new CapturingDriverFactory();
                using var extractDataCore = new DataCoreService(new InMemoryConfigService(extractHmiCfg), capturingFactory);
                extractDataCore.StartAsync().GetAwaiter().GetResult();
                var extractedAddresses = capturingFactory.CapturedTags.Select(t => t.Address).ToHashSet();
                string[] expectedPumpAddrs = { "00001", "00002", "10001", "40001", "30001", "30003", "30005" };
                foreach (var addr in expectedPumpAddrs)
                {
                    if (!extractedAddresses.Contains(addr))
                        throw new Exception($"DataCoreService.ExtractAllTags missed PumpConfig address '{addr}'");
                }

                // 32.6 WidgetEditorViewModel Pump secondary TagPicker commands
                var mockPumpDialog = new MockTestDialogService();
                var pumpEditorTags = new List<TagDefinition>
                {
                    new() { TagId = "t_fb", Name = "Pump FB", ConnId = "plc_pump", Address = "10001", DataType = "Bool" },
                    new() { TagId = "t_sp", Name = "Pump SP", ConnId = "plc_pump", Address = "40001", DataType = "Float32" },
                    new() { TagId = "t_fq", Name = "Pump FQ", ConnId = "plc_pump", Address = "30001", DataType = "Float32" },
                    new() { TagId = "t_cur", Name = "Pump CUR", ConnId = "plc_pump", Address = "30003", DataType = "Float32" },
                    new() { TagId = "t_sw", Name = "Pump SW", ConnId = "plc_pump", Address = "30005", DataType = "UInt16" }
                };
                var pumpEditCfg = new PumpConfig
                {
                    Type = "Pump",
                    Title = "P-Test",
                    ControlMode = PumpControlMode.CombinedVfd,
                    Source = new DataSourceConfig { ConnId = "plc_pump", Address = "00001", DataType = "Bool" }
                };
                var pumpEditorVm = new WidgetEditorViewModel(
                    pumpEditCfg,
                    new List<ConnectionConfig> { new() { Id = "plc_pump", Type = "ModbusTCP" } },
                    null,
                    pumpEditorTags,
                    mockPumpDialog);

                mockPumpDialog.TagPickerResult = pumpEditorTags[0];
                pumpEditorVm.BrowseFeedbackTagCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (pumpEditorVm.FeedbackAddress != "10001" || mockPumpDialog.LastTagPickerTargetDataType != "Bool")
                    throw new Exception("Pump BrowseFeedbackTagCommand failed");

                mockPumpDialog.TagPickerResult = pumpEditorTags[1];
                pumpEditorVm.BrowsePumpSetpointTagCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (pumpEditorVm.PumpSetpointAddress != "40001")
                    throw new Exception("Pump BrowsePumpSetpointTagCommand failed");

                mockPumpDialog.TagPickerResult = pumpEditorTags[2];
                pumpEditorVm.BrowsePumpFreqFeedbackTagCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (pumpEditorVm.PumpFreqFeedbackAddress != "30001")
                    throw new Exception("Pump BrowsePumpFreqFeedbackTagCommand failed");

                mockPumpDialog.TagPickerResult = pumpEditorTags[3];
                pumpEditorVm.BrowsePumpCurrentFeedbackTagCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (pumpEditorVm.PumpCurrentFeedbackAddress != "30003")
                    throw new Exception("Pump BrowsePumpCurrentFeedbackTagCommand failed");

                mockPumpDialog.TagPickerResult = pumpEditorTags[4];
                pumpEditorVm.BrowsePumpStatusWordTagCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (pumpEditorVm.PumpStatusWordAddress != "30005")
                    throw new Exception("Pump BrowsePumpStatusWordTagCommand failed");

                var savedPumpCfg = pumpEditorVm.ToWidgetConfig() as PumpConfig
                    ?? throw new Exception("ToWidgetConfig did not return PumpConfig");
                if (savedPumpCfg.FeedbackSource?.Address != "10001" ||
                    savedPumpCfg.SetpointSource?.Address != "40001" ||
                    savedPumpCfg.FrequencyFeedbackSource?.Address != "30001" ||
                    savedPumpCfg.CurrentFeedbackSource?.Address != "30003" ||
                    savedPumpCfg.StatusWordSource?.Address != "30005")
                {
                    throw new Exception("Saved PumpConfig did not preserve all browsed secondary tag sources");
                }
            }
    }
}
