using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Popups;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;
using Avalonia.Threading;
using System.Reactive.Linq;
using System.Reactive.Disposables;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class ValveWidgetViewModel : WidgetViewModelBase
    {
        #region Constants
        private const int RegulatingWindowWidth  = 450;
        private const int CutOffWindowWidth      = 340;
        private const int KeypadExtraWidth       = 190;
        private const int RegulatingWindowHeight = 450;
        private const int CutOffWindowHeight     = 302;
        private const double DefaultTolerance    = 10.0;
        private const int AlarmFlashIntervalMs   = 500;
        #endregion

        public ValveConfig TypedConfig => (ValveConfig)OriginalConfig;

        [ObservableProperty]
        private bool _isOpen;

        [ObservableProperty]
        private double _currentValue;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowInlineFeedbackBar))]
        private string _displayValue = "---";

        [ObservableProperty]
        private string _currentColor = "#FF0000";

        // Regulating valve properties
        [ObservableProperty]
        private double _setpoint;

        [ObservableProperty]
        private double _feedback;

        [ObservableProperty]
        private bool _hasFeedbackSource;

        [ObservableProperty]
        private bool _hasClosedFeedbackSource;

        [ObservableProperty]
        private bool _isOpenLimitSwitch;

        [ObservableProperty]
        private bool _isClosedLimitSwitch;

        [ObservableProperty]
        private bool _isMoving;

        [ObservableProperty]
        private bool _isSensorFault;

        [ObservableProperty]
        private bool _isVertical;

        [ObservableProperty]
        private string _actuatorType = "Solenoid";

        // --- New HMI Properties ---

        [ObservableProperty]
        private bool _showStatusText = true;

        [ObservableProperty]
        private double _labelOffset = 0.0;

        [ObservableProperty]
        private int _rotation;

        [ObservableProperty]
        private double _tolerance = 10.0;

        [ObservableProperty]
        private bool _alarmDisabled;

        [ObservableProperty]
        private bool _isAlarmActive;

        [ObservableProperty]
        private bool _isAlarmFlashing;

        partial void OnIsAlarmFlashingChanged(bool value)
        {
            if (value)
            {
                _alarmTimer?.Start();
            }
            else
            {
                _alarmTimer?.Stop();
                IsAlarmFlashState = false;
            }
        }

        [ObservableProperty]
        private bool _isAlarmFlashState;

        [ObservableProperty]
        private bool _showStaticAlarmIcon;

        [ObservableProperty]
        private bool _isManualMode = true;

        public string ValveType => string.IsNullOrEmpty(TypedConfig.ValveType) ? "CutOff" : TypedConfig.ValveType;
        public string ActiveColor => string.IsNullOrEmpty(TypedConfig.ActiveColor) ? "#00FF00" : TypedConfig.ActiveColor;
        public string InactiveColor => string.IsNullOrEmpty(TypedConfig.InactiveColor) ? "#FF0000" : TypedConfig.InactiveColor;

        public bool UseNativeLayout => TypedConfig.UseNativeLayout;
        public bool UseStandardLayout => !UseNativeLayout;
        public bool ShowInlineFeedbackBar => UseStandardLayout && !ShowStatusText && DisplayValue != "---";

        public bool IsRegulating => string.Equals(ValveType, "Regulating", StringComparison.OrdinalIgnoreCase);

        private readonly DispatcherTimer _alarmTimer;
        private string AlarmKey => $"valve:{Id}";

        private double? _lastPopupX;
        private double? _lastPopupY;

        public ValveWidgetViewModel(ValveConfig config, IDataCoreService dataService, IProjectContextService projectContext) 
            : base(config, dataService, projectContext)
        {
            HasFeedbackSource = !string.IsNullOrEmpty(config.FeedbackSource?.Address);
            HasClosedFeedbackSource = !string.IsNullOrEmpty(config.ClosedFeedbackSource?.Address);
            IsVertical = config.IsVertical;
            ActuatorType = string.IsNullOrEmpty(config.ActuatorType) ? "Solenoid" : config.ActuatorType;

            // Load new config values
            ShowStatusText = config.ShowStatusText;
            LabelOffset = config.LabelOffset;
            Rotation = config.Rotation;
            Tolerance = config.Tolerance == 0 ? DefaultTolerance : config.Tolerance;
            AlarmDisabled = config.AlarmDisabled;

            // Initialize Mode
            UpdateModeState();

            // Set up 500ms alarm flashing timer
            _alarmTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(AlarmFlashIntervalMs)
            };
            _alarmTimer.Tick += (s, e) =>
            {
                IsAlarmFlashState = !IsAlarmFlashState;
            };
            
            if (IsAlarmFlashing)
                _alarmTimer.Start();

            // Set up reactive subscriptions for extra sources
            var fbSource = TypedConfig.FeedbackSource;
            if (fbSource != null && !string.IsNullOrEmpty(fbSource.ConnId) && !string.IsNullOrEmpty(fbSource.Address))
            {
                DataService.TagUpdates
                    .Where(t => t.ConnId == fbSource.ConnId && t.Address == fbSource.Address)
                    .Subscribe(_ => Dispatcher.UIThread.Post(UpdateFeedback))
                    .DisposeWith(Disposables);
            }

            var closedFbSource = TypedConfig.ClosedFeedbackSource;
            if (closedFbSource != null && !string.IsNullOrEmpty(closedFbSource.ConnId) && !string.IsNullOrEmpty(closedFbSource.Address))
            {
                DataService.TagUpdates
                    .Where(t => t.ConnId == closedFbSource.ConnId && t.Address == closedFbSource.Address)
                    .Subscribe(_ => Dispatcher.UIThread.Post(UpdateFeedback))
                    .DisposeWith(Disposables);
            }

            var modeSrc = TypedConfig.ModeSource;
            if (modeSrc != null && !string.IsNullOrEmpty(modeSrc.ConnId) && !string.IsNullOrEmpty(modeSrc.Address))
            {
                DataService.TagUpdates
                    .Where(t => t.ConnId == modeSrc.ConnId && t.Address == modeSrc.Address)
                    .Subscribe(_ => Dispatcher.UIThread.Post(UpdateModeState))
                    .DisposeWith(Disposables);
            }

            UpdateState();
        }

        protected override void OnTagValueUpdated(object newValue)
        {
            UpdateState();
        }

        private void UpdateState()
        {
            if (Source == null)
            {
                CurrentColor = InactiveColor;
                return;
            }

            var val = DataService.GetCurrentValue(Source.ConnId, Source.Address);
            if (val != null)
            {
                if (!IsRegulating)
                {
                    bool cmdOpen = TagValueConverter.ToBool(val);
                    Setpoint = cmdOpen ? 100 : 0;
                    
                    if (!HasFeedbackSource && !HasClosedFeedbackSource)
                    {
                        IsOpen = cmdOpen;
                        DisplayValue = IsOpen ? "ОТКРЫТ" : "ЗАКРЫТ";
                        CurrentColor = IsOpen ? ActiveColor : InactiveColor;
                        IsMoving = false;
                        IsSensorFault = false;
                    }
                }
                else // Regulating
                {
                    double dVal = TagValueConverter.ToDouble(val);
                    CurrentValue = dVal;
                    Setpoint = Math.Clamp(dVal, 0, 100);
                    if (!HasFeedbackSource)
                    {
                        DisplayValue = $"{CurrentValue:F1} %";
                        CurrentColor = CurrentValue > 0 ? ActiveColor : InactiveColor;
                    }
                }
            }
            else
            {
                Setpoint = 0;
                if (!HasFeedbackSource && !HasClosedFeedbackSource)
                {
                    DisplayValue = "---";
                    CurrentColor = InactiveColor;
                    IsOpen = false;
                    IsMoving = false;
                    IsSensorFault = false;
                }
            }

            // If no separate feedback source, feedback mirrors setpoint
            if (!HasFeedbackSource && !HasClosedFeedbackSource)
            {
                Feedback = Setpoint;
            }
            else
            {
                UpdateFeedback();
            }

            EvaluateAlarm();
        }

        private void UpdateFeedback()
        {
            if (HasClosedFeedbackSource)
            {
                var fbSource = TypedConfig.FeedbackSource;
                var closedFbSource = TypedConfig.ClosedFeedbackSource;

                object? fbVal = (fbSource != null && !string.IsNullOrEmpty(fbSource.Address))
                    ? DataService.GetCurrentValue(fbSource.ConnId, fbSource.Address)
                    : null;

                object? closedVal = (closedFbSource != null && !string.IsNullOrEmpty(closedFbSource.Address))
                    ? DataService.GetCurrentValue(closedFbSource.ConnId, closedFbSource.Address)
                    : null;

                bool sqh = fbVal != null && TagValueConverter.ToBool(fbVal);
                bool sql = closedVal != null && TagValueConverter.ToBool(closedVal);

                IsOpenLimitSwitch = sqh;
                IsClosedLimitSwitch = sql;

                if (sqh && !sql)
                {
                    // Fully Open
                    IsOpen = true;
                    IsMoving = false;
                    IsSensorFault = false;
                    DisplayValue = "ОТКРЫТ";
                    CurrentColor = ActiveColor;
                    Feedback = 100;
                }
                else if (!sqh && sql)
                {
                    // Fully Closed
                    IsOpen = false;
                    IsMoving = false;
                    IsSensorFault = false;
                    DisplayValue = "ЗАКРЫТ";
                    CurrentColor = InactiveColor;
                    Feedback = 0;
                }
                else if (!sqh && !sql)
                {
                    // Moving / Intermediate
                    IsOpen = false;
                    IsMoving = true;
                    IsSensorFault = false;
                    DisplayValue = "В ПУТИ";
                    CurrentColor = "#FFB300"; // Amber / Yellow
                    Feedback = 50;
                }
                else // sqh && sql
                {
                    // Sensor fault / Inconsistent
                    IsOpen = false;
                    IsMoving = false;
                    IsSensorFault = true;
                    DisplayValue = "АВАРИЯ ДАТЧИКОВ";
                    CurrentColor = "#FF1744"; // Flashing red
                    Feedback = 0;
                }
            }
            else if (HasFeedbackSource)
            {
                var fbSource = TypedConfig.FeedbackSource;
                if (fbSource == null || string.IsNullOrEmpty(fbSource.Address)) return;

                var fbVal = DataService.GetCurrentValue(fbSource.ConnId, fbSource.Address);
                if (fbVal != null)
                {
                    if (IsRegulating)
                    {
                        double dFb = TagValueConverter.ToDouble(fbVal);
                        Feedback = Math.Clamp(dFb, 0, 100);
                        DisplayValue = $"{Feedback:F1} %";
                        CurrentColor = Feedback > 0 ? ActiveColor : InactiveColor;
                    }
                    else // CutOff (Single feedback switch)
                    {
                        IsOpen = TagValueConverter.ToBool(fbVal);
                        IsOpenLimitSwitch = IsOpen;
                        IsClosedLimitSwitch = !IsOpen;
                        IsMoving = false;
                        IsSensorFault = false;
                        Feedback = IsOpen ? 100 : 0;
                        DisplayValue = IsOpen ? "ОТКРЫТ" : "ЗАКРЫТ";
                        CurrentColor = IsOpen ? ActiveColor : InactiveColor;
                    }
                }
            }

            EvaluateAlarm();
        }

        private void UpdateModeState()
        {
            var modeSrc = TypedConfig.ModeSource;
            if (modeSrc == null || string.IsNullOrEmpty(modeSrc.Address))
            {
                IsManualMode = true;
                return;
            }

            var mVal = DataService.GetCurrentValue(modeSrc.ConnId, modeSrc.Address);
            if (mVal != null)
            {
                // auto = true, manual = false
                IsManualMode = !TagValueConverter.ToBool(mVal);
            }
            else
            {
                IsManualMode = true;
            }
        }

        partial void OnIsManualModeChanged(bool value)
        {
            var modeSrc = TypedConfig.ModeSource;
            if (modeSrc != null && !string.IsNullOrEmpty(modeSrc.Address))
            {
                object writeVal = !value; // Auto = true, Manual = false
                if (modeSrc.DataType == "Float32" || modeSrc.DataType == "Float")
                    writeVal = !value ? 1.0f : 0.0f;
                else if (modeSrc.DataType == "Int16" || modeSrc.DataType == "Int32")
                    writeVal = !value ? 1 : 0;

                DataService.WriteCommand(modeSrc.ConnId, modeSrc.Address, writeVal);
            }
        }

        partial void OnAlarmDisabledChanged(bool value)
        {
            // Persist locally in config if desired, but keep in memory for now
            TypedConfig.AlarmDisabled = value;
            EvaluateAlarm();
        }

        private void EvaluateAlarm()
        {
            if (!HasFeedbackSource && !HasClosedFeedbackSource)
            {
                AlarmService?.Detach(AlarmKey);
                IsAlarmActive = false;
                IsAlarmFlashing = false;
                ShowStaticAlarmIcon = false;
                return;
            }

            if (IsRegulating)
            {
                IsAlarmActive = Math.Abs(Setpoint - Feedback) > Tolerance;
            }
            else
            {
                if (HasClosedFeedbackSource)
                {
                    // Sensor fault is always an alarm condition.
                    // Also if commanded OPEN (Setpoint > 0) but closed limit switch is ON (IsClosedLimitSwitch),
                    // or commanded CLOSE (Setpoint == 0) but open limit switch is ON (IsOpenLimitSwitch).
                    IsAlarmActive = IsSensorFault || (Setpoint > 0 && IsClosedLimitSwitch) || (Setpoint == 0 && IsOpenLimitSwitch);
                }
                else
                {
                    IsAlarmActive = (Setpoint > 0) != IsOpen;
                }
            }

            IsAlarmFlashing = IsAlarmActive && !AlarmDisabled;
            ShowStaticAlarmIcon = IsAlarmActive && AlarmDisabled;

            if (!IsAlarmActive || AlarmDisabled)
            {
                if (IsAlarmActive) AlarmService?.Detach(AlarmKey);
                else AlarmService?.Resolve(AlarmKey);
                return;
            }

            string ctrlStr = IsRegulating ? $"{Setpoint:F0}%" : (Setpoint > 0 ? "ОТКРЫТ" : "ЗАКРЫТ");
            string fbStr = IsRegulating ? $"{Feedback:F0}%" : DisplayValue;
            AlarmService?.Raise(AlarmKey, $"Ошибка рассогласования [{Title}]",
                $"управление = {ctrlStr}, обратная связь = {fbStr}", Id,
                IsSensorFault ? AlarmPriority.High : AlarmPriority.Normal);
        }

        private ChildWindowViewModel? _controlWindow;

        [RelayCommand]
        private void OpenControlPopup()
        {
            System.Diagnostics.Debug.WriteLine($"[ValveWidget] OpenControlPopup called. IsDesignMode={ProjectContext?.IsDesignMode == true}, Source={Source?.Address}, ChildWindowService={ChildWindowService != null}");
            if (ProjectContext?.IsDesignMode == true || Source == null) return;

            if (_controlWindow != null)
            {
                _controlWindow.CloseCommand.Execute(null);
                _controlWindow = null;
                return;
            }

            var titleToFind = $"{Title} · {(IsRegulating ? "Регулирующий" : "Отсечной")} клапан";
            ValveControlPopupViewModel? popupVm = null;
            popupVm = new ValveControlPopupViewModel(this, () => _controlWindow?.CloseCommand.Execute(null));

            // Create window frame
            _controlWindow = ChildWindowService?.OpenChildWindow(titleToFind, popupVm);
            if (_controlWindow != null)
            {
                // Position window
                if (_lastPopupX is double px && _lastPopupY is double py)
                {
                    _controlWindow.X = px;
                    _controlWindow.Y = py;
                }
                else
                {
                    _controlWindow.X = 100;
                    _controlWindow.Y = 100;
                }

                _controlWindow.Content = popupVm;

                // Adjust width dynamically
                int baseWidth = IsRegulating ? RegulatingWindowWidth : CutOffWindowWidth;
                _controlWindow.Width = popupVm.IsKeypadVisible ? (baseWidth + KeypadExtraWidth) : baseWidth;
                _controlWindow.Height = IsRegulating ? RegulatingWindowHeight : CutOffWindowHeight;

                var originalClose = _controlWindow.CloseAction;
                _controlWindow.CloseAction = () =>
                {
                    if (_controlWindow != null)
                    {
                        _lastPopupX = _controlWindow.X;
                        _lastPopupY = _controlWindow.Y;
                    }

                    originalClose?.Invoke();
                    popupVm.Dispose();
                    _controlWindow = null;
                };

                // Track keypad visibility to expand or contract window dynamically
                popupVm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(ValveControlPopupViewModel.IsKeypadVisible) && _controlWindow != null)
                    {
                        int currentBase = IsRegulating ? RegulatingWindowWidth : CutOffWindowWidth;
                        _controlWindow.Width = popupVm.IsKeypadVisible ? (currentBase + KeypadExtraWidth) : currentBase;
                    }
                };
            }
        }

        [RelayCommand]
        private void Rotate()
        {
            Rotation = (Rotation + 90) % 360;
            TypedConfig.Rotation = Rotation;
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is ValveConfig valveConfig)
            {
                TypedConfig.ValveType = valveConfig.ValveType;
                TypedConfig.UseNativeLayout = valveConfig.UseNativeLayout;
                TypedConfig.ActiveColor = valveConfig.ActiveColor;
                TypedConfig.InactiveColor = valveConfig.InactiveColor;
                TypedConfig.ActuatorType = valveConfig.ActuatorType;
                TypedConfig.IsVertical = valveConfig.IsVertical;
                TypedConfig.Rotation = valveConfig.Rotation;
                TypedConfig.ShowStatusText = valveConfig.ShowStatusText;
                TypedConfig.LabelOffset = valveConfig.LabelOffset;
                TypedConfig.Tolerance = valveConfig.Tolerance;
                TypedConfig.AlarmDisabled = valveConfig.AlarmDisabled;
                TypedConfig.FeedbackSource = valveConfig.FeedbackSource;
                TypedConfig.ClosedFeedbackSource = valveConfig.ClosedFeedbackSource;
                TypedConfig.ModeSource = valveConfig.ModeSource;

                HasFeedbackSource = !string.IsNullOrEmpty(valveConfig.FeedbackSource?.Address);
                HasClosedFeedbackSource = !string.IsNullOrEmpty(valveConfig.ClosedFeedbackSource?.Address);

                IsVertical = valveConfig.IsVertical;
                ActuatorType = string.IsNullOrEmpty(valveConfig.ActuatorType) ? "Solenoid" : valveConfig.ActuatorType;
                ShowStatusText = valveConfig.ShowStatusText;
                LabelOffset = valveConfig.LabelOffset;
                Rotation = valveConfig.Rotation;
                Tolerance = valveConfig.Tolerance == 0 ? DefaultTolerance : valveConfig.Tolerance;
                AlarmDisabled = valveConfig.AlarmDisabled;

                OnPropertyChanged(nameof(ValveType));
                OnPropertyChanged(nameof(UseNativeLayout));
                OnPropertyChanged(nameof(UseStandardLayout));
                OnPropertyChanged(nameof(ShowInlineFeedbackBar));
                OnPropertyChanged(nameof(ActiveColor));
                OnPropertyChanged(nameof(InactiveColor));
                OnPropertyChanged(nameof(IsRegulating));
                UpdateState();
            }
        }

        public override void Dispose()
        {
            _alarmTimer.Stop();
            AlarmService?.Detach(AlarmKey);
            base.Dispose();
        }
    }
}
