using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Panels;
using System.Text;
using System.Xml;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestSvg(DrawingStudio? studio)
    {
        const string text = "<svg viewBox='0 0 100 100'><circle cx='50' cy='50' r='45' fill='#17879D'/><path d='M32 24 L80 50 L32 76 Z' fill='#FFFFFF'/><image href='ignored.png'/></svg>";
        using var input = new MemoryStream(Encoding.UTF8.GetBytes(text));
        var (symbol, skipped) = SvgSymbolReader.Read(input,"Привод");
        if (symbol.Parts.Count != 2 || symbol.Parts[1].Points.Count != 3 || !skipped.Contains("image"))
            throw new Exception("SVG import mismatch");
        studio?.ImportSymbol(symbol, skipped);
        using var invalid = new MemoryStream(Encoding.UTF8.GetBytes("<!DOCTYPE svg><svg/>"));
        try { SvgSymbolReader.Read(invalid,"ignored"); }
        catch (XmlException) { return; }
        throw new Exception("DTD accepted");
    }
}
