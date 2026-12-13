using System.Security.Cryptography;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using SkiaSharp;

namespace AvaloniaApplication1.UIValidation;

internal sealed class Preview(string folder, string view, string[] args)
{
    public bool Fast => args.Contains("--fast");
    private readonly string? _target = args.FirstOrDefault(x => x.StartsWith("--target="))?[9..];

    public void Clear()
    {
        foreach (var file in new[] { "ui_preview.png", "ui_before.png", "ui_diff.png", "ui_summary.txt", "ui_tree.json" })
            File.Delete(Path.Combine(folder, file));
    }

    private static IEnumerable<Control> Controls(Control root) =>
        root.GetVisualDescendants().OfType<Control>().Prepend(root)
            .Where(c => c.IsEffectivelyVisible && c.Bounds.Width > 0 && c.Bounds.Height > 0);

    public Control Select(Window window)
    {
        if (_target == null) return window;
        var matches = Controls(window).Where(c => c.Name == _target).ToArray();
        if (matches.Length == 0)
            matches = Controls(window).Where(c => c.GetType().Name == _target).ToArray();
        if (matches.Length != 1)
            throw new InvalidOperationException($"Target '{_target}' has {matches.Length} visible matches. Specify a unique x:Name or type.");
        return matches[0];
    }

    private static Rect Bounds(Control control, Window window) =>
        control.TransformToVisual(window) is { } matrix
            ? new Rect(control.Bounds.Size).TransformToAABB(matrix)
            : throw new InvalidOperationException("Detached preview control.");

    public void Save(Bitmap frame, Window window, Control root)
    {
        using var stream = new MemoryStream();
        frame.Save(stream);
        stream.Position = 0;
        using var full = SKBitmap.Decode(stream) ?? throw new IOException("Invalid frame.");
        var rect = Bounds(root, window);
        var scale = window.RenderScaling;
        var area = new SKRectI(Math.Max(0, (int)Math.Floor(rect.Left * scale)),
            Math.Max(0, (int)Math.Floor(rect.Top * scale)),
            Math.Min(full.Width, (int)Math.Ceiling(rect.Right * scale)),
            Math.Min(full.Height, (int)Math.Ceiling(rect.Bottom * scale)));
        using var crop = new SKBitmap();
        if (area.Width <= 0 || area.Height <= 0 || !full.ExtractSubset(crop, area))
            throw new IOException("Target outside captured area.");

        var nodes = Controls(root).ToArray();
        var lines = new List<string> { $"{view} / {_target ?? "window"} | {crop.Width}x{crop.Height}px | {nodes.Length} visible controls" };
        var warnings = new List<string>();
        foreach (var c in nodes)
        {
            if (c != root && (c.Name?.StartsWith("PART_") == true ||
                (c.Name == null && c is not (TextBlock or Button or TextBox or UserControl)))) continue;
            var b = Bounds(c, window);
            var label = $"{c.GetType().Name} {c.Name}".TrimEnd();
            if (lines.Count <= 30)
                lines.Add($"{label} ({b.X-rect.X:0},{b.Y-rect.Y:0}) {b.Width:0}x{b.Height:0}");
            if (c is TextBlock text && text.TextLayout.TextLines.Any(l => l.HasOverflowed || l.HasCollapsed))
                warnings.Add($"{label} at {b.X:0},{b.Y:0}: overflow or ellipsis");
        }
        lines.Insert(1, $"Text warnings: {warnings.Count}");
        lines.InsertRange(2, warnings.Take(10));
        var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(view.ToUpperInvariant() + "|" + _target)));
        var history = Directory.CreateDirectory(Path.Combine(folder, "ui_history")).FullName;
        var previous = Path.Combine(history, key + ".png");
        if (args.Contains("--diff"))
            lines.Insert(1, File.Exists(previous) ? Compare(previous, crop) : "Initial baseline saved.");
        var layout = LayoutAudit.Check(window);
        lines.InsertRange(1, new[] { $"Layout warnings: {layout.Count}" }.Concat(layout.Take(12)));
        var summary = Path.Combine(folder, "ui_summary.txt");
        File.WriteAllLines(summary, lines);
        Console.WriteLine(string.Join(Environment.NewLine, lines.Take(4)));
        var temp = previous + ".tmp";
        Write(crop, temp);
        File.Move(temp, previous, true);
        File.Copy(previous, Path.Combine(folder, "ui_preview.png"));
    }

    private static void Write(SKBitmap bitmap, string path)
    {
        using var png = bitmap.Encode(SKEncodedImageFormat.Png, 100) ?? throw new IOException("PNG encoding failed.");
        using var output = File.Create(path);
        png.SaveTo(output);
    }

    private string Compare(string previous, SKBitmap current)
    {
        using var before = SKBitmap.Decode(previous) ?? throw new IOException("Invalid baseline.");
        File.Copy(previous, Path.Combine(folder, "ui_before.png"));
        using var diff = new SKBitmap(Math.Max(before.Width, current.Width), Math.Max(before.Height, current.Height));
        diff.Erase(SKColors.Transparent);
        int changed = 0;
        for (int y = 0; y < diff.Height; y++)
        for (int x = 0; x < diff.Width; x++)
        {
            bool oldPixel = x < before.Width && y < before.Height;
            bool newPixel = x < current.Width && y < current.Height;
            if (oldPixel == newPixel && (!oldPixel || before.GetPixel(x,y) == current.GetPixel(x,y))) continue;
            diff.SetPixel(x, y, SKColors.Magenta);
            changed++;
        }
        Write(diff, Path.Combine(folder, "ui_diff.png"));
        return $"Changed pixels: {changed} / {diff.Width * diff.Height} (previous {before.Width}x{before.Height})";
    }
}
