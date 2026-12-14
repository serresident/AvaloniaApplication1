using System.Collections.Generic;
using System.Linq;
using AvaloniaApplication1.ViewModels.Core;
using System;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public class WidgetFactory : IWidgetFactory
    {
        private readonly IDataCoreService _dataService;
        private readonly IProjectContextService _projectContext;
        private readonly IAlarmNotificationService _alarmService;
        private readonly IThemeService? _themeService;
        public IChildWindowService? ChildWindowService { get; set; }
        public IDialogService? DialogService { get; set; }

        public WidgetFactory(IDataCoreService dataService, IProjectContextService projectContext,
            IAlarmNotificationService alarmService, IThemeService? themeService = null)
        {
            _dataService = dataService;
            _projectContext = projectContext;
            _alarmService = alarmService;
            _themeService = themeService;
            _descriptors = new WidgetDescriptor[]
            {
                Describe<ValueDisplayConfig>(c => new ValueDisplayViewModel(c, _dataService, _projectContext)),
                Describe<PilotLightConfig>(c => new PilotLightViewModel(c, _dataService, _projectContext)),
                Describe<StatePanelConfig>(c => new StatePanelWidgetViewModel(c, _dataService, _projectContext)),
                Describe<ContainerButtonConfig>(c => new ContainerButtonViewModel(c, _dataService, _projectContext)),
                Describe<CommandButtonConfig>(c => new CommandButtonViewModel(c, _dataService, _projectContext)),
                Describe<SliderConfig>(c => new SliderViewModel(c, _dataService, _projectContext)),
                Describe<SetValueConfig>(c => new SetValueViewModel(c, _dataService, _projectContext)),
                Describe<RealTimeTrendConfig>(c => new RealTimeTrendViewModel(c, _dataService, _projectContext)),
                Describe<PipeConfig>(c => new PipeWidgetViewModel(c, _dataService, _projectContext)),
                Describe<ValveConfig>(c => new ValveWidgetViewModel(c, _dataService, _projectContext)),
                Describe<VesselConfig>(c => new VesselWidgetViewModel(c, _dataService, _projectContext)),
                Describe<TankConfig>(c => new TankWidgetViewModel(c, _dataService, _projectContext, _themeService)),
                Describe<PumpConfig>(c => new PumpWidgetViewModel(c, _dataService, _projectContext)),
                Describe<HeatExchangerConfig>(c => new HeatExchangerWidgetViewModel(c, _dataService, _projectContext)),
                Describe<ReactorConfig>(c => new ReactorWidgetViewModel(c, _dataService, _projectContext, ChildWindowService, _themeService)),
                Describe<LevelSensorConfig>(c => new LevelSensorWidgetViewModel(c, _dataService, _projectContext, _themeService)),
                Describe<GraphicConfig>(c => new GraphicViewModel(c, _dataService, _projectContext))
            }.ToDictionary(d => d.ConfigType);
        }

        private readonly Dictionary<Type, WidgetDescriptor> _descriptors;
        public IEnumerable<WidgetDescriptor> Descriptors => _descriptors.Values;

        private static WidgetDescriptor Describe<T>(Func<T, WidgetViewModelBase> build) where T : WidgetConfig, new()
            => new(typeof(T), new T().Type, () => new T(), config => build((T)config));

        public WidgetViewModelBase CreateWidgetViewModel(WidgetConfig config)
        {
            if (!_descriptors.TryGetValue(config.GetType(), out var descriptor))
                throw new ArgumentException($"Unknown widget config type: {config.GetType().Name}");
            var vm = descriptor.Build(config);

            vm.AlarmService = _alarmService;
            vm.ChildWindowService = ChildWindowService;
            vm.DialogService = DialogService;

            return vm;
        }
    }
}
