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
using Avalonia.Controls.Presenters;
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
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions
            {
                UseHeadlessDrawing = true
            })
            .UseSkia()
            .WithInterFont();

    public static async Task Main(string[] args)
    {
        var targetView = args.Length > 0 ? args[0] : (Environment.GetEnvironmentVariable("UI_TARGET_VIEW") ?? "MainWindow");
        Console.WriteLine($"[UIValidation] Starting headless render for target view: {targetView}");

        var outDir = Path.Combine(Directory.GetCurrentDirectory(), "artifacts");
        Directory.CreateDirectory(outDir);
        var preview = new Preview(outDir, targetView, args);
        preview.Clear();
        if (!preview.Fast) await TestProjectFilesAsync();

        EnsureAppIconGenerated();

        var lifecycle=ProjectCatalog.Template("Acceptance",true);
        HmiConfiguration? edited = null;
        using var session = HeadlessUnitTestSession.StartNew(typeof(Program));
        try
        {
            await session.Dispatch(() =>
            {
            var applicationLogger = new FileApplicationLogger();
            var configService = new ConfigurationService(applicationLogger);
            bool isKolonna = string.Equals(targetView, "Kolonna23b", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(targetView, "Kolonna23bMimic", StringComparison.OrdinalIgnoreCase);
            string? kolonnaConfigPath = null;
            if (string.Equals(targetView, "MimicView", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetView, "Mimic", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetView, "MmaPark", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetView, "MimicRealLab", StringComparison.OrdinalIgnoreCase) || isKolonna)
            {
                string configFileName = isKolonna ? "config_kolonna23b.json" : "config_mma_park.json";
                string[] candidates = new[]
                {
                    configFileName,
                    Path.Combine("AvaloniaApplication1", configFileName),
                    Path.Combine("..", "AvaloniaApplication1", configFileName),
                    Path.Combine(AppContext.BaseDirectory, configFileName),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "AvaloniaApplication1", configFileName)
                };

                string? mmaConfigPath = candidates.FirstOrDefault(File.Exists);
                if (mmaConfigPath != null)
                {
                    configService.CurrentFilePath = mmaConfigPath;
                    if (isKolonna) kolonnaConfigPath = mmaConfigPath;
                    Console.WriteLine($"[UIValidation] Preloaded config path: {Path.GetFullPath(mmaConfigPath)}");
                }
            }
            else
            {
                string[] defaultCandidates = new[]
                {
                    "config.json",
                    Path.Combine("AvaloniaApplication1", "config.json"),
                    Path.Combine("..", "AvaloniaApplication1", "config.json"),
                    Path.Combine(AppContext.BaseDirectory, "config.json"),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "AvaloniaApplication1", "config.json")
                };

                string? defConfigPath = defaultCandidates.FirstOrDefault(File.Exists);
                if (defConfigPath != null)
                {
                    configService.CurrentFilePath = defConfigPath;
                    Console.WriteLine($"[UIValidation] Preloaded default config path: {Path.GetFullPath(defConfigPath)}");
                }
            }

            var services = new ServiceCollection();
            services.AddSingleton<IApplicationLogger>(applicationLogger);
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<IProjectContextService, ProjectContextService>();
            services.AddSingleton<IConfigurationService>(configService);
            services.AddSingleton<IDataCoreService, MockDataCoreService>();
            services.AddSingleton<ISimulationService, MockSimulationService>();
            services.AddSingleton<IAlarmNotificationService, AlarmNotificationService>();
            services.AddSingleton<IWidgetFactory, WidgetFactory>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IHmiClipboardService, HmiClipboardService>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<IChildWindowService>(sp => sp.GetRequiredService<MainViewModel>());
            using var sp = services.BuildServiceProvider();

            var mainVm = sp.GetRequiredService<MainViewModel>();

            for (int i = 0; i < 40 && (mainVm.Dashboard == null || mainVm.Dashboard.Widgets.Count == 0); i++)
            {
                Dispatcher.UIThread.RunJobs();
                Thread.Sleep(50);
            }

            if (isKolonna && kolonnaConfigPath != null && sp.GetRequiredService<IDataCoreService>() is MockDataCoreService previewCore)
            {
                var previewConfig = JsonSerializer.Deserialize<HmiConfiguration>(File.ReadAllText(kolonnaConfigPath));
                foreach (var tag in previewConfig?.Tags ?? Enumerable.Empty<TagDefinition>())
                {
                    object value = tag.DataType switch
                    {
                        "Bool" => tag.TagId == "xCubeAutoStart",
                        "UInt32" => 0u,
                        _ when tag.TagId is "AI_Y2_Pos_SteamVal" or "rValveManSet_SteamPress" => 39.2,
                        _ when tag.TagId is "AI_Y4_Pos_SteamCol" or "rValveManSet_SteamToColumn" => 39.5,
                        _ when tag.TagId is "AI_Y6_Pos_RefluxVal" or "rValveManSet_Reflux" => 0.96,
                        _ when tag.TagId.StartsWith("AI_L", StringComparison.Ordinal) => 55.0,
                        _ when tag.TagId.StartsWith("AI_T", StringComparison.Ordinal) => 75.8,
                        _ when tag.TagId.StartsWith("AI_P", StringComparison.Ordinal) => 1.3,
                        _ when tag.TagId.StartsWith("AI_F", StringComparison.Ordinal) => 1.1,
                        _ when tag.TagId.Contains("CurFreq", StringComparison.Ordinal) => tag.TagId.EndsWith("_9g", StringComparison.Ordinal) ? 0.0 : 30.5,
                        _ when tag.TagId.Contains("CurAmps", StringComparison.Ordinal) => 5.0,
                        _ => 0.0
                    };
                    previewCore.PublishTag(new TagData(tag.ConnId, tag.Address, value));
                }
                Dispatcher.UIThread.RunJobs();
            }

            Window window;
            bool studio = targetView.Equals("ComponentStudio", StringComparison.OrdinalIgnoreCase)
                || targetView.StartsWith("ComponentStudio.", StringComparison.OrdinalIgnoreCase);
            if (studio)
                window = ComponentStudio.Create(targetView);
            else if (targetView.StartsWith("RecoveryPrompt"))
            {
                sp.GetRequiredService<IThemeService>().SetTheme(targetView.Contains("Light") ? "Light" :
                    targetView.Contains("Gray") ? "IndustrialGray" : "Dark");
                window = new ConfirmPromptWindow { DataContext = new ConfirmPromptViewModel
                {
                    Title = "Восстановление проекта",
                    Message = "Обнаружен черновик Ректификационная колонна 511.json. Открыть его в отдельной копии? Оригинал останется без изменений."
                }};
            }
            else if (targetView.StartsWith("SavePrompt"))
            {
                sp.GetRequiredService<IThemeService>().SetTheme(targetView.Contains("Light") ? "Light" :
                    targetView.Contains("Gray") ? "IndustrialGray" : "Dark");
                window = new SavePromptWindow { DataContext = "Реактор 511.json" };
            }
            else if (targetView.StartsWith("AlarmJournal"))
            {
                sp.GetRequiredService<IThemeService>().SetTheme(targetView.Contains("Light") ? "Light" :
                    targetView.Contains("Gray") ? "IndustrialGray" : "Dark");
                var alarms = new AlarmNotificationService();
                alarms.Raise("valve:2", "Ошибка рассогласования [V-02]", "Обратная связь восстановлена", priority: AlarmPriority.Normal);
                alarms.Resolve("valve:2");
                alarms.Raise("write:1", "Ошибка записи команды", "Нет ответа от PLC-01");
                alarms.Acknowledge(alarms.Entries()[0].Id);
                alarms.Raise("valve:1", "Ошибка рассогласования [V-01]", "Управление = ОТКРЫТ, обратная связь = ЗАКРЫТ");
                window = new AlarmJournalWindow { DataContext = new AlarmJournalViewModel(alarms) };
            }
            else if (targetView.StartsWith("MainWindowDesign", StringComparison.OrdinalIgnoreCase))
            {
                mainVm.ProjectContext.IsDesignMode = true;
                mainVm.ShowMimicCommand.Execute(null);
                for (int i = 0; i < 20; i++)
                {
                    Dispatcher.UIThread.RunJobs();
                    Thread.Sleep(20);
                }

                window = new MainWindow
                {
                    DataContext = mainVm,
                    Width = 1400,
                    Height = 900
                };
            }
            else if (string.Equals(targetView, "MimicView", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetView, "Mimic", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetView, "MmaPark", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetView, "MimicRealLab", StringComparison.OrdinalIgnoreCase) || isKolonna)
            {
                if (!string.Equals(targetView, "Kolonna23b", StringComparison.OrdinalIgnoreCase))
                    mainVm.ShowMimicCommand.Execute(null);
                for (int i = 0; i < 20; i++)
                {
                    Dispatcher.UIThread.RunJobs();
                    Thread.Sleep(20);
                }

                window = new MainWindow
                {
                    DataContext = mainVm,
                    Width = isKolonna ? mainVm.WindowWidth : 1400,
                    Height = isKolonna ? mainVm.WindowHeight : 768
                };
            }
            else if (targetView.StartsWith("CommandFeedback"))
            {
                sp.GetRequiredService<IThemeService>().SetTheme(targetView.Contains("Light") ? "Light" :
                    targetView.Contains("Gray") ? "IndustrialGray" : "Dark");
                var scene = new HmiConfiguration();
                scene.Dashboard.CellSize = 32;
                var statuses = new[] { "Отправка…", "Жду подтверждения", "Подтверждено", "Нет связи", "Отклонено", "Нет подтверждения" };
                for (int i = 0; i < statuses.Length; i++)
                    scene.Dashboard.Widgets.Add(new CommandButtonConfig { Title = $"P-{101+i}", ButtonMode = "Latching",
                        LabelOff = $"P-{101+i}", LabelOn = $"P-{101+i}",
                        Position = new WidgetPosition { Col = 1 + i%3*7, Row = 1 + i/3*4, SizeX = 6, SizeY = 3 } });
                var context = new ProjectContextService { IsDesignMode = false };
                var core = new MockDataCoreService();
                var factory = new WidgetFactory(core, context, new AlarmNotificationService());
                var editor = new DashboardViewModel(scene.Dashboard, core, context, scene, null, factory);
                for (int i = 0; i < statuses.Length; i++)
                {
                    var button = (CommandButtonViewModel)editor.Widgets[i];
                    button.IsActive = i == 2;
                    button.WriteStatus = statuses[i];
                }
                window = new Window { Width = 720, Height = 320, Content = new DashboardView { DataContext = editor } };
            }
            else if (targetView is "DrawingStudio" or "DrawingLibrary" or "DrawingStudioLight" or "DrawingDynamics")
            {
                var scene = new HmiConfiguration();
                scene.Dashboard.CellSize = 32;
                if (targetView == "DrawingStudioLight") sp.GetRequiredService<IThemeService>().SetTheme("Light");
                scene.Dashboard.Widgets.AddRange(DrawingSamples.Create(targetView == "DrawingStudioLight"));
                var context = new ProjectContextService { IsDesignMode = true };
                var core = sp.GetRequiredService<IDataCoreService>();
                var factory = new WidgetFactory(core, context, sp.GetRequiredService<IAlarmNotificationService>());
                var editor = new DashboardViewModel(scene.Dashboard, core, context, scene, null, factory);
                editor.Studio.IsOpen = true;
                editor.Widgets.Last().IsSelected = true;
                editor.Studio.Inspect();
                if (targetView == "DrawingDynamics")
                {
                    editor.Studio.LayerIndex = 1;
                    editor.Studio.Action = GraphicAction.Rotation;
                    editor.Studio.PreviewPercent = 45;
                }
                window = new Window { Width = 1280, Height = 880, Content = new DashboardView { DataContext = editor } };
            }
            else if (string.Equals(targetView, "DashboardView", StringComparison.OrdinalIgnoreCase))
            {
                mainVm.ProjectContext.IsDesignMode = true;
                if (mainVm.Dashboard != null && mainVm.Dashboard.Widgets.Count >= 2)
                {
                    mainVm.Dashboard.Widgets[0].IsSelected = true;
                    mainVm.Dashboard.Widgets[1].IsSelected = true;
                    mainVm.Dashboard.UpdateSelectedWidgetsInfo();
                }
                window = new Window
                {
                    Title = "DashboardView Preview",
                    Width = 1400,
                    Height = 900,
                    Content = new DashboardView
                    {
                        DataContext = mainVm.Dashboard
                    }
                };
            }
            else if (targetView.StartsWith("ConnectionManagerWindow", StringComparison.OrdinalIgnoreCase))
            {
                window = new ConnectionManagerWindow
                {
                    Width = 800,
                    Height = 600
                };
            }
            else if (targetView.StartsWith("TagManagerWindow", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(targetView, "TagManager", StringComparison.OrdinalIgnoreCase))
            {
                var testConfig = new HmiConfiguration
                {
                    Connections = new List<ConnectionConfig>
                    {
                        new() { Id = "plc_511", Type = "ModbusTCP", Host = "127.0.0.1", Port = 502 },
                        new() { Id = "mqtt_wb", Type = "MQTT", Host = "10.10.10.234", Port = 1883 }
                    },
                    Tags = new List<TagDefinition>
                    {
                        new() { TagId = "tag_p101_press", Name = "Давление в напорном коллекторе", ConnId = "plc_511", Address = "40001", DataType = "Float32", Unit = "бар", ScaleA = 0.1, ScaleB = 0.0, Deadband = 0.05 },
                        new() { TagId = "tag_t101_temp", Name = "Температура продукта в реакторе R-101", ConnId = "plc_511", Address = "40003", DataType = "Float32", Unit = "°C", ScaleA = 1.0, ScaleB = 0.0 },
                        new() { TagId = "tag_pump1_run", Name = "Состояние насоса H-1 (Пуск)", ConnId = "plc_511", Address = "00001", DataType = "Bool" },
                        new() { TagId = "tag_level_lt101", Name = "Уровень в емкости E-1", ConnId = "mqtt_wb", Address = "/devices/wb-mwac/controls/K1", DataType = "Float32", Unit = "%" },
                        new() { TagId = "tag_valve_xv101", Name = "Отсечной клапан XV-101", ConnId = "plc_511", Address = "00012", DataType = "Bool" }
                    }
                };

                var testTagManager = new TagManagerService(startWatchdogLoop: false);
                testTagManager.Initialize(testConfig.Tags);
                testTagManager.UpdateTagValue("tag_p101_press", 42.5f, TagQuality.Good);
                testTagManager.UpdateTagValue("tag_t101_temp", 85.0f, TagQuality.Stale);
                testTagManager.UpdateTagValue("tag_pump1_run", true, TagQuality.Good);
                testTagManager.ForceOverride("tag_level_lt101", 95.0f);
                testTagManager.UpdateTagValue("tag_valve_xv101", 0, TagQuality.CommFailure, "Timeout");

                var tagManagerVm = new TagManagerViewModel(
                    testConfig, 
                    testTagManager, 
                    sp.GetRequiredService<IDialogService>(), 
                    sp.GetRequiredService<IConfigurationService>(), 
                    sp.GetRequiredService<IHmiClipboardService>());

                window = new TagManagerWindow
                {
                    DataContext = tagManagerVm,
                    Width = 1320,
                    Height = 750
                };
            }
            else if (string.Equals(targetView, "TagPickerWindow", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(targetView, "TagPicker", StringComparison.OrdinalIgnoreCase))
            {
                var sampleTags = new List<TagDefinition>
                {
                    new() { TagId = "tag_p101_press", Name = "Давление в напорном коллекторе", ConnId = "plc_511", Address = "40001", DataType = "Float32", Unit = "бар" },
                    new() { TagId = "tag_t101_temp", Name = "Температура продукта в реакторе R-101", ConnId = "plc_511", Address = "40003", DataType = "Float32", Unit = "°C" },
                    new() { TagId = "tag_pump1_run", Name = "Состояние насоса H-1 (Пуск)", ConnId = "plc_511", Address = "00001", DataType = "Bool" },
                    new() { TagId = "tag_valve_sqh", Name = "Клапан К-1 Открыт (SQH)", ConnId = "wb_plc", Address = "10016", DataType = "Bool" },
                    new() { TagId = "tag_valve_sql", Name = "Клапан К-1 Закрыт (SQL)", ConnId = "wb_plc", Address = "10017", DataType = "Bool" }
                };
                var pickerVm = new TagPickerViewModel(sampleTags);
                window = new TagPickerWindow
                {
                    DataContext = pickerVm,
                    Width = 860,
                    Height = 540
                };
            }
            else if (targetView.StartsWith("WidgetEditorTank", StringComparison.Ordinal))
            {
                var theme = targetView.Contains("Light") ? "Light" :
                    targetView.Contains("Gray") ? "IndustrialGray" : "Dark";
                sp.GetRequiredService<IThemeService>().SetTheme(theme);
                var tank = new TankConfig { Title = "Ёмкость L5", Source = new DataSourceConfig
                    { ConnId = "plc1", Address = "40029", DataType = "Float32" } };
                window = new WidgetEditorWindow
                {
                    DataContext = new WidgetEditorViewModel(tank,
                        new List<ConnectionConfig> { new() { Id = "plc1", Type = "ModbusTCP" } },
                        null, null, sp.GetRequiredService<IDialogService>())
                };
                if (targetView.EndsWith("Small")) { window.Width = 400; window.Height = 500; }
            }
            else if (string.Equals(targetView, "WidgetEditorWindow", StringComparison.OrdinalIgnoreCase))
            {
                window = new WidgetEditorWindow
                {
                    Width = 600,
                    Height = 700
                };
            }
            else if (string.Equals(targetView, "WidgetEditorPumpVfd", StringComparison.OrdinalIgnoreCase))
            {
                sp.GetRequiredService<IThemeService>().SetTheme("IndustrialGray");
                var pumpCfg = new PumpConfig
                {
                    Type = "Pump",
                    Title = "H-201 (ПЧ)",
                    ControlMode = PumpControlMode.CombinedVfd,
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "VFD_CMD", DataType = "Bool" },
                    ModeSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_MODE", DataType = "Bool" },
                    FeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_FB", DataType = "Bool" },
                    SetpointSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_SP", DataType = "Float" },
                    FrequencyFeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_FQ", DataType = "Float" },
                    CurrentFeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_CUR", DataType = "Float" },
                    StatusWordSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_SW", DataType = "UInt16" },
                    FrequencyUnit = "Hz",
                    MinFrequency = 10.0,
                    MaxFrequency = 50.0,
                    StatusWordMap = new List<StatusBitMapping>
                    {
                        new() { BitIndex = 0, Text = "Готов к пуску", Severity = StatusSeverity.Normal },
                        new() { BitIndex = 2, Text = "Авария ПЧ", Severity = StatusSeverity.Fault },
                        new() { BitIndex = 5, Text = "Перегрев двигателя", Severity = StatusSeverity.Warning }
                    }
                };
                var editorVm = new WidgetEditorViewModel(
                    pumpCfg,
                    new List<ConnectionConfig> { new() { Id = "plc1", Type = "ModbusTCP" } },
                    null,
                    null,
                    sp.GetRequiredService<IDialogService>());
                window = new WidgetEditorWindow
                {
                    DataContext = editorVm,
                    Width = 620,
                    Height = 820
                };
            }
            else if (string.Equals(targetView, "PumpFaceplateView", StringComparison.OrdinalIgnoreCase))
            {
                sp.GetRequiredService<IThemeService>().SetTheme("IndustrialGray");
                var pumpCfg = new PumpConfig
                {
                    Type = "Pump",
                    Title = "H-201 (ПЧ)",
                    ControlMode = PumpControlMode.CombinedVfd,
                    Source = new DataSourceConfig { ConnId = "plc1", Address = "VFD_CMD", DataType = "Bool" },
                    ModeSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_MODE", DataType = "Bool" },
                    FeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_FB", DataType = "Bool" },
                    SetpointSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_SP", DataType = "Float" },
                    FrequencyFeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_FQ", DataType = "Float" },
                    CurrentFeedbackSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_CUR", DataType = "Float" },
                    StatusWordSource = new DataSourceConfig { ConnId = "plc1", Address = "VFD_SW", DataType = "UInt16" },
                    FrequencyUnit = "Hz",
                    MinFrequency = 10.0,
                    MaxFrequency = 50.0,
                    StatusWordMap = new List<StatusBitMapping>
                    {
                        new() { BitIndex = 0, Text = "Готов к пуску", Severity = StatusSeverity.Normal },
                        new() { BitIndex = 2, Text = "Авария ПЧ", Severity = StatusSeverity.Fault },
                        new() { BitIndex = 5, Text = "Перегрев двигателя", Severity = StatusSeverity.Warning }
                    }
                };
                var dataService = sp.GetRequiredService<IDataCoreService>();
                var projContext = sp.GetRequiredService<IProjectContextService>();
                var pumpVm = new PumpWidgetViewModel(pumpCfg, dataService, projContext);
                dataService.PublishTag(new TagData("plc1", "VFD_MODE", false));
                dataService.PublishTag(new TagData("plc1", "VFD_FQ", 42.5));
                dataService.PublishTag(new TagData("plc1", "VFD_CUR", 12.8));
                dataService.PublishTag(new TagData("plc1", "VFD_SW", (ushort)37));
                Dispatcher.UIThread.RunJobs();
                var fpVm = new PumpFaceplateViewModel(pumpVm, () => { });
                window = new Window
                {
                    Title = "PumpFaceplateView Preview",
                    Width = 420,
                    Height = 640,
                    Content = new PumpFaceplateView { DataContext = fpVm }
                };
            }
            else if (string.Equals(targetView, "MimicViewIndustrialGray", StringComparison.OrdinalIgnoreCase))
            {
                sp.GetRequiredService<IThemeService>().SetTheme("IndustrialGray");
                mainVm.ShowMimicCommand.Execute(null);
                for (int i = 0; i < 20; i++)
                {
                    Dispatcher.UIThread.RunJobs();
                    Thread.Sleep(20);
                }
                window = new MainWindow
                {
                    DataContext = mainVm,
                    Width = 1400,
                    Height = 768
                };
            }
            else if (string.Equals(targetView, "ValveControlPopupView", StringComparison.OrdinalIgnoreCase))
            {
                var valveCfg = new ValveConfig
                {
                    Type = "Valve",
                    Title = "LV 22 (Прием)",
                    ValveType = "CutOff",
                    ActiveColor = "#00E676",
                    InactiveColor = "#D50000",
                    Source = new DataSourceConfig { ConnId = "wb", Address = "00012", DataType = "Bool" },
                    FeedbackSource = new DataSourceConfig { ConnId = "wb", Address = "10016", DataType = "Bool" },
                    ClosedFeedbackSource = new DataSourceConfig { ConnId = "wb", Address = "10017", DataType = "Bool" },
                    Position = new WidgetPosition { Col = 5, Row = 5, SizeX = 6, SizeY = 6 }
                };
                var projContext = sp.GetRequiredService<IProjectContextService>();
                var dataService = sp.GetRequiredService<IDataCoreService>();
                var valveVm = new ValveWidgetViewModel(valveCfg, dataService, projContext);
                var popupVm = new ValveControlPopupViewModel(valveVm, () => { });

                window = new Window
                {
                    Title = "ValveControlPopupView Preview",
                    Width = 550,
                    Height = 620,
                    Content = new ValveControlPopupView
                    {
                        DataContext = popupVm
                    }
                };
            }
            else if (string.Equals(targetView, "SettingsWindow", StringComparison.OrdinalIgnoreCase))
            {
                var cfgService = sp.GetRequiredService<IConfigurationService>();
                var settingsVm = new SettingsViewModel(new HmiConfiguration
                {
                    Project = new ProjectConfig { Name = "Аппарат 511 - Цех 15", Version = "1.0.0" },
                    Security = new SecurityConfig { RequirePasswordForDesignMode = true, DesignModePassword = "1234" },
                    Mimic = new DashboardConfig { CellSize = 10, ZoomScale = 1.0 }
                }, cfgService, sp.GetRequiredService<IDialogService>());

                window = new SettingsWindow
                {
                    DataContext = settingsVm,
                    Width = 700,
                    Height = 550
                };
            }
            else if (string.Equals(targetView, "PasswordPromptWindow", StringComparison.OrdinalIgnoreCase))
            {
                var promptVm = new PasswordPromptViewModel
                {
                    Title = "Вход в режим редактирования",
                    ExpectedPassword = "1234",
                    Password = "12"
                };

                window = new PasswordPromptWindow
                {
                    DataContext = promptVm,
                    Width = 360,
                    Height = 450
                };
            }
            else if (string.Equals(targetView, "CalculatorView", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(targetView, "Calculator", StringComparison.OrdinalIgnoreCase))
            {
                var clip = sp.GetRequiredService<IHmiClipboardService>();
                var calcVm = new CalculatorViewModel(clip);
                calcVm.ToggleHistoryCommand.Execute(null); // Show with history panel open
                window = new Window
                {
                    Title = "CalculatorView Preview",
                    Width = 560,
                    Height = 520,
                    Content = new CalculatorView
                    {
                        DataContext = calcVm
                    }
                };
            }
            else if (string.Equals(targetView, "TechCalculatorView", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(targetView, "TechCalculator", StringComparison.OrdinalIgnoreCase))
            {
                var clip = sp.GetRequiredService<IHmiClipboardService>();
                var calcVm = new CalculatorViewModel(clip);
                calcVm.SelectedTabIndex = 1;
                calcVm.CalculateTechMassCommand.Execute(null);
                calcVm.CalculatePressureCommand.Execute(null);
                calcVm.ToggleTechHistoryCommand.Execute(null); // Show with tech history panel open
                window = new Window
                {
                    Title = "TechCalculatorView Preview",
                    Width = 560,
                    Height = 520,
                    Content = new CalculatorView
                    {
                        DataContext = calcVm
                    }
                };
            }
            else if (string.Equals(targetView, "NumpadView", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(targetView, "Numpad", StringComparison.OrdinalIgnoreCase))
            {
                var clip = sp.GetRequiredService<IHmiClipboardService>();
                clip.CurrentValue = "125.5";
                var numpadVm = new NumpadViewModel(clip)
                {
                    InputValue = "100.0"
                };
                window = new Window
                {
                    Title = "NumpadView Preview",
                    Width = 320,
                    Height = 420,
                    Content = new NumpadView
                    {
                        DataContext = numpadVm
                    }
                };
            }
            else
            {
                if (!targetView.StartsWith("Runtime") && !string.Equals(targetView, "MainWindow", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException($"Unknown view: {targetView}");
                window = new MainWindow
                {
                    DataContext = mainVm,
                    Width = 1400,
                    Height = 900
                };
            }

            if (targetView.StartsWith("MainWindowDesign"))
            {
                if (targetView.Contains("Tree") && mainVm.Dashboard != null) mainVm.Dashboard.TreeOpen = true;
                if (targetView.Contains("Touch")) mainVm.SetDensityCommand.Execute("Touch");
                if (targetView.Contains("Compact")) mainVm.SetDensityCommand.Execute("Compact");
                if (targetView.Contains("Small")) { window.Width = 1024; window.Height = 600; }
                if (targetView.Contains("Laptop")) { window.Width = 1366; window.Height = 768; }
                if (targetView.Contains("Full")) { window.Width = 1920; window.Height = 1080; }
                sp.GetRequiredService<IThemeService>().SetTheme(targetView.Contains("Light") ? "Light" :
                    targetView.Contains("Gray") ? "IndustrialGray" : "Dark");
            }
            if (targetView.StartsWith("Runtime"))
            {
                window.Width = 1024;
                window.Height = 600;
                if (targetView.Contains("Mimic")) mainVm.ShowMimicCommand.Execute(null);
            }
            if (targetView.EndsWith("Light")) sp.GetRequiredService<IThemeService>().SetTheme("Light");
            if (targetView.EndsWith("Gray")) sp.GetRequiredService<IThemeService>().SetTheme("IndustrialGray");
            if (targetView.Contains("Preflight")) mainVm.CheckProjectCommand.Execute(null);
            if (targetView.Contains("Home")) mainVm.HomeCommand.Execute(null);
            if (targetView.Contains("Package")) mainVm.PackageCommand.Execute(null);
            if (targetView.Contains("Palette")) mainVm.PaletteCommand.Execute(null);
            if (targetView.Contains("Access")) mainVm.AccessCommand.Execute(null);
            if (targetView.Contains("Notices")) mainVm.NoticesCommand.Execute(null);
            if (targetView.Contains("Assistant")) mainVm.AssistantCommand.Execute(null);
            if (targetView.Contains("AssistantDiff"))
            {
                mainVm.ModelResult="""{"moves":[],"parts":[{"kind":"Ellipse","x":0,"y":0,"width":1,"height":1,"fill":"#22C55E"}]}""";
                mainVm.ReviewDrawingCommand.Execute(null);
                if (!mainVm.ProposalReady) throw new Exception("No proposal preview");
            }
            if (targetView.StartsWith("RuntimeValve"))
            {
                var cfg = new ValveConfig
                {
                    Title="YV-101", ValveType=targetView.Contains("Regulating") ? "Regulating" : "CutOff", ActiveColor="#008567", InactiveColor="#B63A45",
                    Source=new() { ConnId="demo", Address="1", DataType="Bool" },
                    ModeSource=new() { ConnId="demo", Address="2", DataType="Bool" },
                    FeedbackSource=new() { ConnId="demo", Address="3", DataType="Bool" },
                    ClosedFeedbackSource=new() { ConnId="demo", Address="4", DataType="Bool" }
                };
                var valve=new ValveWidgetViewModel(cfg,sp.GetRequiredService<IDataCoreService>(),mainVm.ProjectContext)
                    { ChildWindowService=mainVm };
                valve.OpenControlPopupCommand.Execute(null);
                var child=mainVm.ActiveChildWindows.Last();
                child.X=120;
                child.Y=30;
                window.Closed+=(_,_) => valve.Dispose();
                if (targetView.EndsWith("Gray")) sp.GetRequiredService<IThemeService>().SetTheme("IndustrialGray");
            }
            if (targetView.Contains("SystemTools")) mainVm.ShowSystemToolsCommand.Execute(null);
            window.Show();

            Dispatcher.UIThread.RunJobs();
            if (targetView.StartsWith("WidgetEditorTank") && !targetView.EndsWith("Top"))
            {
                var scroll = window.GetVisualDescendants().OfType<ScrollViewer>().First();
                scroll.Offset = new Vector(0, scroll.Extent.Height);
                Dispatcher.UIThread.RunJobs();
            }
            if (string.Equals(targetView, "WidgetEditorPumpVfd", StringComparison.OrdinalIgnoreCase))
            {
                var sv = window.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();
                if (sv != null)
                {
                    sv.Offset = new Vector(0, 620);
                }
            }
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(3);
            Dispatcher.UIThread.RunJobs();

            if (isKolonna)
            {
                int valueControls = window.GetVisualDescendants().OfType<ValueDisplayControl>().Count();
                int tankControls = window.GetVisualDescendants().OfType<TankControl>().Count();
                int vesselControls = window.GetVisualDescendants().OfType<VesselControl>().Count();
                int pumpControls = window.GetVisualDescendants().OfType<PumpControl>().Count();
                int statePanels = window.GetVisualDescendants().OfType<ContentPresenter>()
                    .Count(p => p.DataContext is StatePanelWidgetViewModel);
                if (valueControls != 49 || tankControls != 8 || vesselControls != 19 || pumpControls != 3 || statePanels != 3)
                    throw new Exception($"Kolonna visual realization mismatch: ValueDisplay={valueControls}/49, Tank={tankControls}/8, Vessel={vesselControls}/19, Pump={pumpControls}/3, StatePanel={statePanels}/3");
                var regulatorFrame = window.GetVisualDescendants().OfType<ContentPresenter>()
                    .Where(p => p.DataContext is StatePanelWidgetViewModel vm && vm.TypedConfig.Position.PixelWidth == 118)
                    .SelectMany(p => p.GetVisualDescendants()).OfType<Border>().FirstOrDefault();
                if (regulatorFrame == null || !regulatorFrame.IsVisible || regulatorFrame.BorderThickness != new Thickness(3) ||
                    regulatorFrame.BorderBrush is not ISolidColorBrush frameBrush || frameBrush.Color != Color.Parse("#FFF51111"))
                    throw new Exception($"Kolonna regulator frame was not realized: visible={regulatorFrame?.IsVisible}, thickness={regulatorFrame?.BorderThickness}, brush={regulatorFrame?.BorderBrush}");
                if (!mainVm.IsMimicActive || window.Width != 1805 || window.Height != 1121)
                    throw new Exception($"Kolonna startup mismatch: mimic={mainVm.IsMimicActive}, window={window.Width}x{window.Height}");
            }

            if (targetView == "DrawingLibrary")
            {
                var library = window.GetVisualDescendants().OfType<DrawingStudioView>().First();
                library.FindControl<Expander>("LibraryPanel")!.IsExpanded = true;
                TestSvg((DrawingStudio)library.DataContext!);
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(3);
            }
            if (targetView.Contains("FitMap"))
            {
                var screen = mainVm.Dashboard!;
                var positions = screen.Widgets.Select(w => (w.Col,w.Row,w.SizeX,w.SizeY)).ToArray();
                var view = window.GetVisualDescendants().OfType<DashboardView>().First();
                var fit = view.GetVisualDescendants().OfType<Button>().First(b => b.Content as string == "Вписать");
                fit.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                Dispatcher.UIThread.RunJobs();
                view.FindControl<Avalonia.Controls.Primitives.ToggleButton>("MapButton")!.IsChecked = true;
                view.FindControl<Avalonia.Controls.Primitives.ToggleButton>("RulerButton")!.IsChecked = true;
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(3);
                if (!positions.SequenceEqual(screen.Widgets.Select(w => (w.Col,w.Row,w.SizeX,w.SizeY))) ||
                    view.FindControl<Avalonia.Controls.Canvas>("MiniMap")!.Children.Count < 2)
                    throw new Exception("Fit or map geometry failed");
            }
            if (targetView == "DrawingDynamics")
            {
                var properties = window.GetVisualDescendants().OfType<DrawingStudioView>().Single();
                var scroll = properties.GetVisualDescendants().OfType<ScrollViewer>().First();
                scroll.Offset = new Vector(0, scroll.Extent.Height);
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(3);
            }
            if (studio) ComponentStudio.Validate(window, targetView);
            using var frame = window.CaptureRenderedFrame()
                ?? throw new InvalidOperationException("No frame captured.");
            var root = preview.Select(window);
            if (!preview.Fast || args.Contains("--tree"))
            {
                var json = JsonSerializer.Serialize(DumpVisualTree(root),
                    new JsonSerializerOptions { WriteIndented = true, MaxDepth = 128 });
                File.WriteAllText(Path.Combine(outDir, "ui_tree.json"), json);
            }

            preview.Save(frame, window, root);
            if (targetView.StartsWith("MainWindowDesign") && !targetView.Contains("Touch") &&
                window.FindControl<WrapPanel>("DesignGroups") is {} toolbar && toolbar.Bounds.Height > 42)
                throw new Exception($"Editor toolbar wrapped at {window.Bounds.Width}");
            if (targetView.StartsWith("RuntimeValve"))
            {
                var panel=window.GetVisualDescendants().OfType<ValveControlPopupView>().Single();
                var scroll=panel.FindControl<ScrollViewer>("ValveScroll")!;
                foreach (var item in new Control[] { panel.FindControl<CheckBox>("AlarmOption")!, panel.FindControl<ProgressBar>("FeedbackScale")! })
                {
                    var point=item.TranslatePoint(default,scroll) ?? throw new Exception("Valve panel detached");
                    if (point.X < -1 || point.Y < -1 || point.X+item.Bounds.Width>scroll.Bounds.Width+1 ||
                        point.Y+item.Bounds.Height>scroll.Bounds.Height+1 || !item.IsEffectivelyVisible)
                        throw new Exception($"Valve panel clips {item.Name} at {point}, {item.Bounds} in {scroll.Bounds}");
                }
            }
            if (!preview.Fast)
            {
                if (targetView.StartsWith("Runtime"))
                {
                    if (window.KeyBindings.Any(k => k.Gesture?.Key == Avalonia.Input.Key.S))
                        throw new Exception("Editor shortcut active in runtime");
                    var wasMimic = mainVm.IsMimicActive;
                    if (wasMimic) mainVm.ShowDashboardCommand.Execute(null);
                    else mainVm.ShowMimicCommand.Execute(null);
                    if (mainVm.IsMimicActive == wasMimic) throw new Exception("Runtime navigation failed");
                    if (wasMimic) mainVm.ShowMimicCommand.Execute(null);
                    else mainVm.ShowDashboardCommand.Execute(null);
                }
                RunAutomatedValidations(mainVm, sp);
                edited = TestDashboardGestures(sp);
                TestViewport(sp);
                TestDrawingStudio(sp, edited);
                TestWidgetEditor(sp);
                TestAlarmSummary();
                TestAlarmWindow(mainVm);
                TestCommandFeedback();
                TestTrendQuality();
                LayoutAudit.Test();
                var cursor = new Point(80,110);
                var offset = new Vector(40,10);
                var zoomed = DashboardView.ZoomAt(cursor,offset,1,1.5);
                if ((zoomed + (Vector)cursor) / 1.5 != (offset + (Vector)cursor))
                    throw new Exception("Zoom anchor changed");
                TestLayers(sp);
                TestBatch(sp);
                RunLifecycleScreen(sp,lifecycle);
                TestSvg(null);
                if (targetView.StartsWith("MainWindowDesign") && mainVm.Dashboard is { } screen)
                {
                    var menu = window.GetVisualDescendants().OfType<Menu>().First();
                    var commands = menu.Items.OfType<MenuItem>().SelectMany(m => m.Items.OfType<MenuItem>()).ToArray();
                    if (!commands.Any(m => m.Command == screen.ToggleInspectorCommand) ||
                        !commands.Any(m => m.Command == screen.UndoCommand))
                        throw new Exception("Editor menu commands not bound");
                    screen.ToggleCanvasToolsCommand.Execute(null);
                    if (screen.ShowDesignerTools) throw new Exception("Canvas tools still visible");
                    screen.ToggleCanvasToolsCommand.Execute(null);
                }
                if (targetView.StartsWith("MainWindowDesign"))
                {
                    foreach (var panel in window.GetVisualDescendants().OfType<Panel>()
                        .Where(p => p.Name is "StatusGroups" or "DesignGroups"))
                        if (panel.GetVisualDescendants().OfType<Button>().Any(b => b.IsEffectivelyVisible &&
                            (b.Bounds.Height < mainVm.TargetHeight || (mainVm.Density == "Touch" && b.Bounds.Width < 46))))
                            throw new Exception("Density target missed");
                }
                TestThemeResources(sp);
                if (targetView.StartsWith("MainWindowDesign") && LayoutAudit.Check(window).Count > 0)
                    throw new Exception("Shell layout failed: " + string.Join(", ", LayoutAudit.Check(window)));
                var changeTest = TestProjectChanges();
                if (!changeTest.IsCompletedSuccessfully) throw changeTest.Exception?.GetBaseException() ?? new Exception("Project test pending");
            }
            Console.WriteLine("[UIValidation] SUCCESS: Artifacts generated successfully.");
            }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(60));
            if (edited != null)
            {
                await VerifySavedSceneAsync(edited);
                await TestAlarmHistoryAsync();
                await TestRecoveryAsync();
                await FinishLifecycleAsync(lifecycle);
                Console.WriteLine("[UIValidation] ALL AUTOMATED VALIDATIONS (57/57) PASSED SUCCESSFULLY!");
            }
            Environment.Exit(0);
        }
        catch (TimeoutException)
        {
            Console.Error.WriteLine("[UIValidation] TIMEOUT: Headless session exceeded 60 seconds.");
            Environment.Exit(2);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[UIValidation] VALIDATION ERROR: {ex}");
            Environment.Exit(1);
        }
    }

    private static void RunAutomatedValidations(MainViewModel mainVm, IServiceProvider sp)
    {
        Console.WriteLine("[UIValidation] Running automated validations...");
        RunTest01(mainVm, sp);
        RunTest02(mainVm, sp);
        RunTest03(mainVm, sp);
        RunTest04(mainVm, sp);
        RunTest05(mainVm, sp);
        RunTest06(mainVm, sp);
        RunTest07(mainVm, sp);
        RunTest08(mainVm, sp);
        RunTest09(mainVm, sp);
        RunTest10(mainVm, sp);
        RunTest11(mainVm, sp);
        RunTest12(mainVm, sp);
        RunTest13(mainVm, sp);
        RunTest14(mainVm, sp);
        RunTest15(mainVm, sp);
        RunTest16(mainVm, sp);
        RunTest17(mainVm, sp);
        RunTest18(mainVm, sp);
        RunTest19(mainVm, sp);
        RunTest20(mainVm, sp);
        RunTest21(mainVm, sp);
        RunTest22(mainVm, sp);
        RunTest23(mainVm, sp);
        RunTest24(mainVm, sp);
        RunTest25(mainVm, sp);
        RunTest26(mainVm, sp);
        RunTest27(mainVm, sp);
#if DEBUG
        RunTest28(mainVm, sp);
#endif
        RunTest29(mainVm, sp);
        RunTest30(mainVm, sp);
        RunTest31(mainVm, sp);
        RunTest32(mainVm, sp);
        RunTest33(mainVm, sp);
        RunTest34(mainVm, sp);
        RunTest35(mainVm, sp);
        RunTest36(mainVm, sp);
        RunTest37(mainVm, sp);
        TestSettingsSaveFailure();
#if DEBUG

#else
        Console.WriteLine("[UIValidation] ALL AUTOMATED VALIDATIONS (36/36) PASSED SUCCESSFULLY!");
#endif
    }

    private static VisualTreeNode DumpVisualTree(Visual visual, int currentDepth = 0)
    {
        var control = visual as Control;
        var node = new VisualTreeNode
        {
            Type = visual.GetType().Name,
            Name = control?.Name,
            Bounds = new BoundsDto
            {
                X = Math.Round(visual.Bounds.X, 2),
                Y = Math.Round(visual.Bounds.Y, 2),
                Width = Math.Round(visual.Bounds.Width, 2),
                Height = Math.Round(visual.Bounds.Height, 2)
            },
            IsVisible = visual.IsVisible
        };

        if (control != null)
        {
            node.Margin = new ThicknessDto
            {
                Left = control.Margin.Left,
                Top = control.Margin.Top,
                Right = control.Margin.Right,
                Bottom = control.Margin.Bottom
            };

            var paddingProp = control.GetType().GetProperty("Padding");
            if (paddingProp != null && paddingProp.GetValue(control) is Thickness pad)
            {
                node.Padding = new ThicknessDto
                {
                    Left = pad.Left,
                    Top = pad.Top,
                    Right = pad.Right,
                    Bottom = pad.Bottom
                };
            }
        }

        if (currentDepth < 60)
        {
            foreach (var child in visual.GetVisualChildren())
            {
                if (child is Visual vChild)
                {
                    node.Children.Add(DumpVisualTree(vChild, currentDepth + 1));
                }
            }
        }

        return node;
    }

    private static void EnsureAppIconGenerated()
    {
        try
        {
            var candidates = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "AvaloniaApplication1", "Assets", "app_icon.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "Assets", "app_icon.png"),
                Path.Combine(AppContext.BaseDirectory, "Assets", "app_icon.png"),
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "AvaloniaApplication1", "Assets", "app_icon.png")
            };

            var targetPath = candidates.FirstOrDefault(p => Directory.Exists(Path.GetDirectoryName(p))) 
                             ?? candidates[0];

            var targetDir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(targetDir) && !Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            // Create 256x256 icon with SkiaSharp
            using var surface = SkiaSharp.SKSurface.Create(new SkiaSharp.SKImageInfo(256, 256, SkiaSharp.SKColorType.Rgba8888, SkiaSharp.SKAlphaType.Premul));
            var canvas = surface.Canvas;
            canvas.Clear(SkiaSharp.SKColors.Transparent);

            // 1. Dark Rounded Background with gradient
            using (var bgPaint = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Shader = SkiaSharp.SKShader.CreateLinearGradient(
                    new SkiaSharp.SKPoint(0, 0),
                    new SkiaSharp.SKPoint(256, 256),
                    new[] { new SkiaSharp.SKColor(0x1F, 0x24, 0x30), new SkiaSharp.SKColor(0x0C, 0x0F, 0x14) },
                    null,
                    SkiaSharp.SKShaderTileMode.Clamp)
            })
            {
                canvas.DrawRoundRect(new SkiaSharp.SKRect(8, 8, 248, 248), 52, 52, bgPaint);
            }

            // 2. Glowing Neon Border
            using (var borderPaint = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Style = SkiaSharp.SKPaintStyle.Stroke,
                StrokeWidth = 4f,
                Shader = SkiaSharp.SKShader.CreateLinearGradient(
                    new SkiaSharp.SKPoint(0, 0),
                    new SkiaSharp.SKPoint(256, 256),
                    new[] { new SkiaSharp.SKColor(0x00, 0xE5, 0xFF), new SkiaSharp.SKColor(0x29, 0x79, 0xFF), new SkiaSharp.SKColor(0x00, 0xE6, 0x76) },
                    null,
                    SkiaSharp.SKShaderTileMode.Clamp)
            })
            {
                canvas.DrawRoundRect(new SkiaSharp.SKRect(8, 8, 248, 248), 52, 52, borderPaint);
            }

            // 3. Gauge Track (Dark ring)
            using (var trackPaint = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Style = SkiaSharp.SKPaintStyle.Stroke,
                StrokeWidth = 14f,
                StrokeCap = SkiaSharp.SKStrokeCap.Round,
                Color = new SkiaSharp.SKColor(0x2A, 0x33, 0x44)
            })
            {
                using var path = new SkiaSharp.SKPath();
                path.AddArc(new SkiaSharp.SKRect(44, 44, 212, 212), 135, 270);
                canvas.DrawPath(path, trackPaint);
            }

            // 4. Active Gauge Arc (Neon Cyan to Green)
            using (var arcPaint = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Style = SkiaSharp.SKPaintStyle.Stroke,
                StrokeWidth = 14f,
                StrokeCap = SkiaSharp.SKStrokeCap.Round,
                Shader = SkiaSharp.SKShader.CreateLinearGradient(
                    new SkiaSharp.SKPoint(44, 180),
                    new SkiaSharp.SKPoint(212, 100),
                    new[] { new SkiaSharp.SKColor(0x00, 0xE5, 0xFF), new SkiaSharp.SKColor(0x00, 0xE6, 0x76) },
                    null,
                    SkiaSharp.SKShaderTileMode.Clamp)
            })
            {
                using var path = new SkiaSharp.SKPath();
                path.AddArc(new SkiaSharp.SKRect(44, 44, 212, 212), 135, 195);
                canvas.DrawPath(path, arcPaint);
            }

            // 5. Central Industrial Icon (SCADA Flame/Sensor/Nodes & Core)
            // Center glowing node
            using (var centerGlow = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Color = new SkiaSharp.SKColor(0x00, 0xE5, 0xFF, 0x40)
            })
            {
                canvas.DrawCircle(128, 134, 44, centerGlow);
            }

            // Stylized Valve / Flange Triangles in center
            using (var valvePaint = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Style = SkiaSharp.SKPaintStyle.Fill,
                Shader = SkiaSharp.SKShader.CreateLinearGradient(
                    new SkiaSharp.SKPoint(80, 134),
                    new SkiaSharp.SKPoint(176, 134),
                    new[] { new SkiaSharp.SKColor(0x00, 0xE5, 0xFF), new SkiaSharp.SKColor(0x69, 0xF0, 0xAE) },
                    null,
                    SkiaSharp.SKShaderTileMode.Clamp)
            })
            {
                // Left triangle
                using var leftTri = new SkiaSharp.SKPath();
                leftTri.MoveTo(88, 114);
                leftTri.LineTo(128, 134);
                leftTri.LineTo(88, 154);
                leftTri.Close();
                canvas.DrawPath(leftTri, valvePaint);

                // Right triangle
                using var rightTri = new SkiaSharp.SKPath();
                rightTri.MoveTo(168, 114);
                rightTri.LineTo(128, 134);
                rightTri.LineTo(168, 154);
                rightTri.Close();
                canvas.DrawPath(rightTri, valvePaint);

                // Center actuator stem & circle
                canvas.DrawRect(124, 102, 8, 24, valvePaint);
                canvas.DrawCircle(128, 98, 10, valvePaint);
            }

            // 6. Text "HMI" at the bottom
            using (var font = new SkiaSharp.SKFont(SkiaSharp.SKTypeface.FromFamilyName("Arial", SkiaSharp.SKFontStyleWeight.Bold, SkiaSharp.SKFontStyleWidth.Normal, SkiaSharp.SKFontStyleSlant.Upright), 28f))
            using (var textPaint = new SkiaSharp.SKPaint
            {
                IsAntialias = true,
                Color = SkiaSharp.SKColors.White
            })
            {
                canvas.DrawText("HMI", 128, 206, SkiaSharp.SKTextAlign.Center, font, textPaint);
            }

            // Save to all target paths
            using var image = surface.Snapshot();
            using var data = image.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);

            foreach (var path in candidates)
            {
                try
                {
                    var dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    {
                        using var stream = File.OpenWrite(path);
                        data.SaveTo(stream);
                        Console.WriteLine($"[UIValidation] Generated app icon: {Path.GetFullPath(path)}");
                    }
                }
                catch { }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UIValidation] App icon generation notice: {ex.Message}");
        }
    }
}
