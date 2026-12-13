using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.Views.Windows.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestWidgetEditor(IServiceProvider services)
    {
        var themes = services.GetRequiredService<IThemeService>();
        var original = themes.CurrentTheme;
        var vm = new WidgetEditorViewModel(new TankConfig(), new List<ConnectionConfig>(),
            null, null, services.GetRequiredService<IDialogService>());
        var editor = new WidgetEditorWindow { DataContext = vm, Width = 400, Height = 500 };
        static void Layout()
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
            Dispatcher.UIThread.RunJobs();
        }
        try
        {
            editor.Show();
            Layout();
            var scroll = editor.FindControl<ScrollViewer>("PropertiesScroll")!;
            var footer = editor.FindControl<Border>("PropertyActions")!;
            var input = editor.FindControl<NumericUpDown>("TankLowInput")!;
            var card = input.FindAncestorOfType<Border>()!;
            foreach (var theme in new[] { "Light", "IndustrialGray", "Dark", "Light" })
            {
                themes.SetTheme(theme);
                Layout();
                scroll.Offset = new Vector(0, scroll.Extent.Height);
                Layout();
                void CheckBrush(IBrush? brush, string key)
                {
                    if (!Application.Current!.TryGetResource(key, editor.ActualThemeVariant, out var value)
                        || value is not ISolidColorBrush expected || brush is not ISolidColorBrush actual
                        || actual.Color != expected.Color)
                        throw new InvalidOperationException($"{theme}: {key} not applied to editor ({brush}).");
                }
                CheckBrush(card.Background, "ThemeSurfaceBrush");
                CheckBrush(input.Background, "ThemeBackgroundBrush");
                CheckBrush(footer.Background, "ThemeToolbarBrush");
                var bottom = input.TranslatePoint(new Point(0, input.Bounds.Height), editor)!.Value;
                var bar = footer.TranslatePoint(default, editor)!.Value;
                if (!input.IsEffectivelyVisible || bottom.Y >= bar.Y || bottom.Y < 30 || bar.Y >= editor.Bounds.Height)
                    throw new InvalidOperationException($"{theme}: last field at {bottom} overlaps footer at {bar}.");
                var click = input.TranslatePoint(new Point(input.Bounds.Width - 46, input.Bounds.Height / 2), editor)!.Value;
                var previous = vm.TankAlarmLow;
                editor.MouseMove(click);
                editor.MouseDown(click, MouseButton.Left);
                editor.MouseUp(click, MouseButton.Left);
                Layout();
                if (vm.TankAlarmLow != previous + 5)
                    throw new InvalidOperationException($"{theme}: last input did not increment at {click}.");
            }
        }
        finally
        {
            editor.Close();
            themes.SetTheme(original);
        }
    }
}
