using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaApplication1.Controls.Indication
{
    public partial class ValueDisplayControl : UserControl
    {
        public static readonly StyledProperty<string> TitleProperty =
            AvaloniaProperty.Register<ValueDisplayControl, string>(nameof(Title), string.Empty);

        public static readonly StyledProperty<bool> ShowTitleProperty =
            AvaloniaProperty.Register<ValueDisplayControl, bool>(nameof(ShowTitle), true);

        public static readonly StyledProperty<string> DisplayValueProperty =
            AvaloniaProperty.Register<ValueDisplayControl, string>(nameof(DisplayValue), "---");

        public static readonly StyledProperty<string> CompactValueProperty =
            AvaloniaProperty.Register<ValueDisplayControl, string>(nameof(CompactValue), "---");

        public static readonly StyledProperty<string> CompactUnitProperty =
            AvaloniaProperty.Register<ValueDisplayControl, string>(nameof(CompactUnit), string.Empty);

        public static readonly StyledProperty<IBrush?> ValueBrushProperty =
            AvaloniaProperty.Register<ValueDisplayControl, IBrush?>(nameof(ValueBrush), Brushes.White);

        public static readonly StyledProperty<bool> CompactLayoutProperty =
            AvaloniaProperty.Register<ValueDisplayControl, bool>(nameof(CompactLayout), false);

        public static readonly StyledProperty<bool> StandardLayoutProperty =
            AvaloniaProperty.Register<ValueDisplayControl, bool>(nameof(StandardLayout), true);

        public string Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public bool ShowTitle
        {
            get => GetValue(ShowTitleProperty);
            set => SetValue(ShowTitleProperty, value);
        }

        public string DisplayValue
        {
            get => GetValue(DisplayValueProperty);
            set => SetValue(DisplayValueProperty, value);
        }

        public string CompactValue
        {
            get => GetValue(CompactValueProperty);
            set => SetValue(CompactValueProperty, value);
        }

        public string CompactUnit
        {
            get => GetValue(CompactUnitProperty);
            set => SetValue(CompactUnitProperty, value);
        }

        public IBrush? ValueBrush
        {
            get => GetValue(ValueBrushProperty);
            set => SetValue(ValueBrushProperty, value);
        }

        public bool CompactLayout
        {
            get => GetValue(CompactLayoutProperty);
            set => SetValue(CompactLayoutProperty, value);
        }

        public bool StandardLayout
        {
            get => GetValue(StandardLayoutProperty);
            set => SetValue(StandardLayoutProperty, value);
        }

        public ValueDisplayControl()
        {
            InitializeComponent();
        }
    }
}
