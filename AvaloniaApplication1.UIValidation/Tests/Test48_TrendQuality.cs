using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestTrendQuality()
    {
        using var core = new MockDataCoreService();
        using var pen = new TrendPenViewModel(new TrendPenConfig { Source = new() { ConnId = "c", Address = "a" } }, core);
        if (!double.IsNaN(pen.LatestValue)) throw new Exception("Missing sample became zero");
        using var display = new ValueDisplayViewModel(new ValueDisplayConfig { Source = new() { ConnId = "c", Address = "a" } },
            core, new AvaloniaApplication1.Services.ProjectContextService());
        display.ApplySnapshot(new("test", 0, TagQuality.Stale, DateTime.UtcNow));
        if (display.DisplayValue != "Устарело") throw new Exception("Stale value treated as live");
        display.ApplySnapshot(new("test", 0, TagQuality.Good, DateTime.UtcNow));
        if (!display.DisplayValue.Contains('0')) throw new Exception("Zero hidden after recovery");
        void Sample(double n, TagQuality quality)
        {
            core.PublishTag(new TagData("c", "a", n, quality));
            pen.PushSample();
        }
        Sample(0, TagQuality.Good);
        Sample(150, TagQuality.Stale);
        if (pen.LatestFormatted != "Устарело") throw new Exception("Stale sample");
        Sample(-10, TagQuality.CommFailure);
        Sample(4, TagQuality.Good);
        if (pen.StatMin != 0 || pen.StatMax != 4 || !double.IsNaN(pen.Values[^2]) || pen.LatestValue != 4)
            throw new Exception("Trend gap or range failed");
    }
}
