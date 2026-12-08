using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaApplication1.Controls.Actuation
{
    public partial class ContainerButtonControl : UserControl
    {
        public static readonly StyledProperty<ICommand?> CommandProperty =
            AvaloniaProperty.Register<ContainerButtonControl, ICommand?>(nameof(Command));

        public static readonly StyledProperty<string> TitleProperty =
            AvaloniaProperty.Register<ContainerButtonControl, string>(nameof(Title), string.Empty);

        public static readonly StyledProperty<bool> StandardLayoutProperty =
            AvaloniaProperty.Register<ContainerButtonControl, bool>(nameof(StandardLayout), true);

        public static readonly StyledProperty<bool> NativeRegulatorLayoutProperty =
            AvaloniaProperty.Register<ContainerButtonControl, bool>(nameof(NativeRegulatorLayout), false);

        public static readonly StyledProperty<IBrush> ButtonBackgroundProperty =
            AvaloniaProperty.Register<ContainerButtonControl, IBrush>(nameof(ButtonBackground), Brush.Parse("#FF005A9E"));

        public static readonly StyledProperty<IBrush> ButtonForegroundProperty =
            AvaloniaProperty.Register<ContainerButtonControl, IBrush>(nameof(ButtonForeground), Brushes.White);

        public ICommand? Command
        {
            get => GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public string Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public bool StandardLayout
        {
            get => GetValue(StandardLayoutProperty);
            set => SetValue(StandardLayoutProperty, value);
        }

        public bool NativeRegulatorLayout
        {
            get => GetValue(NativeRegulatorLayoutProperty);
            set => SetValue(NativeRegulatorLayoutProperty, value);
        }

        public IBrush ButtonBackground
        {
            get => GetValue(ButtonBackgroundProperty);
            set => SetValue(ButtonBackgroundProperty, value);
        }

        public IBrush ButtonForeground
        {
            get => GetValue(ButtonForegroundProperty);
            set => SetValue(ButtonForegroundProperty, value);
        }

        public ContainerButtonControl()
        {
            InitializeComponent();
        }
    }
}
