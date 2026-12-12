using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.UIValidation;

internal static class DrawingSamples
{
    private const string Ink = "#D5E9F7";
    private const string Water = "#248BCA";
    private const string Wall = "#23384E";

    public static IEnumerable<GraphicConfig> Create(bool light)
    {
        static GraphicConfig Item(string title, int x, int y, int w, int h, params GraphicPart[] parts) =>
            new() { Title = title, Position = new WidgetPosition { Col = x, Row = y, SizeX = w, SizeY = h }, Parts = [.. parts] };
        GraphicPart Label(string text) => new() { Kind = GraphicKind.Text, Text = text, Fill = light ? Wall : Ink };
        static GraphicPart Model(double level) => new() { X = .02, Y = .94 - level, Width = .96, Height = level,
            Fill = Water, Thickness = 0 };
        static GraphicPart Rim(double y, string fill) => new() { Kind = GraphicKind.Ellipse,
            Y = y, Height = .12, Fill = fill, Stroke = Ink };
        yield return Item("Поток", 6, 10, 16, 3, new GraphicPart
        {
            Kind = GraphicKind.Polyline, Stroke = Water, Thickness = 8,
            Points = [new(0,0), new(.3,0), new(.3,.8), new(.7,.8), new(.7,0), new(1,0)]
        });
        foreach (var (x, number, level) in new[] { (3, "01", .62), (20, "02", .32) })
        {
            yield return Item("Аппарат " + number, x, 3, 5, 9,
                Rim(.88, Water),
                new GraphicPart { Y = .06, Height = .88, Fill = Wall, Stroke = Ink },
                Model(level),
                new GraphicPart { Kind = GraphicKind.Ellipse, X = .02, Y = .88 - level, Width = .96,
                    Height = .12, Fill = "#47BAEE", Thickness = 0 },
                Rim(0, Wall),
                new GraphicPart { Kind = GraphicKind.Text, Text = "T-" + number, X = .22, Y = .16,
                    Width = .56, Height = .12, Fill = Ink });
            yield return Item("Уровень", x, 13, 5, 1, Label(number == "01" ? "70 %" : "36 %"));
        }
        yield return Item("Обозначение", 12, 15, 4, 1, Label("P-01"));
        yield return Item("Насос P-01", 12, 10, 4, 4,
            new GraphicPart { Kind = GraphicKind.Ellipse, Fill = Wall, Stroke = Ink, Thickness = 4 },
            new GraphicPart { Kind = GraphicKind.Polygon, Fill = "#32CFAB", Stroke = "#32CFAB",
                Points = [new(.35,.22), new(.79,.5), new(.35,.78)] });
    }
}
