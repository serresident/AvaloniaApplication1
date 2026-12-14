using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AvaloniaApplication1.UIValidation;

internal static class LayoutAudit
{
    public static List<string> Check(Window window)
    {
        var warnings = new List<string>();
        // Only check shell command groups. Layered widgets intentionally overlap.
        foreach (var panel in window.GetVisualDescendants().OfType<Panel>()
                     .Where(p => p.IsEffectivelyVisible && p.Name is "StatusGroups" or "DesignGroups" or "BottomGroups"))
        {
            var bounds = new Rect(panel.Bounds.Size);
            var groups = panel.Children.Where(c => c.IsEffectivelyVisible).ToArray();
            var buttons = new List<(int Group, Rect Area)>();
            for (int i = 0; i < groups.Length; i++)
            {
                var child = groups[i];
                var rect = child.Bounds;
                if (!bounds.Inflate(1).Contains(rect)) warnings.Add($"{panel.Name} outside {rect} / {bounds}");
                foreach (var other in groups.Take(i))
                    if (rect.Deflate(0.5).Intersects(other.Bounds)) warnings.Add($"{panel.Name} overlap {rect} / {other.Bounds}");
                foreach (var button in child.GetVisualDescendants().Prepend(child).OfType<Button>().Where(b => b.IsEffectivelyVisible))
                {
                    var origin = button.TranslatePoint(default, panel);
                    if (origin is { } position)
                    {
                        var area = new Rect(position, button.Bounds.Size);
                        if (buttons.Any(b => b.Group != i && b.Area.Deflate(0.5).Intersects(area)))
                            warnings.Add($"{panel.Name} overlapping commands at {area}");
                        buttons.Add((i, area));
                    }
                    if (origin == null || button.Bounds.Width <= 0 || button.Bounds.Height <= 0)
                        warnings.Add($"{panel.Name} unavailable button {button.Content}");
                    else if (!bounds.Inflate(1).Contains(new Rect(origin.Value, button.Bounds.Size)) &&
                             !button.GetVisualAncestors().OfType<ScrollViewer>().Any(s => s.Extent.Width > s.Viewport.Width))
                        warnings.Add($"{panel.Name} clipped button {button.Content}");
                }
            }
        }
        return warnings;
    }

    public static void Test()
    {
        var shell = new Grid { Name = "StatusGroups" };
        shell.Children.Add(new Border());
        shell.Children.Add(new Border());
        var window = new Window { Width = 1024, Height = 600, Content = shell };
        try
        {
            window.Show();
            window.UpdateLayout();
            if (!Check(window).Any(s => s.Contains("overlap"))) throw new Exception("Undetected header overlap");
            var scene = new Grid();
            scene.Children.Add(new Border());
            scene.Children.Add(new Border());
            window.Content = scene;
            window.UpdateLayout();
            if (Check(window).Count != 0) throw new Exception("Intentional overlap reported");
        }
        finally { window.Close(); }
    }
}
