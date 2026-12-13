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
    private static void RunTest20(MainViewModel mainVm, IServiceProvider sp)
    {
            // =========================================================================
            // TEST 20: Industrial Tag Manager UI, CRUD, Live Telemetry, Scaling, Override & CSV/JSON
            // =========================================================================
            Console.WriteLine("[UIValidation] Testing Industrial Tag Manager UI, CRUD, Scaling & Import/Export (Test 20)...");
            {
                var graph = new HmiConfiguration();
                var symbol = new GraphicConfig { Parts = { new GraphicPart { TagId="A" } } };
                var trend = new RealTimeTrendConfig { Pens = { new TrendPenConfig { Source = new() { TagId="A", Address="old" } } } };
                graph.Mimic.Widgets.Add(new ContainerButtonConfig { Children = { trend, symbol } });
                var index = new TagReferences(graph);
                var revert = TagReferences.Replace(index.Find("A"),new TagDefinition { TagId="B", Address="new" });
                if (index.Find("B").Length != 2 || trend.Pens.Last().Source.Address!="new") throw new Exception("Tag replacement");
                revert();
                if (index.Find("A").Length != 2 || trend.Pens.Last().Source.Address!="old") throw new Exception("Tag undo");
                var slider = new SliderConfig { MinValue=8, MaxValue=1 };
                graph.Dashboard.Widgets.Add(slider);
                if (!ProjectCheck.Run(graph).Any(i => i.Error && i.Widget==slider.Id)) throw new Exception("Range");
                slider.MaxValue=12;
                if (ProjectCheck.Run(graph).Any(i => i.Widget==slider.Id)) throw new Exception("Stale issue");
                var projectCopy = ProjectCatalog.Template("A",true);
                projectCopy.Dashboard.Widgets.Clear();
                if (ProjectCatalog.Template("B",true).Dashboard.Widgets.Count!=2) throw new Exception("Template shared");
                var packed = ProjectPackage.Pack(graph);
                using (var input = new MemoryStream(packed))
                    if (ProjectPackage.Unpack(input).Mimic.Widgets.Count!=1) throw new Exception("Package");
                try
                {
                    using var corrupt = new MemoryStream(packed[..^20]);
                    ProjectPackage.Unpack(corrupt);
                    throw new Exception("Accepted truncated archive");
                }
                catch (InvalidDataException) { }
                var roleFolder = Directory.CreateTempSubdirectory("hmi-roles");
                var policy = Path.Combine(roleFolder.FullName,"users.json");
                var audit = Path.Combine(roleFolder.FullName,"audit.jsonl");
                File.WriteAllText(policy, """{"engineer":{"Role":"Engineer","Write":true}}""");
                var engineer = new UserSession("engineer",policy,audit);
                var visitor = new UserSession("visitor",policy,audit);
                if (!engineer.Allows(UserRole.Engineer) || engineer.Allows(UserRole.Administrator) ||
                    visitor.Allows(UserRole.Engineer) || visitor.Rights.Write || visitor.Rights.Mimic ||
                    visitor.Recent().Length!=2) throw new Exception("Role policy");
                File.Delete(policy);
                File.Delete(audit);
                roleFolder.Delete();
                slider.Title="private-test";
                slider.Source.Address="private-test";
                if (ModelClient.Context([slider],ProjectCheck.Run(graph)).Contains("private-test")) throw new Exception("AI context");
                ModelClient.ValidateEndpoint("http://127.0.0.1:11434/v1/chat/completions");
                try { ModelClient.ValidateEndpoint("http://example.org"); throw new Exception("Remote HTTP"); }
                catch (ArgumentException) { }
                // 20.1 TagDefinition Scaling Y = A * X + B
                var scaledDef = new TagDefinition
                {
                    TagId = "tag_scale_test",
                    Name = "Давление пара",
                    ConnId = "plc1",
                    Address = "40050",
                    DataType = "Float32",
                    Unit = "бар",
                    ScaleA = 0.1,
                    ScaleB = 5.0,
                    Deadband = 0.05
                };
                if (!scaledDef.ScalingDisplay.Contains("0.1") || !scaledDef.ScalingDisplay.Contains("5"))
                    throw new Exception($"TagDefinition.ScalingDisplay expected '0.1*X + 5', got '{scaledDef.ScalingDisplay}'");

                var tMgr = new TagManagerService(startWatchdogLoop: false);
                tMgr.RegisterTag(scaledDef);
                tMgr.UpdateTagValue("tag_scale_test", 100.0f, TagQuality.Good);
                var snap = tMgr.GetSnapshot("tag_scale_test");
                if (Math.Abs((double)snap.Value! - 15.0) > 0.001)
                    throw new Exception($"Scaling Y = A * X + B failed: expected 15.0, got {snap.Value}");

                // 20.2 TagManagerService RemoveTag & UpdateTag
                scaledDef.Name = "Давление пара (Обновлено)";
                tMgr.UpdateTag(scaledDef);
                if (tMgr.GetTagDefinition("tag_scale_test")?.Name != "Давление пара (Обновлено)")
                    throw new Exception("TagManagerService.UpdateTag failed to update name.");

                bool removed = tMgr.RemoveTag("tag_scale_test");
                if (!removed || tMgr.GetTagDefinition("tag_scale_test") != null)
                    throw new Exception("TagManagerService.RemoveTag failed to delete tag.");

                // 20.3 TagItemViewModel Presentation & Quality Glyphs
                var itemDef = new TagDefinition
                {
                    TagId = "tag_ui_row",
                    Name = "Температура T-200",
                    ConnId = "modbus_main",
                    Address = "40010",
                    DataType = "Float32",
                    Unit = "°C"
                };
                var rowVm = new TagItemViewModel(itemDef);
                if (rowVm.Quality != TagQuality.Uninitialized || rowVm.LiveValue != "---")
                    throw new Exception("TagItemViewModel initial state should be Uninitialized and '---'.");

                // Good state
                rowVm.ApplySnapshot(new TagSnapshot("tag_ui_row", 78.4f, TagQuality.Good, DateTime.UtcNow));
                if (rowVm.Quality != TagQuality.Good || !rowVm.LiveValue.Contains("78.4") || rowVm.QualityGlyph != "✓")
                    throw new Exception($"TagItemViewModel Good state failed: Value='{rowVm.LiveValue}', Glyph='{rowVm.QualityGlyph}'");

                // Stale state
                rowVm.ApplySnapshot(new TagSnapshot("tag_ui_row", 78.4f, TagQuality.Stale, DateTime.UtcNow.AddMinutes(-1)));
                if (rowVm.Quality != TagQuality.Stale || rowVm.QualityGlyph != "⏳")
                    throw new Exception($"TagItemViewModel Stale state failed: Glyph='{rowVm.QualityGlyph}'");

                // Overridden state
                rowVm.ApplySnapshot(new TagSnapshot("tag_ui_row", 99.0f, TagQuality.Overridden, DateTime.UtcNow, null, true));
                if (!rowVm.IsOverridden || rowVm.QualityGlyph != "⚡" || !rowVm.QualityText.Contains("Overridden"))
                    throw new Exception($"TagItemViewModel Overridden state failed: IsOverridden={rowVm.IsOverridden}, Glyph='{rowVm.QualityGlyph}'");

                // 20.4 TagManagerViewModel CRUD, Search & Filtering
                var tmConfig = new HmiConfiguration
                {
                    Connections = new List<ConnectionConfig>
                    {
                        new() { Id = "plc_511", Type = "ModbusTCP" },
                        new() { Id = "wb_mqtt", Type = "MQTT" }
                    },
                    Tags = new List<TagDefinition>
                    {
                        new() { TagId = "tag_t1", Name = "Температура R-101", ConnId = "plc_511", Address = "40001", DataType = "Float32", Unit = "°C" },
                        new() { TagId = "tag_p1", Name = "Давление в линии", ConnId = "plc_511", Address = "40002", DataType = "Float32", Unit = "бар" },
                        new() { TagId = "tag_l1", Name = "Уровень в емкости", ConnId = "wb_mqtt", Address = "level/tank", DataType = "Float32", Unit = "%" }
                    }
                };

                var tagEngine = new TagManagerService(startWatchdogLoop: false);
                tagEngine.Initialize(tmConfig.Tags);
                tagEngine.UpdateTagValue("tag_t1", 85.5f, TagQuality.Good);
                tagEngine.UpdateTagValue("tag_p1", 6.2f, TagQuality.Stale);
                tagEngine.ForceOverride("tag_l1", 99.0f);

                var mockDialog = new MockTestDialogService();
                var tmVm = new TagManagerViewModel(tmConfig, tagEngine, mockDialog, sp.GetRequiredService<IConfigurationService>(), sp.GetRequiredService<IHmiClipboardService>());

                if (tmVm.Tags.Count != 3 || tmVm.FilteredTags.Count != 3)
                    throw new Exception($"TagManagerViewModel expected 3 tags, got {tmVm.Tags.Count}");
                if (tmVm.GoodCount != 1 || tmVm.StaleCount != 1 || tmVm.OverriddenCount != 1)
                    throw new Exception($"TagManagerViewModel statistics mismatch: Good={tmVm.GoodCount}, Stale={tmVm.StaleCount}, Overridden={tmVm.OverriddenCount}");

                // Filter by search query
                tmVm.OnlyOverrides = true;
                if (tmVm.FilteredTags.Count != 1 || !tmVm.FilteredTags[0].IsOverridden)
                    throw new Exception("Forced tag filter failed");
                tmVm.OnlyOverrides = false;
                tmVm.GroupConnections = true;
                if (tmVm.FilteredTags.First().GroupHeader == null) throw new Exception("Missing connection header");
                tmVm.GroupConnections = false;
                var width = tmVm.Widths[0];
                tmVm.AdjustColumnCommand.Execute("Plus");
                tmVm.AdjustColumnCommand.Execute("Right");
                if (tmConfig.Project.TagColumnWidths[0] != width + 20 || tmConfig.Project.TagColumnOrder[1] != 0)
                    throw new Exception("Tag layout was not stored");
                tmVm.AdjustColumnCommand.Execute("Reset");
                tmVm.SearchText = "линии";
                if (tmVm.FilteredTags.Count != 1 || tmVm.FilteredTags[0].TagId != "tag_p1")
                    throw new Exception($"TagManagerViewModel SearchText 'линии' failed: found {tmVm.FilteredTags.Count} tags");

                // Filter by connection
                tmVm.SearchText = "";
                tmVm.SelectedConnectionFilter = "wb_mqtt";
                if (tmVm.FilteredTags.Count != 1 || tmVm.FilteredTags[0].TagId != "tag_l1")
                    throw new Exception($"TagManagerViewModel ConnectionFilter 'wb_mqtt' failed: found {tmVm.FilteredTags.Count} tags");

                // Filter by quality
                tmVm.SelectedConnectionFilter = "Все подключения";
                tmVm.SelectedQualityFilter = "⚡ [M] Overridden (Фиксация)";
                if (tmVm.FilteredTags.Count != 1 || tmVm.FilteredTags[0].TagId != "tag_l1")
                    throw new Exception($"TagManagerViewModel QualityFilter 'Overridden' failed: found {tmVm.FilteredTags.Count} tags");

                tmVm.SelectedQualityFilter = "Все качества";

                // Test multi-column interactive sorting in TagManagerViewModel
                tmVm.SortCommand.Execute("Name");
                if (tmVm.SortColumn != "Name" || !tmVm.SortAscending)
                    throw new Exception("TagManagerViewModel SortCommand 'Name' ascending failed.");
                if (tmVm.FilteredTags[0].TagId != "tag_p1" || tmVm.FilteredTags[^1].TagId != "tag_l1")
                    throw new Exception("TagManagerViewModel Name ascending sort order invalid.");
                if (!tmVm.NameHeader.Contains("▲"))
                    throw new Exception("TagManagerViewModel NameHeader should contain ascending arrow.");

                // Toggle Name descending
                tmVm.SortCommand.Execute("Name");
                if (tmVm.SortAscending || tmVm.FilteredTags[0].TagId != "tag_l1" || tmVm.FilteredTags[^1].TagId != "tag_p1")
                    throw new Exception("TagManagerViewModel Name descending sort order invalid.");
                if (!tmVm.NameHeader.Contains("▼"))
                    throw new Exception("TagManagerViewModel NameHeader should contain descending arrow.");

                // Sort by TagId ascending
                tmVm.SortCommand.Execute("TagId");
                if (tmVm.SortColumn != "TagId" || !tmVm.SortAscending)
                    throw new Exception("TagManagerViewModel TagId sort failed.");
                if (tmVm.FilteredTags[0].TagId != "tag_l1" || tmVm.FilteredTags[^1].TagId != "tag_t1")
                    throw new Exception("TagManagerViewModel TagId ascending sort order invalid.");

                // Test CloseCommand & CloseAction
                bool tmClosed = false;
                tmVm.CloseAction = () => tmClosed = true;
                tmVm.CloseCommand.Execute(null);
                if (!tmClosed)
                    throw new Exception("TagManagerViewModel.CloseCommand failed to invoke CloseAction.");

                // Force override & Clear override from VM
                var targetRow = tmVm.Tags.First(t => t.TagId == "tag_t1");
                tmVm.ForceOverrideCommand.Execute(targetRow);
                if (!targetRow.IsOverridden || targetRow.Quality != TagQuality.Overridden)
                    throw new Exception("TagManagerViewModel.ForceOverrideCommand failed to set Overridden quality.");

                tmVm.ClearOverrideCommand.Execute(targetRow);
                if (targetRow.IsOverridden)
                    throw new Exception("TagManagerViewModel.ClearOverrideCommand failed to remove override.");

                // 20.5 CSV Export & Import Service
                var csvOut = TagExportImportService.ExportCsv(tmConfig.Tags);
                if (!csvOut.Contains("TagId") || !csvOut.Contains("tag_t1") || !csvOut.Contains("tag_p1"))
                    throw new Exception("TagExportImportService.ExportCsv failed to output CSV header or tags.");

                var importedFromCsv = TagExportImportService.ImportCsv(csvOut);
                if (importedFromCsv.Count != 3 || importedFromCsv[0].TagId != "tag_t1" || importedFromCsv[0].Unit != "°C")
                    throw new Exception($"TagExportImportService.ImportCsv failed: expected 3 tags, got {importedFromCsv.Count}");

                // Test CSV import with custom Excel semicolon delimited columns
                var customCsv = "ID;Наименование;Драйвер;Регистр;Тип;ЕдИзм;МасштабA;МасштабB;Апертура\n" +
                                "tag_gas_flow;Расход газа;plc_511;40020;Float32;м³/ч;1.5;0.0;0.1\n";
                var customParsed = TagExportImportService.ImportCsv(customCsv);
                if (customParsed.Count != 1 || customParsed[0].TagId != "tag_gas_flow" || customParsed[0].Unit != "м³/ч" || Math.Abs(customParsed[0].ScaleA - 1.5) > 0.001)
                    throw new Exception("TagExportImportService failed to parse Russian Excel signal table.");

                // 20.6 JSON Export & Import Service
                var jsonOut = TagExportImportService.ExportJson(tmConfig.Tags);
                if (!jsonOut.Contains("\"TagId\": \"tag_t1\""))
                    throw new Exception("TagExportImportService.ExportJson failed.");

                var importedFromJson = TagExportImportService.ImportJson(jsonOut);
                if (importedFromJson.Count != 3 || importedFromJson[1].TagId != "tag_p1")
                    throw new Exception("TagExportImportService.ImportJson failed.");

                // 20.7 TagPickerViewModel & WidgetEditorViewModel 1-Click Integration
                var pickerVm = new TagPickerViewModel(tmConfig.Tags);
                pickerVm.SearchText = "R-101";
                if (pickerVm.FilteredTags.Count != 1 || pickerVm.FilteredTags[0].TagId != "tag_t1")
                    throw new Exception("TagPickerViewModel SearchText failed.");

                pickerVm.SelectedTag = pickerVm.FilteredTags[0];
                pickerVm.ConfirmCommand.Execute(null);
                if (!pickerVm.IsConfirmed)
                    throw new Exception("TagPickerViewModel ConfirmCommand failed.");

                var widgetCfgToEdit = new ValueDisplayConfig
                {
                    Type = "ValueDisplay",
                    Title = "Новый виджет",
                    Format = "{0}"
                };
                var widgetEditVm = new WidgetEditorViewModel(widgetCfgToEdit, tmConfig.Connections, tags: tmConfig.Tags);
                widgetEditVm.ApplyTag(pickerVm.SelectedTag);

                if (widgetEditVm.SelectedTagId != "tag_t1" ||
                    widgetEditVm.SelectedConnectionId != "plc_511" ||
                    widgetEditVm.Address != "40001" ||
                    widgetEditVm.SelectedDataType != "Float32" ||
                    widgetEditVm.Title != "Температура R-101" ||
                    widgetEditVm.Format != "{0:F1} °C")
                {
                    throw new Exception($"WidgetEditorViewModel.ApplyTag failed to auto-fill properties: Title='{widgetEditVm.Title}', Format='{widgetEditVm.Format}', TagId='{widgetEditVm.SelectedTagId}'");
                }
            }
    }
}
