using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AvaloniaApplication1.Controls.Primitives;

namespace AvaloniaApplication1.Models.Config
{
    public class HmiConfiguration
    {
        public List<GraphicConfig> Symbols { get; set; } = new();
        public int SchemaVersion { get; set; } = 1;
        public string Theme { get; set; } = "Dark";
        public ProjectConfig Project { get; set; } = new();
        public SecurityConfig Security { get; set; } = new();
        public List<ConnectionConfig> Connections { get; set; } = new();
        public List<TagDefinition> Tags { get; set; } = new();
        public List<BridgeRuleConfig> BridgeRules { get; set; } = new();
        public DashboardConfig Dashboard { get; set; } = new();
        public DashboardConfig Mimic { get; set; } = new();
        public PipingPresetsConfig PipingPresets { get; set; } = new();
    }

    public class ProjectConfig
    {
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = "1.0.0";
        public List<int> TagColumnOrder { get; set; } = new();
        public List<int> TagColumnWidths { get; set; } = new();
        public string InterfaceDensity { get; set; } = "Comfortable";
        public bool IsCompactMode { get; set; } = false;
        public string Theme { get; set; } = "Dark";
        public string StartupView { get; set; } = "Dashboard";
        public double WindowWidth { get; set; } = 1400;
        public double WindowHeight { get; set; } = 900;
        public PipingPresetsConfig PipingPresets { get; set; } = new();
    }

    public class PipingPresetsConfig
    {
        public double DefaultPipeThickness { get; set; } = 12.0;
        public int DefaultValveSize { get; set; } = 4;
        public List<double> StandardPipeThicknesses { get; set; } = new() { 4.0, 8.0, 12.0, 16.0 };
        public List<int> StandardValveSizes { get; set; } = new() { 2, 3, 4, 6 };
    }

    public class SecurityConfig
    {
        public bool RequirePasswordForDesignMode { get; set; } = false;
        public string DesignModePassword { get; set; } = "1234";
    }

