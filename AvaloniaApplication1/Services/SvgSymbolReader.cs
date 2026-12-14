using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public static class SvgSymbolReader
{
    public static (GraphicConfig Symbol, string[] Skipped) Read(Stream input, string name)
    {
        using var reader = XmlReader.Create(input, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 2_000_000
        });
        var root = XDocument.Load(reader).Root;
        if (root?.Name.LocalName != "svg") throw new FormatException("Ожидается документ SVG");
        var box = Numbers(root.Attribute("viewBox")?.Value ?? "");
        if (box.Length != 4) box = [0,0,Number(root,"width"),Number(root,"height")];
        var (x0,y0,width,height) = (box[0],box[1],box[2],box[3]);
        if (width <= 0 || height <= 0) throw new FormatException("Укажите viewBox или размер SVG");
        var graphic = new GraphicConfig { Title = name, Position = new() { Col = 1, Row = 1,
            SizeX = 6, SizeY = (int)Math.Clamp(Math.Round(6*height/width),1,100) } };
        var skipped = new HashSet<string>();
        var count = 0;
        foreach (var el in root.Descendants())
        {
            if (++count > 5000 || graphic.Parts.Count >= 512) throw new FormatException("Слишком много элементов SVG");
            string kind = el.Name.LocalName;
            if (kind is "title" or "desc" or "g" or "metadata") continue;
            if (el.Ancestors().Any(e => e != root && e.Name.LocalName != "g")) continue;
            if (el.AncestorsAndSelf().Any(e => e.Attribute("transform") != null)) { skipped.Add("transform"); continue; }
            string Paint(string key,string fallback)
            {
                var color = el.AncestorsAndSelf().Select(e => e.Attribute(key)?.Value).FirstOrDefault(v => v != null) ?? fallback;
                if (color == "none") return "#00000000";
                if (color.StartsWith("url(",StringComparison.OrdinalIgnoreCase)) { skipped.Add("url"); return fallback; }
                return color;
            }
            try
            {
                if (el.Attribute("style") != null) skipped.Add("style");
                var part = new GraphicPart { Fill = Paint("fill","#000000"), Stroke = Paint("stroke","#00000000"),
                    Thickness = Math.Clamp(Number(el,"stroke-width",1),0,40) };
                double x = Number(el,"x"), y = Number(el,"y"), w = Number(el,"width"), h = Number(el,"height");
                switch (kind)
                {
                    case "rect": part.Kind = GraphicKind.Rectangle; break;
                    case "circle": case "ellipse":
                        part.Kind = GraphicKind.Ellipse;
                        w = 2*Number(el,kind == "circle" ? "r" : "rx");
                        h = 2*Number(el,kind == "circle" ? "r" : "ry");
                        x = Number(el,"cx") - w/2; y = Number(el,"cy") - h/2;
                        break;
                    case "text":
                        part.Kind = GraphicKind.Text; part.Text = el.Value;
                        h = Number(el,"font-size",12); w = Math.Min(width, Math.Max(h,part.Text.Length*h*.6)); y -= h;
                        break;
                    case "line": case "polygon": case "polyline": case "path":
                        var data = el.Attribute("d")?.Value ?? "";
                        if (kind == "path" && !Regex.IsMatch(data, @"^\s*M[-0-9.,+\sL]+[Zz]?\s*$"))
                        { skipped.Add("path (кривые или относительные координаты)"); continue; }
                        double[] pts = kind switch
                        {
                            "line" => [Number(el,"x1"),Number(el,"y1"),Number(el,"x2"),Number(el,"y2")],
                            "path" => Numbers(data.Trim().TrimEnd('Z','z').Replace('M',' ').Replace('L',' ')),
                            _ => Numbers(el.Attribute("points")?.Value ?? "")
                        };
                        bool closed = kind == "polygon" || data.TrimEnd().EndsWith("z",StringComparison.OrdinalIgnoreCase);
                        if (pts.Length < (closed ? 6 : 4) || pts.Length % 2 != 0 || pts.Length > 8192) throw new FormatException();
                        part.Kind = closed ? GraphicKind.Polygon : kind == "line" ? GraphicKind.Line : GraphicKind.Polyline;
                        for (int i=0; i<pts.Length; i+=2) part.Points.Add(new((pts[i]-x0)/width,(pts[i+1]-y0)/height));
                        graphic.Parts.Add(part);
                        continue;
                    default: skipped.Add(kind); continue;
                }
                if (w <= 0 || h <= 0) throw new FormatException();
                part.X = (x-x0)/width; part.Y = (y-y0)/height;
                part.Width = w/width; part.Height = h/height;
                graphic.Parts.Add(part);
            }
            catch (FormatException) { skipped.Add(kind); }
        }
        if (graphic.Parts.Count == 0) throw new FormatException("Нет поддерживаемых фигур. " + string.Join(", ",skipped));
        return (graphic, skipped.ToArray());
    }

    private static double Number(XElement e, string name, double fallback = 0) =>
        e.Attribute(name) is { } a ? Parse(a.Value.Replace("px","")) : fallback;
    private static double Parse(string raw) =>
        double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture,out var value) &&
        double.IsFinite(value) && Math.Abs(value) < 1e8 ? value : throw new FormatException("Координаты SVG");
    private static double[] Numbers(string text) =>
        text.Split([' ', ',', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(Parse).ToArray();
}
