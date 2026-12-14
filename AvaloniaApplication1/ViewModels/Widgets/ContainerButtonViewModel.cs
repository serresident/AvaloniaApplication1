using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Panels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class ContainerButtonViewModel : WidgetViewModelBase
    {
        public ContainerButtonConfig TypedConfig => (ContainerButtonConfig)OriginalConfig;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ButtonBackground))]
        private bool _isActive;

        public bool IsNativeRegulator => string.Equals(TypedConfig.DisplayStyle, "NativeRegulator", StringComparison.OrdinalIgnoreCase);
        public bool IsStandardLayout => !IsNativeRegulator;
        public IBrush ButtonBackground => ParseBrush(IsActive ? TypedConfig.ActiveBackground : TypedConfig.Background);
        public IBrush ButtonForeground => ParseBrush(TypedConfig.Foreground);

        private ChildWindowViewModel? _controlWindow;
        private double? _lastPopupX;
        private double? _lastPopupY;
        private readonly List<WidgetConfig> _childrenConfig;
        public ContainerButtonViewModel(ContainerButtonConfig config, IDataCoreService dataService, IProjectContextService projectContext) 
            : base(config, dataService, projectContext)
        {
            _childrenConfig = config.Children ?? new List<WidgetConfig>();
            UpdateActiveState();
        }

        protected override void OnTagValueUpdated(object newValue) => IsActive = TagValueConverter.ToBool(newValue);

        private void UpdateActiveState()
        {
            var value = Source == null || string.IsNullOrEmpty(Source.Address)
                ? null
                : DataService.GetCurrentValue(Source.ConnId, Source.Address);
            IsActive = value != null && TagValueConverter.ToBool(value);
        }

        private static IBrush ParseBrush(string value) =>
            Color.TryParse(value, out var color) ? new SolidColorBrush(color) : Brushes.Transparent;

        [RelayCommand]
        private async Task OpenContainerAsync()
        {
            if (_controlWindow != null)
            {
                _controlWindow.CloseAction?.Invoke();
                _controlWindow = null;
                return;
            }

            var dashboardConfig = new DashboardConfig 
            { 
                CellSize = TypedConfig.CellSize > 0 ? TypedConfig.CellSize : 40,
                ZoomScale = TypedConfig.ZoomScale > 0 ? TypedConfig.ZoomScale : 1.0,
                Widgets = _childrenConfig 
            };

            if (ChildWindowService != null)
            {
                _controlWindow = ChildWindowService.OpenChildWindow(Title, (object)dashboardConfig);
                if (_controlWindow != null)
                {
                    if (_controlWindow.Content is DashboardViewModel innerDashboardVm)
                    {
                        innerDashboardVm.OnGridOrScaleChanged += (cellSize, zoomScale) =>
                        {
                            TypedConfig.CellSize = (int)System.Math.Round(cellSize);
                            TypedConfig.ZoomScale = zoomScale;
                        };
                    }

                    if (_lastPopupX.HasValue && _lastPopupY.HasValue)
                    {
                        _controlWindow.X = _lastPopupX.Value;
                        _controlWindow.Y = _lastPopupY.Value;
                    }

                    var originalClose = _controlWindow.CloseAction;
                    _controlWindow.CloseAction = () =>
                    {
                        if (_controlWindow != null)
                        {
                            _lastPopupX = _controlWindow.X;
                            _lastPopupY = _controlWindow.Y;
                        }
                        originalClose?.Invoke();
                        _controlWindow = null;
                    };
                }
            }
            else if (DialogService != null)
            {
                await DialogService.ShowContainerDashboardAsync(Title, dashboardConfig);
                TypedConfig.CellSize = dashboardConfig.CellSize;
                TypedConfig.ZoomScale = dashboardConfig.ZoomScale;
            }
        }

        [RelayCommand]
        public void PasteWidgetIntoContainer()
        {
            var clonedConfig = WidgetClipboard.PasteClone();
            if (clonedConfig == null) return;

            if (TypedConfig.Children == null)
            {
                TypedConfig.Children = new List<WidgetConfig>();
            }

            // Position at beginning or below existing widgets
            double maxRow = TypedConfig.Children.Count > 0
                ? TypedConfig.Children.Max(c => c.Position.Row + c.Position.SizeY)
                : 0;
            clonedConfig.Position.Col = 0;
            clonedConfig.Position.Row = maxRow > 0 ? maxRow + 1 : 0;

            if (_controlWindow?.Content is DashboardViewModel innerDashboardVm)
            {
                innerDashboardVm.AddWidgetFromConfig(clonedConfig);
            }
            else
            {
                TypedConfig.Children.Add(clonedConfig);
                if (!_childrenConfig.Contains(clonedConfig))
                {
                    _childrenConfig.Add(clonedConfig);
                }
            }
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is ContainerButtonConfig cConfig)
            {
                TypedConfig.CellSize = cConfig.CellSize;
                TypedConfig.ZoomScale = cConfig.ZoomScale;
                TypedConfig.Children = cConfig.Children;
                TypedConfig.DisplayStyle = cConfig.DisplayStyle;
                TypedConfig.Background = cConfig.Background;
                TypedConfig.ActiveBackground = cConfig.ActiveBackground;
                TypedConfig.Foreground = cConfig.Foreground;
                OnPropertyChanged(nameof(IsNativeRegulator));
                OnPropertyChanged(nameof(IsStandardLayout));
                OnPropertyChanged(nameof(ButtonBackground));
                OnPropertyChanged(nameof(ButtonForeground));
                UpdateActiveState();
            }
        }
    }
}
