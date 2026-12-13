using Avalonia;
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
        [NotifyPropertyChangedFor(nameof(CompactValue))]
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
        public bool IsCompactLayout => string.Equals(TypedConfig.LayoutMode, "NativeValueBlock", StringComparison.OrdinalIgnoreCase);
        public bool IsStandardLayout => !IsCompactLayout;
        public Thickness ChromePadding => IsCompactLayout ? new Thickness(0) : new Thickness(4, 2);
        public string CompactUnit => IsCompactLayout ? TypedConfig.Unit : string.Empty;
        public string CompactValue
        {
            get
            {
                if (!IsCompactLayout || string.IsNullOrEmpty(TypedConfig.Unit)) return DisplayValue;
                string suffix = " " + TypedConfig.Unit;
                return DisplayValue.EndsWith(suffix, StringComparison.Ordinal)
                    ? DisplayValue[..^suffix.Length]
                    : DisplayValue;
            }
        }

        protected override void OnTagSnapshotUpdated(TagSnapshot snapshot)
        {
            if (HasCommError || Quality is TagQuality.Uninitialized or TagQuality.OutOfRange or TagQuality.Timeout)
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

            if (HasCommError || Quality is TagQuality.Uninitialized or TagQuality.OutOfRange or TagQuality.Timeout)
            {
                DisplayValue = "---";
                return;
            }

            if (IsStale)
            {
                DisplayValue = "Устарело";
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
                TypedConfig.LayoutMode = valConfig.LayoutMode;
                TypedConfig.Unit = valConfig.Unit;
                TypedConfig.StaticText = valConfig.StaticText;
                OnPropertyChanged(nameof(IsCompactLayout));
                OnPropertyChanged(nameof(IsStandardLayout));
                OnPropertyChanged(nameof(ChromePadding));
                OnPropertyChanged(nameof(CompactValue));
                OnPropertyChanged(nameof(CompactUnit));
                OnPropertyChanged(nameof(Format));
                OnPropertyChanged(nameof(ValueColor));
                OnPropertyChanged(nameof(ValueFontSize));
                UpdateDisplayValue();
            }
        }
    }
}
