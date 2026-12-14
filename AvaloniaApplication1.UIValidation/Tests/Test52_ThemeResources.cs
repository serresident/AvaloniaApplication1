using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Views.Windows.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestThemeResources(IServiceProvider provider)
    {
        var theme = provider.GetRequiredService<IThemeService>();
        var original = theme.CurrentTheme;
        var prompt = new SavePromptWindow { DataContext = "Test.json" };
        var colors = new HashSet<Color>();
        try
        {
            prompt.Show();
            foreach (var name in new[] { "Dark", "Light", "IndustrialGray" })
            {
                theme.SetTheme(name);
                Dispatcher.UIThread.RunJobs();
                var title = prompt.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Classes.Contains("dialogTitle"));
                if (title.FontSize != 18 || title.Foreground is not ISolidColorBrush text ||
                    prompt.Background is not ISolidColorBrush background || background.Color == text.Color)
                    throw new Exception("Dialog theme did not resolve: " + name);
                colors.Add(background.Color);
            }
            if (colors.Count != 3) throw new Exception("Live theme did not update");
        }
        finally { prompt.Close(); theme.SetTheme(original); }
    }
}
