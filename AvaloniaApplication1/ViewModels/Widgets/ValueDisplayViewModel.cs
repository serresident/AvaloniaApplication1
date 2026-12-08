using AvaloniaApplication1.ViewModels.Core;
using System;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class ValueDisplayViewModel : WidgetViewModelBase
    {
        public ValueDisplayConfig TypedConfig => (ValueDisplayConfig)OriginalConfig;

        [ObservableProperty]
        private string _displayValue = "---";

        public ValueDisplayViewModel(ValueDisplayConfig config, IDataCoreService dataService, IProjectContextService projectContext) 
            : base(config, dataService, projectContext)
        {
            UpdateDisplayValue();
        }

        // Rx.NET subscription automatically calls this on the MainThread
        protected override void OnTagValueUpdated(object newValue)
        {
            UpdateDisplayValue(newValue);
        }

        public string Format => string.IsNullOrEmpty(TypedConfig.Format) ? "{0}" : TypedConfig.Format;
        public string ValueColor => string.IsNullOrEmpty(TypedConfig.ValueColor) ? "#00FF00" : TypedConfig.ValueColor;
        public double ValueFontSize => TypedConfig.ValueFontSize <= 0 ? 28 : TypedConfig.ValueFontSize;

        protected override void OnTagSnapshotUpdated(TagSnapshot snapshot)
        {
            if (HasCommError)
            {
                DisplayValue = "---";
            }
            else if (snapshot.Value != null)
            {
                UpdateDisplayValue(snapshot.Value);
            }
        }

        private void UpdateDisplayValue(object? val = null)
        {
            if (!string.IsNullOrEmpty(TypedConfig.StaticText))
            {
                DisplayValue = TypedConfig.StaticText;
                return;
            }

            if (HasCommError)
            {
                DisplayValue = "---";
                return;
            }

            if (Source == null) return;
            val ??= DataService.GetCurrentValue(Source.ConnId, Source.Address);

            if (val != null)
            {
                try
                {
                    DisplayValue = string.Format(Format, val);
                }
                catch
                {
                    DisplayValue = val.ToString() ?? "---";
                }
            }
            else
            {
                DisplayValue = "---";
            }
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is ValueDisplayConfig valConfig)
            {
                TypedConfig.Format = valConfig.Format;
                TypedConfig.ValueColor = valConfig.ValueColor;
                TypedConfig.ValueFontSize = valConfig.ValueFontSize;
                TypedConfig.StaticText = valConfig.StaticText;
                OnPropertyChanged(nameof(Format));
                OnPropertyChanged(nameof(ValueColor));
                OnPropertyChanged(nameof(ValueFontSize));
                UpdateDisplayValue();
            }
        }
    }
}