    public class ConnectionConfig
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; 
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;
        public int PollIntervalMs { get; set; } = 500;
        public string ByteOrder { get; set; } = "ABCD"; 
        public byte SlaveId { get; set; } = 1;
    }

    public class BridgeRuleConfig
    {
        public string Name { get; set; } = string.Empty;
        public BridgeEndpoint Source { get; set; } = new();
        public BridgeEndpoint Destination { get; set; } = new();
        public string Direction { get; set; } = "SrcToDst"; 
    }

    public class BridgeEndpoint
    {
        public string? TagId { get; set; }
        public string ConnId { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }

    public class DashboardConfig
    {
        public int CellSize { get; set; } = 160;
        public double ZoomScale { get; set; } = 1.0;
        public List<WidgetConfig> Widgets { get; set; } = new();
    }

    [JsonConverter(typeof(WidgetJsonConverter))]
    public abstract class WidgetConfig
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Type { get; set; } = string.Empty; 
        public string Title { get; set; } = string.Empty;
        public DataSourceConfig Source { get; set; } = new();
        public WidgetPosition Position { get; set; } = new();

        // Responsive typography & layout properties
        public double FontSize { get; set; } = 0;              // 0 = auto-scale from cell size
        public bool AutoScaleText { get; set; } = true;         // Wrap in Viewbox
        public bool ShowTitle { get; set; } = true;             // Show / hide title
        public bool ShowBorder { get; set; } = true;            // Background panel border
        public string LabelPosition { get; set; } = "Default";  // Default | Top | Bottom | Left | Right | Inside | Hidden
        public bool CompactMode { get; set; } = false;
        public string? GroupId { get; set; }
        public string EditorLayer { get; set; } = "Основной";
        public bool LayerLocked { get; set; }
        public bool LayerHidden { get; set; }
    }

    // Generic fallback for unknown widgets
    public class WidgetConfigBase : WidgetConfig { }

    public class ValueDisplayConfig : WidgetConfig
    {
        public ValueDisplayConfig() { Type = "ValueDisplay"; }
        public string Format { get; set; } = "{0}";
        public string ValueColor { get; set; } = string.Empty;
        public double ValueFontSize { get; set; } = 0;
        public string LayoutMode { get; set; } = "Vertical";    // Vertical | Horizontal | ValueOnly
        public string Unit { get; set; } = string.Empty;
        // Optional static label mode for runtime-generated mimic text (no tag source required).
        public string StaticText { get; set; } = string.Empty;
    }

    public class PilotLightConfig : WidgetConfig
    {
        public PilotLightConfig() { Type = "PilotLight"; }
        public string TrueColor { get; set; } = "#00FF00";
        public string FalseColor { get; set; } = "#440000";
    }

    public class StatePanelConfig : WidgetConfig
    {
        public StatePanelConfig() { Type = "StatePanel"; }
        public string Fill { get; set; } = "#2A579A";
        public string BorderColor { get; set; } = "#FF000000";
        public double BorderThickness { get; set; } = 1;
        public double CornerRadius { get; set; } = 0;
        public bool VisibleWhen { get; set; } = true;
        public string Text { get; set; } = string.Empty;
        public string Foreground { get; set; } = "#FF000000";
        public double TextFontSize { get; set; } = 12;
        public double TextPadding { get; set; } = 0;
    }

    public class ContainerButtonConfig : WidgetConfig
    {
        public ContainerButtonConfig() { Type = "ContainerButton"; }
        public int CellSize { get; set; } = 40;
        public double ZoomScale { get; set; } = 1.0;
        public List<WidgetConfig> Children { get; set; } = new();
        public string DisplayStyle { get; set; } = "Standard";
        public string Background { get; set; } = "#FF005A9E";
        public string ActiveBackground { get; set; } = "#FF005A9E";
        public string Foreground { get; set; } = "#FFFFFFFF";
    }

    public class CommandButtonConfig : WidgetConfig
    {
        public CommandButtonConfig() { Type = "CommandButton"; }
        // Toggle | Momentary | Latching | ToggleSwitch
        public string ButtonMode    { get; set; } = "Toggle";
        // Labels
        public string LabelOn       { get; set; } = "ВКЛ";
        public string LabelOff      { get; set; } = "ВЫКЛ";
        // Colors
        public string ColorOn       { get; set; } = "#00AA44";
        public string ColorOff      { get; set; } = "#AA2200";
        public bool ShowIconOnly    { get; set; } = false;
        public string Icon          { get; set; } = string.Empty;
        public double CornerRadius  { get; set; } = 6;
        // ToggleSwitch styles: Pill | Rocker | Lever
        public string SwitchStyle   { get; set; } = "Pill";
        // Orientation: Horizontal | Vertical
        public string Orientation   { get; set; } = "Horizontal";
        public bool RequireConfirmation { get; set; } = false;
    }

    public class SliderConfig : WidgetConfig
    {
        public SliderConfig() { Type = "Slider"; }
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;
    }

    public class SetValueConfig : WidgetConfig
    {
        public SetValueConfig() { Type = "SetValue"; }
        public string Format { get; set; } = "{0}";
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;
        public string ValueColor { get; set; } = string.Empty;
        public double ValueFontSize { get; set; } = 0;
        public string Unit { get; set; } = string.Empty;
        public string LayoutMode { get; set; } = "Vertical";
    }

    public class RealTimeTrendConfig : WidgetConfig
    {
        public RealTimeTrendConfig()
        {
            Type = "RealTimeTrend";
            EnsureDefaultPen();
        }

        // Legacy fields for backward compatibility
        public string Format { get; set; } = "{0:F1}";
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;

        // Multi-Pen configuration
        public List<TrendPenConfig> Pens { get; set; } = new();

        // Scaling & Axes
        public string ScalingMode { get; set; } = "DualAxis"; // "DualAxis" or "Individual"
        public int TimeWindowSeconds { get; set; } = 60; // 60, 300, 900, 1800, 3600

        // Setpoint & Limit Thresholds
        public bool ShowSetpoint { get; set; } = false;
        public double SetpointValue { get; set; } = 50.0;

        public bool ShowWarningLimits { get; set; } = false;
        public double WarningHigh { get; set; } = 80.0;
        public double WarningLow { get; set; } = 20.0;

        public bool ShowAlarmLimits { get; set; } = false;
        public double AlarmHigh { get; set; } = 90.0;
        public double AlarmLow { get; set; } = 10.0;

        // Legend Display Options
        public bool ShowLegendTable { get; set; } = true;
        public bool ShowLegendLatestValue { get; set; } = true;
        public bool ShowLegendMinMax { get; set; } = true;
        public bool ShowLegendUnits { get; set; } = true;

        // Interactive Crosshair Inspection
        public bool EnableCrosshair { get; set; } = true;

        public void EnsureDefaultPen()
        {
            if (Pens == null)
            {
                Pens = new List<TrendPenConfig>();
            }

            if (Pens.Count == 0)
            {
                Pens.Add(new TrendPenConfig
                {
                    Id = Guid.NewGuid(),
                    Name = string.IsNullOrWhiteSpace(Title) ? "Перо 1" : Title,
                    Source = Source != null 
                        ? new DataSourceConfig { ConnId = Source.ConnId, Address = Source.Address, DataType = Source.DataType, TagId = Source.TagId } 
                        : new DataSourceConfig(),
                    ColorHex = "#00FFCC",
                    Thickness = 2.0,
                    StrokeStyle = "Solid",
                    InterpolationMode = "Linear",
                    YAxisBinding = "Left",
                    MinValue = MinValue,
                    MaxValue = MaxValue > MinValue ? MaxValue : (MinValue >= 100.0 ? MinValue + 10.0 : 100.0),
                    AutoScale = false,
                    Units = "",
                    Format = string.IsNullOrWhiteSpace(Format) ? "{0:F1}" : Format,
                    IsVisible = true
                });
            }
        }
    }

    public class PipeConfig : WidgetConfig
    {
        public PipeConfig() { Type = "Pipe"; }
        public string PipePoints { get; set; } = string.Empty;
        public string ActiveColor { get; set; } = string.Empty;
        public string InactiveColor { get; set; } = string.Empty;
        public bool ShowFlanges { get; set; } = true;
        public double Thickness { get; set; } = 12.0;
        public double BendRadius { get; set; }
        public string StartFitting { get; set; } = "None";
        public string EndFitting { get; set; } = "None";
    }

    public class ValveConfig : WidgetConfig
    {
        public ValveConfig() { Type = "Valve"; }
        public bool UseNativeLayout { get; set; }
        public string ValveType { get; set; } = "CutOff";
        public string ActiveColor { get; set; } = string.Empty;
        public string InactiveColor { get; set; } = string.Empty;
        public DataSourceConfig? FeedbackSource { get; set; }
        public DataSourceConfig? ClosedFeedbackSource { get; set; }
        public bool IsVertical { get; set; } = false;
        public string ActuatorType { get; set; } = "Solenoid";
        public int Rotation { get; set; } = 0;
        public bool AlarmDisabled { get; set; } = false;
        public double Tolerance { get; set; } = 10.0;
        public DataSourceConfig? ModeSource { get; set; }
        public bool ShowStatusText { get; set; } = true;
        public double LabelOffset { get; set; } = 0;
    }

    public class VesselConfig : WidgetConfig
    {
        public VesselConfig() { Type = "Vessel"; }
        public string VesselStyle { get; set; } = "Cylinder"; // Cylinder | Horizontal | Funnel | CapTop | CapBottom
        public string Text { get; set; } = string.Empty;
        public string TextColor { get; set; } = "#FF263238";
        public double Rotation { get; set; } = 0;
        public string StartFitting { get; set; } = "None";
        public string EndFitting { get; set; } = "None";
    }

    public class TankConfig : WidgetConfig
    {
        public TankConfig() { Type = "Tank"; }
        public string Format { get; set; } = "{0}";
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;
        public double AlarmHigh { get; set; } = 90;
        public double AlarmLow { get; set; } = 10;
        public bool ShowAlarmMarkers { get; set; } = true;
        public bool ShowValue { get; set; } = true;
        public string VesselStyle { get; set; } = "Cylindrical"; // Cylindrical | Rectangular | Circular | Gauge
        public string FillColor { get; set; } = string.Empty;
        public string ValueColor { get; set; } = string.Empty;
        public double ValueFontSize { get; set; } = 0;
        public bool LabelInside { get; set; } = false;
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PumpControlMode
    {
        Discrete,
        DiscreteWithFeedback,
        CombinedVfd
    }

    public class StatusBitMapping
    {
        public int BitIndex { get; set; }
        public string Text { get; set; } = string.Empty;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public StatusSeverity Severity { get; set; } = StatusSeverity.Normal;

        public string CustomColorHex { get; set; } = string.Empty;
    }

    public class PumpConfig : WidgetConfig
    {
        public PumpConfig() { Type = "Pump"; }
        public string ActiveColor { get; set; } = string.Empty;
        public string InactiveColor { get; set; } = string.Empty;
        public double ControlWindowWidth { get; set; } = 0;
        public double ControlWindowHeight { get; set; } = 0;
        public bool ShowStatusText { get; set; } = true;
        public string DisplayStyle { get; set; } = "Standard";

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PumpControlMode ControlMode { get; set; } = PumpControlMode.Discrete;

        public DataSourceConfig? ModeSource { get; set; }
        public DataSourceConfig? FeedbackSource { get; set; }
        public DataSourceConfig? SetpointSource { get; set; }
        public DataSourceConfig? FrequencyFeedbackSource { get; set; }
        public DataSourceConfig? CurrentFeedbackSource { get; set; }
        public DataSourceConfig? StatusWordSource { get; set; }

        public string FrequencyUnit { get; set; } = "Hz";
        public double MinFrequency { get; set; } = 0.0;
        public double MaxFrequency { get; set; } = 50.0;
        public int Rotation { get; set; } = 0;

        public List<StatusBitMapping> StatusWordMap { get; set; } = new();
    }

    public class HeatExchangerConfig : WidgetConfig
    {
        public HeatExchangerConfig() { Type = "HeatExchanger"; }
        public string ExchangerType { get; set; } = "ShellAndTube"; // ShellAndTube | Plate
        public DataSourceConfig? SecondarySource { get; set; }
        public string Format { get; set; } = "{0:F1} °C";
        public string ActiveColor { get; set; } = "#00FFCC";
        public string InactiveColor { get; set; } = "#777777";
        public bool ShowFlanges { get; set; } = true;
    }

    public class ReactorConfig : WidgetConfig
    {
        public ReactorConfig() { Type = "Reactor"; }
        public DataSourceConfig? AgitatorSource { get; set; }
        public DataSourceConfig? AgitatorFeedbackSource { get; set; }
        public DataSourceConfig? TempSource { get; set; }
        public DataSourceConfig? TempSetpointSource { get; set; }
        public DataSourceConfig? ModeSource { get; set; }
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;
        public double MinTemp { get; set; } = 0;
        public double MaxTemp { get; set; } = 200;
        public double HighTempAlarm { get; set; } = 150;
        public double HighLevelAlarm { get; set; } = 90;
        public double LowLevelAlarm { get; set; } = 10;
        public string Format { get; set; } = "{0:F1} %";
        public bool HasJacket { get; set; } = true;
        public string ActiveColor { get; set; } = "#00FF00";
        public string InactiveColor { get; set; } = "#555555";
    }

    public class LevelSensorConfig : WidgetConfig
    {
        public LevelSensorConfig() { Type = "LevelSensor"; }
        public string SensorType { get; set; } = "Radar"; // Radar | Ultrasonic | Hydrostatic
        public string TagNumber { get; set; } = "LT-101";
        public string Unit { get; set; } = "%";
        public string Format { get; set; } = "{0:F1}";
        public double MinValue { get; set; } = 0;
        public double MaxValue { get; set; } = 100;
        public double AlarmHigh { get; set; } = 90;
        public double AlarmLow { get; set; } = 10;
        public string ValueColor { get; set; } = "#FFFFFF";
    }

    public class DataSourceConfig
    {
        public string? TagId { get; set; }
        public string ConnId { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
    }

    public class WidgetPosition
    {
        public double Row { get; set; } = 0;
        public double Col { get; set; } = 0;
        public int SizeX { get; set; } = 1;
        public int SizeY { get; set; } = 1;
        public double? PixelWidth { get; set; }
        public double? PixelHeight { get; set; }
    }
}
