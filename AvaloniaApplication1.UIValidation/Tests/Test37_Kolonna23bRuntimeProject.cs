using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using AvaloniaApplication1;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Windows.Common;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void RunTest37(MainViewModel mainVm, IServiceProvider sp)
    {
        Console.WriteLine("[UIValidation] Testing Kolonna 23B runtime project (Test 37)...");
        var path = Path.Combine(AppContext.BaseDirectory, "config_kolonna23b.json");
        if (!File.Exists(path))
            path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "AvaloniaApplication1", "config_kolonna23b.json"));
        if (!File.Exists(path))
            throw new Exception($"config_kolonna23b.json not found at {path}");

        var cfg = JsonSerializer.Deserialize<HmiConfiguration>(File.ReadAllText(path))
            ?? throw new Exception("Failed to deserialize config_kolonna23b.json");
        if (cfg.SchemaVersion != 2 || cfg.Tags.Count != 161)
            throw new Exception($"Kolonna schema/tag count mismatch: schema={cfg.SchemaVersion}, tags={cfg.Tags.Count}");
        if (cfg.Project.StartupView != "Mimic" || cfg.Project.WindowWidth != 1805 || cfg.Project.WindowHeight != 1121)
            throw new Exception("Kolonna startup view or native window dimensions mismatch");
        if (new ProjectConfig().StartupView != "Dashboard" || new WidgetPosition().PixelWidth.HasValue ||
            new PumpConfig().DisplayStyle != "Standard" || new ContainerButtonConfig().DisplayStyle != "Standard" ||
            new VesselConfig().VesselStyle != "Cylinder")
            throw new Exception("Generic project compatibility defaults changed");

        var plc = cfg.Connections.SingleOrDefault(c => c.Id == "plc_kolonna23b")
            ?? throw new Exception("Kolonna PLC connection is missing");
        if (plc.Type != "ModbusTCP" || plc.Host != "192.168.140.77" || plc.Port != 502 ||
            plc.SlaveId != 1 || plc.PollIntervalMs != 250 || plc.ByteOrder != "CDAB")
            throw new Exception("Kolonna Modbus connection parameters mismatch");

        var tags = cfg.Tags.ToDictionary(t => t.TagId, StringComparer.Ordinal);
        AssertTag("DI_Stat_Run_Pump18g", "00001", "Bool");
        AssertTag("AI_T1_Temp_Tank22b", "40009", "Float32");
        AssertTag("rCubeTempSetpoint", "40213", "Float32");
        AssertTag("iCubeModeSelect", "40215", "UInt32");
        AssertTag("iSourceSelect", "40241", "UInt32");
        AssertTag("iSourceSelect_PID_TOP", "40243", "UInt32");

        var widgets = cfg.Mimic.Widgets;
        if (cfg.Mimic.CellSize != 10 || widgets.Count != 155)
            throw new Exception($"Kolonna mimic is incomplete: cell={cfg.Mimic.CellSize}, widgets={widgets.Count}");
        if (widgets.OfType<ValueDisplayConfig>().Count(w => !string.IsNullOrEmpty(w.Source.Address)) != 29)
            throw new Exception("Kolonna dynamic value display count mismatch");
        if (widgets.OfType<PumpConfig>().Count() != 3 || widgets.OfType<ValveConfig>().Count() != 4 ||
            widgets.OfType<ContainerButtonConfig>().Count() != 3 || widgets.OfType<TankConfig>().Count() != 8 ||
            widgets.OfType<VesselConfig>().Count() != 19 || widgets.OfType<PipeConfig>().Count() != 66)
            throw new Exception("Kolonna equipment count mismatch");

        var allWidgets = Flatten(widgets).ToList();
        if (allWidgets.Select(w => w.Id).Distinct().Count() != allWidgets.Count)
            throw new Exception("Kolonna widget IDs are not unique");
        foreach (var widget in allWidgets)
            ValidateSources(widget);

        var statePanels = widgets.OfType<StatePanelConfig>().ToList();
        if (statePanels.Count != 3)
            throw new Exception("Kolonna automatic-mode state panels are incomplete");
        var statePanel = statePanels.SingleOrDefault(p => p.Position.PixelWidth == 599)
            ?? throw new Exception("Kolonna automatic-mode state panel is missing");
        if (statePanel.Source.TagId != "xCubeAutoStart" || statePanel.Position.PixelHeight != 439 ||
            statePanel.Position.Row != 27.5 || statePanel.Position.Col != 33.8)
            throw new Exception("Kolonna automatic-mode state panel mapping or native canvas offset mismatch");
        var pidText = statePanels.SingleOrDefault(p => p.Text.StartsWith("Активно ПИД", StringComparison.Ordinal))
            ?? throw new Exception("Kolonna active PID text is missing");
        var regulatorFrame = statePanels.SingleOrDefault(p => p.Position.PixelWidth == 118)
            ?? throw new Exception("Kolonna regulator frame is missing");
        if (pidText.Source.TagId != "xCubeAutoStart" || regulatorFrame.Source.TagId != "xCubeAutoStart" ||
            regulatorFrame.BorderColor != "#FFF51111" || regulatorFrame.Position.PixelHeight != 40)
            throw new Exception("Kolonna PID status mapping mismatch");
        foreach (var regulator in widgets.OfType<ContainerButtonConfig>())
        {
            if (regulator.DisplayStyle != "NativeRegulator" || string.IsNullOrEmpty(regulator.Source.Address) ||
                string.IsNullOrWhiteSpace(regulator.Title) || regulator.Title.Contains("ПОДДЕРЖАНИЕ ТЕМПЕРАТУРЫ", StringComparison.Ordinal))
                throw new Exception($"Kolonna native regulator mapping mismatch: {regulator.Title}");
        }

        var nativeValue = widgets.OfType<ValueDisplayConfig>().FirstOrDefault(w => w.Title == "T 22б")
            ?? throw new Exception("Kolonna native value block is missing");
        if (nativeValue.Position.PixelWidth != 74 || nativeValue.Position.PixelHeight != 40 ||
            nativeValue.LayoutMode != "NativeValueBlock")
            throw new Exception("Kolonna native value block dimensions/layout mismatch");

        foreach (var pump in widgets.OfType<PumpConfig>())
        {
            if (pump.DisplayStyle != "NativeHorizontal" || pump.ControlMode != PumpControlMode.CombinedVfd || pump.StatusWordMap.Count != 7 ||
                pump.Position.PixelHeight != 96 ||
                string.IsNullOrEmpty(pump.Source.Address) || string.IsNullOrEmpty(pump.ModeSource?.Address) ||
                string.IsNullOrEmpty(pump.SetpointSource?.Address) || string.IsNullOrEmpty(pump.FrequencyFeedbackSource?.Address) ||
                string.IsNullOrEmpty(pump.CurrentFeedbackSource?.Address) || string.IsNullOrEmpty(pump.StatusWordSource?.Address))
                throw new Exception($"Incomplete VFD mapping: {pump.Title}");
        }
        foreach (var valve in widgets.OfType<ValveConfig>())
        {
            if (!valve.UseNativeLayout || valve.ShowTitle || valve.Position.PixelWidth != 30 ||
                valve.Position.PixelHeight != 54 || valve.ValveType != "Regulating" || string.IsNullOrEmpty(valve.Source.Address) ||
                string.IsNullOrEmpty(valve.FeedbackSource?.Address) || string.IsNullOrEmpty(valve.ModeSource?.Address))
                throw new Exception($"Incomplete regulating valve mapping: {valve.Title}");
        }

        if (!widgets.OfType<ValueDisplayConfig>().Any(w => w.StaticText == "TV23Б"))
            throw new Exception("Kolonna reflux valve caption is missing");

        var label = widgets.OfType<ValueDisplayConfig>().FirstOrDefault(w => w.StaticText == "23д")
            ?? throw new Exception("Kolonna static mimic labels were not generated");
        using (var core = new MockDataCoreService())
        using (var labelVm = new ValueDisplayViewModel(label, core, new ProjectContextService()))
        {
            if (labelVm.DisplayValue != "23д")
                throw new Exception($"Static ValueDisplay failed: {labelVm.DisplayValue}");
        }
        var vessels = widgets.OfType<VesselConfig>().ToList();
        if (vessels.Count(w => w.VesselStyle == "Cylinder") != 7 || vessels.Count(w => w.VesselStyle == "Funnel") != 2 ||
            vessels.SingleOrDefault(w => w.Text == "23б") == null || vessels.Count(w => w.Rotation == 90) != 1 ||
            !vessels.Any(w => w.Text.Contains("23e", StringComparison.Ordinal) && w.Text.Contains("/1", StringComparison.Ordinal)) ||
            widgets.OfType<PipeConfig>().Count(w => w.EndFitting == "Arrow") != 11)
            throw new Exception("Kolonna native vessel mapping mismatch");

        if (!new TankConfig().ShowValue || widgets.OfType<TankConfig>().Count(w => !w.ShowValue) != 8 ||
            widgets.OfType<TankConfig>().Count(w => w.VesselStyle == "Circular") != 5 ||
            widgets.OfType<TankConfig>().Count(w => w.VesselStyle == "Gauge") != 3 ||
            widgets.OfType<TankConfig>().Count(w => (w.VesselStyle is "Gauge" or "Circular") && w.FillColor != "#FF009CFF") != 0)
            throw new Exception("Tank native instrument mapping mismatch");

        void AssertTag(string id, string address, string dataType)
        {
            if (!tags.TryGetValue(id, out var tag) || tag.Address != address || tag.DataType != dataType || tag.ConnId != plc.Id)
                throw new Exception($"Kolonna tag mismatch: {id}; expected {address}/{dataType}");
        }

        void ValidateSources(WidgetConfig widget)
        {
            var sources = new List<DataSourceConfig?> { widget.Source };
            switch (widget)
            {
                case PumpConfig pump:
                    sources.AddRange(new[] { pump.ModeSource, pump.FeedbackSource, pump.SetpointSource,
                        pump.FrequencyFeedbackSource, pump.CurrentFeedbackSource, pump.StatusWordSource });
                    break;
                case ValveConfig valve:
                    sources.AddRange(new[] { valve.FeedbackSource, valve.ClosedFeedbackSource, valve.ModeSource });
                    break;
            }
            foreach (var source in sources.Where(s => s != null && !string.IsNullOrEmpty(s.Address)))
            {
                if (source!.TagId == null || !tags.TryGetValue(source.TagId, out var tag) ||
                    tag.Address != source.Address || tag.DataType != source.DataType || tag.ConnId != source.ConnId)
                    throw new Exception($"Broken source in {widget.Title}: {source.TagId}/{source.Address}");
            }
        }
    }

    private static IEnumerable<WidgetConfig> Flatten(IEnumerable<WidgetConfig> widgets)
    {
        foreach (var widget in widgets)
        {
            yield return widget;
            if (widget is ContainerButtonConfig container)
            {
                foreach (var child in Flatten(container.Children))
                    yield return child;
            }
        }
    }
}
