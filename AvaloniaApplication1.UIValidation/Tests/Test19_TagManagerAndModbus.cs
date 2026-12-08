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
    private static void RunTest19(MainViewModel mainVm, IServiceProvider sp)
    {
            // =========================================================================
            // TEST 19: Enterprise TagManager, Modbus Coalescing & Stale Watchdog
            // =========================================================================
            Console.WriteLine("[UIValidation] Testing Enterprise TagManager, Modbus Coalescing & Stale Watchdog (Test 19)...");
            {
                // 19.1 Domain Models
                var now = DateTime.UtcNow;
                var snapshot = new TagSnapshot("test_tag", 42.5f, TagQuality.Good, now, null, false);
                if (snapshot.TagId != "test_tag" || (float)(snapshot.Value!) != 42.5f || snapshot.Quality != TagQuality.Good)
                    throw new Exception("TagSnapshot struct values not preserved.");

                // 19.2 TagManagerService Registration, Updates & Lookup
                var tagManager = new TagManagerService(startWatchdogLoop: false);
                var testDef = new TagDefinition
                {
                    TagId = "tag_plc1_40001",
                    Name = "Давление в ресивере",
                    ConnId = "plc1",
                    Address = "40001",
                    DataType = "Float32",
                    StaleTimeout = TimeSpan.FromMilliseconds(50)
                };
                tagManager.RegisterTag(testDef);

                var retrieved = tagManager.GetTagDefinition("tag_plc1_40001");
                if (retrieved == null || retrieved.Address != "40001")
                    throw new Exception("TagManager failed to retrieve registered tag definition by TagId.");

                var retrievedByAddr = tagManager.FindTagByAddress("plc1", "40001");
                if (retrievedByAddr == null || retrievedByAddr.TagId != "tag_plc1_40001")
                    throw new Exception("TagManager failed to lookup tag definition by connection and address.");

                var initialSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (initialSnap.Quality != TagQuality.Uninitialized)
                    throw new Exception($"Initial snapshot should be Uninitialized, got: {initialSnap.Quality}");

                // 19.3 Telemetry Update
                tagManager.UpdateTagValue("plc1", "40001", 123.4f, TagQuality.Good);
                var goodSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (goodSnap.Quality != TagQuality.Good || Math.Abs((float)goodSnap.Value! - 123.4f) > 0.001)
                    throw new Exception("TagManager failed to update value and quality.");

                // 19.4 Watchdog Stale & Timeout Detection
                Thread.Sleep(60);
                tagManager.CheckStaleTags();
                var staleSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (staleSnap.Quality != TagQuality.Stale)
                    throw new Exception($"Watchdog failed to downgrade unrefreshed tag to Stale. Got: {staleSnap.Quality}");

                Thread.Sleep(60);
                tagManager.CheckStaleTags();
                var timeoutSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (timeoutSnap.Quality != TagQuality.Timeout)
                    throw new Exception($"Watchdog failed to downgrade unrefreshed tag to Timeout. Got: {timeoutSnap.Quality}");

                // 19.5 Manual Override & Safety
                tagManager.ForceOverride("tag_plc1_40001", 999.0f);
                var overrideSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (!overrideSnap.IsOverridden || overrideSnap.Quality != TagQuality.Overridden || Math.Abs((float)overrideSnap.Value! - 999.0f) > 0.001)
                    throw new Exception("ForceOverride failed to apply override flag and value.");

                // Incoming telemetry should not overwrite operator manual override
                tagManager.UpdateTagValue("plc1", "40001", 111.0f, TagQuality.Good);
                var guardedSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (!guardedSnap.IsOverridden || Math.Abs((float)guardedSnap.Value! - 999.0f) > 0.001)
                    throw new Exception("Telemetry erroneously overwrote operator manual override.");

                tagManager.ClearOverride("tag_plc1_40001");
                var clearedSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (clearedSnap.IsOverridden)
                    throw new Exception("ClearOverride failed to remove override flag.");
                if (Math.Abs((float)clearedSnap.Value! - 111.0f) > 0.001 || clearedSnap.Quality != TagQuality.Good)
                    throw new Exception("ClearOverride failed to restore real physical telemetry.");

                // Deadband suppression & emission
                testDef.Deadband = 5.0;
                tagManager.UpdateTagValue("plc1", "40001", 113.0f, TagQuality.Good); // delta = 2.0 < 5.0
                var deadbandSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (Math.Abs((float)deadbandSnap.Value! - 111.0f) > 0.001)
                    throw new Exception("Deadband failed to suppress noise below threshold.");
                tagManager.UpdateTagValue("plc1", "40001", 120.0f, TagQuality.Good); // delta = 9.0 >= 5.0
                var deadbandPassedSnap = tagManager.GetSnapshot("tag_plc1_40001");
                if (Math.Abs((float)deadbandPassedSnap.Value! - 120.0f) > 0.001)
                    throw new Exception("Deadband failed to emit update above threshold.");
                testDef.Deadband = 0.0;

                // Clock jump backwards handling
                tagManager.UpdateTagValue("plc1", "40001", 125.0f, TagQuality.Good);
                tagManager.CheckStaleTags(); // Ensures normalization without crash

                // 19.6 Modbus Bulk Coalescing & PDU Splitting (MaxGap <= 5, <= 120 registers)
                var modbusConfig = new ConnectionConfig
                {
                    Id = "mb_test",
                    Type = "ModbusTCP",
                    Host = "127.0.0.1",
                    Port = 502,
                    PollIntervalMs = 200,
                    ByteOrder = "CDAB"
                };

                // Create tags: 40001, 40003 (Float32, gap 0), 40007 (gap 2), 40020 (gap 11 -> new block)
                var tagsToPoll = new List<DataSourceConfig>
                {
                    new() { ConnId = "mb_test", Address = "40001", DataType = "Float32" },
                    new() { ConnId = "mb_test", Address = "40003", DataType = "Float32" },
                    new() { ConnId = "mb_test", Address = "40007", DataType = "Float32" },
                    new() { ConnId = "mb_test", Address = "40020", DataType = "Float32" }
                };

                var modbusDriver = new AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver(modbusConfig, tagsToPoll);
                if (modbusDriver.CoalescedBlocks.Count != 2)
                    throw new Exception($"Modbus Coalescing expected 2 blocks, got: {modbusDriver.CoalescedBlocks.Count}");

                var firstBlock = modbusDriver.CoalescedBlocks[0];
                if (firstBlock.StartOffset != 0 || firstBlock.Tags.Count != 3)
                    throw new Exception($"First coalesced block has unexpected start {firstBlock.StartOffset} or tags count {firstBlock.Tags.Count}");

                var secondBlock = modbusDriver.CoalescedBlocks[1];
                if (secondBlock.StartOffset != 19 || secondBlock.Tags.Count != 1)
                    throw new Exception($"Second coalesced block has unexpected start {secondBlock.StartOffset} or tags count {secondBlock.Tags.Count}");

                // 19.7 Configuration Migration (Schema v1 -> v2)
                var v1Config = new HmiConfiguration
                {
                    SchemaVersion = 1,
                    Dashboard = new DashboardConfig
                    {
                        Widgets = new List<WidgetConfig>
                        {
                            new ValueDisplayConfig
                            {
                                Title = "Датчик давления",
                                Source = new DataSourceConfig { ConnId = "plc_511", Address = "40001", DataType = "Float32" }
                            },
                            new PilotLightConfig
                            {
                                Title = "Авария насоса",
                                Source = new DataSourceConfig { ConnId = "plc_511", Address = "00001", DataType = "Bool" }
                            }
                        }
                    }
                };

                if (!ConfigMigrationService.NeedsMigration(v1Config))
                    throw new Exception("NeedsMigration returned false for Schema v1 config.");

                var migrated = ConfigMigrationService.Migrate(v1Config);
                if (migrated.SchemaVersion != 2)
                    throw new Exception($"Migration failed: expected SchemaVersion 2, got {migrated.SchemaVersion}");
                if (migrated.Tags.Count != 2)
                    throw new Exception($"Migration failed: expected 2 tags in centralized dictionary, got {migrated.Tags.Count}");
                if (string.IsNullOrEmpty(migrated.Dashboard.Widgets[0].Source.TagId))
                    throw new Exception("Migration failed: widget Source.TagId was not populated.");

                // 19.8 Widget ViewModel Quality Feedback
                var mockCore = new MockDataCoreService();
                var vdConfig = new ValueDisplayConfig
                {
                    Title = "Температура T-101",
                    Format = "{0:F1} °C",
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "40010", TagId = "tag_t101" }
                };
                var vdVm = new ValueDisplayViewModel(vdConfig, mockCore, new ProjectContextService { IsDesignMode = false });

                // Normal state
                vdVm.ApplySnapshot(new TagSnapshot("tag_t101", 75.3f, TagQuality.Good, DateTime.UtcNow));
                if (vdVm.Quality != TagQuality.Good || vdVm.QualityOpacity != 1.0 || vdVm.DisplayValue.Replace(',', '.') != "75.3 °C" || vdVm.QualityGlyph != "")
                    throw new Exception($"Normal state visual feedback failed: {vdVm.DisplayValue}, Opacity={vdVm.QualityOpacity}");

                // Stale state
                vdVm.ApplySnapshot(new TagSnapshot("tag_t101", 75.3f, TagQuality.Stale, DateTime.UtcNow.AddSeconds(-10)));
                if (!vdVm.IsStale || vdVm.QualityOpacity != 0.55 || vdVm.QualityGlyph != "⏳")
                    throw new Exception($"Stale state visual feedback failed: Opacity={vdVm.QualityOpacity}, Glyph={vdVm.QualityGlyph}");

                // CommFailure state
                vdVm.ApplySnapshot(new TagSnapshot("tag_t101", null, TagQuality.CommFailure, DateTime.UtcNow, "Connection timeout"));
                if (!vdVm.HasCommError || vdVm.DisplayValue != "---" || vdVm.QualityOpacity != 0.55 || vdVm.QualityGlyph != "⚠️")
                    throw new Exception($"CommFailure state visual feedback failed: Display={vdVm.DisplayValue}, Opacity={vdVm.QualityOpacity}, Glyph={vdVm.QualityGlyph}");

                // Overridden state
                vdVm.ApplySnapshot(new TagSnapshot("tag_t101", 88.0f, TagQuality.Overridden, DateTime.UtcNow, null, true));
                if (!vdVm.IsOverridden || vdVm.QualityOpacity != 1.0 || vdVm.QualityGlyph != "[M]")
                    throw new Exception($"Overridden state visual feedback failed: Opacity={vdVm.QualityOpacity}, Glyph={vdVm.QualityGlyph}");

                // 19.9 Modbus Address Parsing Edge Cases
                if (!AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver.ParseModbusAddress("10", out var fc1, out var off1) || fc1 != 3 || off1 != 10)
                    throw new Exception("ParseModbusAddress failed for direct offset 10.");
                if (!AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver.ParseModbusAddress("4000", out var fc2, out var off2) || fc2 != 3 || off2 != 4000)
                    throw new Exception("ParseModbusAddress failed for 4-digit address 4000.");
                if (!AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver.ParseModbusAddress("00001", out var fc3, out var off3) || fc3 != 1 || off3 != 1)
                    throw new Exception("ParseModbusAddress failed for 5-digit coil 00001.");
                if (!AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver.ParseModbusAddress("30005", out var fc4, out var off4) || fc4 != 4 || off4 != 30005)
                    throw new Exception("ParseModbusAddress failed for 5-digit input register 30005.");
                if (!AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver.ParseModbusAddress("40012", out var fc5, out var off5) || fc5 != 3 || off5 != 40012)
                    throw new Exception("ParseModbusAddress failed for 5-digit holding register 40012.");

                // 19.10 Safety & Operator Confirmation on Degraded Communication
                var testDialog = new MockTestDialogService { ConfirmResult = false };
                var cmdConfig = new CommandButtonConfig
                {
                    Title = "Пуск R-101",
                    ButtonMode = "Toggle",
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "40001", TagId = "tag_plc1_40001" }
                };
                var cmdVm = new CommandButtonViewModel(cmdConfig, mockCore, new ProjectContextService { IsDesignMode = false }) { DialogService = testDialog };
                cmdVm.ApplySnapshot(new TagSnapshot("tag_plc1_40001", 0, TagQuality.Stale, DateTime.UtcNow.AddMinutes(-5)));

                // Test operator cancel: must NOT force override
                cmdVm.ExecuteCommandCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (!testDialog.ShowConfirmCalled)
                    throw new Exception("CommandButton did not prompt operator confirmation on degraded communications.");
                if (cmdVm.IsOverridden)
                    throw new Exception("CommandButton force-overrode despite operator cancelling confirmation.");

                // Test operator confirm: must force override and set [M]
                testDialog.ConfirmResult = true;
                testDialog.ShowConfirmCalled = false;
                cmdVm.ExecuteCommandCommand.ExecuteAsync(null).GetAwaiter().GetResult();
                if (!testDialog.ShowConfirmCalled || !cmdVm.IsOverridden)
                    throw new Exception("CommandButton failed to execute and set Overridden after operator confirmation.");

                // 19.11 SetValueViewModel Comm Failure Handling
                var svConfig = new SetValueConfig
                {
                    Title = "Уставка давления",
                    Format = "{0:F1}",
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "40001", TagId = "tag_plc1_40001" }
                };
                var svVm = new SetValueViewModel(svConfig, mockCore, new ProjectContextService { IsDesignMode = false });
                svVm.ApplySnapshot(new TagSnapshot("tag_plc1_40001", 50.0f, TagQuality.Good, DateTime.UtcNow));
                if (svVm.DisplayValue.Replace(',', '.') != "50.0")
                    throw new Exception($"SetValueViewModel expected 50.0, got: {svVm.DisplayValue}");
                svVm.ApplySnapshot(new TagSnapshot("tag_plc1_40001", null, TagQuality.CommFailure, DateTime.UtcNow));
                if (svVm.DisplayValue != "---" || svVm.QualityOpacity != 0.55)
                    throw new Exception($"SetValueViewModel failed to display '---' on comm error. Got: {svVm.DisplayValue}");
            }
    }
}
