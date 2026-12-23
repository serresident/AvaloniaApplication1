using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Windows.Tags;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using AvaloniaApplication1.Controls.Primitives;
using AvaloniaApplication1.Models.Config;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common
{
    public partial class StatusBitMappingItem : ObservableObject
    {
        [ObservableProperty] private int _bitIndex;
        [ObservableProperty] private string _text = string.Empty;
        [ObservableProperty] private StatusSeverity _severity = StatusSeverity.Normal;
        [ObservableProperty] private string _customColorHex = string.Empty;
    }

    public partial class WidgetEditorViewModel : ViewModelBase
    {
        // --- Widget Type ---
        public string[] AvailableWidgetTypes => WidgetTypes.All;

        [ObservableProperty]
        private string _selectedWidgetType = WidgetTypes.All[0];

        [ObservableProperty]
        private string _title = string.Empty;

        // --- Position ---
        [ObservableProperty]
        private double _row;

        [ObservableProperty]
        private double _col;

        [ObservableProperty]
        private int _sizeX = 1;

        [ObservableProperty]
        private int _sizeY = 1;

        private bool _loadingDimensions;

        partial void OnSizeXChanged(int value)
        {
            if (!_loadingDimensions && SelectedWidgetType == "Valve" && SizeY != value)
            {
                SizeY = value;
            }
        }

        partial void OnSizeYChanged(int value)
        {
            if (!_loadingDimensions && SelectedWidgetType == "Valve" && SizeX != value)
            {
                SizeX = value;
            }
        }

        // --- Data Source ---
        public List<string> AvailableConnections { get; }
        public List<AvaloniaApplication1.Models.TagDefinition> AvailableTags { get; } = new();

        [ObservableProperty]
        private AvaloniaApplication1.Models.TagDefinition? _selectedTag;

        [ObservableProperty]
        private string? _selectedTagId;

        public Services.IDialogService? DialogService { get; set; }

        partial void OnSelectedTagChanged(AvaloniaApplication1.Models.TagDefinition? value)
        {
            ApplyTag(value);
        }

        public void ApplyTag(AvaloniaApplication1.Models.TagDefinition? value)
        {
            if (value != null)
            {
                if (SelectedTag != value)
                {
                    SelectedTag = value;
                }
                SelectedTagId = value.TagId;
                if (!string.IsNullOrEmpty(value.ConnId)) SelectedConnectionId = value.ConnId;
                if (!string.IsNullOrEmpty(value.Address)) Address = value.Address;
                if (!string.IsNullOrEmpty(value.DataType)) SelectedDataType = value.DataType;

                // Auto-populate Title if empty or default
                if (string.IsNullOrWhiteSpace(Title) || Title == "Новый виджет")
                {
                    Title = value.Name;
                }

                // Auto-populate Unit / Format
                if (!string.IsNullOrWhiteSpace(value.Unit))
                {
                    if (string.IsNullOrWhiteSpace(Format) || Format == "{0}")
                    {
                        Format = $"{{0:F1}} {value.Unit}";
                    }
                }
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseTagsAsync()
        {
            if (DialogService == null) return;
            string? targetType = null;
            if (SelectedWidgetType == "PilotLight" || SelectedWidgetType == "CommandButton" || (SelectedWidgetType == "Valve" && SelectedValveType == "CutOff"))
            {
                targetType = "Bool";
            }
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, SelectedTagId, targetType);
            if (picked != null)
            {
                ApplyTag(picked);
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseFeedbackTagAsync()
        {
            if (DialogService == null) return;
            var targetType = (SelectedWidgetType == "Pump" || (SelectedWidgetType == "Valve" && SelectedValveType == "CutOff")) ? "Bool" : null;
            var currentTagId = !string.IsNullOrEmpty(FeedbackAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(FeedbackConnectionId) || t.ConnId == FeedbackConnectionId) && t.Address == FeedbackAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, targetType);
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                FeedbackConnectionId = picked.ConnId;
                FeedbackAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task PickFeedbackTagAsync() => await BrowseFeedbackTagAsync();

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseClosedFeedbackTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(ClosedFeedbackAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(ClosedFeedbackConnectionId) || t.ConnId == ClosedFeedbackConnectionId) && t.Address == ClosedFeedbackAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, "Bool");
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                ClosedFeedbackConnectionId = picked.ConnId;
                ClosedFeedbackAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task PickClosedFeedbackTagAsync() => await BrowseClosedFeedbackTagAsync();

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseModeTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(ModeAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(ModeConnectionId) || t.ConnId == ModeConnectionId) && t.Address == ModeAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, "Bool");
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                ModeConnectionId = picked.ConnId;
                ModeAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task PickModeTagAsync() => await BrowseModeTagAsync();

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowsePumpSetpointTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(PumpSetpointAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(PumpSetpointConnectionId) || t.ConnId == PumpSetpointConnectionId) && t.Address == PumpSetpointAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, null);
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                PumpSetpointConnectionId = picked.ConnId;
                PumpSetpointAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowsePumpFreqFeedbackTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(PumpFreqFeedbackAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(PumpFreqFeedbackConnectionId) || t.ConnId == PumpFreqFeedbackConnectionId) && t.Address == PumpFreqFeedbackAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, null);
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                PumpFreqFeedbackConnectionId = picked.ConnId;
                PumpFreqFeedbackAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowsePumpCurrentFeedbackTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(PumpCurrentFeedbackAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(PumpCurrentFeedbackConnectionId) || t.ConnId == PumpCurrentFeedbackConnectionId) && t.Address == PumpCurrentFeedbackAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, null);
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                PumpCurrentFeedbackConnectionId = picked.ConnId;
                PumpCurrentFeedbackAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowsePumpStatusWordTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(PumpStatusWordAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(PumpStatusWordConnectionId) || t.ConnId == PumpStatusWordConnectionId) && t.Address == PumpStatusWordAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, null);
            if (picked != null)
            {
                if (!string.IsNullOrEmpty(picked.ConnId) && !AvailableConnections.Contains(picked.ConnId))
                {
                    AvailableConnections.Add(picked.ConnId);
                    OnPropertyChanged(nameof(AvailableConnections));
                }
                PumpStatusWordConnectionId = picked.ConnId;
                PumpStatusWordAddress = picked.Address;
            }
        }

        [ObservableProperty]
        private string? _selectedConnectionId;

        [ObservableProperty]
        private string _address = string.Empty;

        public string[] AvailableDataTypes => DataTypes.All;

        [ObservableProperty]
        private string _selectedDataType = DataTypes.All[0];

        // --- Layout, Typography & Adaptability ---
        [ObservableProperty]
        private bool _showTitle = true;

        [ObservableProperty]
        private bool _showBorder = true;

        [ObservableProperty]
        private bool _autoScaleText = true;

        [ObservableProperty]
        private double _customFontSize = 0;

        public string[] AvailableLabelPositions => new[] { "Bottom", "Top", "Left", "Right", "Inside", "None" };

        [ObservableProperty]
        private string _selectedLabelPosition = "Bottom";

        [ObservableProperty]
        private bool _compactMode = false;

        [ObservableProperty]
        private bool _showStatusText = true;

        // --- Pump Production Settings ---
        [ObservableProperty]
        private bool _showPumpSettings;

        public PumpControlMode[] AvailablePumpControlModes => new[]
        {
            PumpControlMode.Discrete,
            PumpControlMode.DiscreteWithFeedback,
            PumpControlMode.CombinedVfd
        };

        [ObservableProperty]
        private PumpControlMode _selectedPumpControlMode = PumpControlMode.Discrete;

        public bool IsPumpFeedbackMode => SelectedPumpControlMode == PumpControlMode.DiscreteWithFeedback || SelectedPumpControlMode == PumpControlMode.CombinedVfd;
        public bool IsPumpVfdMode => SelectedPumpControlMode == PumpControlMode.CombinedVfd;

        partial void OnSelectedPumpControlModeChanged(PumpControlMode value)
        {
            OnPropertyChanged(nameof(IsPumpFeedbackMode));
            OnPropertyChanged(nameof(IsPumpVfdMode));
        }

        [ObservableProperty] private string? _pumpSetpointConnectionId;
        [ObservableProperty] private string _pumpSetpointAddress = string.Empty;
        [ObservableProperty] private string? _pumpFreqFeedbackConnectionId;
        [ObservableProperty] private string _pumpFreqFeedbackAddress = string.Empty;
        [ObservableProperty] private string? _pumpCurrentFeedbackConnectionId;
        [ObservableProperty] private string _pumpCurrentFeedbackAddress = string.Empty;
        [ObservableProperty] private string? _pumpStatusWordConnectionId;
        [ObservableProperty] private string _pumpStatusWordAddress = string.Empty;
        [ObservableProperty] private string _pumpFrequencyUnit = "Hz";
        public string[] AvailableFrequencyUnits => new[] { "Hz", "%" };
        [ObservableProperty] private double _pumpMinFrequency = 0.0;
        [ObservableProperty] private double _pumpMaxFrequency = 50.0;

        public ObservableCollection<StatusBitMappingItem> PumpStatusWordMap { get; } = new();
        public StatusSeverity[] AvailableStatusSeverities => new[] { StatusSeverity.Normal, StatusSeverity.Info, StatusSeverity.Warning, StatusSeverity.Fault };

        [RelayCommand]
        private void AddStatusBitMapping()
        {
            var nextBit = PumpStatusWordMap.Count > 0 ? Math.Min(15, PumpStatusWordMap.Max(x => x.BitIndex) + 1) : 0;
            PumpStatusWordMap.Add(new StatusBitMappingItem
            {
                BitIndex = nextBit,
                Text = $"Бит {nextBit}",
                Severity = StatusSeverity.Normal
            });
        }

        [RelayCommand]
        private void RemoveStatusBitMapping(StatusBitMappingItem? item)
        {
            if (item != null)
                PumpStatusWordMap.Remove(item);
        }

        // --- Tank & LevelSensor Production Settings ---
        [ObservableProperty] private bool _showTankSettings;
        [ObservableProperty] private string _tankVesselStyle = "Cylindrical";
        public string[] AvailableTankVesselStyles => new[] { "Cylindrical", "Rectangular", "Circular", "Gauge" };
        [ObservableProperty] private bool _tankShowAlarmMarkers = true;
        [ObservableProperty] private bool _tankShowValue = true;
        [ObservableProperty] private double _tankAlarmHigh = 90.0;
        [ObservableProperty] private double _tankAlarmLow = 10.0;

        [ObservableProperty] private bool _showLevelSensorSettings;
        [ObservableProperty] private string _levelSensorType = "Radar";
        public string[] AvailableLevelSensorTypes => new[] { "Radar", "Ultrasonic", "Float", "Hydrostatic" };
        [ObservableProperty] private string _levelTagNumber = "LT-101";
        [ObservableProperty] private string _levelUnit = "%";
        [ObservableProperty] private double _levelAlarmHigh = 90.0;
        [ObservableProperty] private double _levelAlarmLow = 10.0;

        // --- Reactor Production Settings ---
        [ObservableProperty] private bool _showReactorSettings;
        [ObservableProperty] private bool _reactorHasJacket = true;
        [ObservableProperty] private double _reactorMinTemp = 0.0;
        [ObservableProperty] private double _reactorMaxTemp = 200.0;
        [ObservableProperty] private double _reactorHighTempAlarm = 150.0;
        [ObservableProperty] private double _reactorHighLevelAlarm = 90.0;
        [ObservableProperty] private double _reactorLowLevelAlarm = 10.0;
        [ObservableProperty] private string? _reactorAgitatorConnectionId;
        [ObservableProperty] private string _reactorAgitatorAddress = string.Empty;
        [ObservableProperty] private string? _reactorAgitatorFeedbackConnectionId;
        [ObservableProperty] private string _reactorAgitatorFeedbackAddress = string.Empty;
        [ObservableProperty] private string? _reactorTempConnectionId;
        [ObservableProperty] private string _reactorTempAddress = string.Empty;
        [ObservableProperty] private string? _reactorTempSetpointConnectionId;
        [ObservableProperty] private string _reactorTempSetpointAddress = string.Empty;

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseReactorAgitatorTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(ReactorAgitatorAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(ReactorAgitatorConnectionId) || t.ConnId == ReactorAgitatorConnectionId) && t.Address == ReactorAgitatorAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, "Bool");
            if (picked != null)
            {
                ReactorAgitatorConnectionId = picked.ConnId;
                ReactorAgitatorAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseReactorAgitatorFeedbackTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(ReactorAgitatorFeedbackAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(ReactorAgitatorFeedbackConnectionId) || t.ConnId == ReactorAgitatorFeedbackConnectionId) && t.Address == ReactorAgitatorFeedbackAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, "Bool");
            if (picked != null)
            {
                ReactorAgitatorFeedbackConnectionId = picked.ConnId;
                ReactorAgitatorFeedbackAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseReactorTempTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(ReactorTempAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(ReactorTempConnectionId) || t.ConnId == ReactorTempConnectionId) && t.Address == ReactorTempAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, null);
            if (picked != null)
            {
                ReactorTempConnectionId = picked.ConnId;
                ReactorTempAddress = picked.Address;
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowseReactorTempSetpointTagAsync()
        {
            if (DialogService == null) return;
            var currentTagId = !string.IsNullOrEmpty(ReactorTempSetpointAddress)
                ? AvailableTags.FirstOrDefault(t => (string.IsNullOrEmpty(ReactorTempSetpointConnectionId) || t.ConnId == ReactorTempSetpointConnectionId) && t.Address == ReactorTempSetpointAddress)?.TagId
                : null;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, currentTagId, null);
            if (picked != null)
            {
                ReactorTempSetpointConnectionId = picked.ConnId;
                ReactorTempSetpointAddress = picked.Address;
            }
        }

        [ObservableProperty]
        private double _labelOffset = 0;

        // --- Widget-specific: ValueDisplay ---
        [ObservableProperty]
        private string _format = "{0}";

        [ObservableProperty]
        private string _valueColor = string.Empty;

        [ObservableProperty]
        private double _valueFontSize;

        // --- Widget-specific: CommandButton ---
        public string[] AvailableButtonModes => ButtonModes.All;

        [ObservableProperty]
        private string _selectedButtonMode = ButtonModes.All[0];

        public string[] AvailableSwitchStyles => SwitchStyles.All;

        [ObservableProperty]
        private string _selectedSwitchStyle = SwitchStyles.All[0];

        public string[] AvailableOrientations => SwitchOrientations.All;

        [ObservableProperty]
        private string _selectedOrientation = SwitchOrientations.All[0];

        [ObservableProperty]
        private bool _isToggleSwitchSelected;

        [ObservableProperty]
        private bool _requireConfirmation;

        partial void OnSelectedButtonModeChanged(string value)
        {
            IsToggleSwitchSelected = SelectedWidgetType == "CommandButton" && value == "ToggleSwitch";
        }

        [ObservableProperty]
        private string _labelOn = "ВКЛ";

        [ObservableProperty]
        private string _labelOff = "ВЫКЛ";

        [ObservableProperty]
        private string _colorOn = "#00AA44";

        [ObservableProperty]
        private string _colorOff = "#AA2200";

        // --- Widget-specific: Slider ---
        [ObservableProperty]
        private double _minValue = 0;

        [ObservableProperty]
        private double _maxValue = 100;

        // --- Widget-specific: PilotLight ---
        [ObservableProperty]
        private string _trueColor = "#00FF00";

        [ObservableProperty]
        private string _falseColor = "#440000";

        // --- Widget-specific: Industrial / Mimic ---
        [ObservableProperty]
        private string _pipePoints = string.Empty;

        [ObservableProperty]
        private string _activeColor = "#00FF00";

        [ObservableProperty]
        private string _inactiveColor = "#FF0000";

        public string[] AvailableValveTypes => new[] { "CutOff", "Regulating" };

        [ObservableProperty]
        private string _selectedValveType = "CutOff";

        [ObservableProperty]
        private bool _showFlanges = true;

        [ObservableProperty]
        private double _thickness = 12.0;

        public string[] AvailableFittings => new[] { "None", "Flange", "Elbow90", "ElbowMinus90", "Elbow45", "ElbowMinus45" };

        [ObservableProperty]
        private string _selectedStartFitting = "None";

        [ObservableProperty]
        private string _selectedEndFitting = "None";

        // --- Widget-specific: Regulating Valve Feedback & Dual Limit Switches ---
        [ObservableProperty]
        private string? _feedbackConnectionId;

        [ObservableProperty]
        private string _feedbackAddress = string.Empty;

        [ObservableProperty]
        private string? _closedFeedbackConnectionId;

        [ObservableProperty]
        private string _closedFeedbackAddress = string.Empty;

        [ObservableProperty]
        private double _controlWindowWidth = 320;

        [ObservableProperty]
        private double _controlWindowHeight = 280;

        [ObservableProperty]
        private bool _showRegulatingSettings;

        [ObservableProperty]
        private bool _isVertical;

        public int[] AvailableRotations => new[] { 0, 90, 180, 270 };

        [ObservableProperty]
        private int _selectedRotation = 0;

        [ObservableProperty]
        private double _tolerance = 10.0;

        [ObservableProperty]
        private string? _modeConnectionId;

        [ObservableProperty]
        private string _modeAddress = string.Empty;

        public string[] AvailableActuatorTypes => new[] { "Solenoid", "Diaphragm", "Manual", "None" };

        [ObservableProperty]
        private string _selectedActuatorType = "Solenoid";

        // --- Visibility helpers ---
        [ObservableProperty]
        private bool _showValueDisplaySettings;

        [ObservableProperty]
        private bool _showCommandButtonSettings;

        [ObservableProperty]
        private bool _showSliderSettings;

        [ObservableProperty]
        private bool _showPilotLightSettings;

        [ObservableProperty]
        private bool _showPipeSettings;

        [ObservableProperty]
        private bool _showValveSettings;

        [ObservableProperty]
        private bool _showIndustrialSettings;

        // --- Widget-specific: ContainerButton ---
        [ObservableProperty]
        private int _containerCellSize = 40;

        [ObservableProperty]
        private double _containerZoomPercent = 100;

        [ObservableProperty]
        private bool _showContainerSettings;

        // --- Widget-specific: RealTimeTrend ---
        public string[] AvailableScalingModes => new[] { "DualAxis", "Individual" };
        public int[] AvailableTimeWindows => new[] { 60, 300, 900, 1800, 3600 };
        public string[] AvailableStrokeStyles => new[] { "Solid", "Dash", "Dot" };
        public string[] AvailableInterpolationModes => new[] { "Linear", "Step" };
        public string[] AvailableYAxisBindings => new[] { "Left", "Right", "Individual" };

        [ObservableProperty]
        private string _trendScalingMode = "DualAxis";

        [ObservableProperty]
        private int _trendTimeWindowSeconds = 60;

        [ObservableProperty]
        private bool _trendShowSetpoint = false;

        [ObservableProperty]
        private double _trendSetpointValue = 50.0;

        [ObservableProperty]
        private bool _trendShowWarningLimits = false;

        [ObservableProperty]
        private double _trendWarningHigh = 80.0;

        [ObservableProperty]
        private double _trendWarningLow = 20.0;

        [ObservableProperty]
        private bool _trendShowAlarmLimits = false;

        [ObservableProperty]
        private double _trendAlarmHigh = 90.0;

        [ObservableProperty]
        private double _trendAlarmLow = 10.0;

        [ObservableProperty]
        private bool _trendShowLegendTable = true;

        [ObservableProperty]
        private bool _trendShowLegendLatestValue = true;

        [ObservableProperty]
        private bool _trendShowLegendMinMax = true;

        [ObservableProperty]
        private bool _trendShowLegendUnits = true;

        [ObservableProperty]
        private bool _trendEnableCrosshair = true;

        public System.Collections.ObjectModel.ObservableCollection<TrendPenEditModel> TrendPens { get; } = new();

        [ObservableProperty]
        private TrendPenEditModel? _selectedTrendPen;

        partial void OnSelectedTrendPenChanged(TrendPenEditModel? value)
        {
            OnPropertyChanged(nameof(SelectedPenTag));
        }

        public AvaloniaApplication1.Models.TagDefinition? SelectedPenTag
        {
            get
            {
                if (SelectedTrendPen == null || string.IsNullOrEmpty(SelectedTrendPen.SelectedTagId))
                    return null;
                return AvailableTags.FirstOrDefault(t => t.TagId == SelectedTrendPen.SelectedTagId);
            }
            set
            {
                if (SelectedTrendPen != null && value != null)
                {
                    SelectedTrendPen.ApplyTag(value);
                    OnPropertyChanged(nameof(SelectedPenTag));
                }
            }
        }

        [RelayCommand]
        public async System.Threading.Tasks.Task BrowsePenTagAsync()
        {
            if (DialogService == null || SelectedTrendPen == null) return;
            var picked = await DialogService.ShowTagPickerAsync(AvailableTags, SelectedTrendPen.SelectedTagId);
            if (picked != null)
            {
                SelectedTrendPen.ApplyTag(picked);
                OnPropertyChanged(nameof(SelectedPenTag));
            }
        }

        [ObservableProperty]
        private bool _showTrendSettings;

        [RelayCommand]
        private void AddTrendPen()
        {
            if (TrendPens.Count >= 8) return;

            string[] defaultColors = { "#00FFCC", "#FF8000", "#FF3366", "#FFFF00", "#3399FF", "#9933FF", "#00FF66", "#FF66B2" };
            string nextColor = defaultColors[TrendPens.Count % defaultColors.Length];

            var newPen = new TrendPenEditModel
            {
                Id = Guid.NewGuid(),
                Name = $"Перо {TrendPens.Count + 1}",
                ColorHex = nextColor,
                Thickness = 2.0,
                StrokeStyle = "Solid",
                InterpolationMode = "Linear",
                YAxisBinding = TrendPens.Count % 2 == 1 ? "Right" : "Left",
                MinValue = MinValue,
                MaxValue = MaxValue > MinValue ? MaxValue : 100.0,
                AutoScale = false,
                Units = "",
                Format = "{0:F1}",
                IsVisible = true
            };
            TrendPens.Add(newPen);
            SelectedTrendPen = newPen;
        }

        [RelayCommand]
        private void RemoveTrendPen()
        {
            if (SelectedTrendPen != null && TrendPens.Count > 1)
            {
                int idx = TrendPens.IndexOf(SelectedTrendPen);
                TrendPens.Remove(SelectedTrendPen);
                if (TrendPens.Count > 0)
                {
                    SelectedTrendPen = TrendPens[Math.Clamp(idx, 0, TrendPens.Count - 1)];
                }
            }
        }

        private bool _isEditing;
        private readonly WidgetConfig? _existingConfig;

        // --- Result ---
        public bool IsConfirmed { get; private set; }
        public Action? CloseAction { get; set; }

        public WidgetEditorViewModel(
            WidgetConfig? existingConfig, 
            List<ConnectionConfig> connections, 
            WidgetPosition? initialPosition = null, 
            IEnumerable<AvaloniaApplication1.Models.TagDefinition>? tags = null,
            Services.IDialogService? dialogService = null)
        {
            DialogService = dialogService;
            _existingConfig = existingConfig;
            AvailableConnections = connections.Select(c => c.Id).ToList();
            if (tags != null)
            {
                AvailableTags.AddRange(tags.OrderBy(t => t.TagId, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase));
            }

            if (existingConfig != null)
            {
                _isEditing = true;
                SelectedWidgetType = existingConfig.Type;
                Title = existingConfig.Title;
                ShowTitle = existingConfig.ShowTitle;
                ShowBorder = existingConfig.ShowBorder;
                AutoScaleText = existingConfig.AutoScaleText;
                CustomFontSize = existingConfig.FontSize;
                SelectedLabelPosition = existingConfig.LabelPosition ?? "Bottom";
                CompactMode = existingConfig.CompactMode;
                Row = existingConfig.Position.Row;
                Col = existingConfig.Position.Col;
                // Loading a legacy non-square valve is not a user resize.
                _loadingDimensions = true;
                SizeX = existingConfig.Position.SizeX;
                SizeY = existingConfig.Position.SizeY;
                _loadingDimensions = false;
                SelectedConnectionId = existingConfig.Source.ConnId;
                Address = existingConfig.Source.Address;
                SelectedTagId = existingConfig.Source.TagId;
                if (!string.IsNullOrEmpty(SelectedTagId))
                {
                    SelectedTag = AvailableTags.FirstOrDefault(t => string.Equals(t.TagId, SelectedTagId, StringComparison.OrdinalIgnoreCase));
                }
                SelectedDataType = string.IsNullOrEmpty(existingConfig.Source.DataType) 
                    ? DataTypes.All[0] 
                    : existingConfig.Source.DataType;

                if (existingConfig is ValueDisplayConfig vd) { Format = vd.Format; ValueColor = vd.ValueColor; ValueFontSize = vd.ValueFontSize; }
                if (existingConfig is PilotLightConfig pl) { TrueColor = pl.TrueColor; FalseColor = pl.FalseColor; }
                if (existingConfig is CommandButtonConfig cb)
                {
                    if (string.IsNullOrEmpty(SelectedWidgetType))
                        SelectedWidgetType = "CommandButton";
                    SelectedButtonMode = cb.ButtonMode;
                    LabelOn = cb.LabelOn;
                    LabelOff = cb.LabelOff;
                    ColorOn = cb.ColorOn;
                    ColorOff = cb.ColorOff;
                    SelectedSwitchStyle = string.IsNullOrEmpty(cb.SwitchStyle) ? "Pill" : cb.SwitchStyle;
                    SelectedOrientation = string.IsNullOrEmpty(cb.Orientation) ? "Horizontal" : cb.Orientation;
                    RequireConfirmation = cb.RequireConfirmation;
                    IsToggleSwitchSelected = cb.ButtonMode == "ToggleSwitch";
                }
                if (existingConfig is SliderConfig sl) { MinValue = sl.MinValue; MaxValue = sl.MaxValue; }
                if (existingConfig is SetValueConfig sv) { Format = sv.Format; MinValue = sv.MinValue; MaxValue = sv.MaxValue; ValueColor = sv.ValueColor; ValueFontSize = sv.ValueFontSize; }
                if (existingConfig is RealTimeTrendConfig rt)
                {
                    rt.EnsureDefaultPen();
                    Format = rt.Format;
                    MinValue = rt.MinValue;
                    MaxValue = rt.MaxValue;
                    TrendScalingMode = string.IsNullOrEmpty(rt.ScalingMode) ? "DualAxis" : rt.ScalingMode;
                    TrendTimeWindowSeconds = rt.TimeWindowSeconds > 0 ? rt.TimeWindowSeconds : 60;
                    TrendShowSetpoint = rt.ShowSetpoint;
                    TrendSetpointValue = rt.SetpointValue;
                    TrendShowWarningLimits = rt.ShowWarningLimits;
                    TrendWarningHigh = rt.WarningHigh;
                    TrendWarningLow = rt.WarningLow;
                    TrendShowAlarmLimits = rt.ShowAlarmLimits;
                    TrendAlarmHigh = rt.AlarmHigh;
                    TrendAlarmLow = rt.AlarmLow;
                    TrendShowLegendTable = rt.ShowLegendTable;
                    TrendShowLegendLatestValue = rt.ShowLegendLatestValue;
                    TrendShowLegendMinMax = rt.ShowLegendMinMax;
                    TrendShowLegendUnits = rt.ShowLegendUnits;
                    TrendEnableCrosshair = rt.EnableCrosshair;

                    TrendPens.Clear();
                    foreach (var pen in rt.Pens)
                    {
                        TrendPens.Add(TrendPenEditModel.FromConfig(pen));
                    }
                    SelectedTrendPen = TrendPens.FirstOrDefault();
                }
                if (existingConfig is PipeConfig pc) { PipePoints = pc.PipePoints; ActiveColor = pc.ActiveColor; InactiveColor = pc.InactiveColor; ShowFlanges = pc.ShowFlanges; Thickness = pc.Thickness; SelectedStartFitting = pc.StartFitting; SelectedEndFitting = pc.EndFitting; }
                if (existingConfig is ValveConfig vc) { 
                    SelectedValveType = vc.ValveType; 
                    ActiveColor = vc.ActiveColor; 
                    InactiveColor = vc.InactiveColor; 
                    FeedbackConnectionId = vc.FeedbackSource?.ConnId; 
                    FeedbackAddress = vc.FeedbackSource?.Address ?? string.Empty; 
                    ClosedFeedbackConnectionId = vc.ClosedFeedbackSource?.ConnId;
                    ClosedFeedbackAddress = vc.ClosedFeedbackSource?.Address ?? string.Empty;
                    IsVertical = vc.IsVertical; 
                    SelectedActuatorType = vc.ActuatorType; 
                    SelectedRotation = vc.Rotation; 
                    Tolerance = vc.Tolerance; 
                    ModeConnectionId = vc.ModeSource?.ConnId; 
                    ModeAddress = vc.ModeSource?.Address ?? string.Empty; 
                    ShowStatusText = vc.ShowStatusText;
                    LabelOffset = vc.LabelOffset;
                }
                if (existingConfig is TankConfig tc)
                {
                    Format = tc.Format;
                    MinValue = tc.MinValue;
                    MaxValue = tc.MaxValue;
                    ValueColor = tc.ValueColor;
                    ValueFontSize = tc.ValueFontSize;
                    TankAlarmHigh = tc.AlarmHigh;
                    TankAlarmLow = tc.AlarmLow;
                    TankShowAlarmMarkers = tc.ShowAlarmMarkers;
                    TankShowValue = tc.ShowValue;
                    TankVesselStyle = string.IsNullOrEmpty(tc.VesselStyle) ? "Cylindrical" : tc.VesselStyle;
                }
                if (existingConfig is PumpConfig pu)
                {
                    ActiveColor = pu.ActiveColor;
                    InactiveColor = pu.InactiveColor;
                    ControlWindowWidth = pu.ControlWindowWidth;
                    ControlWindowHeight = pu.ControlWindowHeight;
                    SelectedPumpControlMode = pu.ControlMode;
                    ModeConnectionId = pu.ModeSource?.ConnId;
                    ModeAddress = pu.ModeSource?.Address ?? string.Empty;
                    FeedbackConnectionId = pu.FeedbackSource?.ConnId;
                    FeedbackAddress = pu.FeedbackSource?.Address ?? string.Empty;
                    PumpSetpointConnectionId = pu.SetpointSource?.ConnId;
                    PumpSetpointAddress = pu.SetpointSource?.Address ?? string.Empty;
                    PumpFreqFeedbackConnectionId = pu.FrequencyFeedbackSource?.ConnId;
                    PumpFreqFeedbackAddress = pu.FrequencyFeedbackSource?.Address ?? string.Empty;
                    PumpCurrentFeedbackConnectionId = pu.CurrentFeedbackSource?.ConnId;
                    PumpCurrentFeedbackAddress = pu.CurrentFeedbackSource?.Address ?? string.Empty;
                    PumpStatusWordConnectionId = pu.StatusWordSource?.ConnId;
                    PumpStatusWordAddress = pu.StatusWordSource?.Address ?? string.Empty;
                    PumpFrequencyUnit = string.IsNullOrEmpty(pu.FrequencyUnit) ? "Hz" : pu.FrequencyUnit;
                    PumpMinFrequency = pu.MinFrequency;
                    PumpMaxFrequency = pu.MaxFrequency > pu.MinFrequency ? pu.MaxFrequency : 50.0;
                    SelectedRotation = pu.Rotation;
                    PumpStatusWordMap.Clear();
                    if (pu.StatusWordMap != null)
                    {
                        foreach (var m in pu.StatusWordMap)
                        {
                            PumpStatusWordMap.Add(new StatusBitMappingItem
                            {
                                BitIndex = m.BitIndex,
                                Text = m.Text,
                                Severity = m.Severity,
                                CustomColorHex = m.CustomColorHex
                            });
                        }
                    }
                }
                if (existingConfig is HeatExchangerConfig he) { Format = he.Format; ActiveColor = he.ActiveColor; InactiveColor = he.InactiveColor; ShowFlanges = he.ShowFlanges; }
                if (existingConfig is ReactorConfig re)
                {
                    Format = re.Format;
                    MinValue = re.MinValue;
                    MaxValue = re.MaxValue;
                    ActiveColor = re.ActiveColor;
                    InactiveColor = re.InactiveColor;
                    ReactorHasJacket = re.HasJacket;
                    ReactorMinTemp = re.MinTemp;
                    ReactorMaxTemp = re.MaxTemp;
                    ReactorHighTempAlarm = re.HighTempAlarm;
                    ReactorHighLevelAlarm = re.HighLevelAlarm;
                    ReactorLowLevelAlarm = re.LowLevelAlarm;
                    ReactorAgitatorConnectionId = re.AgitatorSource?.ConnId;
                    ReactorAgitatorAddress = re.AgitatorSource?.Address ?? string.Empty;
                    ReactorAgitatorFeedbackConnectionId = re.AgitatorFeedbackSource?.ConnId;
                    ReactorAgitatorFeedbackAddress = re.AgitatorFeedbackSource?.Address ?? string.Empty;
                    ReactorTempConnectionId = re.TempSource?.ConnId;
                    ReactorTempAddress = re.TempSource?.Address ?? string.Empty;
                    ReactorTempSetpointConnectionId = re.TempSetpointSource?.ConnId;
                    ReactorTempSetpointAddress = re.TempSetpointSource?.Address ?? string.Empty;
                    ModeConnectionId = re.ModeSource?.ConnId;
                    ModeAddress = re.ModeSource?.Address ?? string.Empty;
                }
                if (existingConfig is LevelSensorConfig ls)
                {
                    Format = ls.Format;
                    MinValue = ls.MinValue;
                    MaxValue = ls.MaxValue;
                    ValueColor = ls.ValueColor;
                    LevelSensorType = string.IsNullOrEmpty(ls.SensorType) ? "Radar" : ls.SensorType;
                    LevelTagNumber = ls.TagNumber;
                    LevelUnit = ls.Unit;
                    LevelAlarmHigh = ls.AlarmHigh;
                    LevelAlarmLow = ls.AlarmLow;
                }
                if (existingConfig is ContainerButtonConfig ctn)
                {
                    ContainerCellSize = ctn.CellSize > 0 ? ctn.CellSize : 40;
                    ContainerZoomPercent = Math.Round((ctn.ZoomScale > 0 ? ctn.ZoomScale : 1.0) * 100.0);
                }
            }
            else
            {
                _isEditing = false;
                SetDefaultSizes(SelectedWidgetType);
                if (initialPosition != null)
                {
                    Row = initialPosition.Row;
                    Col = initialPosition.Col;
                    if (initialPosition.SizeX > 0) SizeX = initialPosition.SizeX;
                    if (initialPosition.SizeY > 0) SizeY = initialPosition.SizeY;
                }
            }

            UpdateVisibility();
        }

        private void SetDefaultSizes(string type)
        {
            ValueColor = "#00FF00";
            ValueFontSize = 28;
            switch (type)
            {
                case "Valve":
                case "Pump":
                    SizeX = 6;
                    SizeY = 6;
                    break;
                case "HeatExchanger":
                    SizeX = 14;
                    SizeY = 8;
                    ValueColor = "#00FFCC";
                    break;
                case "Reactor":
                    SizeX = 14;
                    SizeY = 20;
                    ValueColor = "#00FF00";
                    break;
                case "LevelSensor":
                    SizeX = 6;
                    SizeY = 10;
                    ValueColor = "#00B4FF";
                    break;
                case "Tank":
                    SizeX = 12;
                    SizeY = 20;
                    ValueColor = "#E5C158";
                    ValueFontSize = 14;
                    break;
                case "Pipe":
                    SizeX = 16;
                    SizeY = 2;
                    break;
                case "ValueDisplay":
                    SizeX = 8;
                    SizeY = 4;
                    ValueColor = "#00FF00";
                    ValueFontSize = 28;
                    break;
                case "SetValue":
                    SizeX = 8;
                    SizeY = 4;
                    ValueColor = "#FFD700";
                    ValueFontSize = 22;
                    break;
                case "RealTimeTrend":
                    SizeX = 16;
                    SizeY = 10;
                    break;
                case "Slider":
                    SizeX = 12;
                    SizeY = 3;
                    break;
                default:
                    SizeX = 4;
                    SizeY = 4;
                    break;
            }
        }

        partial void OnSelectedWidgetTypeChanged(string value)
        {
            UpdateVisibility();
            if (value == "Pipe" && string.IsNullOrEmpty(PipePoints))
            {
                PipePoints = "0,0;10,0";
            }
            if (!_isEditing)
            {
                SetDefaultSizes(value);
            }
        }

        private void UpdateVisibility()
        {
            ShowValueDisplaySettings = SelectedWidgetType == "ValueDisplay" || SelectedWidgetType == "SetValue" || SelectedWidgetType == "Tank" || SelectedWidgetType == "HeatExchanger" || SelectedWidgetType == "Reactor" || SelectedWidgetType == "LevelSensor";
            ShowCommandButtonSettings = SelectedWidgetType == "CommandButton";
            IsToggleSwitchSelected = SelectedWidgetType == "CommandButton" && SelectedButtonMode == "ToggleSwitch";
            ShowSliderSettings = SelectedWidgetType == "Slider" || SelectedWidgetType == "SetValue" || SelectedWidgetType == "Tank" || SelectedWidgetType == "Reactor" || SelectedWidgetType == "LevelSensor";
            ShowPilotLightSettings = SelectedWidgetType == "PilotLight";
            ShowPipeSettings = SelectedWidgetType == "Pipe";
            ShowValveSettings = SelectedWidgetType == "Valve";
            ShowPumpSettings = SelectedWidgetType == "Pump";
            ShowReactorSettings = SelectedWidgetType == "Reactor";
            ShowTankSettings = SelectedWidgetType == "Tank";
            ShowLevelSensorSettings = SelectedWidgetType == "LevelSensor";
            ShowIndustrialSettings = SelectedWidgetType == "Pipe" || SelectedWidgetType == "Valve" || SelectedWidgetType == "Pump" || SelectedWidgetType == "HeatExchanger" || SelectedWidgetType == "Reactor";
            ShowRegulatingSettings = SelectedWidgetType == "Valve";
            ShowContainerSettings = SelectedWidgetType == "ContainerButton";
            ShowTrendSettings = SelectedWidgetType == "RealTimeTrend";
            if (ShowTrendSettings && TrendPens.Count == 0)
            {
                AddTrendPen();
            }
        }

        [RelayCommand]
        private void Save()
        {
            IsConfirmed = true;
            CloseAction?.Invoke();
        }

        [RelayCommand]
        private void Cancel()
        {
            IsConfirmed = false;
            CloseAction?.Invoke();
        }

        public WidgetConfig ToWidgetConfig()
        {
            WidgetConfig config = SelectedWidgetType switch
            {
                "ValueDisplay" => new ValueDisplayConfig { Format = Format, ValueColor = ValueColor, ValueFontSize = ValueFontSize, StaticText = (_existingConfig as ValueDisplayConfig)?.StaticText ?? string.Empty },
                "PilotLight" => new PilotLightConfig { TrueColor = TrueColor, FalseColor = FalseColor },
                "CommandButton" => new CommandButtonConfig
                {
                    ButtonMode = SelectedButtonMode,
                    LabelOn = LabelOn,
                    LabelOff = LabelOff,
                    ColorOn = ColorOn,
                    ColorOff = ColorOff,
                    SwitchStyle = SelectedSwitchStyle,
                    Orientation = SelectedOrientation,
                    RequireConfirmation = RequireConfirmation,
                    ShowIconOnly = (_existingConfig as CommandButtonConfig)?.ShowIconOnly ?? false,
                    Icon = (_existingConfig as CommandButtonConfig)?.Icon ?? string.Empty,
                    CornerRadius = (_existingConfig as CommandButtonConfig)?.CornerRadius ?? 6
                },
                "Slider" => new SliderConfig { MinValue = MinValue, MaxValue = MaxValue },
                "SetValue" => new SetValueConfig { Format = Format, MinValue = MinValue, MaxValue = MaxValue, ValueColor = ValueColor, ValueFontSize = ValueFontSize },
                "RealTimeTrend" => new RealTimeTrendConfig
                {
                    Format = Format,
                    MinValue = MinValue,
                    MaxValue = MaxValue,
                    ScalingMode = TrendScalingMode,
                    TimeWindowSeconds = TrendTimeWindowSeconds,
                    ShowSetpoint = TrendShowSetpoint,
                    SetpointValue = TrendSetpointValue,
                    ShowWarningLimits = TrendShowWarningLimits,
                    WarningHigh = TrendWarningHigh,
                    WarningLow = TrendWarningLow,
                    ShowAlarmLimits = TrendShowAlarmLimits,
                    AlarmHigh = TrendAlarmHigh,
                    AlarmLow = TrendAlarmLow,
                    ShowLegendTable = TrendShowLegendTable,
                    ShowLegendLatestValue = TrendShowLegendLatestValue,
                    ShowLegendMinMax = TrendShowLegendMinMax,
                    ShowLegendUnits = TrendShowLegendUnits,
                    EnableCrosshair = TrendEnableCrosshair,
                    Pens = TrendPens.Select(p => p.ToConfig()).ToList()
                },
                "Pipe" => new PipeConfig { PipePoints = PipePoints, ActiveColor = ActiveColor, InactiveColor = InactiveColor, ShowFlanges = ShowFlanges, Thickness = Thickness, BendRadius = (_existingConfig as PipeConfig)?.BendRadius ?? 0, StartFitting = SelectedStartFitting, EndFitting = SelectedEndFitting },
                "Valve" => new ValveConfig { 
                    ValveType = SelectedValveType, 
                    ActiveColor = ActiveColor, 
                    InactiveColor = InactiveColor, 
                    FeedbackSource = !string.IsNullOrEmpty(FeedbackAddress) ? new DataSourceConfig { ConnId = FeedbackConnectionId ?? SelectedConnectionId ?? string.Empty, Address = FeedbackAddress, DataType = SelectedDataType } : null,
                    ClosedFeedbackSource = !string.IsNullOrEmpty(ClosedFeedbackAddress) ? new DataSourceConfig { ConnId = ClosedFeedbackConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ClosedFeedbackAddress, DataType = "Bool" } : null,
                    IsVertical = IsVertical,
                    ActuatorType = SelectedActuatorType,
                    Rotation = SelectedRotation,
                    AlarmDisabled = (_existingConfig as ValveConfig)?.AlarmDisabled ?? false,
                    Tolerance = Tolerance == 0 ? 10.0 : Tolerance,
                    ModeSource = !string.IsNullOrEmpty(ModeAddress) ? new DataSourceConfig { ConnId = ModeConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ModeAddress, DataType = "Bool" } : null,
                    ShowStatusText = ShowStatusText,
                    UseNativeLayout = (_existingConfig as ValveConfig)?.UseNativeLayout ?? false,
                    LabelOffset = LabelOffset
                },
                "Tank" => new TankConfig
                {
                    Format = Format,
                    MinValue = MinValue,
                    MaxValue = MaxValue,
                    AlarmHigh = TankAlarmHigh,
                    AlarmLow = TankAlarmLow,
                    ShowAlarmMarkers = TankShowAlarmMarkers,
                    ShowValue = TankShowValue,
                    VesselStyle = TankVesselStyle,
                    FillColor = (_existingConfig as TankConfig)?.FillColor ?? string.Empty,
                    ValueColor = ValueColor,
                    ValueFontSize = ValueFontSize
                },
                "Pump" => new PumpConfig
                {
                    ActiveColor = ActiveColor,
                    InactiveColor = InactiveColor,
                    ControlWindowWidth = ControlWindowWidth,
                    ControlWindowHeight = ControlWindowHeight,
                    ControlMode = SelectedPumpControlMode,
                    ModeSource = !string.IsNullOrEmpty(ModeAddress) ? new DataSourceConfig { ConnId = ModeConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ModeAddress, DataType = "Bool" } : null,
                    FeedbackSource = !string.IsNullOrEmpty(FeedbackAddress) ? new DataSourceConfig { ConnId = FeedbackConnectionId ?? SelectedConnectionId ?? string.Empty, Address = FeedbackAddress, DataType = "Bool" } : null,
                    SetpointSource = !string.IsNullOrEmpty(PumpSetpointAddress) ? new DataSourceConfig { ConnId = PumpSetpointConnectionId ?? SelectedConnectionId ?? string.Empty, Address = PumpSetpointAddress, DataType = "Float" } : null,
                    FrequencyFeedbackSource = !string.IsNullOrEmpty(PumpFreqFeedbackAddress) ? new DataSourceConfig { ConnId = PumpFreqFeedbackConnectionId ?? SelectedConnectionId ?? string.Empty, Address = PumpFreqFeedbackAddress, DataType = "Float" } : null,
                    CurrentFeedbackSource = !string.IsNullOrEmpty(PumpCurrentFeedbackAddress) ? new DataSourceConfig { ConnId = PumpCurrentFeedbackConnectionId ?? SelectedConnectionId ?? string.Empty, Address = PumpCurrentFeedbackAddress, DataType = "Float" } : null,
                    StatusWordSource = !string.IsNullOrEmpty(PumpStatusWordAddress) ? new DataSourceConfig { ConnId = PumpStatusWordConnectionId ?? SelectedConnectionId ?? string.Empty, Address = PumpStatusWordAddress, DataType = "UInt16" } : null,
                    FrequencyUnit = PumpFrequencyUnit,
                    MinFrequency = PumpMinFrequency,
                    MaxFrequency = PumpMaxFrequency,
                    Rotation = SelectedRotation,
                    StatusWordMap = PumpStatusWordMap.Select(m => new StatusBitMapping
                    {
                        BitIndex = m.BitIndex,
                        Text = m.Text,
                        Severity = m.Severity,
                        CustomColorHex = m.CustomColorHex
                    }).ToList()
                },
                "HeatExchanger" => new HeatExchangerConfig { ExchangerType = "ShellAndTube", Format = Format, ActiveColor = ActiveColor, InactiveColor = InactiveColor, ShowFlanges = ShowFlanges },
                "Reactor" => new ReactorConfig
                {
                    MinValue = MinValue,
                    MaxValue = MaxValue,
                    Format = Format,
                    HasJacket = ReactorHasJacket,
                    ActiveColor = ActiveColor,
                    InactiveColor = InactiveColor,
                    MinTemp = ReactorMinTemp,
                    MaxTemp = ReactorMaxTemp,
                    HighTempAlarm = ReactorHighTempAlarm,
                    HighLevelAlarm = ReactorHighLevelAlarm,
                    LowLevelAlarm = ReactorLowLevelAlarm,
                    AgitatorSource = !string.IsNullOrEmpty(ReactorAgitatorAddress) ? new DataSourceConfig { ConnId = ReactorAgitatorConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ReactorAgitatorAddress, DataType = "Bool" } : null,
                    AgitatorFeedbackSource = !string.IsNullOrEmpty(ReactorAgitatorFeedbackAddress) ? new DataSourceConfig { ConnId = ReactorAgitatorFeedbackConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ReactorAgitatorFeedbackAddress, DataType = "Bool" } : null,
                    TempSource = !string.IsNullOrEmpty(ReactorTempAddress) ? new DataSourceConfig { ConnId = ReactorTempConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ReactorTempAddress, DataType = "Float" } : null,
                    TempSetpointSource = !string.IsNullOrEmpty(ReactorTempSetpointAddress) ? new DataSourceConfig { ConnId = ReactorTempSetpointConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ReactorTempSetpointAddress, DataType = "Float" } : null,
                    ModeSource = !string.IsNullOrEmpty(ModeAddress) ? new DataSourceConfig { ConnId = ModeConnectionId ?? SelectedConnectionId ?? string.Empty, Address = ModeAddress, DataType = "Bool" } : null
                },
                "LevelSensor" => new LevelSensorConfig
                {
                    SensorType = LevelSensorType,
                    TagNumber = LevelTagNumber,
                    Unit = LevelUnit,
                    Format = Format,
                    MinValue = MinValue,
                    MaxValue = MaxValue,
                    AlarmHigh = LevelAlarmHigh,
                    AlarmLow = LevelAlarmLow,
                    ValueColor = ValueColor
                },
                "ContainerButton" => new ContainerButtonConfig 
                { 
                    Children = (_existingConfig as ContainerButtonConfig)?.Children ?? new(),
                    CellSize = ContainerCellSize > 0 ? ContainerCellSize : 40,
                    ZoomScale = Math.Round(ContainerZoomPercent / 100.0, 2),
                    DisplayStyle = (_existingConfig as ContainerButtonConfig)?.DisplayStyle ?? "Standard",
                    Background = (_existingConfig as ContainerButtonConfig)?.Background ?? "#FF005A9E",
                    ActiveBackground = (_existingConfig as ContainerButtonConfig)?.ActiveBackground ?? "#FF005A9E",
                    Foreground = (_existingConfig as ContainerButtonConfig)?.Foreground ?? "#FFFFFFFF"
                },
                _ => new WidgetConfigBase()
            };

            config.Type = SelectedWidgetType;
            if (_existingConfig != null)
            {
                config.Id = _existingConfig.Id;
                config.GroupId = _existingConfig.GroupId;
                config.EditorLayer = _existingConfig.EditorLayer;
                config.LayerLocked = _existingConfig.LayerLocked;
                config.LayerHidden = _existingConfig.LayerHidden;
            }
            config.Title = Title;
            config.ShowTitle = ShowTitle;
            config.ShowBorder = ShowBorder;
            config.AutoScaleText = AutoScaleText;
            config.FontSize = CustomFontSize;
            config.LabelPosition = SelectedLabelPosition;
            config.CompactMode = CompactMode;
            config.Position = new WidgetPosition { Row = Row, Col = Col, SizeX = SizeX, SizeY = SizeY };
            if (_existingConfig?.Position is {} previous)
            {
                if (SizeX == previous.SizeX) config.Position.PixelWidth = previous.PixelWidth;
                if (SizeY == previous.SizeY) config.Position.PixelHeight = previous.PixelHeight;
            }
            if (_existingConfig is ValveConfig original && config is ValveConfig result)
            {
                static DataSourceConfig? PreserveBinding(DataSourceConfig? old, DataSourceConfig? edited)
                {
                    if (old == null || old.Address != (edited?.Address ?? string.Empty) ||
                        (edited != null && old.ConnId != edited.ConnId)) return edited;
                    return new DataSourceConfig { ConnId=old.ConnId, TagId=old.TagId, Address=old.Address, DataType=old.DataType };
                }
                result.FeedbackSource=PreserveBinding(original.FeedbackSource,result.FeedbackSource);
                result.ClosedFeedbackSource=PreserveBinding(original.ClosedFeedbackSource,result.ClosedFeedbackSource);
                result.ModeSource=PreserveBinding(original.ModeSource,result.ModeSource);
            }
            config.Source = new DataSourceConfig { TagId = SelectedTagId, ConnId = SelectedConnectionId ?? string.Empty, Address = Address, DataType = SelectedDataType };

            return config;
        }
    }
}
