using Avalonia;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AvaloniaApplication1.Views.Canvas.Overlays
{
    public partial class WidgetChrome : UserControl
    {
        public static readonly StyledProperty<object?> InnerContentProperty =
            AvaloniaProperty.Register<WidgetChrome, object?>(nameof(InnerContent));

        public static readonly StyledProperty<Thickness> CardPaddingProperty =
            AvaloniaProperty.Register<WidgetChrome, Thickness>(nameof(CardPadding), new Thickness(0));

        public static readonly StyledProperty<Thickness> CardMarginProperty =
            AvaloniaProperty.Register<WidgetChrome, Thickness>(nameof(CardMargin), new Thickness(1));

        public static readonly StyledProperty<Thickness> CardBorderThicknessProperty =
            AvaloniaProperty.Register<WidgetChrome, Thickness>(nameof(CardBorderThickness), new Thickness(1));

        public static readonly StyledProperty<CornerRadius> CardCornerRadiusProperty =
            AvaloniaProperty.Register<WidgetChrome, CornerRadius>(nameof(CardCornerRadius), new CornerRadius(6));

        public static readonly StyledProperty<bool> NativeChromeProperty =
            AvaloniaProperty.Register<WidgetChrome, bool>(nameof(NativeChrome));

        [Content]
        public object? InnerContent
        {
            get => GetValue(InnerContentProperty);
            set => SetValue(InnerContentProperty, value);
        }

        public Thickness CardPadding
        {
            get => GetValue(CardPaddingProperty);
            set => SetValue(CardPaddingProperty, value);
        }

        public Thickness CardMargin
        {
            get => GetValue(CardMarginProperty);
            set => SetValue(CardMarginProperty, value);
        }

        public Thickness CardBorderThickness
        {
            get => GetValue(CardBorderThicknessProperty);
            set => SetValue(CardBorderThicknessProperty, value);
        }

        public CornerRadius CardCornerRadius
        {
            get => GetValue(CardCornerRadiusProperty);
            set => SetValue(CardCornerRadiusProperty, value);
        }

        public bool NativeChrome
        {
            get => GetValue(NativeChromeProperty);
            set => SetValue(NativeChromeProperty, value);
        }

        public WidgetChrome()
        {
            InitializeComponent();
        }
    }
}
