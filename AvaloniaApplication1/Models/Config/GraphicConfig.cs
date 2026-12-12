using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AvaloniaApplication1.Models.Config;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum GraphicKind { Rectangle, Ellipse, Text, Line, Polyline, Polygon }

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum GraphicAction { None, Color, Visibility, Rotation, Opacity, MoveX, MoveY, Scale, Text }

public readonly record struct Vertex(double X, double Y);

// Coordinates are relative to the symbol and survive changes to the grid and zoom.
public sealed class GraphicPart
{
    public GraphicKind Kind { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; } = 1;
    public double Height { get; set; } = 1;
    public List<Vertex> Points { get; set; } = new();
    public string Text { get; set; } = "Текст";
    public string Fill { get; set; } = "#3077B5";
    public string Stroke { get; set; } = "#79C5FF";
    public int Angle { get; set; }
    public double Thickness { get; set; } = 2;
    public string TagId { get; set; } = "";
    public GraphicAction Action { get; set; }
    public double Minimum { get; set; }
    public double Maximum { get; set; } = 100;
    public string ActiveFill { get; set; } = "#22C55E";
    public double Amplitude { get; set; } = 90;
}

public sealed class GraphicConfig : WidgetConfig
{
    public GraphicConfig() { Type = "Graphic"; ShowTitle = ShowBorder = false; }
    public List<GraphicPart> Parts { get; set; } = new();
}
