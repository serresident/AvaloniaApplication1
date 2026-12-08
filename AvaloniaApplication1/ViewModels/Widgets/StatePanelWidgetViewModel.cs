using Avalonia;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class StatePanelWidgetViewModel : WidgetViewModelBase
    {
        public StatePanelConfig TypedConfig => (StatePanelConfig)OriginalConfig;

        [ObservableProperty]
        private bool _isPanelVisible = true;

        public string Fill => TypedConfig.Fill;
        public string BorderColor => TypedConfig.BorderColor;
        public Thickness BorderThickness => new(TypedConfig.BorderThickness);
        public CornerRadius CornerRadius => new(TypedConfig.CornerRadius);
        public string Text => TypedConfig.Text;
        public string Foreground => TypedConfig.Foreground;
        public double TextFontSize => TypedConfig.TextFontSize;
        public Thickness TextPadding => new(TypedConfig.TextPadding);
        public bool HasText => !string.IsNullOrWhiteSpace(TypedConfig.Text);

        public StatePanelWidgetViewModel(
            StatePanelConfig config,
            IDataCoreService dataService,
            IProjectContextService projectContext)
            : base(config, dataService, projectContext)
        {
            UpdateState();
        }

        protected override void OnTagValueUpdated(object newValue) => UpdateState();

        private void UpdateState()
        {
            if (Source == null || string.IsNullOrEmpty(Source.Address))
            {
                IsPanelVisible = TypedConfig.VisibleWhen;
                return;
            }

            var value = DataService.GetCurrentValue(Source.ConnId, Source.Address);
            IsPanelVisible = value != null && TagValueConverter.ToBool(value) == TypedConfig.VisibleWhen;
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is not StatePanelConfig panelConfig) return;

            TypedConfig.Fill = panelConfig.Fill;
            TypedConfig.BorderColor = panelConfig.BorderColor;
            TypedConfig.BorderThickness = panelConfig.BorderThickness;
            TypedConfig.CornerRadius = panelConfig.CornerRadius;
            TypedConfig.VisibleWhen = panelConfig.VisibleWhen;
            TypedConfig.Text = panelConfig.Text;
            TypedConfig.Foreground = panelConfig.Foreground;
            TypedConfig.TextFontSize = panelConfig.TextFontSize;
            TypedConfig.TextPadding = panelConfig.TextPadding;

            OnPropertyChanged(nameof(Fill));
            OnPropertyChanged(nameof(BorderColor));
            OnPropertyChanged(nameof(BorderThickness));
            OnPropertyChanged(nameof(CornerRadius));
            OnPropertyChanged(nameof(Text));
            OnPropertyChanged(nameof(Foreground));
            OnPropertyChanged(nameof(TextFontSize));
            OnPropertyChanged(nameof(TextPadding));
            OnPropertyChanged(nameof(HasText));
            UpdateState();
        }
    }
}
