using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public class VesselWidgetViewModel : WidgetViewModelBase
    {
        public VesselConfig TypedConfig => (VesselConfig)OriginalConfig;

        public string VesselStyle => TypedConfig.VesselStyle;
        public string Text => TypedConfig.Text;
        public string TextColor => TypedConfig.TextColor;
        public double VesselFontSize => TypedConfig.FontSize > 0 ? TypedConfig.FontSize : 14;
        public double Rotation => TypedConfig.Rotation;
        public string StartFitting => TypedConfig.StartFitting;
        public string EndFitting => TypedConfig.EndFitting;

        public VesselWidgetViewModel(VesselConfig config, IDataCoreService dataService, IProjectContextService projectContext)
            : base(config, dataService, projectContext)
        {
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is not VesselConfig vessel) return;

            TypedConfig.VesselStyle = vessel.VesselStyle;
            TypedConfig.Text = vessel.Text;
            TypedConfig.TextColor = vessel.TextColor;
            TypedConfig.FontSize = vessel.FontSize;
            TypedConfig.Rotation = vessel.Rotation;
            TypedConfig.StartFitting = vessel.StartFitting;
            TypedConfig.EndFitting = vessel.EndFitting;
            OnPropertyChanged(nameof(VesselStyle));
            OnPropertyChanged(nameof(Text));
            OnPropertyChanged(nameof(TextColor));
            OnPropertyChanged(nameof(VesselFontSize));
            OnPropertyChanged(nameof(Rotation));
            OnPropertyChanged(nameof(StartFitting));
            OnPropertyChanged(nameof(EndFitting));
        }
    }
}
